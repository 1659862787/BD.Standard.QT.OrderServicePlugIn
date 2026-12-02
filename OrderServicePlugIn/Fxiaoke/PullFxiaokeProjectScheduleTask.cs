using BD.Standard.FOM.Program.Utils;
using Kingdee.BOS;
using Kingdee.BOS.App;
using Kingdee.BOS.Contracts;
using Kingdee.BOS.Core;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace BD.Standard.QT.OrderServicePlugIn.Fxiaoke
{
    [Kingdee.BOS.Util.HotUpdate]
    [Description("纷享销客项目数据拉取")]
    /// <summary>
    /// 执行计划：拉取纷享销客最近 N 天内有修改的项目数据。
    /// 注册类名：BD.Standard.QT.OrderServicePlugIn.Fxiaoke.PullFxiaokeProjectScheduleTask,BD.Standard.QT.OrderServicePlugIn
    /// 配置读取自存储过程 QT_PluginConfig，参数 'Fxiaoke'。
    /// </summary>
    public class PullFxiaokeProjectScheduleTask : IScheduleService
    {
        private const string LogDirectory = @"C:\BdStandPlugin\Fxiaoke";

        public void Run(Context ctx, Schedule schedule)
        {
            Logger logger = new Logger(LogDirectory, DateTime.Now.ToString("yyyy-MM-dd") + ".txt");

            try
            {
                FxiaokeConfig config = FxiaokeConfig.Load(ctx);
                var since = DateTimeOffset.UtcNow.AddDays(-config.Days);

                string result = new FxiaokeClient(config).QueryAll(since);
                logger.WriteLog("返回结果：" + result);

                // 用配置里的 Fields 做全量解析，结果用 string 接收
                string parsed = HandleResult(ctx,logger, result, config.Fields);
            }
            catch (Exception ex)
            {
                logger.WriteLog("ERROR: " + ex.Message);
                throw; // 抛出异常，避免执行计划假成功
            }
        }

        /// <summary>
        /// 业务处理入口：按配置 Fields 全量解析每页 data.dataList，返回拼接后的字符串。
        /// 标量字段输出 field=value；对象字段（如 owner__r）解析其中的 id / name 子字段，
        /// 输出 field.id=... | field.name=...。
        /// </summary>
        /// <param name="fields">配置 Fields 串，逗号分隔，例如 " _id,name,owner,..."</param>
        private  string HandleResult(Context ctx, Logger logger, string result, string fields)
        {
            
            if (string.IsNullOrWhiteSpace(result)) return string.Empty;

            string[] fieldList = (fields ?? string.Empty)
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < fieldList.Length; i++) fieldList[i] = fieldList[i].Trim();

            StringBuilder output = new StringBuilder();

            // 结果由多页原始响应按行拼接而成，逐页解析
            string[] pages = result.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string page in pages)
            {
                JObject root;
                try
                {
                    root = JObject.Parse(page);
                }
                catch (JsonReaderException)
                {
                    continue; // 非 JSON 行跳过
                }

                JToken dataList = root.SelectToken("data.dataList");
                if (dataList == null) continue;

                foreach (JToken record in dataList)
                {
                    StringBuilder sb = new StringBuilder();
                    JObject data = JObject.Parse(record.ToString());
                    string _id = data["_id"].ToString(); // 主键
                    logger.WriteLog("主键 _id=" + _id);
                    string name = data["name"].ToString(); //   
                    logger.WriteLog("项目名称 name=" + name);
                    string field_WUea0__c__r = data["field_WUea0__c__r"].ToString(); // 客户
                    logger.WriteLog("客户 field_WUea0__c__r=" + field_WUea0__c__r);
                    string owner = data["owner"].ToString(); // 负责人
                    logger.WriteLog("负责人 owner=" + owner);
                    string owner__r = data["owner__r"].ToString(); // 负责人（显示值）
                    logger.WriteLog("负责人（显示值） owner__r=" + owner__r);
                    string field_zSGw3__c = data["field_zSGw3__c"].ToString(); // 项目编号
                    logger.WriteLog("项目编号 field_zSGw3__c=" + field_zSGw3__c);
                    string field_7w1z8__c__r = data["field_7w1z8__c__r"].ToString(); // 项目一级行业
                    logger.WriteLog("项目一级行业 field_7w1z8__c__r=" + field_7w1z8__c__r);
                    string field_wG4r2__c__r = data["field_wG4r2__c__r"].ToString(); // 项目二级行业
                    logger.WriteLog("项目二级行业 field_wG4r2__c__r=" + field_wG4r2__c__r);
                    string product_category_1__c__r = data["product_category_1__c__r"].ToString(); // 产品类别
                    logger.WriteLog("产品类别 product_category_1__c__r=" + product_category_1__c__r);
                    string field_0nfko__c = data["field_0nfko__c"].ToString(); // 项目概况
                    logger.WriteLog("项目概况 field_0nfko__c=" + field_0nfko__c);
                    string related_end_customer__c__r = data["related_end_customer__c__r"].ToString(); // 关联终端客户
                    logger.WriteLog("关联终端客户 related_end_customer__c__r=" + related_end_customer__c__r);
                    string solution_level__c = data["solution_level__c"].ToString(); // 解决方案等级
                    logger.WriteLog("解决方案等级 solution_level__c=" + solution_level__c);
                    string solution_level__c__r = data["solution_level__c__r"].ToString(); // 解决方案等级（显示值）
                    logger.WriteLog("解决方案等级（显示值） solution_level__c__r=" + solution_level__c__r);
                    string field_AsAya__c = data["field_AsAya__c"].ToString(); // 技术人员-A
                    logger.WriteLog("技术人员-A field_AsAya__c=" + field_AsAya__c);
                    string field_501TK__c = data["field_501TK__c"].ToString(); // 技术人员-B
                    logger.WriteLog("技术人员-B field_501TK__c=" + field_501TK__c);
                    string field_9Z36r__c = data["field_9Z36r__c"].ToString(); // 技术人员-C
                    logger.WriteLog("技术人员-C field_9Z36r__c=" + field_9Z36r__c);
                    string field_GLn54__c__r = data["field_GLn54__c__r"].ToString(); // 是否需要技术支持
                    logger.WriteLog("是否需要技术支持 field_GLn54__c__r=" + field_GLn54__c__r);
                    string estimated_solution_process__c = data["estimated_solution_process__c"].ToString(); // 预计处理方案时间
                    logger.WriteLog("预计处理方案时间 estimated_solution_process__c=" + estimated_solution_process__c);
                    string last_modified_time = data["last_modified_time"].ToString(); // 修改时间
                    logger.WriteLog("修改时间 last_modified_time=" + last_modified_time);
                    string create_time = data["create_time"].ToString(); // 创建时间
                    logger.WriteLog("创建时间 create_time=" + create_time);
                    string life_status__r = data["life_status__r"].ToString(); // 状态（生命状态）
                    logger.WriteLog("生命状态 life_status__r=" + life_status__r);
                    string sales_status__r = data["sales_status__r"].ToString(); // 状态（阶段状态）
                    logger.WriteLog("阶段状态 sales_status__r=" + sales_status__r);
                    string lock_status = data["lock_status"].ToString(); // 状态（锁定状态）
                    logger.WriteLog("锁定状态 lock_status=" + lock_status);
                    string lock_status__r = data["lock_status__r"].ToString(); // 状态（锁定状态，显示值）
                    logger.WriteLog("锁定状态（显示值） lock_status__r=" + lock_status__r);


                }
            }

            return output.ToString();
        }


        private void CreateBill(Context ctx, Logger logger,string fid, string fsrcid, string orprformid)
        {
            var saveSrv = ServiceHelper.GetService<ISaveService>();
            FormMetadata meta = MetaDataServiceHelper.Load(ctx, orprformid) as FormMetadata;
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
            model["CategoryID_Id"] = Convert.ToInt64(orprformid.Substring(0, 19));
           // model["CREATORID_Id"] = ;
            model["Icon"] = "T:" + orprformid.Substring(0, 19) + ",G:aj";
            model["VerNO"] = "A 0";
            model["LifeCircleStage"] = "AJ";

            model["Code"] = fsrcid;
            model["Name"] = fsrcid;
            model["MainRelation_Id"] = fsrcid;


            datas.Add(model);
            Kingdee.BOS.Core.DynamicForm.IOperationResult operationResult = saveSrv.Save(ctx, meta.BusinessInfo, datas.ToArray());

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
        /// 写一个字段：对象取内部 id / name 子字段（输出 field.id=... | field.name=...），
        /// 数组逐元素扁平化后合并成一个值，标量直接输出 field=value。
        /// </summary>
        private static void AppendField(StringBuilder sb, string field, JToken value)
        {
            if (value == null || value.Type == JTokenType.Null)
            {
                AppendPair(sb, field, "");
                return;
            }

            JObject obj = value as JObject;
            if (obj != null)
            {
                JToken id = obj["id"];
                JToken name = obj["name"];
                if (id != null || name != null)
                {
                    if (id != null) AppendPair(sb, field + ".id", ToText(id));
                    if (name != null) AppendPair(sb, field + ".name", ToText(name));
                    return;
                }

                // 没有 id / name 的对象，退化为紧凑 JSON，避免丢数据
                AppendPair(sb, field, obj.ToString(Formatting.None));
                return;
            }

            JArray array = value as JArray;
            if (array != null)
            {
                StringBuilder joined = new StringBuilder();
                foreach (JToken item in array)
                {
                    if (joined.Length > 0) joined.Append(',');
                    joined.Append(ToFlatText(item));
                }
                AppendPair(sb, field, joined.ToString());
                return;
            }

            AppendPair(sb, field, ToText(value));
        }

        private static void AppendPair(StringBuilder sb, string name, string value)
        {
            if (sb.Length > 0) sb.Append(" | ");
            sb.Append(name).Append('=').Append(value);
        }

        /// <summary>数组元素取显示文本：对象优先 name，其次 id，都没有则取紧凑 JSON。</summary>
        private static string ToFlatText(JToken value)
        {
            if (value == null || value.Type == JTokenType.Null) return "";

            JObject obj = value as JObject;
            if (obj != null)
            {
                string name = ToText(obj["name"]);
                if (!string.IsNullOrEmpty(name)) return name;

                string id = ToText(obj["id"]);
                if (!string.IsNullOrEmpty(id)) return id;

                return obj.ToString(Formatting.None);
            }

            return ToText(value);
        }

        /// <summary>字段值统一转成字符串：标量取值本身，对象/数组取紧凑 JSON，空值返回空串。</summary>
        private static string ToText(JToken value)
        {
            if (value == null || value.Type == JTokenType.Null) return "";

            JValue scalar = value as JValue;
            return scalar != null ? scalar.ToString() : value.ToString(Formatting.None);
        }
    }
}
