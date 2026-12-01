using BD.Standard.FOM.Program.Utils;
using Kingdee.BOS.Authentication.CASAuth.Cas20;
using Kingdee.BOS.Core.Bill.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.DynamicForm.PlugIn.ControlModel;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace BD.Standard.QT.OrderServicePlugIn.SelectionList
{
    [Kingdee.BOS.Util.HotUpdate]
    [Description("测试表单插件")]
     class SelectionListBillPlugins : AbstractBillPlugIn
    {
        public override void AfterBindData(EventArgs e)
        {
            base.AfterBindData(e);
            string Logpath = @"C:\import\" + DateTime.Now.ToString("yyyyMM");
            Logger logger = new Logger( Logpath, DateTime.Now.ToString("yyyy-MM-dd") + ".txt");

            Kingdee.BOS.Core.Metadata.EntityElement.EntryEntity entryEntity = Model.BillBusinessInfo.GetEntryEntity("F_UJED_Entity");
            List<Kingdee.BOS.Core.Metadata.FieldElement.Field> fields = entryEntity.Fields;
            foreach (var field in fields)
            {
                string fieldName = field.FieldName;
                Kingdee.BOS.LocaleValue name = field.Name;
                string name1 = field.DynamicProperty.Name;
                logger.WriteLog(name + "：" + fieldName+",属性名："+ name1);
            }

            DynamicObjectCollection asType = Model.DataObject["UJED_ConfigEntity"] as DynamicObjectCollection;
            if (asType.Count > 0)
            {
                foreach (DynamicObject item in asType)
                {  // 直接遍历 DynamicObject
                    

                }
            }
            

        }

        public override void BarItemClick(BarItemClickEventArgs e)
        {
            base.BarItemClick(e);
            if (e.BarItemKey.EqualsIgnoreCase("aaa"))
            {
                string Logpath = @"C:\import\" + DateTime.Now.ToString("yyyyMM");
                Logger logger = new Logger(Logpath, DateTime.Now.ToString("yyyy-MM-dd") + ".txt");

                Kingdee.BOS.Core.Metadata.EntityElement.EntryEntity entryEntity = Model.BillBusinessInfo.GetEntryEntity("F_UJED_Entity");
                List<Kingdee.BOS.Core.Metadata.FieldElement.Field> fields = entryEntity.Fields;
                foreach (var field in fields)
                {
                    string fieldName = field.FieldName;
                    Kingdee.BOS.LocaleValue name = field.Name;
                    string name1 = field.DynamicProperty.Name;
                    logger.WriteLog(name + "：" + fieldName + ",属性名：" + name1);
                }

                DynamicObjectCollection asType = Model.DataObject["UJED_ConfigEntity"] as DynamicObjectCollection;
                if (asType.Count > 0)
                {
                    foreach (DynamicObject item in asType)
                    {  // 直接遍历 DynamicObject
                        View.Model.SetValue("F_UJED_ParaValue", "123", Convert.ToInt32(item["seq"])-1);
                        EntryGrid entryGrid = this.View.GetControl<EntryGrid>("F_UJED_Entity");
                        entryGrid.SetForecolor("F_UJED_ParaValue", "#FF0000", 1);

                       

                    }
                }
               
            }
        }
    }
}
