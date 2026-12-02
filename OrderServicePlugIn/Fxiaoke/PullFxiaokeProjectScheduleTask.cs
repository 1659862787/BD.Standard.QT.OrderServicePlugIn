using BD.Standard.FOM.Program.Utils;
using Kingdee.BOS;
using Kingdee.BOS.Contracts;
using Kingdee.BOS.Core;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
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
                string parsed = HandleResult(ctx, result, config.Fields);
                logger.WriteLog("解析结果：" + parsed);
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
        protected virtual string HandleResult(Context ctx, string result, string fields)
        {
            Logger logger = new Logger(LogDirectory, DateTime.Now.ToString("yyyy-MM-dd") + ".txt");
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
                    string _id= data["_id"].ToString(); // id 字段名统一为 _id
                    logger.WriteLog("解析数据 _id=" + _id);
                    string name = data["name"].ToString(); // name 字段名统一为 _name
                    logger.WriteLog("解析数据 name=" + name);


                }
            }

            return output.ToString();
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
