using BD.Standard.FOM.Program.Utils;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using Kingdee.K3.PLM.Business.PlugIn;
using Kingdee.K3.PLM.STD.Business.PlugIn.EngineeringChange;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography;

namespace BD.Standard.QT.OrderServicePlugIn.BOM
{
    [Kingdee.BOS.Util.HotUpdate]
    [Description("相关变更动态表单插件")]
    public class ChangeDynamicFromPlugin: RelatedChangePlugin
    {
        public override void AfterBindData(EventArgs e)
        {
            base.AfterBindData(e);
            try
            {
                //plm_param_Platform_TempObjectId
                Logger logger = new Logger(@"C:\BdStandPlugin\ebom", DateTime.Now.ToString("yyyy-MM-dd") + ".txt");
                Kingdee.BOS.Core.DynamicForm.IDynamicFormView parentFormView = this.View.ParentFormView;
                string fid = Convert.ToString(parentFormView.Model.OpenParameter.GetCustomParameter("plm_param_Platform_TempObjectId", true));
                if (fid.IsNullOrEmptyOrWhiteSpace())
                {
                    fid = "0";
                }
                logger.WriteLog("plm_param_Platform_TempObjectId:" + Math.Abs(Convert.ToInt64(fid)).ToString());
                long objectid = Math.Abs(Convert.ToInt64(fid));

                DynamicObjectCollection dys = this.View.Model.DataObject["Entity"] as DynamicObjectCollection;
                if (dys.Count > 0)
                {
                    foreach (var item in dys)
                    {
                        string id = item["Base_Id"].ToString();
                        //物料objectid
                        string sql = $"select FDESCRIPTION from  T_PLM_STD_EC_ITEM where  fid={id} and  FOBJECTCODE IN (select FCODE from  T_PLM_PDM_BASE where  fcategoryId like '101%' and  fid={objectid})";
                        DynamicObjectCollection dy = DBUtils.ExecuteDynamicObject(this.Context, sql);
                        if (dy.Count > 0)
                        {
                            item["F_QT_XGMS"] = dy[0]["FDESCRIPTION"];
                        }
                        //bom objectid
                        else
                        {
                            sql = $"select FDESCRIPTION from  T_PLM_STD_EC_ITEM where  fid={id} and  FOBJECTCODE IN (select b.FCODE from t_plm_pdm_base_r a inner join T_PLM_PDM_BASE b on a.FMAINRELATION=b.FID and fcategoryId like '101%' where a.fid={objectid})";
                            dy = DBUtils.ExecuteDynamicObject(this.Context, sql);
                            if (dy.Count > 0)
                            {
                                item["F_QT_XGMS"] = dy[0]["FDESCRIPTION"];
                            }
                        }
                    }
                }
                this.View.UpdateView("FEntity");
            }
            catch (Exception ex)
            {
                this.View.ShowErrMessage(ex.Message);
            }

        }

    }
}
