using BD.Standard.FOM.Program.Utils;
using Kingdee.BOS.Contracts;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.List;
using Kingdee.BOS.Core.List.PlugIn;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS.Util;
using Kingdee.K3.PLM.Business.PlugIn;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace BD.Standard.QT.OrderServicePlugIn.BOM
{
    [HotUpdate]
    [Description("EBOM列表实际数量赋值插件")]
    public class EBOMBillListPlugin: AbstractListPlugIn
    {
        Logger logger = new Logger(@"C:\BdStandPlugin\ebom", DateTime.Now.ToString("yyyy-MM-dd") + ".txt");

        public override void BeforeDoOperation(BeforeDoOperationEventArgs e)
        {
            base.BeforeDoOperation(e);

            string strOperationName = e.Operation.FormOperation.Operation.ToString();

            switch (strOperationName)
            {
                // 启动流程
                case "DoStartFlow":
                    SetValueColumns();
                    break;

                // 检出按钮
                case "OpCheckOut":
                    logger.WriteLog("EBOM列表插件-BeforeDoOperation,物料数量字段赋值开始");
                    SetValueColumns();
                    break;
            }
        }


        /// <summary>
        /// 单据体字段赋值
        /// 逻辑：满足条件则“物料数量”= “数量”
        /// </summary>
        private void SetValueColumns()
        {
            ListSelectedRowCollection listSelectedRows = this.ListView.SelectedRowsInfo;
            string formKey = this.View.BillBusinessInfo.GetForm().Id;

            if (listSelectedRows == null || listSelectedRows.Count == 0)
            {
                this.View.ShowErrMessage("没有选择任何数据，请先选择数据！");
                return;
            }

            List<object> pkIds = new List<object>();
            foreach (var row in listSelectedRows)
            {
                pkIds.Add(row.PrimaryKeyValue);
            }

            FormMetadata meta = MetaDataServiceHelper.Load(this.Context, formKey) as FormMetadata;
            DynamicObject[] dynamicObjects = BusinessDataServiceHelper.Load(
                this.Context,
                pkIds.ToArray(),
                meta.BusinessInfo.GetDynamicObjectType()
            );

            foreach (var dynamicObject in dynamicObjects)
            {
                DynamicObjectCollection fEntryObjects = dynamicObject["SlaveRelationEntry"] as DynamicObjectCollection;
                if (fEntryObjects == null || fEntryObjects.Count == 0)
                    continue;

                foreach (var fentry in fEntryObjects)
                {
                    decimal decQty = Convert.ToDecimal(fentry["RP_FBOMNUMBER"] == null ? 0 : fentry["RP_FBOMNUMBER"]);
                    decimal decWLQty = Convert.ToDecimal(fentry["RP_F_QT_SJSL1"] == null ? 0 : fentry["RP_F_QT_SJSL1"]);
                    if (decWLQty > 0)
                        continue;
                    fentry["RP_F_QT_SJSL1"] = decQty;
                }
            }

            SaveAndRefresh(dynamicObjects, meta);
        }

        private void SaveAndRefresh(DynamicObject[] dynamicObjects, FormMetadata meta)
        {
            ISaveService saveService = ServiceFactory.GetService<ISaveService>(this.Context);
            BusinessDataServiceHelper.Save(this.Context, meta.BusinessInfo, dynamicObjects, "Save");
            this.View.Refresh();
        }

    }
}
