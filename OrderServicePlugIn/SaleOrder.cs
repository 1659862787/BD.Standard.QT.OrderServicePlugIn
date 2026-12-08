using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.List.PlugIn;
using System;
using System.ComponentModel;

namespace BD.Standard.QT.OrderServicePlugIn
{
    [Kingdee.BOS.Util.HotUpdate]
    [Description("盘盈单【反写数量】列表插件")]
    public class PanYingDan : AbstractListPlugIn
    {
        public override void BarItemClick(BarItemClickEventArgs e)
        {
            base.BarItemClick(e);
            try
            {
                if (e.BarItemKey.Equals("QFBM_panyingdan"))
                {
                    DBUtils.Execute(this.Context, "exec zzb_panyingdan");
                }
            }
            catch (Exception ex)
            {
                throw new KDException("异常信息：", ex.Message + "\r\n 异常详情：" + ex.StackTrace);
            }

        }
    }
}
