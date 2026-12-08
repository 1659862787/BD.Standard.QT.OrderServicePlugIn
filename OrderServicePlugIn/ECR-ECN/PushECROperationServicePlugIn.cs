using BD.Standard.FOM.Program.Utils;
using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using Kingdee.K3.PLM.App.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace BD.Standard.QT.OrderServicePlugIn.ECR_ECN
{
    [HotUpdate]
    [Description("ECR-ECN操作插件(执行人分组)")]
    public class PushECROperationServicePlugIn : AbstractPLMOperationServicePlugIn

    {
        public override void OnPreparePropertys(PreparePropertysEventArgs e)
        {
            base.OnPreparePropertys(e);
            List<Kingdee.BOS.Core.Metadata.FieldElement.Field> fields = this.BusinessInfo.GetFieldList();
            foreach (var item in fields)
            {
                e.FieldKeys.Add(item.Key);
            }
        }
        public override void EndOperationTransaction(EndOperationTransactionArgs e)
        {
            base.EndOperationTransaction(e);
            try
            {
                Logger logger = new Logger(@"C:\BdStandPlugin\ECR-ECN", DateTime.Now.ToString("yyyy-MM-dd") + ".txt");
                IOperationResult operationResult = new OperationResult();
                foreach (var DataObject in e.DataEntitys)
                {
                    // 规则校验（提前做）
                    //if ( Convert.ToInt64(DataObject["ChargeUserId_Id"]) != Context.UserId)
                    //{
                    //    throw new KDBusinessException("", "不符合只有负责人才可以创建变更单的规则!");
                    //}

                    DynamicObjectCollection allEntries = (DynamicObjectCollection)DataObject["ChangeObjectEntity"];

                    if (allEntries == null || allEntries.Count == 0)
                    {
                        throw new KDBusinessException("", "变更对象为空，无法下推ECN！");

                    }

                    // 按 Assign 分组（使用 Id 作为 key）
                    var groups = new Dictionary<string, List<DynamicObject>>();
                    foreach (DynamicObject entry in allEntries)
                    {
                        DynamicObject executor = (DynamicObject)entry["Assign1"];
                        //string processorId = string.IsNullOrEmpty(executor["F_QT_ISRD"]?.ToString()) ? "0" : executor["F_QT_ISRD"].ToString();
                        string processorId = executor[0].ToString();
                        if (!groups.ContainsKey(processorId))
                        {
                            groups[processorId] = new List<DynamicObject>();
                        }
                        groups[processorId].Add(entry);

                    }

                    if (groups.Count == 0)
                    {
                        throw new KDBusinessException("", "未找到有效的执行人，请检查变更对象中的执行人字段！");
                    }

                    // 收集所有操作结果，最后统一显示


                    foreach (var group in groups)
                    {
                        // 克隆原始单据（包含分录体）
                        DynamicObject clonedEcr = OrmUtils.Clone(DataObject, true, false) as DynamicObject;

                        // 获取原有的分录体集合（这是关键！不能 new）
                        DynamicObjectCollection originalEntries = (DynamicObjectCollection)clonedEcr["ChangeObjectEntity"];

                        // 清空原有明细
                        originalEntries.Clear();

                        // 将当前分组的明细逐个克隆并添加进去
                        foreach (var item in group.Value)
                        {
                            DynamicObject clonedEntry = OrmUtils.Clone(item, true, false) as DynamicObject;
                            originalEntries.Add(clonedEntry);
                        }
                        // 现在 clonedEcr 的分录体已更新为当前分组，且未破坏只读约束
                        operationResult = new PushHelper2(this.PLMContext, base.Context).PushEcnByGroup(PLMContext, clonedEcr, operationResult); // 调用新方法
                    }
                    // 统一显示所有结果
                    //var allMessages = new OperateResultCollection();
                    //foreach (var result in allOperationResults)
                    //{
                    //    var messages = OperationResultHelper.GetResults(result);
                    //    if (messages != null)
                    //    {
                    //        foreach (var msg in messages)
                    //        {
                    //            allMessages.Add(msg);
                    //        }
                    //    }
                    //}

                }
                this.OperationResult.MergeResult(operationResult);

            }
            catch (Exception ex)
            {
                throw new KDBusinessException("", ex.Message);

            }
        }
    }
}
