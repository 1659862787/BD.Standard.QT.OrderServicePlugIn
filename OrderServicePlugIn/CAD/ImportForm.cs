using BD.Standard.FOM.Program.Utils;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.DynamicForm.PlugIn.ControlModel;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using Kingdee.K3.PLM.Common.Core.Common;
using Kingdee.K3.PLM.STD.Business.PlugIn.CAD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Xml.Linq;

namespace BD.Standard.QT.OrderServicePlugIn.CAD
{
    [Kingdee.BOS.Util.HotUpdate]
    [Description("PLM_CAD【上传】按钮表单插件")]
    public class ImportForm : CADImportForm
    {
        public override void BarItemClick(BarItemClickEventArgs e)
        {
            base.BarItemClick(e);
            try
            {
                if (e.BarItemKey.EqualsIgnoreCase("tbUpLoadFile"))
                {
                    Logger logger = new Logger(@"C:\BdStandPlugin\CAD", DateTime.Now.ToString("yyyy-MM-dd") + ".txt");
                    DynamicObjectCollection asType = Model.DataObject[MainEntity].GetAsType<DynamicObjectCollection>();
                    bool isCheck = false;
                    if (asType.Count > 0)
                    {
                        int seq = 0;
                        foreach (var item in asType)
                        {
                            string partNo = item["AI_FPartNo"] is null ? string.Empty : item["AI_FPartNo"].ToString();
                            if (!string.IsNullOrEmpty(partNo))
                            {
                                DynamicObjectCollection dy = DBUtils.ExecuteDynamicObject(Context, " select 1 from T_PLM_PDM_BASE where FCODE='" + partNo + "'");
                                if (dy.Count == 0)
                                {
                                    isCheck = true;
                                    View.Model.SetValue("FFileState", "编码:" + partNo + "在PLM中不存在，请检查!", seq);
                                    View.GetControl<EntryGrid>(MainEntity).SetForecolor("FFileState", "#FF0000", seq);
                                }
                            }
                            else
                            {
                                isCheck = true;
                                View.Model.SetValue("FFileState", "物料编码为空，请在文件属性中维护!", seq);
                                View.GetControl<EntryGrid>(MainEntity).SetForecolor("FFileState", "#FF0000", seq);
                            }
                            seq++;
                        }
                    }
                    
                    if (isCheck)
                    {
                        e.Cancel = true;
                        this.View.ShowErrMessage("明细中物料编码在PLM中不存在或明细物料编码为空，请检查!");
                    }
                }
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
