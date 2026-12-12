using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.Bill.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.ComponentModel;

namespace BD.Standard.QT.OrderServicePlugIn.RDSampling
{
    [Description("研发打样单【保存】-BOM子项供应组织回写表单插件")]
    [HotUpdate]
    public class RDSamplingBomSupplyOrgBillPlugin : AbstractBillPlugIn
    {
        public override void BeforeDoOperation(BeforeDoOperationEventArgs e)
        {
            base.BeforeDoOperation(e);
            try
            {
                //formid：1690000000000000000302CB9FC3A5B7E57
                string formId = this.View.BusinessInfo.GetForm().Id;
                string refFormId = "1690000000000000000302CB9FC3A5B7E57";
                //formid相同，或与上面formid的前六位一样，才放行
                if (!formId.EqualsIgnoreCase(refFormId) && !formId.StartsWith(refFormId.Substring(0, 6), StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                //判断保存操作触发
                if (!e.Operation.FormOperation.Operation.EqualsIgnoreCase("Save"))
                {
                    return;
                }

                //1.获取基础资料F_QT_BOM，为空则不处理
                DynamicObject bomObj = this.View.Model.GetValue("F_QT_BOM") as DynamicObject;
                if (bomObj == null)
                {
                    return;
                }
                long bomId = Convert.ToInt64(bomObj["Id"]);
                if (bomId == 0)
                {
                    return;
                }

                //2.循环明细体，以当前BOM为根正查，找到物料所在子项后回写供应组织
                DynamicObjectCollection entrys = this.View.Model.GetEntityDataObject(this.View.BusinessInfo.GetEntryEntity("F_QT_YFDY_DJT2"));
                if (entrys == null || entrys.Count == 0)
                {
                    return;
                }

                for (int i = 0; i < entrys.Count; i++)
                {
                    DynamicObject material = this.View.Model.GetValue("F_QT_WL", i) as DynamicObject;
                    string zzfs = Convert.ToString(this.View.Model.GetValue("F_QT_YFDYZZFS", i));
                    if (material == null || zzfs.IsNullOrEmptyOrWhiteSpace())
                    {
                        continue;
                    }

                    long materialId = Convert.ToInt64(material["Id"]);
                    //下拉框只处理101、102
                    if (materialId == 0 || (zzfs != "101" && zzfs != "102"))
                    {
                        continue;
                    }

                    //以当前BOM为根正查BOM树（子项按物料取最新已审核BOM，与“展开BOM并合并”逻辑一致），只回写命中物料的那条子项
                    string sql = $@"/*dialect*/;with LATESTBOM as (
                        select FID, FMATERIALID, row_number() over(partition by FMATERIALID order by FID desc) as RN
                        from T_ENG_BOM
                        where FUSEORGID=1 and FDOCUMENTSTATUS='C' and FFORBIDSTATUS='A'
                    ),
                    BOMTREE as (
                        select B.FID as BOMFID, 1 as LVL from T_ENG_BOM B where B.FID={bomId}
                        union all
                        select L.FID, T.LVL+1
                        from BOMTREE T
                        inner join T_ENG_BOMCHILD BC on BC.FID=T.BOMFID
                        inner join LATESTBOM L on L.FMATERIALID=BC.FMATERIALID and L.RN=1
                        where T.LVL<20
                    )
                    update BC set BC.FCHILDSUPPLYORGID=(select O.FORGID from T_ORG_ORGANIZATIONS O where O.FNUMBER='{zzfs}')
                    from T_ENG_BOMCHILD BC
                    inner join BOMTREE T on BC.FID=T.BOMFID
                    where BC.FMATERIALID={materialId}";
                    DBUtils.Execute(this.Context, sql);
                }
            }
            catch (Exception ex)
            {
                throw new KDBusinessException("", ex.Message);
            }
        }
    }
}
