using BD.Standard.FOM.Program.Utils;
using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.Bill;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.List;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Resource;
using Kingdee.K3.PLM.CFG.Common.BusinessEntity.Manager;
using Kingdee.K3.PLM.CFG.Common.BusinessEntity.Manager.Base;
using Kingdee.K3.PLM.CFG.Common.Core.Configuration.BillConvert;
using Kingdee.K3.PLM.CFG.Common.Core.ViewProxy;
using Kingdee.K3.PLM.Common.BusinessEntity.View;
using Kingdee.K3.PLM.Common.Core.BOSBridge;
using Kingdee.K3.PLM.Common.Core.Operation;
using Kingdee.K3.PLM.Common.Core.ServiceHelper;
using Kingdee.K3.PLM.Common.Framework.Exceptions;
using Kingdee.K3.PLM.STD.Common.BusinessEntity.EngineeringChange;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BD.Standard.QT.OrderServicePlugIn
{
    public class PushHelper2
    {
        public Context Context = null;
        public PLMContext PLMContext = null;
        public IBillView billView = null;
        public IListView listView = null;

        public PushHelper2(PLMContext plmContext, Context context)
        {
            this.PLMContext = plmContext;
            this.Context = context;
        }

        public PushHelper2(PLMContext plmContext, Context context, IBillView billView)
        {
            this.PLMContext = plmContext;
            this.Context = context;
            this.billView = billView;
        }
        public PushHelper2(PLMContext plmContext, Context context, IListView listView)
        {
            this.PLMContext = plmContext;
            this.Context = context;
            this.listView = listView;
        }

        /// <summary>
        /// 变更申请单根据选中行进行下推变更单
        /// </summary>
        /// <param name="ctx"></param>
        /// <param name="ecr"></param>
        /// <param name="ECRUpdateSql"></param>
        /// <param name="ListEntryKeys"></param>
        /// <returns></returns>
        public IOperationResult PushEcn(PLMContext ctx, DynamicObject ecr, StringBuilder ECRUpdateSql, Dictionary<long, string> ListEntryKeys, IOperationResult operationResult)
        {
            return DoPushEcn(ctx, ecr, ECRUpdateSql, ListEntryKeys, operationResult);
        }

        /// <summary>
        /// 变更申请单根据执行人分组下推变更单
        /// </summary>
        /// <param name="ctx"></param>
        /// <param name="ecr"></param>
        /// <returns></returns>
        public IOperationResult PushEcnByGroup(PLMContext ctx, DynamicObject ecr, IOperationResult operationResult)
        {
            // 此时 ecr 已裁剪为单组明细，直接使用全部行
            var entryIds = ((DynamicObjectCollection)ecr["ChangeObjectEntity"])
                .Cast<DynamicObject>()
                  .Select(x => new
                  {
                      Id = (long)x["Id"],
                      Name = Convert.ToString(((DynamicObject)x["Assign1"])[0]) // 假设另一个字段叫 EntryName，且是字符串类型
                  })
                .ToList();
            foreach (var item in entryIds)
            {

            }

            Dictionary<long, string> dictionary = entryIds.ToDictionary(x => x.Id, x => x.Name); // 转换为字典，键为 Id，值为 Name

            return DoPushEcn(ctx, ecr, null, dictionary, operationResult);
        }

        private IOperationResult DoPushEcn(PLMContext ctx, DynamicObject ecr, StringBuilder ECRUpdateSql, Dictionary<long, string> dictionary, IOperationResult operationResult)
        {

            string Logpath = @"C:\import\" + DateTime.Now.ToString("yyyyMM");
            Logger logger = new Logger(Logpath, DateTime.Now.ToString("yyyy-MM-dd") + ".txt");

            if (ecr == null) return null;

            long ecrId = Convert.ToInt64(ecr["Id"]);

            // 🔍 关键：校验是否已存在关联 ECN
            if (dictionary != null && dictionary.Count > 0)
            {
                if (!ExiesECN(dictionary))
                {
                    //SaveOperationResult result = new SaveOperationResult();
                    operationResult.IsSuccess = false;
                    //operationResult.OperateResult.Add(OperationResultHelper.CreateOperateResult(
                    //    ecrId.ToString(), 0,
                    //    ResManager.LoadKDString("下推变更单失败", "120038000015754", SubSystemType.PLM),
                    //    false,
                    //    ResManager.LoadKDString("已经存在相关联变更单，不允许再下推！", "120038000015755", SubSystemType.PLM),
                    //    MessageType.Warning));

                    operationResult.OperateResult.Add(new OperateResult()
                    {
                        SuccessStatus = false,
                        Name = "下推变更单失败",
                        Message = "已经存在相关联变更单，不允许再下推！",
                        MessageType = MessageType.Warning,
                        PKValue = 0,
                    });


                    return operationResult;
                }
            }

            DefaultConvertPolicy policy = ConvertPolicyManager.Instance.GetPolicy(ctx, StandardCategoryType.ECR, StandardCategoryType.ECN);

            using (CommonViewProxy commonViewProxy = new CommonViewProxy(
                ctx,
                CategoryManager.Instance.GetFormIdByCategory(ctx, 1070200000000000000L, true),
                false))
            {
                IBillView emptyView = commonViewProxy.GetEmptyView(null);
                ECRManager.Instance.SetHeadFieldValue(ctx, commonViewProxy,
                    PLMBusinessDataServiceHelper.Load(ctx, "PLM_CFG_ECRCONVERT",
                        $"FCategoryID = {1070100000000000000L} AND FSTARTUP = '1'").ToArray(),
                    emptyView, ecr);

                DynamicObject ecnCategory = CategoryManager.Instance.Get(ctx, 1070200000000000000L);
                DynamicObject dataObject = emptyView.Model.DataObject;

                dataObject["CategoryID"] = ecnCategory;
                dataObject["CategoryID_Id"] = ecnCategory["Id"];
                dataObject["ApplyId"] = ecr;
                dataObject["ApplyId_Id"] = ecrId;
                dataObject["FinishDate"] = ecr["CompleteDate"];
                BaseObjectManager.Instance(ctx).SetIcon(ctx, dataObject);

                // 👇 这里是关键：SetEntityRowsValue 会复制 ecr 中的 ChangeObjectEntity
                // 所以必须确保传入的 ecr 是“裁剪后”的（新逻辑）或“完整但只关心部分行”（旧逻辑）
                CommonViewProxyManager.Instance.SetEntityRowsValue(commonViewProxy, policy.EntityMaps, emptyView, ecr);

                // 如果是旧逻辑（传了 listEntryKeys），需要设置 FECRENTRY
                if (dictionary != null && dictionary.Count > 0)
                {
                    DynamicObjectCollection targetEntries = (DynamicObjectCollection)dataObject["ChangeObjectEntity"];
                    // 注意：targetEntries 的数量可能 ≠ listEntryKeys.Count（如果策略映射了更多字段）
                    // 更安全的做法：只处理前 N 行，或按 ID 匹配（但通常顺序一致）
                    for (int i = 0; i < Math.Min(dictionary.Count, targetEntries.Count); i++)
                    {
                        targetEntries[i]["FECRENTRY"] = dictionary.Keys.ElementAt(i);
                        targetEntries[i]["Assign1_ID"] = dictionary.Values.ElementAt(i);
                    }
                }
                AbstractFormOperation saveOp = emptyView.GetFormOperation("Save") as AbstractFormOperation;
                if (saveOp == null)
                    throw new PLMException(0, ResManager.LoadKDString("没有找到相关保存的处理！", "120038000015757", SubSystemType.PLM));

                saveOp.Option.SetVariableValue("TBECRPUSHECN", true);
                OperationHelper.MarkBackCalling(saveOp.Option);
                bool executed = saveOp.Execute();

                try
                {
                    operationResult = saveOp.Option.GetVariableValue<IOperationResult>("_DynamicFormOperationResult_");
                }
                catch
                {
                    throw new PLMException(0, ResManager.LoadKDString("保存失败！", "120038000015756", SubSystemType.PLM));
                }

                if (!executed || !operationResult.IsSuccess)
                {
                    operationResult.IsSuccess = false;
                }
                else
                {
                    string ecnName = $"{dataObject["Name"]}({dataObject["Code"]})";

                    operationResult.IsSuccess = true;
                    operationResult.OperateResult.Add(new OperateResult()
                    {
                        SuccessStatus = true,
                        Name = ecnName,
                        Message = "下推变更单成功完成！",
                        MessageType = MessageType.Normal,
                        PKValue = 0,
                    });



                    long chargeUserId = Convert.ToInt64(dataObject["ChargeUserId_Id"]);

                    long[] longs = dictionary.Select(item => Convert.ToInt64(item.Value)).ToArray();


                    if (chargeUserId > 0)
                    {
                        // 可选：执行更新 SQL（如标记已下推）
                        // if (ECRUpdateSql != null && ecr["ChangeObjectEntity"] is DynamicObjectCollection coll && coll.Count > 0)
                        //     DBUtils.Execute(ctx.BOSContext, ECRUpdateSql.ToString());

                        string title = ResManager.LoadKDString("负责变更任务下达通知", "120038000015759", SubSystemType.PLM);
                        string content = string.Format(
                            ResManager.LoadKDString("{0} {1} 变更单", "120038000015760", SubSystemType.PLM),
                            dataObject["Code"], dataObject["Name"]);
                        MessageSendManager.Instance.Send(ctx, title, content, Convert.ToInt64(dataObject["Id"]), title, longs);
                    }
                }

                //billView?.Refresh();
                //listView?.Refresh();
                return operationResult;
            }
        }

        private bool ExiesECN(Dictionary<long, string> dictionary)
        {
            StringBuilder stringBuilder = new StringBuilder();
            foreach (long key in dictionary.Keys)
            {
                stringBuilder.Append(key);
                stringBuilder.Append(",");
            }
            stringBuilder.Remove(stringBuilder.Length - 1, 1);
            string text = string.Format("SELECT  FECRENTRY FROM T_PLM_STD_EC_ITEM WHERE FECRENTRY IN({0}) AND FID IN(SELECT FID FROM T_PLM_PDM_BASE)", stringBuilder);
            return DBUtils.ExecuteDynamicObject(Context, text, null, null, CommandType.Text, new SqlParam[0]).Count == 0;
        }
    }
}
