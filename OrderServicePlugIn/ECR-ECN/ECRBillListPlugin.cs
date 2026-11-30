
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using Kingdee.K3.PLM.Business.PlugIn;
using Kingdee.K3.PLM.CFG.Common.BusinessEntity.Manager;
using Kingdee.K3.PLM.Common.BusinessEntity.Operation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;


namespace BD.Standard.QT.OrderServicePlugIn.ECR_ECN
{
    [Kingdee.BOS.Util.HotUpdate]
    [Description("ECR-ECN列表(执行人分组)")]
    public class ECRBillListPlugin : AbstractPLMListPlugIn
    {
    
        public override void AfterDoOperation(AfterDoOperationEventArgs e)
        {
            base.AfterDoOperation(e);
            string strOperationName = e.Operation.Operation.ToString();
            if (strOperationName.EqualsIgnoreCase("PLMOP_1054_AL"))
            {
                var selectObjs = this.ListView.SelectedRowsInfo;
                if (selectObjs.Count == 0)
                {
                    this.View.ShowNotificationMessage("请选择变更申请单据对象！");
                    return;
                }
                var dicObjects = DomainObjectManager.AutoLoad(PLMContext, selectObjs.Select(m => Convert.ToInt64(m.PrimaryKeyValue)).ToArray());

                foreach (var originalEcr in dicObjects)
                {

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
                        if (!groups.ContainsKey(processorId))
                        {
                            groups[processorId] = new List<DynamicObject>();
                        }
                        groups[processorId].Add(entry);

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
                        // 现在 clonedEcr 的分录体已更新为当前分组，且未破坏只读约束
                        IOperationResult result = new PushHelper(base.PLMContext, base.Context, base.ListView).PushEcnByGroup(PLMContext, clonedEcr); // 调用新方法
                        allOperationResults.Add(result);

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
        }   

    }
}
