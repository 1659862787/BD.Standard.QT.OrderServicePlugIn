using BD.Standard.FOM.Program.Utils;
using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.List.PlugIn.Args;
using Kingdee.BOS.Orm;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Resource;
using Kingdee.BOS.Util;
using Kingdee.K3.PLM.Business.PlugIn;
using Kingdee.K3.PLM.CFG.Common.BusinessEntity.CategoryStatus;
using Kingdee.K3.PLM.Common.BusinessEntity.Operation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Text;

namespace BD.Standard.QT.OrderServicePlugIn.ECR_ECN
{
    [Kingdee.BOS.Util.HotUpdate]
    [Description("ECR-ECN(执行人分组)")]
    public class ECRBillFormPlugin : AbstractPLMBillPlugIn
    {

        Logger logger = new Logger(@"C:\BdStandPlugin\ECR-ECN", DateTime.Now.ToString("yyyy-MM-dd") + ".txt");


        public override void AfterDoOperation(AfterDoOperationEventArgs e)
        {
            base.AfterDoOperation(e);
            string strOperationName = e.Operation.Operation.ToString();
            //string strOperationName = e.Operation.FormOperation.Operation.ToString();
            logger.WriteLog("ECR表单操作前：" + strOperationName);
            if (strOperationName.EqualsIgnoreCase("PLMOP_1054_AL"))
            {
                // 规则校验（提前做）
                if (CategoryRule.Instance.Check(this.PLMContext, this.Model.DataObject, "R1")
                    && Convert.ToInt64(this.PLMView.CurrentView.Model.DataObject["ChargeUserId_Id"]) != this.PLMContext.UserId)
                {
                    this.PLMView.ShowNotificationMessage(
                        ResManager.LoadKDString("不符合只有负责人才可以创建变更单的规则!", "120036000015333", SubSystemType.PLM, new object[0]),
                        "", MessageBoxType.Advise);
                    return;
                }

                DynamicObject originalEcr = this.Model.DataObject;
                DynamicObjectCollection allEntries = (DynamicObjectCollection)originalEcr["ChangeObjectEntity"];

                if (allEntries == null || allEntries.Count == 0)
                {
                    this.View.ShowErrMessage("变更对象为空，无法下推ECN！");
                    return;
                }

                // 按 Assign 分组（使用 Id 作为 key）
                var groups = new Dictionary<string, List<DynamicObject>>();
                foreach (DynamicObject entry in allEntries)
                {
                    DynamicObject executor = (DynamicObject)entry["Assign1"];
                    //string processorId = string.IsNullOrEmpty(executor["F_QT_ISRD"]?.ToString()) ? "0" : executor["F_QT_ISRD"].ToString();
                    string processorId = executor[0].ToString();
                    logger.WriteLog("分组执行人：" + processorId);
                    if (!groups.ContainsKey(processorId))
                    {
                        groups[processorId] = new List<DynamicObject>();
                    }
                    groups[processorId].Add(entry);
                    logger.WriteLog("分组执行人状态：" + processorId);
                    
                }

                if (groups.Count == 0)
                {
                    this.View.ShowErrMessage("未找到有效的执行人，请检查变更对象中的执行人字段！");
                    return;
                }

                // 收集所有操作结果，最后统一显示
                var allOperationResults = new List<IOperationResult>();

                foreach (var group in groups)
                {
                    // 克隆原始单据（包含分录体）
                    DynamicObject clonedEcr = OrmUtils.Clone(originalEcr, true, false) as DynamicObject;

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
                    logger.WriteLog("分组：" + group.Key);
                    logger.WriteLog("分组执行人明细数量：" + originalEntries.Count);
                    // 现在 clonedEcr 的分录体已更新为当前分组，且未破坏只读约束
                    IOperationResult result = new PushHelper(base.PLMContext, base.Context, base.View).PushEcnByGroup(PLMContext, clonedEcr); // 调用新方法
                    allOperationResults.Add(result);
                    
                        var messages = OperationResultHelper.GetResults(result);
                        if (messages != null)
                        {
                            foreach (var msg in messages)
                            {
                                logger.WriteLog("下推消息：" + msg.Message);
                            }
                        }
                    
                }

                // 统一显示所有结果
                var allMessages = new OperateResultCollection();
                foreach (var result in allOperationResults)
                {
                    var messages = OperationResultHelper.GetResults(result);
                    if (messages != null)
                    {
                        foreach (var msg in messages)
                        {
                            allMessages.Add(msg);
                        }
                    }
                }
                this.PLMView.ShowOperateResult(allMessages, null);
            }
        
        }

        /// <summary>
        /// 保存赋值
        /// 赋值逻辑：执行人为空且创建人在职：执行人=创建人，创建人离职：执行人=null
        /// </summary>
        private void SetValueColumns()
        {
            DynamicObjectCollection dynEntity = GetDataEntityById();

            if (dynEntity == null || dynEntity.Count == 0)
                return;

            for (int i = 0; i < dynEntity.Count; i++)
            {
                // 执行人
                DynamicObjectCollection dynExecutor = dynEntity[i]["Assign"] as DynamicObjectCollection;

                // 创建人
                DynamicObject dynCreator = dynEntity[i]["F_BNL_CreatorId"] as DynamicObject;
                if (dynCreator == null)
                    continue;

                long lId = Convert.ToInt64(dynCreator["Id"]);
                // 在职状态
                string strJobStatus = dynCreator["F_BNL_JobStatus"] == null ? string.Empty : dynCreator["F_BNL_JobStatus"].ToString();

                if (!strJobStatus.IsNullOrEmptyOrWhiteSpace() && dynExecutor.Count == 0 && strJobStatus == "A")
                {
                    this.View.Model.SetItemValueByID("FAssign", lId, i);
                    this.View.InvokeFieldUpdateService("FAssign", i);
                }
                else
                {
                    this.View.Model.SetItemValueByID("FAssign", 0, i);
                    this.View.InvokeFieldUpdateService("FAssign", i);
                }
            }

            this.View.UpdateView("FAssign");
        }

        /// <summary>
        /// 提交校验
        /// </summary>
        /// <returns></returns>
        private string ValidateAndSetExecutor()
        {
            DynamicObjectCollection dynEntity = GetDataEntityById();

            if (dynEntity == null || dynEntity.Count == 0)
                return null;

            List<int> invalidRows = new List<int>(); // 用于记录不合规的行号

            for (int i = 0; i < dynEntity.Count; i++)
            {
                // 执行人
                DynamicObjectCollection dynExecutor = dynEntity[i]["Assign"] as DynamicObjectCollection;

                // 创建人
                DynamicObject dynCreator = dynEntity[i]["F_BNL_CreatorId"] as DynamicObject;
                if (dynCreator == null)
                    continue;

                string jobStatus = dynCreator["F_BNL_JobStatus"]?.ToString() ?? string.Empty;

                if (dynExecutor.Count == 0)
                {
                    if (!string.Equals(jobStatus, "A", StringComparison.OrdinalIgnoreCase))
                    {
                        invalidRows.Add(i + 1);
                    }
                }
            }

            // 提交时：若有不合规行，统一提示
            if (invalidRows.Count > 0)
            {
                string rowsText = string.Join("、", invalidRows);
                return $"第{rowsText}行【执行人】为空且【创建人】已离职，请手动指定执行人！";
            }

            return null; // 校验通过
        }

        /// <summary>
        /// 根据单据体标识获取单据体数据包
        /// </summary>
        /// <returns></returns>
        private DynamicObjectCollection GetDataEntityById()
        {
            var datasouce = this.View.BillBusinessInfo.GetEntity("FChangeObjectEntity");
            var entity = Model.GetEntityDataObject(datasouce);

            return entity;
        }

        public override void BarItemClick(BarItemClickEventArgs e)
        {
            base.BarItemClick(e);
            string aa = e.BarItemKey.ToLower();
            
            //logger.WriteLog("ECR表单按钮后1：" + aa);
            // 按照“执行人”为分组维度进行下推
            //if (e.BarItemKey.EqualsIgnoreCase("btn_plmop_1054_al"))
            //{
            //    // 规则校验（提前做）
            //    if (CategoryRule.Instance.Check(this.PLMContext, this.Model.DataObject, "R1")
            //        && Convert.ToInt64(this.PLMView.CurrentView.Model.DataObject["ChargeUserId_Id"]) != this.PLMContext.UserId)
            //    {
            //        this.PLMView.ShowNotificationMessage(
            //            ResManager.LoadKDString("不符合只有负责人才可以创建变更单的规则!", "120036000015333", SubSystemType.PLM, new object[0]),
            //            "", MessageBoxType.Advise);
            //        return;
            //    }

            //    DynamicObject originalEcr = this.Model.DataObject;
            //    DynamicObjectCollection allEntries = (DynamicObjectCollection)originalEcr["ChangeObjectEntity"];

            //    if (allEntries == null || allEntries.Count == 0)
            //    {
            //        this.View.ShowErrMessage("变更对象为空，无法下推ECN！");
            //        return;
            //    }

            //    // 按 Assign 分组（使用 Id 作为 key）
            //    var groups = new Dictionary<string, List<DynamicObject>>();
            //    foreach (DynamicObject entry in allEntries)
            //    {
            //        var executor = entry["Assign"] as DynamicObjectCollection;
            //        string processorId = executor?[0]["Assign_Id"]?.ToString() ?? string.Empty;

            //        if (!string.IsNullOrEmpty(processorId))
            //        {
            //            if (!groups.ContainsKey(processorId))
            //                groups[processorId] = new List<DynamicObject>();
            //            groups[processorId].Add(entry);
            //        }
            //    }

            //    if (groups.Count == 0)
            //    {
            //        this.View.ShowErrMessage("未找到有效的执行人，请检查变更对象中的执行人字段！");
            //        return;
            //    }

            //    // 收集所有操作结果，最后统一显示
            //    var allOperationResults = new List<IOperationResult>();

            //    foreach (var group in groups)
            //    {
            //        // 克隆原始单据（包含分录体）
            //        DynamicObject clonedEcr = OrmUtils.Clone(originalEcr, true, false) as DynamicObject;

            //        // 获取原有的分录体集合（这是关键！不能 new）
            //        DynamicObjectCollection originalEntries = (DynamicObjectCollection)clonedEcr["ChangeObjectEntity"];

            //        // 清空原有明细
            //        originalEntries.Clear();

            //        // 将当前分组的明细逐个克隆并添加进去
            //        foreach (var item in group.Value)
            //        {
            //            DynamicObject clonedEntry = OrmUtils.Clone(item, true, false) as DynamicObject;
            //            originalEntries.Add(clonedEntry);
            //        }

            //        // 现在 clonedEcr 的分录体已更新为当前分组，且未破坏只读约束
            //        IOperationResult result = new PushHelper(base.PLMContext, base.Context, base.View).PushEcnByGroup(PLMContext, clonedEcr); // 调用新方法
            //        allOperationResults.Add(result);
            //    }

            //    // 统一显示所有结果
            //    var allMessages = new OperateResultCollection();
            //    foreach (var result in allOperationResults)
            //    {
            //        var messages = OperationResultHelper.GetResults(result);
            //        if (messages != null)
            //        {
            //            foreach (var msg in messages)
            //            {
            //                allMessages.Add(msg);
            //            }
            //        }
            //    }
            //    this.PLMView.ShowOperateResult(allMessages, null);
            //}
        }

        
    }
}
