using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Orm.DataEntity;
using System;

namespace BD.Standard.QT.OrderServicePlugIn.Fxiaoke
{
    /// <summary>
    /// 纷享销客接口配置，统一从金蝶数据库存储过程 QT_PluginConfig 读取。
    /// 调用方式：exec QT_PluginConfig 'Fxiaoke'
    /// </summary>
    public class FxiaokeConfig
    {
        /// <summary>存储过程 QT_PluginConfig 的判断参数</summary>
        public const string ConfigKey = "Fxiaoke";

        public string AppId { get; set; }
        public string AppSecret { get; set; }
        public string PermanentCode { get; set; }

        /// <summary>企业账号，如 836455_sandbox（传纯数字会报 10008）</summary>
        public string Ea { get; set; }

        /// <summary>员工ID（人员 → 账号信息里的员工ID，不是手机号/工号）</summary>
        public string EmployeeId { get; set; }

        public string BaseUrl { get; set; }

        /// <summary>拉取最近多少天内有变更的数据</summary>
        public int Days { get; set; }

        /// <summary>对象 apiName，项目 = NewOpportunityObj</summary>
        public string ObjectApiName { get; set; }

        /// <summary>返回字段，逗号分隔（必须包含 create_time，翻页靠它计数）</summary>
        public string Fields { get; set; }

        /// <summary>
        /// 查询过滤条件（JSON 数组），如 [{"field_name":"last_modified_time","operator":"GTE","field_values":[{sinceMs}]}]。
        /// 支持占位符 {sinceMs} / {since}，运行时替换为按 Days 计算的毫秒时间戳；
        /// 为空时回退为默认条件 last_modified_time &gt;= 近期。
        /// </summary>
        public string Filters { get; set; }

        /// <summary>
        /// 创建物料使用的组织编码（可选列）。执行计划调度上下文没有当前登录组织，
        /// 新增权限与 PLM 业务类型授权校验都依赖组织，需用该组织补全上下文；未配置时默认取内码 1 的组织。
        /// 应配置为执行计划执行人有物料新增权限的组织。
        /// </summary>
        public string OrgNumber { get; set; }

        public static FxiaokeConfig Load(Context ctx, string key = ConfigKey)
        {
            DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(
                ctx, string.Format("exec QT_PluginConfig '{0}'", key));
            if (rows == null || rows.Count == 0)
                throw new Exception("未找到纷享销客接口配置，请检查存储过程 QT_PluginConfig 参数：" + key);

            DynamicObject row = rows[0];
            var config = new FxiaokeConfig
            {
                AppId = Convert.ToString(row["AppId"]),
                AppSecret = Convert.ToString(row["AppSecret"]),
                PermanentCode = Convert.ToString(row["PermanentCode"]),
                Ea = Convert.ToString(row["Ea"]),
                EmployeeId = Convert.ToString(row["EmployeeId"]),
                BaseUrl = Convert.ToString(row["BaseUrl"]),
                Days = ToInt(row["Days"], 7),
                ObjectApiName = Convert.ToString(row["ObjectApiName"]),
                Fields = Convert.ToString(row["Fields"]),
                Filters = GetOptional(row, "Filters"),
                OrgNumber = GetOptional(row, "OrgNumber")
            };

            if (string.IsNullOrWhiteSpace(config.BaseUrl)) config.BaseUrl = "https://open.fxiaoke.com";
            if (string.IsNullOrWhiteSpace(config.ObjectApiName)) config.ObjectApiName = "NewOpportunityObj";

            if (string.IsNullOrWhiteSpace(config.AppId)
                || string.IsNullOrWhiteSpace(config.AppSecret)
                || string.IsNullOrWhiteSpace(config.PermanentCode)
                || string.IsNullOrWhiteSpace(config.Ea)
                || string.IsNullOrWhiteSpace(config.EmployeeId)
                || string.IsNullOrWhiteSpace(config.Fields))
            {
                throw new Exception("纷享销客配置不完整，AppId / AppSecret / PermanentCode / Ea / EmployeeId / Fields 均不能为空");
            }

            return config;
        }

        /// <summary>读取可选列：存储过程尚未升级（无该列）时返回 null，不抛异常。</summary>
        private static string GetOptional(DynamicObject row, string key)
        {
            try
            {
                return Convert.ToString(row[key]);
            }
            catch
            {
                return null;
            }
        }

        private static int ToInt(object value, int defaultValue)
        {
            int result;
            return int.TryParse(Convert.ToString(value), out result) ? result : defaultValue;
        }
    }
}
