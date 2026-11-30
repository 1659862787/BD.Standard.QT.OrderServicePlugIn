using BD.Standard.FOM.Program.Utils;
using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.Bill;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.List;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using Kingdee.K3.PLM.Business.PlugIn;
using Kingdee.K3.PLM.CFG.Common.BusinessEntity.Validator;
using System;
using System.ComponentModel;

namespace BD.Standard.QT.OrderServicePlugIn.Conversion
{
    [HotUpdate]
    [Description("联查（上查与下查）")]
    public class JoinQuery : AbstractPLMBillPlugIn
    {
        Logger logger = new Logger(@"C:\BdStandPlugin\Conversion", DateTime.Now.ToString("yyyy-MM-dd") + ".txt");

        public override void AfterBarItemClick(AfterBarItemClickEventArgs e)
        {
            base.AfterBarItemClick(e);
            try
            {
                var formId = this.View.BusinessInfo.GetForm().Id;
                DynamicObjectCollection formList = DBUtils.ExecuteDynamicObject(this.Context, string.Format($"exec QT_PluginConfig '{formId}'"));
                if (formList == null || formList.Count == 0)
                {
                    this.View.ShowMessage("未找到对应的单据联查配置");
                    return;
                }
                if (e.BarItemKey.EqualsIgnoreCase("LookDown"))
                {
                    //暂时保留
                    string JoinQueryformId = formList[0]["tarFormid"].ToString();
                    if (JoinQueryformId.IsNullOrEmptyOrWhiteSpace())
                    {
                        this.View.ShowMessage("下查时未找到对应的单据联查配置！");
                        return;
                    }
                    DynamicObject dataObject = this.Model.DataObject;
                    string fid = Math.Abs(Convert.ToInt64(dataObject[0])).ToString();
                    ShowSubList(fid, JoinQueryformId);
                }
                if (e.BarItemKey.EqualsIgnoreCase("LookUp"))
                {
                    //获取源单formid
                    string JoinQueryformId = this.Model.DataObject["F_QT_WB2"].ToString();
                    if (JoinQueryformId.IsNullOrEmptyOrWhiteSpace())
                    {
                        this.View.ShowMessage("上查时未找到对应的单据联查配置！");
                        return;
                    }
                    //获取源单id
                    string fid = this.Model.DataObject["F_QT_WB1"].ToString();

                    if (fid.IsNullOrEmptyOrWhiteSpace()&& fid=="0")
                    {
                        this.View.ShowMessage("无法联查到原始需求单据！");
                        return;
                    }
                    fid = Math.Abs(Convert.ToInt64(fid)).ToString();

                    DynamicObjectCollection dy = DBUtils.ExecuteDynamicObject(Context, string.Format($"select * from T_PLM_PDM_BASE where fid ='{fid}'"));
                    if (dy == null || dy.Count == 0)
                    {
                        this.View.ShowMessage($"您要读取的数据在系统中不存在,可能已经被删除！[ID={fid}]");
                        return;
                    }
                    logger.WriteLog("产品需求上查原始需求id" + fid.ToString());

                    ShowSubBill(fid, JoinQueryformId);
                }
            }
            catch (Exception ex)
            {
                throw new KDBusinessException("", "联查异常:" + ex.Message);
            }

        }

        //打开产品需求
        private void ShowSubList(string fid,string JoinQueryformId)
        {
            var listShowParameter = new ListShowParameter();
            listShowParameter.FormId = JoinQueryformId;
            listShowParameter.PageId = Guid.NewGuid().ToString();
            listShowParameter.ParentPageId = this.View.PageId;
            listShowParameter.OpenStyle.ShowType = ShowType.Floating;
            listShowParameter.HideListMenu = false;
            listShowParameter.IsShowQuickFilter = true;
            listShowParameter.MultiSelect = false;
            listShowParameter.IsShowUsed = false;
            listShowParameter.IsShowApproved = false;
            // 给列表设置固定过滤条件
            listShowParameter.ListFilterParameter.Filter = string.Format($"F_QT_WB1='{fid}'");

            this.View.ShowForm(listShowParameter);
        }
        //打开原始需求
        private void ShowSubBill(string fid,string JoinQueryformId)
        {
            BillShowParameter billShowParameter = new BillShowParameter();
            billShowParameter.FormId = JoinQueryformId;
            billShowParameter.PKey = fid;
            billShowParameter.OpenStyle.ShowType = ShowType.MainNewTabPage;
            billShowParameter.SyncCallBackAction = true;
            billShowParameter.Status = OperationStatus.EDIT;
            this.View.ShowForm(billShowParameter);
        }

    }
}
