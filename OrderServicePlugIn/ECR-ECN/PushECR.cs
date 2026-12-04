using Kingdee.BOS;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BD.Standard.QT.OrderServicePlugIn92.ECR_ECN
{
    public class PushECR : AbstractOperationServicePlugIn
    {
        public override void EndOperationTransaction(EndOperationTransactionArgs e)
        {
            base.EndOperationTransaction(e);
            try
            {

            }
            catch (Exception ex)
            {
                throw new KDBusinessException("", ex.Message);

            }
        }
    }
}
