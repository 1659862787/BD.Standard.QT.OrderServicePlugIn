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
    [Description("生产订单操作插件")]
    public class PredictBillOperationPlugin : AbstractOperationServicePlugIn
    {
        public override void EndOperationTransaction(EndOperationTransactionArgs e)
        {
            base.EndOperationTransaction(e);
            try
            {
                //保存操作
                bool isSave = this.FormOperation.Operation.EqualsIgnoreCase("Save") && this.OperationResult.IsSuccess;
                //删除操作
                bool isDelete = (this.FormOperation.Operation.EqualsIgnoreCase("Delete") || this.FormOperation.Operation.EqualsIgnoreCase("DeleteVer")) && this.OperationResult.IsSuccess;
                if (!isSave && !isDelete)
                {
                    return;
                }

                foreach (var dynamicObject in e.DataEntitys)
                {
                    DynamicObjectCollection FORECASTENTRY = dynamicObject["TreeEntity"] as DynamicObjectCollection;
                    if (FORECASTENTRY == null || FORECASTENTRY.Count == 0)
                    {
                        continue;
                    }
                    string billno = dynamicObject["Billno"].ToString();
                    foreach (var item in FORECASTENTRY)
                    {
                        string srcid = item["F_QT_YFDYID"].ToString();
                        if (!srcid.IsNullOrEmptyOrWhiteSpace())
                        {
                            //保存操作：回写已下退标识和下退单号
                            if (isSave)
                            {
                                DBUtils.Execute(this.Context, $"update T_PLM_PDM_BASE_0 set F_QT_WB5='已下退',F_QT_WB6='{billno}'   where  FID={srcid}");
                            }

                            //删除操作：清空已下退标识和下退单号
                            if (isDelete)
                            {
                                DBUtils.Execute(this.Context, $"update T_PLM_PDM_BASE_0 set F_QT_WB5='',F_QT_WB6=''   where  FID={srcid}");
                            }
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
