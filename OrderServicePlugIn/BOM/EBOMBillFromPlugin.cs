using BD.Standard.FOM.Program.Utils;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS.Util;
using Kingdee.K3.PLM.Business.PlugIn;
using System;
using System.ComponentModel;

namespace BD.Standard.QT.OrderServicePlugIn.BOM
{
    [HotUpdate]
    [Description("EBOM表单实际数量赋值插件")]
    public class EBOMBillFromPlugin: AbstractPLMBillPlugIn
    {
        Logger logger = new Logger(@"C:\BdStandPlugin\ebom", DateTime.Now.ToString("yyyy-MM-dd") + ".txt");


        public override void AfterBindData(EventArgs e)
        {
            base.AfterBindData(e);
            var datasouce = this.View.BillBusinessInfo.GetEntity("FSlaveRelationEntry");
            var entity = Model.GetEntityDataObject(datasouce);

            if (entity == null || entity.Count == 0)
                return;

            for (int i = 0; i < entity.Count; i++)
            {
                DynamicObject v = (DynamicObject)entity[i]["SlaveRelation"];
                if (v != null)
                {
                    DynamicObject BASEUNITID = (DynamicObject)v["BASEUNITID"];
                    if (BASEUNITID != null)
                    {
                        if (!BASEUNITID["Number"].ToString().EqualsIgnoreCase("mi"))
                        {
                            this.View.GetFieldEditor("FRP_F_QT_SJSL1", i).Enabled = false;
                        }
                    }
                    else
                    {
                        this.View.GetFieldEditor("FRP_F_QT_SJSL1", i).Enabled = false;
                    }

                }
            }


            }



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
            var datasouce = this.View.BillBusinessInfo.GetEntity("FSlaveRelationEntry");
            var entity = Model.GetEntityDataObject(datasouce);

            if (entity == null || entity.Count == 0)
                return;

            for (int i = 0; i < entity.Count; i++)
            {
                // 物料数量
                decimal decMaterialQty = Convert.ToDecimal(entity[i]["RP_F_QT_SJSL1"] == null ? 0 : entity[i]["RP_F_QT_SJSL1"]);
                if (decMaterialQty > 0)
                    continue;
                // 数量
                decimal decQty = Convert.ToDecimal(entity[i]["RP_FBOMNUMBER"] == null ? 0 : entity[i]["RP_FBOMNUMBER"]);
                this.View.Model.SetValue("FRP_F_QT_SJSL1", decQty, i);
            }
            this.View.UpdateView("FRP_F_QT_SJSL1");

            logger.WriteLog("EBOM表单插件-BeforeDoOperation,物料数量字段赋值完成");
            logger.WriteLog("------------------------------------------------------------");
            BusinessDataServiceHelper.Save(this.Context, this.View.BusinessInfo, this.View.Model.DataObject);
        }

    }
}
