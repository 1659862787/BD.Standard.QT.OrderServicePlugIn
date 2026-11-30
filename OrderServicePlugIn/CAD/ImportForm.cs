using BD.Standard.FOM.Program.Utils;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.K3.PLM.Common.Core.Common;
using Kingdee.K3.PLM.STD.Business.PlugIn.CAD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Xml.Linq;

namespace BD.Standard.QT.OrderServicePlugIn.CAD
{
    [Kingdee.BOS.Util.HotUpdate]
    [Description("PLM_CAD导入三幻神二开")]
    public class ImportForm : CADImportForm
    {
        public override void AfterBindData(EventArgs e)
        {
            base.AfterBindData(e);

            Logger logger = new Logger(@"C:\BdStandPlugin\CAD", DateTime.Now.ToString("yyyy-MM-dd") + ".txt");

            Kingdee.BOS.Core.Metadata.EntityElement.EntryEntity entryEntity = Model.BillBusinessInfo.GetEntryEntity(MainEntity);
            List<Kingdee.BOS.Core.Metadata.FieldElement.Field> fields = entryEntity.Fields;
            foreach (var field in fields)
            {
                string fieldName = field.FieldName;
                Kingdee.BOS.LocaleValue name = field.Name;
                string name1 = field.DynamicProperty.Name;
                logger.WriteLog(name + "：" + fieldName + ",属性名：" + name1);
            }
            DynamicObjectCollection asType = Model.DataObject[MainEntity].GetAsType<DynamicObjectCollection>();
            StringBuilder sb = new StringBuilder();
            if (asType.Count > 0)
            {
                foreach (var item in asType)
                {
                    string partNo = item["AI_FPartNo"] is null ? string.Empty : item["AI_FPartNo"].ToString();
                    logger.WriteLog("获取明细编码：" + partNo);
                    if (!string.IsNullOrEmpty(partNo))
                    {
                        DynamicObjectCollection dy = DBUtils.ExecuteDynamicObject(Context, " select 1 from T_PLM_PDM_BASE where FCODE='" + partNo + "'");
                        if (dy.Count == 0)
                        {
                            sb.AppendLine("编码:" + partNo + "在PLM中不存在，请检查!");
                        }
                    }
                    else
                    {
                       sb.AppendLine("明细存在为空的编码，请检查!");
                    
                    }
                }
            }
            if (sb.Length > 0)
            {
                this.View.ShowErrMessage(sb.ToString());
                //throw new Exception("以下编码在PLM中不存在，请检查：" + sb.ToString());
            }

        }
    }
}
