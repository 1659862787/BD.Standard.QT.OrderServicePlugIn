using BD.Standard.FOM.Program.Utils;
using BD.Standard.QT.OrderServicePlugIn.Fxiaoke;
using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.Metadata.FieldElement;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS.Util;
using System;
using System.ComponentModel;
using System.Globalization;

namespace BD.Standard.QT.OrderServicePlugIn.SelectionList
{
    /// <summary>
    /// 选型清单操作插件：单据上的 FProject（基础资料）编码即纷享销客 CRM 项目编码。
    /// 操作完成后按项目编码定位 CRM 项目，并修改其指定字段。
    ///
    /// 目标字段与值读取自存储过程 QT_PluginConfig 参数 'SelectionListCrm'：
    ///   CrmFieldName  —— 要修改的纷享销客项目对象（NewOpportunityObj）字段 apiName
    ///   CrmFieldValue —— 修改后的值（支持 {ProjectCode} 占位符）
    /// 连接配置（AppId / AppSecret 等）复用 QT_PluginConfig 参数 'Fxiaoke'。
    ///
    /// 注册示例（类名,程序集名）：
    ///   BD.Standard.QT.OrderServicePlugIn.SelectionList.SelectionListToCrmOperationPlugin,BD.Standard.QT.OrderServicePlugIn35
    /// </summary>
    [HotUpdate]
    [Description("选型清单审核操作插件：按项目编码回写纷享销客CRM项目字段")]
    public class SelectionListToCrmOperationPlugin : AbstractOperationServicePlugIn
    {
        /// <summary>CRM 项目对象上的“项目编号”字段 apiName（见纷享销客字段映射表）</summary>
        private const string CrmProjectCodeField = "field_zSGw3__c";

        /// <summary>QT_PluginConfig 中配置目标字段与值的参数</summary>
        private const string ConfigKey = "SelectionList";

        private const string LogDirectory = @"C:\BdStandPlugin\SelectionListCrm";

        public override void OnPreparePropertys(PreparePropertysEventArgs e)
        {
            base.OnPreparePropertys(e);
            // 操作插件默认只加载主键，需显式声明后续要用到的字段
            e.FieldKeys.Add("FProject");
        }

        public override void EndOperationTransaction(EndOperationTransactionArgs e)
        {
            base.EndOperationTransaction(e);

            Logger logger = new Logger(LogDirectory, DateTime.Now.ToString("yyyy-MM-dd") + ".txt");

            try
            {
                CrmUpdateConfig config = CrmUpdateConfig.Load(this.Context);
                FxiaokeClient client = new FxiaokeClient(FxiaokeConfig.Load(this.Context));

                foreach (DynamicObject dataObject in e.DataEntitys)
                {
                    string projectCode = GetProjectCode(dataObject);
                    if (string.IsNullOrWhiteSpace(projectCode))
                    {
                        logger.WriteLog("单据未选择项目（FProject）或项目无编码，跳过 CRM 回写");
                        continue;
                    }

                    // 1. 通过项目编码定位 CRM 项目
                    string queryResponse = client.QueryByField(
                        CrmProjectCodeField, projectCode, "_id," + CrmProjectCodeField);
                    if (!FxiaokeClient.IsSuccess(queryResponse))
                    {
                        throw new KDBusinessException("",
                            "按项目编码查询纷享销客项目失败：" + FxiaokeClient.GetErrorMessage(queryResponse));
                    }

                    string crmProjectId = FxiaokeClient.GetFirstRecordId(queryResponse);
                    if (string.IsNullOrWhiteSpace(crmProjectId))
                    {
                        logger.WriteLog("纷享销客未找到项目编号为 " + projectCode + " 的项目，跳过回写");
                        continue;
                    }

                    // 2. 修改 CRM 项目上的指定字段
                    object value = ParseFieldValue(config.CrmFieldValue, projectCode);
                    string updateResponse = client.UpdateField(crmProjectId, config.CrmFieldName, value);
                    if (!FxiaokeClient.IsSuccess(updateResponse))
                    {
                        throw new KDBusinessException("",
                            "修改纷享销客项目字段失败：" + FxiaokeClient.GetErrorMessage(updateResponse));
                    }

                    logger.WriteLog(string.Format(
                        "项目 {0}（CRM _id={1}）字段 {2} 修改为 {3} 成功",
                        projectCode, crmProjectId, config.CrmFieldName, config.CrmFieldValue));
                }
            }
            catch (KDBusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.WriteLog("ERROR: " + ex);
                throw new KDBusinessException("", "对接纷享销客失败：" + ex.Message);
            }
        }

        /// <summary>
        /// 取单据 FProject 基础资料的编码（即 CRM 项目编码）。
        /// 优先读基础资料对象上的 Number；只加载到内码时按基础资料再加载一次兜底。
        /// </summary>
        private string GetProjectCode(DynamicObject dataObject)
        {
            DynamicObject project = GetValue(dataObject, "FProject") as DynamicObject;
            if (project != null)
            {
                string code = GetString(project, "Number", "FNumber");
                if (!string.IsNullOrWhiteSpace(code)) return code;
            }

            long projectId;
            string idText = GetString(dataObject, "FProject_Id");
            if (long.TryParse(idText, NumberStyles.Integer, CultureInfo.InvariantCulture, out projectId)
                && projectId > 0)
            {
                BaseDataField field = this.BusinessInfo.GetField("FProject") as BaseDataField;
                if (field != null)
                {
                    DynamicObject loaded = BusinessDataServiceHelper.LoadSingle(
                        this.Context, projectId, field.RefFormDynamicObjectType);
                    if (loaded != null) return GetString(loaded, "Number", "FNumber");
                }
            }

            return null;
        }

        /// <summary>
        /// 解析配置的目标值：替换 {ProjectCode}；布尔/数字/JSON 按对应类型发送，便于更新
        /// 布尔、数值、选项类字段；其余按字符串发送。
        /// </summary>
        private static object ParseFieldValue(string configuredValue, string projectCode)
        {
            string value = (configuredValue ?? string.Empty)
                .Replace("{ProjectCode}", projectCode ?? string.Empty);
            string trimmed = value.Trim();

            if (string.Equals(trimmed, "true", StringComparison.OrdinalIgnoreCase)) return true;
            if (string.Equals(trimmed, "false", StringComparison.OrdinalIgnoreCase)) return false;
            if (string.Equals(trimmed, "null", StringComparison.OrdinalIgnoreCase)) return null;

            long longValue;
            if (long.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out longValue))
                return longValue;

            double doubleValue;
            if (double.TryParse(trimmed, NumberStyles.Float, CultureInfo.InvariantCulture, out doubleValue))
                return doubleValue;

            return value;
        }

        /// <summary>安全读取 DynamicObject 属性（字段不存在时返回 null，不抛异常）</summary>
        private static object GetValue(DynamicObject dataObject, string key)
        {
            if (dataObject == null) return null;
            try
            {
                return dataObject[key];
            }
            catch
            {
                return null;
            }
        }

        /// <summary>按候选属性名依次取值，返回第一个非空字符串</summary>
        private static string GetString(DynamicObject dataObject, params string[] keys)
        {
            foreach (string key in keys)
            {
                object value = GetValue(dataObject, key);
                if (value == null) continue;

                string text = Convert.ToString(value);
                if (!string.IsNullOrWhiteSpace(text)) return text.Trim();
            }

            return null;
        }

        /// <summary>
        /// CRM 回写配置：要修改的字段 apiName 与目标值。
        /// 读取自存储过程 QT_PluginConfig 参数 'SelectionListCrm'。
        /// </summary>
        private sealed class CrmUpdateConfig
        {
            public string CrmFieldName { get; set; }

            public string CrmFieldValue { get; set; }

            public static CrmUpdateConfig Load(Context ctx)
            {
                DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(
                    ctx, string.Format("exec QT_PluginConfig '{0}'", ConfigKey));
                if (rows == null || rows.Count == 0)
                {
                    throw new Exception("未找到 CRM 回写配置，请检查存储过程 QT_PluginConfig 参数：" + ConfigKey);
                }

                DynamicObject row = rows[0];
                CrmUpdateConfig config = new CrmUpdateConfig
                {
                    CrmFieldName = Convert.ToString(row["CrmFieldName"]),
                    CrmFieldValue = Convert.ToString(row["CrmFieldValue"])
                };

                if (string.IsNullOrWhiteSpace(config.CrmFieldName))
                {
                    throw new Exception(
                        "CRM 回写配置 CrmFieldName（要修改的纷享销客项目字段 apiName）不能为空");
                }

                return config;
            }
        }
    }
}
