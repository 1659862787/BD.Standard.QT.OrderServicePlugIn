using BD.Standard.FOM.Program.Utils;
using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.Bill.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.Metadata.FormElement;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Cryptography;

namespace BD.Standard.QT.OrderServicePlugIn.RDSampling
{

    [Description("研发打样单表单插件")]
    [Kingdee.BOS.Util.HotUpdate]
    public class RDSamplingBillPlugin : AbstractBillPlugIn
    {
        Logger logger = new Logger(@"C:\BdStandPlugin\RDSampling", DateTime.Now.ToString("yyyy-MM-dd") + ".txt");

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
                    this.View.Model.SetItemValueByID("F_QT_BOM", boms[0]["BOMFID"], 0 );

                }
            }
            catch(Exception ex)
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
                        logger.WriteLog("展开BOM并合并完成，开始写入明细行:"+dic.Count);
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
