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
            //plm_param_Platform_TempObjectId
            Logger logger = new Logger(@"C:\BdStandPlugin\ebom", DateTime.Now.ToString("yyyy-MM-dd") + ".txt");
            Kingdee.BOS.Core.DynamicForm.IDynamicFormView parentFormView = this.View.ParentFormView;
            string fid = Convert.ToString(parentFormView.Model.OpenParameter.GetCustomParameter("plm_param_Platform_TempObjectId",true));
            if(fid.IsNullOrEmptyOrWhiteSpace())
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
                    string sql = $"select FDESCRIPTION from  T_PLM_STD_EC_ITEM where  fid={id}";
                    DynamicObjectCollection dy = DBUtils.ExecuteDynamicObject(this.Context,sql);
                    string FDESCRIPTION = string.Empty;
                    if (dy.Count > 0)
                    {
                        List<string> list = dy.Where(m => !string.IsNullOrWhiteSpace(m["FDESCRIPTION"]?.ToString())).Select(m => m["FDESCRIPTION"].ToString()).ToList();
                        FDESCRIPTION = string.Join(",", list);
                    }
                    item["F_QT_XGMS"]= FDESCRIPTION;
                }

            }
            this.View.UpdateView("FEntity");
        
        }

    }
}
