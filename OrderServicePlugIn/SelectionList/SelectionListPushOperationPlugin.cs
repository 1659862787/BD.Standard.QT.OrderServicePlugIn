using BD.Standard.FOM.Program.Utils;
using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.DynamicForm.Operation;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.List;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Core.Metadata.ConvertElement;
using Kingdee.BOS.Core.Metadata.ConvertElement.ServiceArgs;
using Kingdee.BOS.Core.Metadata.FieldElement;
using Kingdee.BOS.Orm;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;

namespace BD.Standard.QT.OrderServicePlugIn.SelectionList
{
    /// <summary>
    /// 选型清单保存操作插件：单据已审核且勾选 F_CheckBox1 时，按树形单据体 FTreeEntity
    /// 中层级（F_ora_Level）=1 的明细行下推目标单据。
    ///
    /// 仅下推“物料 F_masterials 上指定字段为空”的明细行；字段有值的行不下推。
    ///
    /// 配置读取自存储过程 QT_PluginConfig 参数 'SelectionList'：
    ///   TargetFormId      —— 下推目标单据 FormId（必填）
    ///   RuleKey           —— 转换规则 Id/Key，为空时取默认规则
    ///   MaterialTextField —— 物料上用于判断的文本字段标识（必填）
    /// </summary>
    [HotUpdate]
    [Description("选型清单保存操作插件：审核且勾选复选框时按层级1明细下推")]
    public class SelectionListPushOperationPlugin : AbstractOperationServicePlugIn
    {
        /// <summary>树形单据体标识</summary>
        private const string EntryKey = "FTreeEntity";

        /// <summary>树形单据体中表示层级的字段</summary>
        private const string LevelField = "F_ora_Level";

        /// <summary>只下推层级为 1 的明细行</summary>
        private const int TargetLevel = 1;

        /// <summary>明细行上的物料字段</summary>
        private const string MaterialField = "F_masterials";

        private const string ConfigKey = "SelectionList";

        private const string LogDirectory = @"C:\BdStandPlugin\SelectionListPush";

        public override void OnPreparePropertys(PreparePropertysEventArgs e)
        {
            base.OnPreparePropertys(e);
            // 操作插件默认只加载主键，需显式加载后续要用到的字段
            List<Field> fields = this.BusinessInfo.GetFieldList();
            foreach (Field field in fields)
            {
                e.FieldKeys.Add(field.Key);
            }
        }

        public override void EndOperationTransaction(EndOperationTransactionArgs e)
        {
            base.EndOperationTransaction(e);

            Logger logger = new Logger(LogDirectory, DateTime.Now.ToString("yyyy-MM-dd") + ".txt");

            try
            {
                PushConfig config = PushConfig.Load(this.Context);
                string sourceFormId = this.BusinessInfo.GetForm().Id;

                foreach (DynamicObject bill in e.DataEntitys)
                {
                    // 1. 单据须为审核状态
                    if (Convert.ToString(bill["DocumentStatus"]) != "C")
                    {
                        logger.WriteLog("单据不是审核状态，跳过下推");
                        continue;
                    }

                    // 2. 复选框 F_CheckBox1 须勾选
                    if (!Convert.ToBoolean(bill["F_CheckBox1"]))
                    {
                        logger.WriteLog("未勾选 F_CheckBox1，跳过下推");
                        continue;
                    }

                    DynamicObjectCollection entries = bill[EntryKey] as DynamicObjectCollection;
                    if (entries == null || entries.Count == 0)
                    {
                        logger.WriteLog("树形单据体为空，跳过下推");
                        continue;
                    }

                    // 3. 筛选层级=1、且物料目标字段为空的明细行（为空才下推）
                    List<DynamicObject> rowsToPush = new List<DynamicObject>();
                    foreach (DynamicObject entry in entries)
                    {
                        if (Convert.ToInt32(entry[LevelField]) != TargetLevel) continue;

                        if (!ShouldPushRow(entry, config.MaterialTextField, logger))
                        {
                            logger.WriteLog(string.Format("层级{0}明细物料字段 {1} 有值，该行不下推",
                                TargetLevel, config.MaterialTextField));
                            continue;
                        }

                        rowsToPush.Add(entry);
                    }

                    if (rowsToPush.Count == 0)
                    {
                        logger.WriteLog("没有满足下推条件的层级1明细行，不下推");
                        continue;
                    }

                    // 4. 按明细行下推并保存目标单
                    PushDown(bill, rowsToPush, sourceFormId, config, logger);
                }
            }
            catch (KDBusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.WriteLog("ERROR: " + ex);
                throw new KDBusinessException("", "选型清单下推失败：" + ex.Message);
            }
        }

        /// <summary>
        /// 判断明细行是否需要下推：物料（F_masterials）上指定字段为空则下推，有值则不下推。
        /// 物料字段可能是单选/多选基础资料，逐个加载后判断；任一物料为空即下推。
        /// </summary>
        private bool ShouldPushRow(DynamicObject entry, string fieldName, Logger logger)
        {
            List<long> materialIds = GetMaterialIds(entry);
            if (materialIds.Count == 0)
            {
                logger.WriteLog("明细行未解析到物料（" + MaterialField + "），无法判断，该行不下推");
                return false;
            }

            BaseDataField field = GetMaterialField();
            if (field == null)
            {
                throw new KDBusinessException("", "未找到明细行物料字段：" + MaterialField);
            }

            foreach (long materialId in materialIds)
            {
                DynamicObject material;
                try
                {
                    material = BusinessDataServiceHelper.LoadSingle(
                        this.Context, materialId, field.RefFormDynamicObjectType);
                }
                catch (Exception ex)
                {
                    logger.WriteLog("加载物料失败：" + materialId + "，" + ex.Message);
                    continue;
                }

                if (material == null)
                {
                    logger.WriteLog("物料加载为空：" + materialId);
                    continue;
                }

                string materialCode = GetString(material, "Number", "FNumber");
                string fieldValue = GetMaterialFieldValue(material, materialId, fieldName, logger);

                logger.WriteLog(string.Format("物料编码：{0}，字段 {1} 的值：{2}",
                    string.IsNullOrWhiteSpace(materialCode) ? materialId.ToString() : materialCode,
                    fieldName,
                    IsEmptyValue(fieldValue) ? "（空）" : fieldValue));

                // 字段为空 → 该行需要下推
                if (IsEmptyValue(fieldValue)) return true;
            }

            return false;
        }

        /// <summary>
        /// 读取物料字段值：先按数据包属性名取（兼容 Key→PropertyName，如 FRefCost→RefCost）；
        /// 取不到时再按数据库字段名查询物料库存表（参考成本 FRefCost 位于 T_BD_MATERIALSTOCK）。
        /// </summary>
        private string GetMaterialFieldValue(DynamicObject material, long materialId,
            string fieldName, Logger logger)
        {
            object raw = GetValue(material, fieldName);
            if (raw == null && fieldName.Length > 1
                && (fieldName[0] == 'F' || fieldName[0] == 'f'))
            {
                // 字段标识与数据包属性名不同时（标准字段常见，如 FRefCost → RefCost）
                raw = GetValue(material, fieldName.Substring(1));
            }

            if (raw != null) return Convert.ToString(raw);

            object stockValue = GetMaterialStockValue(materialId, fieldName, logger);
            if (stockValue != null) return Convert.ToString(stockValue);

            return string.Empty;
        }

        /// <summary>读取物料库存表（T_BD_MATERIALSTOCK）字段，如参考成本 FREFCOST</summary>
        private object GetMaterialStockValue(long materialId, string fieldName, Logger logger)
        {
            string column = GetMaterialStockColumn(fieldName);
            if (column == null) return null;

            string sql = string.Format(
                "SELECT TOP 1 {0} AS FieldValue FROM T_BD_MATERIALSTOCK WHERE FMATERIALID = {1}",
                column, materialId);

            try
            {
                DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(this.Context, sql);
                if (rows == null || rows.Count == 0) return null;
                return GetValue(rows[0], "FieldValue");
            }
            catch (Exception ex)
            {
                logger.WriteLog("查询物料库存字段失败（物料 " + materialId + "，" + fieldName + "）：" + ex.Message);
                return null;
            }
        }

        /// <summary>物料库存表中的字段映射（字段标识/属性名 → 数据库列名）</summary>
        private static string GetMaterialStockColumn(string fieldName)
        {
            if (string.Equals(fieldName, "FRefCost", StringComparison.OrdinalIgnoreCase)
                || string.Equals(fieldName, "RefCost", StringComparison.OrdinalIgnoreCase))
            {
                return "FREFCOST";
            }

            return null;
        }

        /// <summary>字段值是否为空：null/空白，或数值 0 都视为空</summary>
        private static bool IsEmptyValue(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return true;

            decimal number;
            return decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out number)
                   && number == 0;
        }

        private BaseDataField GetMaterialField()
        {
            var entryEntity = this.BusinessInfo.GetEntryEntity(EntryKey);
            if (entryEntity == null || entryEntity.Fields == null) return null;

            Field materialField = entryEntity.Fields.FirstOrDefault(
                field => string.Equals(field.Key, MaterialField, StringComparison.OrdinalIgnoreCase));
            return materialField as BaseDataField;
        }

        /// <summary>取明细行物料内码：兼容单选基础资料、多选基础资料、标量内码三种存储形式</summary>
        private static List<long> GetMaterialIds(DynamicObject entry)
        {
            List<long> ids = new List<long>();
            object value = GetValue(entry, MaterialField);

            DynamicObjectCollection collection = value as DynamicObjectCollection;
            if (collection != null)
            {
                foreach (DynamicObject material in collection) AddId(ids, material);
                return ids;
            }

            DynamicObject single = value as DynamicObject;
            if (single != null)
            {
                AddId(ids, single);
                return ids;
            }

            long scalarId;
            if (TryToLong(GetValue(entry, MaterialField + "_Id") ?? value, out scalarId) && scalarId > 0)
                ids.Add(scalarId);

            return ids;
        }

        private static void AddId(List<long> ids, DynamicObject material)
        {
            long id;
            if (TryToLong(GetValue(material, "Id", "FID") ?? GetOrdinal0(material), out id) && id > 0)
            {
                if (!ids.Contains(id)) ids.Add(id);
            }
        }

        private static object GetOrdinal0(DynamicObject dataObject)
        {
            if (dataObject == null) return null;
            try
            {
                return dataObject[0];
            }
            catch
            {
                return null;
            }
        }

        /// <summary>按明细行下推目标单据并保存</summary>
        private void PushDown(DynamicObject bill, List<DynamicObject> rows, string sourceFormId,
            PushConfig config, Logger logger)
        {
            ConvertRuleElement rule = ResolveConvertRule(sourceFormId, config.TargetFormId, config.RuleKey);
            if (rule == null)
            {
                throw new KDBusinessException("", "未找到选型清单到目标单据的转换规则，请检查配置");
            }

            ListSelectedRow[] selectedRows = new ListSelectedRow[rows.Count];
            for (int i = 0; i < rows.Count; i++)
            {
                long entryId = GetEntryId(rows[i]);
                if (entryId <= 0)
                {
                    throw new KDBusinessException("", "树形单据体存在无法识别的明细行内码，无法下推");
                }

                // 按分录下推：非整单，分录内码与单据体标识必须设置
                string ruleSourceFormId = string.IsNullOrWhiteSpace(rule.SourceFormId)
                    ? sourceFormId
                    : rule.SourceFormId;
                ListSelectedRow row = new ListSelectedRow(string.Empty, entryId.ToString(), i, ruleSourceFormId);
                row.EntryEntityKey = EntryKey;
                selectedRows[i] = row;
            }

            OperateOption option = OperateOption.Create();
            // 按分录下推，不能按整单 ID 选择
            option.SetVariableValue("SelectByBillId", false);

            ConvertOperationResult pushResult;
            try
            {
                pushResult = ConvertServiceHelper.Push(this.Context, new PushArgs(rule, selectedRows), option);
            }
            catch (Exception ex)
            {
                logger.WriteLog("下推异常：" + ex);
                throw new KDBusinessException("", "选型清单下推失败：" + ex.Message);
            }

            if (pushResult == null || !pushResult.IsSuccess)
            {
                throw new KDBusinessException("", "选型清单下推失败：" + GetResultMessage(pushResult));
            }

            DynamicObject[] targets = pushResult.TargetDataEntities
                .Select(item => item.DataEntity)
                .Where(data => data != null)
                .ToArray();

            if (targets.Length == 0)
            {
                logger.WriteLog("下推未生成目标单据数据，无需保存");
                return;
            }

            FormMetadata targetMeta = MetaDataServiceHelper.Load(this.Context, config.TargetFormId) as FormMetadata;
            if (targetMeta == null)
            {
                throw new KDBusinessException("", "未找到目标单据元数据：" + config.TargetFormId);
            }

            IOperationResult saveResult = BusinessDataServiceHelper.Save(
                this.Context, targetMeta.BusinessInfo, targets, OperateOption.Create(), "Save");

            if (!saveResult.IsSuccess)
            {
                throw new KDBusinessException("", "目标单据保存失败：" + GetResultMessage(saveResult));
            }

            logger.WriteLog(string.Format("单据 {0} 下推成功，明细行 {1} 行，目标单据 {2} 张",
                Convert.ToString(bill["Number"]), rows.Count, targets.Length));
        }

        private ConvertRuleElement ResolveConvertRule(string sourceFormId, string targetFormId, string ruleKey)
        {
            List<ConvertRuleElement> rules = ConvertServiceHelper.GetConvertRules(
                this.Context, sourceFormId, targetFormId);

            if (rules == null || rules.Count == 0) return null;

            if (!string.IsNullOrWhiteSpace(ruleKey))
            {
                ConvertRuleElement matched = rules.FirstOrDefault(
                    r => string.Equals(r.Id, ruleKey, StringComparison.OrdinalIgnoreCase)
                         || string.Equals(r.Key, ruleKey, StringComparison.OrdinalIgnoreCase));
                if (matched != null) return matched;
            }

            return rules.FirstOrDefault(r => r.IsDefault && r.Status)
                   ?? rules.FirstOrDefault(r => r.Status)
                   ?? rules.FirstOrDefault();
        }

        private static long GetEntryId(DynamicObject entry)
        {
            long id;
            foreach (string key in new[] { "Id", "FEntryID", "FDetailID" })
            {
                if (TryToLong(GetValue(entry, key), out id) && id > 0) return id;
            }
            return 0;
        }

        private static string GetResultMessage(IOperationResult result)
        {
            if (result == null) return "返回为空";

            if (result.ValidationErrors != null && result.ValidationErrors.Count > 0)
            {
                List<string> messages = result.ValidationErrors
                    .Select(error => error.Message)
                    .Where(message => !string.IsNullOrWhiteSpace(message))
                    .ToList();
                if (messages.Count > 0) return string.Join("；", messages.ToArray());
            }

            if (result.OperateResult != null && result.OperateResult.Count > 0)
            {
                List<string> messages = result.OperateResult
                    .Select(item => item.Message)
                    .Where(message => !string.IsNullOrWhiteSpace(message))
                    .ToList();
                if (messages.Count > 0) return string.Join("；", messages.ToArray());
            }

            return "未知错误";
        }

        private static bool TryToLong(object value, out long result)
        {
            result = 0;
            if (value == null) return false;
            return long.TryParse(Convert.ToString(value), NumberStyles.Integer,
                CultureInfo.InvariantCulture, out result);
        }

        /// <summary>安全读取 DynamicObject 属性（属性不存在时返回 null，不抛异常）</summary>
        private static object GetValue(DynamicObject dataObject, params string[] keys)
        {
            if (dataObject == null) return null;

            foreach (string key in keys)
            {
                try
                {
                    object value = dataObject[key];
                    if (value != null) return value;
                }
                catch
                {
                    // 属性不存在时尝试下一个候选键
                }
            }

            return null;
        }

        /// <summary>按候选属性名依次取非空字符串</summary>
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
        /// 下推配置：目标单据、转换规则、物料文本字段。
        /// 读取自存储过程 QT_PluginConfig 参数 'SelectionListPush'。
        /// </summary>
        private sealed class PushConfig
        {
            public string TargetFormId { get; set; }

            public string RuleKey { get; set; }

            public string MaterialTextField { get; set; }

            public static PushConfig Load(Context ctx)
            {
                DynamicObjectCollection rows = DBUtils.ExecuteDynamicObject(
                    ctx, string.Format("exec QT_PluginConfig '{0}'", ConfigKey));
                if (rows == null || rows.Count == 0)
                {
                    throw new Exception("未找到下推配置，请检查存储过程 QT_PluginConfig 参数：" + ConfigKey);
                }

                DynamicObject row = rows[0];
                PushConfig config = new PushConfig
                {
                    TargetFormId = Convert.ToString(row["TargetFormId"]),
                    RuleKey = Convert.ToString(row["RuleKey"]),
                    MaterialTextField = Convert.ToString(row["MaterialTextField"])
                };

                if (string.IsNullOrWhiteSpace(config.TargetFormId))
                {
                    throw new Exception("下推配置 TargetFormId（目标单据 FormId）不能为空");
                }

                if (string.IsNullOrWhiteSpace(config.MaterialTextField))
                {
                    throw new Exception("下推配置 MaterialTextField（物料文本字段标识）不能为空");
                }

                return config;
            }
        }
    }
}
