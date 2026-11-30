using BD.Standard.FOM.Program.Utils;
using Kingdee.BOS;
using Kingdee.BOS.App;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Contracts;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Orm;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace BD.Standard.QT.OrderServicePlugIn.Conversion
{
    [HotUpdate]
    [Description("ORPRX相关操作插件(原始、产品、任务、子任务【删除、删除对象】操作插件,产品、子任务【保存】操作插件)")]
    public class CreateORPRBillPlugin : AbstractOperationServicePlugIn
    {
        Logger logger = new Logger(@"C:\BdStandPlugin\Conversion", DateTime.Now.ToString("yyyy-MM-dd") + ".txt");
        
        public override void OnPreparePropertys(PreparePropertysEventArgs e)
        {
            base.OnPreparePropertys(e);
            List<Kingdee.BOS.Core.Metadata.FieldElement.Field> fields = this.BusinessInfo.GetFieldList();
            foreach (var item in fields)
            {
                e.FieldKeys.Add(item.Key);
            }
        }

        public override void EndOperationTransaction(EndOperationTransactionArgs e)
        {
            base.EndOperationTransaction(e);
            try
            {
                DynamicObjectCollection formList = DBUtils.ExecuteDynamicObject(this.Context, string.Format($"exec QT_PluginConfig '{this.BusinessInfo.GetForm().Id}'"));
                if (formList == null || formList.Count == 0)
                {
                    throw new KDBusinessException("", "未找到对应的单据配置");
                }
                foreach (var dynamicObject in e.DataEntitys)
                {
                    string fid = Math.Abs(Convert.ToInt64(dynamicObject[0])).ToString();
                    if (this.FormOperation.Operation.EqualsIgnoreCase("Save") && this.OperationResult.IsSuccess)
                    {
                        logger.WriteLog("目标单据id：" + fid);
                        string fsrcid = Math.Abs(Convert.ToInt64(string.IsNullOrEmpty(dynamicObject["F_QT_WB1"]?.ToString()) ? "0" : dynamicObject["F_QT_WB1"]?.ToString())).ToString();
                        logger.WriteLog("源单id：" + fsrcid);
                        //获取ORPO对象数据
                        DynamicObjectCollection dys = DBUtils.ExecuteDynamicObject(this.Context, $"select a.fid from  T_PLM_PDM_BASE_R a inner join  T_PLM_PDM_BASE b on a.FID=b.FID where FMAINRELATION='{fsrcid}'");
                        if (dys != null && dys.Count > 0)
                        {
                            logger.WriteLog("已存在ORPR：" + fsrcid);
                            DynamicObjectCollection dys1 = DBUtils.ExecuteDynamicObject(this.Context, $"SELECT fid FROM T_PLM_CFG_RELATION where FSLAVERELATION='{fid}'");
                            if (dys1 != null && dys1.Count > 0)
                            {
                                logger.WriteLog("无需生成，源单已存在对应ORPR：" + fid);
                                return;
                            }
                            else
                            {
                                logger.WriteLog("源单已存在对应ORPR，但未生成对应关系，开始生成对应关系：" + fid);
                                UpdateORPR(fid, fsrcid, dys[0]["fid"].ToString(), formList[0]["orprformid"].ToString());
                            }
                        }
                        else
                        {
                            logger.WriteLog("不存在ORPR：" + fsrcid);
                            CreateORPR(fid, fsrcid, formList[0]["orprformid"].ToString());
                        }
                    }
                    //删除操作
                    if ((this.FormOperation.Operation.EqualsIgnoreCase("Delete") || this.FormOperation.Operation.EqualsIgnoreCase("DeleteVer")) && this.OperationResult.IsSuccess)
                    {
                        //原始需求删除操作
                        if (formList[0]["deleteOperation"].ToString().EqualsIgnoreCase("0"))
                        {
                            String sql = $"delete from T_PLM_PDM_BASE where fid in (select FID from  T_PLM_PDM_BASE_R where FMAINRELATION  = {fid});";
                            sql += $" delete from T_PLM_PDM_BASE_R where FMAINRELATION = {fid}";
                            int v = DBUtils.Execute(this.Context, sql);
                            logger.WriteLog("删除源单ORPR结果：" + v+"源单id:"+fid);
                        }
                        //产品需求删除操作
                        else if (formList[0]["deleteOperation"].ToString().EqualsIgnoreCase("1"))
                        {
                            string sql = $"delete from T_PLM_CFG_RELATION where FSLAVERELATION = {fid}";
                            int v = DBUtils.Execute(this.Context, sql);
                            logger.WriteLog("删除目标单ORPR结果：" + v+"目标单id:"+fid);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.WriteLog("异常：" + ex.Message);
                throw new KDBusinessException("", "插件生成ORPR异常：" + ex.Message);
            }
            
        }


        /// <summary>
        /// 生成ORPR
        /// </summary>
        /// <param name="fid"></param>
        /// <param name="fsrcid"></param>
        /// <param name="orprformid"></param>
        public void CreateORPR(string fid, string fsrcid,string orprformid)
        {
            var saveSrv = ServiceHelper.GetService<ISaveService>();
            FormMetadata meta = MetaDataServiceHelper.Load(this.Context, orprformid) as FormMetadata;
            DynamicObject model = (DynamicObject)meta.BusinessInfo.GetDynamicObjectType().CreateInstance();
            var datas = new List<DynamicObject>();
            if (meta == null)
            {
                logger.WriteLog("未找到对应的单据元数据");
                return;
            }
            if (model == null)
            {
                logger.WriteLog("未找到对应的单据数据对象");
                return;
            }
            model["CreateOrgId_Id"] = 1;
            model["CategoryID_Id"] = Convert.ToInt64(orprformid.Substring(0,19));
            model["CREATORID_Id"] = this.Context.UserId;
            model["Icon"] = "T:"+ orprformid.Substring(0, 19) + ",G:aj";
            model["VerNO"] = "A 0";
            model["LifeCircleStage"] = "AJ";

            model["Code"] = fsrcid;
            model["Name"] = fsrcid;
            model["MainRelation_Id"] = fsrcid;
            DynamicObject entity = new DynamicObject(meta.BusinessInfo.GetEntryEntity("FSlaveRelationEntry").DynamicObjectType);
            logger.WriteLog("实体对象：" + entity);
            DynamicObjectCollection aaa = model["SlaveRelationEntry"] as DynamicObjectCollection;
            logger.WriteLog("实体集合：" + aaa);
            entity["SlaveRelation_Id"] = fid;
            aaa.Add(entity);
            datas.Add(model);
            Kingdee.BOS.Core.DynamicForm.IOperationResult operationResult = saveSrv.Save(this.Context, meta.BusinessInfo, datas.ToArray());

            logger.WriteLog("保存结果：" + operationResult.IsSuccess);
            logger.WriteLog("保存结果1：" + operationResult.OperateResult);
            foreach (var item in operationResult.ValidationErrors)
            {
                logger.WriteLog("保存结果错误信息：" + item.Message);
            }
            foreach (var item in operationResult.OperateResult)
            {
                logger.WriteLog("保存结果信息：" + item.Message);
            }

        }


        /// <summary>
        /// 修改ORPR明细
        /// </summary>
        /// <param name="fid"></param>
        /// <param name="fsrcid"></param>
        public void UpdateORPR(string fid, string fsrcid,string orprfid,string orprformid)
        {
            var bInfo = FormMetaDataCache.GetCachedFormMetaData(this.Context, orprformid).BusinessInfo;
            DynamicObject model = BusinessDataServiceHelper.LoadSingle(this.Context, orprfid, bInfo, null);

            logger.WriteLog("开始修改数ORPR数据");
            DynamicObject entity = new DynamicObject(bInfo.GetEntryEntity("FSlaveRelationEntry").DynamicObjectType);
            DynamicObjectCollection aaa = model["SlaveRelationEntry"] as DynamicObjectCollection;
            entity["SlaveRelation_Id"] = fid;
            aaa.Add(entity);
            OperateOption saveOption = OperateOption.Create();
            var operationResult = BusinessDataServiceHelper.Save(this.Context, bInfo, model, saveOption, "Save");
            foreach (var item in operationResult.ValidationErrors)
            {
                logger.WriteLog("修改保存结果错误信息：" + item.Message);
            }
            foreach (var item in operationResult.OperateResult)
            {
                logger.WriteLog("修改保存结果信息：" + item.Message);
            }

        }


    }
}
