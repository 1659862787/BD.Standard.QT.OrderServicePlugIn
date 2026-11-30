using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.ComponentModel;

namespace BD.Standard.QT.OrderServicePlugInTest.RDSampling
{
    [HotUpdate]
    [Description("预测单操作插件")]
    public class PredictBillOperationPlugin : AbstractOperationServicePlugIn
    {
        public override void EndOperationTransaction(EndOperationTransactionArgs e)
        {
            base.EndOperationTransaction(e);
            try
            {
                foreach (var dynamicObject in e.DataEntitys)
                {
                    string billno = dynamicObject["Billno"].ToString();
                    DynamicObjectCollection FORECASTENTRY = dynamicObject["PLN_FORECASTENTRY"] as DynamicObjectCollection;
                    foreach (var item in FORECASTENTRY)
                    {
                        string srcid = item["F_QT_YFDYID"].ToString();
                        if (!srcid.IsNullOrEmptyOrWhiteSpace())
                        {
                            DBUtils.Execute(this.Context, $"update T_PLM_PDM_BASE_0 set F_QT_WB5='已下退',F_QT_WB6='{billno}'   where  FID={srcid}");
                        }
                    }
                }
             }
            catch (Exception ex)
            {
                throw new KDBusinessException("", ex.Message);
            }
        }
    }
}
