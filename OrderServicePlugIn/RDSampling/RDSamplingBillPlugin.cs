using BD.Standard.FOM.Program.Utils;
using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.Bill.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace BD.Standard.QT.OrderServicePlugIn.RDSampling
{

    [Description("研发打样单表单插件")]
    [Kingdee.BOS.Util.HotUpdate]
    public class RDSamplingBillPlugin : AbstractBillPlugIn
    {
        Logger logger = new Logger(@"C:\BdStandPlugin\RDSampling", DateTime.Now.ToString("yyyy-MM-dd") + ".txt");


        //研发打样单【保存】-BOM子项供应组织回写表单插件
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
                    logger.WriteLog("BeforeDoOperation：formid不匹配，跳过。当前formid：" + formId);
                    return;
                }

                // 另一种更易读的写法
                string currentOp = e.Operation.FormOperation.Operation;
                if (!(currentOp.EqualsIgnoreCase("Save") || currentOp.EqualsIgnoreCase("Refresh")))
                {
                    logger.WriteLog("BeforeDoOperation：非保存或刷新操作，跳过。当前操作：" + currentOp);
                    return;
                }


                //1.获取基础资料F_QT_BOM，为空则不处理
                DynamicObject bomObj = this.View.Model.GetValue("F_QT_BOM") as DynamicObject;
                if (bomObj == null)
                {
                    logger.WriteLog("BeforeDoOperation：F_QT_BOM为空，跳过");
                    return;
                }
                long bomId = Convert.ToInt64(bomObj["Id"]);
                if (bomId == 0)
                {
                    logger.WriteLog("BeforeDoOperation：F_QT_BOM主键为0，跳过");
                    return;
                }

                //2.循环明细体，以当前BOM为根正查，找到物料所在子项后回写供应组织
                DynamicObjectCollection entrys = this.View.Model.GetEntityDataObject(this.View.BusinessInfo.GetEntryEntity("F_QT_YFDY_DJT2"));
                if (entrys == null || entrys.Count == 0)
                {
                    logger.WriteLog("BeforeDoOperation：明细体F_QT_YFDY_DJT2为空，跳过");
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



        public override void DataChanged(DataChangedEventArgs e)
        {
            base.DataChanged(e);
            try
            {
                if (e.Field.Key.EqualsIgnoreCase("F_QT_JCZLWL1"))
                {
                    long fid = Convert.ToInt64(e.NewValue);
                    logger.WriteLog("F_QT_JCZLWL1的fid：" + fid);
                    if (fid != Convert.ToInt64(e.OldValue))
                    {
                        DynamicObjectCollection dys = this.View.Model.GetEntityDataObject(this.View.BusinessInfo.GetEntryEntity("F_QT_YFDY_DJT2"));
                        dys.Clear();
                        this.View.UpdateView("F_QT_YFDY_DJT2");
                    }
                    if (fid == 0)
                    {
                        this.View.Model.SetItemValueByID("F_QT_Masterial", 0, 0);
                        this.View.Model.SetItemValueByID("F_QT_BOM", 0, 0);
                        return;
                    }

                    DynamicObjectCollection boms = DBUtils.ExecuteDynamicObject(this.Context, string.Format($@"/*dialect*/select B.FMATERIALID,C.FID AS BOMFID from  T_PLM_PDM_BASE a 
                        inner join T_BD_MATERIAL b on a.fcode=b.FNUMBER and b.FUSEORGID=1 and b.FDOCUMENTSTATUS='C' AND b.FFORBIDSTATUS='A' 
                        inner join T_ENG_BOM C ON C.FMATERIALID=B.FMATERIALID and c.FDOCUMENTSTATUS='C' AND c.FFORBIDSTATUS='A' 
                        where A.fid={fid}  and fcategoryId like '101%' order by c.FID desc"));
                    if (boms == null || boms.Count == 0)
                    {
                        this.View.Model.SetItemValueByID("F_QT_JCZLWL1", 0, 0);
                        this.View.Model.SetItemValueByID("F_QT_Masterial", 0, 0);
                        this.View.Model.SetItemValueByID("F_QT_BOM", 0, 0);
                        throw new KDBusinessException("", "该物料未查询到相关BOM，请先维护BOM！");
                    }
                    this.View.Model.SetItemValueByID("F_QT_Masterial", boms[0]["FMATERIALID"], 0);
                    this.View.Model.SetItemValueByID("F_QT_BOM", boms[0]["BOMFID"], 0);

                }
            }
            catch (Exception ex)
            {
                logger.WriteLog("DataChanged异常：" + ex.Message);
                throw new KDBusinessException("", ex.Message);
            }

        }

        /// <summary>
        /// 明细按钮
        /// </summary>
        /// <param name="e"></param>
        public override void EntryBarItemClick(BarItemClickEventArgs e)
        {
            base.EntryBarItemClick(e);

            //展开BOM并合并
            if (e.BarItemKey.ToString().EqualsIgnoreCase("FbomsMerge"))
            {
                logger.WriteLog("展开BOM并合并触发");
                //F_QT_YFDY_DJT2    XVSR_Cust_Entry100056
                DynamicObject number = (DynamicObject)this.View.Model.GetValue("F_QT_JCZLWL1", 0);
                if (number != null)
                {
                    DynamicObjectCollection dys = this.View.Model.GetEntityDataObject(this.View.BusinessInfo.GetEntryEntity("F_QT_YFDY_DJT2"));
                    dys.Clear();
                    string fid = number[0].ToString();
                    logger.WriteLog("F_QT_JCZLWL1的fid：" + fid);
                    decimal bomNum = Convert.ToDecimal(this.View.Model.GetValue("F_QT_DYTS", 0));

                    DynamicObjectCollection boms = DBUtils.ExecuteDynamicObject(this.Context, string.Format($@"/*dialect*/select b.FMATERIALID from  T_PLM_PDM_BASE a 
                        inner join T_BD_MATERIAL b on a.fcode=b.FNUMBER and b.FUSEORGID=1 and b.FDOCUMENTSTATUS='C' AND b.FFORBIDSTATUS='A' 
                        where A.fid={fid}  and fcategoryId like '101%' "));

                    Dictionary<string, string> dic = new Dictionary<string, string>();
                    NewMethod(boms[0]["FMATERIALID"].ToString(), bomNum, dic);
                    if (dic.Count > 0)
                    {
                        logger.WriteLog("展开BOM并合并完成，开始写入明细行:" + dic.Count);
                        this.View.Model.BatchCreateNewEntryRow("F_QT_YFDY_DJT2", dic.Count);
                        int i = 0;
                        foreach (var item in dic)
                        {
                            logger.WriteLog("写入明细行：" + item.Key + "，数量：" + item.Value);
                            this.View.Model.SetItemValueByID("F_QT_WL", item.Key, i);
                            this.View.Model.SetValue("F_QT_SL", Convert.ToDecimal(item.Value), i);
                            i++;

                        }
                    }
                }
                else
                {
                    this.View.ShowErrMessage("组件物料编码为空，无法展开BOM！");
                }
                this.View.UpdateView("F_QT_YFDY_DJT2");
            }
        }

        public void NewMethod(string fid, decimal bomNum, Dictionary<string, string> dic)
        {
            //判断是否是bom
            DynamicObjectCollection bomfid = DBUtils.ExecuteDynamicObject(this.Context, string.Format($@"/*dialect*/select FID from T_ENG_BOM where FUSEORGID=1 and FDOCUMENTSTATUS='C' AND FFORBIDSTATUS='A' AND  FMATERIALID={fid} order by fid desc"));
            if (bomfid != null && bomfid.Count > 0)
            {
                DynamicObjectCollection boms = DBUtils.ExecuteDynamicObject(this.Context, string.Format($@"/*dialect*/select FMATERIALID,FNUMERATOR/FDENOMINATOR as ratio from  T_ENG_BOMCHILD where FID='{bomfid[0]["fid"].ToString()}'"));
                //存在子项数据
                if (boms != null && boms.Count > 0)
                {
                    logger.WriteLog("存在子项数据，开始循环处理BOM明细");
                    foreach (DynamicObject bom in boms)
                    {
                        string bomid = bom["FMATERIALID"].ToString();
                        decimal bomNum1 = Convert.ToDecimal(bom["ratio"]) * bomNum;
                        if (!dic.ContainsKey(bomid))
                        {
                            dic.Add(bomid, bomNum1.ToString());
                        }
                        else
                        {
                            dic[bomid] = (Convert.ToDecimal(dic[bomid]) + bomNum1).ToString();
                        }
                        NewMethod(bomid, bomNum1, dic);
                    }

                }
            }
        }
    }
}
