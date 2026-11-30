using BD.Standard.FOM.Program.Utils;
using Kingdee.BOS.Authentication.CASAuth.Cas20;
using Kingdee.BOS.Core.Bill.PlugIn;
using Kingdee.BOS.Orm.DataEntity;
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

            Kingdee.BOS.Core.Metadata.EntityElement.EntryEntity entryEntity = Model.BillBusinessInfo.GetEntryEntity("F_YDIE_Entity");
            List<Kingdee.BOS.Core.Metadata.FieldElement.Field> fields = entryEntity.Fields;
            foreach (var field in fields)
            {
                string fieldName = field.FieldName;
                Kingdee.BOS.LocaleValue name = field.Name;
                string name1 = field.DynamicProperty.Name;
                logger.WriteLog(name + "：" + fieldName+",属性名："+ name1);
            }

            DynamicObjectCollection asType = Model.DataObject["F_YDIE_Entity"] as DynamicObjectCollection;
            if (asType.Count > 0)
            {
                foreach (DynamicObject item in asType)
                {  // 直接遍历 DynamicObject
                    
                }
            }
            

        }

    }
}
