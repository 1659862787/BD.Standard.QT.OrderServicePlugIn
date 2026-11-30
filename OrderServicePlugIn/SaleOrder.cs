using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.List.PlugIn;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Core.Permission;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS.Util;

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
            }catch (Exception ex)
            {
                throw new KDException("异常信息：", ex.Message + "\r\n 异常详情：" +ex.StackTrace );
            }
            
        }
    }
}
