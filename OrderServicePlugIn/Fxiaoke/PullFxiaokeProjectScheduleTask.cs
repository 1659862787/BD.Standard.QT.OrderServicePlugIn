using BD.Standard.FOM.Program.Utils;
using Kingdee.BOS;
using Kingdee.BOS.App;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.BusinessEntity.BusinessFlow;
using Kingdee.BOS.Contracts;
using Kingdee.BOS.Core;
using Kingdee.BOS.Core.Bill;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.Interaction;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Core.Metadata.FormElement;
using Kingdee.BOS.Orm;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Xml.Linq;

namespace BD.Standard.QT.OrderServicePlugIn.Fxiaoke
{
    [Kingdee.BOS.Util.HotUpdate]
    [Description("纷享销客项目数据拉取")]
    /// <summary>
    /// 执行计划：拉取纷享销客最近 N 天内有修改的项目数据。
    /// 注册类名：BD.Standard.QT.OrderServicePlugIn.Fxiaoke.PullFxiaokeProjectScheduleTask,BD.Standard.QT.OrderServicePlugIn87
    /// 配置读取自存储过程 QT_PluginConfig，参数 'Fxiaoke'。
    /// </summary>
    public class PullFxiaokeProjectScheduleTask : IScheduleService
    {
        private const string LogDirectory = @"C:\BdStandPlugin\Fxiaoke";
        private Context _context;
        public void Run(Context ctx, Schedule schedule)
        {
            Logger logger = new Logger(LogDirectory, DateTime.Now.ToString("yyyy-MM-dd") + ".txt");
            _context = ctx;
            try
            {
                FxiaokeConfig config = FxiaokeConfig.Load(ctx);
                // 定时调度的上下文没有当前登录组织，新增权限与 PLM 业务类型授权校验都依赖组织，先补全
                FillCurrentOrganization(ctx, config.OrgNumber, logger);
                var since = DateTimeOffset.UtcNow.AddDays(-config.Days);

                string result = new FxiaokeClient(config).QueryAll(since);
                logger.WriteLog("返回结果：" + result);

                // 用配置里的 Fields 做全量解析，结果用 string 接收
                string parsed = HandleResult(ctx,logger, result, config.Fields);

            }
            catch (Exception ex)
            {
                logger.WriteLog("ERROR: " + ex.Message);
                //throw; // 抛出异常，避免执行计划假成功
            }
        }

        /// <summary>
        /// 定时调度的 Context 没有当前登录组织，会导致新增权限、PLM 业务类型授权校验失败
        /// （“没有新增当前对象的权限！业务类型授权-没有分配合适的角色!”）。
        /// 优先按配置的组织编码 OrgNumber 补全，未配置时取内码 1 的组织。
        /// </summary>
        private static void FillCurrentOrganization(Context ctx, string orgNumber, Logger logger)
        {
            if (ctx.CurrentOrganizationInfo != null && ctx.CurrentOrganizationInfo.ID > 0) return;

            long orgId = string.IsNullOrWhiteSpace(orgNumber)
                ? 1
                : OrganizationServiceHelper.GetOrgIdByNumber(ctx, orgNumber);
            var org = OrganizationServiceHelper.ReadOrgInfoByOrgId(ctx, orgId);
            if (org == null)
            {
                logger.WriteLog("未找到用于补全上下文的组织：" + (string.IsNullOrWhiteSpace(orgNumber) ? orgId.ToString() : orgNumber));
                return;
            }

            var functions = new List<long>();
            if (!string.IsNullOrWhiteSpace(org.OrgFunctions))
            {
                functions = new List<long>(Array.ConvertAll(
                    org.OrgFunctions.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries),
                    a => Convert.ToInt64(a)));
            }
            ctx.CurrentOrganizationInfo = new OrganizationInfo
            {
                ID = org.Id,
                Name = org.Name,
                FunctionIds = functions,
                AcctOrgType = org.AcctOrgType
            };
            logger.WriteLog("已补全执行计划上下文当前组织：" + org.Number + " " + org.Name);
        }

        /// <summary>
        /// 业务处理入口：按配置 Fields 全量解析每页 data.dataList，返回拼接后的字符串。
        /// 标量字段输出 field=value；对象字段（如 owner__r）解析其中的 id / name 子字段，
        /// 输出 field.id=... | field.name=...。
        /// </summary>
        /// <param name="fields">配置 Fields 串，逗号分隔，例如 " _id,name,owner,..."</param>
        private string HandleResult(Context ctx, Logger logger, string result, string fields)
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

                    string field_GLn54__c__r = ToText(data["field_GLn54__c__r"]); // 是否需要技术支持

                    string field_AsAya__c__r = ToText(data["field_AsAya__c__r"]); // 技术人员-A（显示值）
                    string field_501TK__c__r = ToText(data["field_501TK__c__r"]); // 技术人员-B（显示值）
                    string field_9Z36r__c__r = ToText(data["field_9Z36r__c__r"]); // 技术人员-C（显示值）

                    string plm_project_type__c = ToText(data["plm_project_type__c"]); // PLMA项目类型A
                    string plm_b_project_type__c = ToText(data["plm_b_project_type__c"]); // PLM项目类型B
                    string plm_c_project_type__c = ToText(data["plm_c_project_type__c"]); // PLM项目类型C


                    // A、B 行暂时使用默认字符串 C2 / C3，后续维护时替换为实际取值
                    List<FieldValueItem> fieldValues = new List<FieldValueItem>();
                    fieldValues.Add(new FieldValueItem { Key = "A", Value = field_AsAya__c__r, ProjectTemp = plm_project_type__c });
                    fieldValues.Add(new FieldValueItem { Key = "B", Value = field_501TK__c__r, ProjectTemp = plm_b_project_type__c });
                    fieldValues.Add(new FieldValueItem { Key = "C", Value = field_9Z36r__c__r, ProjectTemp = plm_c_project_type__c });

                    string _id = ToText(data["_id"]); // 主键
                    string name = ToText(data["name"]); //   
                    string field_WUea0__c__r = ToText(data["field_WUea0__c__r"]); // 客户
                    string owner = ToText(data["owner"]); // 负责人
                    string owner__r = ToText(data["owner__r"]); // 负责人（显示值）
                    string field_zSGw3__c = ToText(data["field_zSGw3__c"]); // 项目编号
                    string field_7w1z8__c__r = ToText(data["field_7w1z8__c__r"]); // 项目一级行业
                    string field_wG4r2__c__r = ToText(data["field_wG4r2__c__r"]); // 项目二级行业
                    string product_category_1__c__r = ToText(data["product_category_1__c__r"]); // 产品类别
                    string field_0nfko__c = ToText(data["field_0nfko__c"]); // 项目概况
                    string related_end_customer__c__r = ToText(data["related_end_customer__c__r"]); // 关联终端客户
                    string solution_level__c = ToText(data["solution_level__c"]); // 解决方案等级
                    string solution_level__c__r = ToText(data["solution_level__c__r"]); // 解决方案等级（显示值）

                    int estimated_solution_process__c = ToInt(data["estimated_solution_process__c"]); // 预计处理方案时间
                    string last_modified_time = ToText(data["last_modified_time"]); // 修改时间
                    string create_time = ToText(data["create_time"]); // 创建时间
                    string life_status__r = ToText(data["life_status__r"]); // 状态（生命状态）
                    string sales_status__r = ToText(data["sales_status__r"]); // 状态（阶段状态）
                    string lock_status = ToText(data["lock_status"]); // 状态（锁定状态）
                    string lock_status__r = ToText(data["lock_status__r"]); // 状态（锁定状态，显示值）

                    // 循环取值演示
                    foreach (FieldValueItem item in fieldValues)
                    {
                        if (!string.IsNullOrWhiteSpace(item.Value)&&!string.IsNullOrWhiteSpace(item.ProjectTemp))
                        {
                            logger.WriteLog("创建项目单据：" + name + "_" + item.Key+",业务类型："+item.ProjectTemp);
                            CreateBill(ctx, logger, name, field_zSGw3__c + "_" + item.Key, field_WUea0__c__r, field_7w1z8__c__r, field_wG4r2__c__r, field_0nfko__c, related_end_customer__c__r, solution_level__c__r, product_category_1__c__r, item.Value, estimated_solution_process__c, item.ProjectTemp);
                        }

                    }
                }
            }

            return output.ToString();
        }


        private void CreateBill(Context ctx, Logger logger, string name, string field_zSGw3__c, string field_WUea0__c__r, string field_7w1z8__c__r, string field_wG4r2__c__r, string field_0nfko__c, string related_end_customer__c__r, string solution_level__c__r, string product_category_1__c__r, string person, int estimated_solution_process__c,string ProjectTempCode)
        {
            DynamicObjectCollection projectConfigs = DBUtils.ExecuteDynamicObject(ctx, "exec QT_PluginConfig 'Project'");
            long ResDir_ID = Convert.ToInt64(projectConfigs[0]["ResDir_ID"]);
            long CalendarId_ID = Convert.ToInt64(projectConfigs[0]["CalendarId_ID"]);


            DynamicObjectCollection formIds = DBUtils.ExecuteDynamicObject(ctx, $"SELECT o.FID AS FormId, l.FNAME AS 名称\r\nFROM T_META_OBJECTTYPE o\r\nJOIN T_META_OBJECTTYPE_L l\r\n  ON o.FID = l.FID AND l.FLOCALEID = 2052\r\nWHERE l.FNAME LIKE '%业务类型_{ProjectTempCode}%'\r\nORDER BY o.FID;");
            if (formIds.Count == 0)
            {
                logger.WriteLog("未找到对应的formid：" + ProjectTempCode);
                return;
            }
            logger.WriteLog("查询到对应的formid：" + formIds[0]["FormId"].ToString());


            DynamicObjectCollection ProjectTempID = DBUtils.ExecuteDynamicObject(ctx, $"select top 1 b.FID  from  T_PLM_CFG_CATEGORY a\r\ninner join T_PLM_PDM_BASE b on a.FID=b.FCATEGORYID\r\ninner join T_PLM_PDM_BASE_X c on b.FID=c.FID\r\nwhere  a.Fcode ='{ProjectTempCode}'  and FMODELFLAG=1\r\norder by b.FCREATEDATE desc");
            if (ProjectTempID.Count== 0)
            {
                logger.WriteLog("未找到对应的项目模板：" + ProjectTempCode);
                return;
            }
            long ProjectTemp_ID = Convert.ToInt64(ProjectTempID[0]["FID"]);

            IBillViewService billViewService;
            IBillView billView = CreateView(this._context, formIds[0]["FormId"].ToString(), out billViewService);
            // 后台模拟视图只触发 OnLoad，不触发 AfterBindData，插件 InitCtrStatus 不会执行，
            // FModelFlag 会保留元数据默认值 1（模板）；这里显式置 0，确保保存为项目实例。
            int personid = DBUtils.ExecuteScalar<Int32>(ctx, $"select top 1 FUSERID from  T_SEC_USER where FNAME='{person}' and FFORBIDSTATUS='A' ", 0);

            billView.Model.SetValue("FModelFlag", 0);
            //billView.Model.SetItemValueByID("FCreatorId", _context.UserId, 0);
            logger.WriteLog("项目单据创建人员：" + person);
            billView.Model.SetItemValueByID("FCreatorId", personid, 0);

            //日历
            var CalendarId = (Kingdee.BOS.Core.Metadata.FieldElement.BaseDataField)billView.BillBusinessInfo.GetField("FCalendarId");
            DynamicObject FCalendarId = BusinessDataServiceHelper.LoadSingle(this._context, CalendarId_ID, CalendarId.RefFormDynamicObjectType);
            billView.Model.SetValue("FCalendarId", FCalendarId, 0);

            ////业务类型
            var categoryField = (Kingdee.BOS.Core.Metadata.FieldElement.BaseDataField)billView.BillBusinessInfo.GetField("FCategoryID");
            long categoryId = Convert.ToInt64(formIds[0]["FormId"].ToString().Substring(0, 19));
            DynamicObject categoryObj = BusinessDataServiceHelper.LoadSingle(this._context, categoryId, categoryField.RefFormDynamicObjectType);
            billView.Model.SetValue("FCategoryID", categoryObj, 0);

            //模板
            var ProjectTemp = (Kingdee.BOS.Core.Metadata.FieldElement.BaseDataField)billView.BillBusinessInfo.GetField("FProjectTemp");
            DynamicObject FProjectTemp = BusinessDataServiceHelper.LoadSingle(this._context, ProjectTemp_ID, ProjectTemp.RefFormDynamicObjectType);
            billView.Model.SetValue("FProjectTemp", FProjectTemp, 0);

            //文件
            var ResDir = (Kingdee.BOS.Core.Metadata.FieldElement.BaseDataField)billView.BillBusinessInfo.GetField("FResDir");
            DynamicObject FResDir = BusinessDataServiceHelper.LoadSingle(this._context, ResDir_ID, ResDir.RefFormDynamicObjectType);
            billView.Model.SetValue("FResDir", FResDir, 0);


            billView.Model.SetValue("FNAME", name, 0);
            billView.Model.SetValue("FCODE", field_zSGw3__c, 0);
            billView.Model.SetValue("F_QT_WB1", field_WUea0__c__r, 0);
            billView.Model.SetValue("F_QT_WB2", field_7w1z8__c__r, 0);
            billView.Model.SetValue("F_QT_WB3", field_wG4r2__c__r, 0);
            billView.Model.SetValue("F_QT_WB4", field_0nfko__c, 0);
            billView.Model.SetValue("F_QT_WB5", related_end_customer__c__r, 0);
            billView.Model.SetValue("F_QT_WB6", solution_level__c__r, 0);
            billView.Model.SetValue("F_QT_PRODUCT_TYPE", product_category_1__c__r, 0);
            billView.Model.SetItemValueByID("F_QT_JCZL2", personid, 0);
            billView.Model.SetValue("F_QT_SHELF_LIFE_YEAR", estimated_solution_process__c, 0);


            OperateOption saveOption = OperateOption.Create();
            IOperationResult operationResult = billView.Model.Save();
            List<Kingdee.BOS.Core.Validation.ValidationErrorInfo> validationErrors = operationResult.ValidationErrors;
            object value = validationErrors;
            foreach (var item in validationErrors)
            {
                logger.WriteLog("项目保存结果错误信息: " + item.Message);
            }
            foreach (var item in operationResult.OperateResult)
            {
                logger.WriteLog("保存结果信息：" + item.Message);
            }
            billView.Close();

        }

        /// <summary>
        /// fieldValues 列表元素：技术人员类型（A/B/C）、对应人员数据、模板。
        /// </summary>
        private class FieldValueItem
        {
            public string Key { get; set; }
            public string Value { get; set; }
            public string ProjectTemp { get; set; }
        }

        /// <summary>
        /// 数值字段统一转成整数：兼容数值型与字符串型 double（如 "24.0"），
        /// 按四舍五入保留整数部分，空值或解析失败返回 0。
        /// </summary>
        private static int ToInt(JToken value)
        {
            string text = ToText(value).Trim().TrimEnd('.');
            if (string.IsNullOrEmpty(text)) return 0;

            double number;
            if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out number))
                return (int)Math.Round(number, MidpointRounding.AwayFromZero);

            return 0;
        }

        /// <summary>
        /// 字段值统一转成字符串：标量取值本身；
        /// 对象（如客户、负责人显示值）只取内部 name 属性，数组取各元素 name；
        /// 其他情况取紧凑 JSON，空值返回空串。
        /// </summary>
        private static string ToText(JToken value)
        {
            if (value == null || value.Type == JTokenType.Null) return "";

            // 对象字段（客户、负责人显示值等）取内部 name 属性
            if (value.Type == JTokenType.Object)
            {
                JToken name = value["name"];
                if (name != null && name.Type != JTokenType.Null)
                    return name.ToString();
            }

            // 数组字段逐个取 name（或标量），用逗号拼接
            if (value.Type == JTokenType.Array)
            {
                List<string> parts = new List<string>();
                foreach (JToken item in value)
                {
                    string text = ToText(item);
                    if (!string.IsNullOrEmpty(text)) parts.Add(text);
                }
                return string.Join(",", parts);
            }

            JValue scalar = value as JValue;
            return scalar != null ? scalar.ToString() : value.ToString(Formatting.None);
        }

        public static IBillView CreateView(Context ctx, String targetFormId, out IBillViewService billViewService)

        {

            FormMetadata meta = MetaDataServiceHelper.Load(ctx, targetFormId) as FormMetadata;

            BusinessInfo info = meta.BusinessInfo;

            IResourceServiceProvider formServiceProvider = meta.BusinessInfo.GetForm().GetFormServiceProvider(true);

            billViewService = formServiceProvider.GetService(typeof(IDynamicFormView)) as IBillViewService;



            Form form = meta.BusinessInfo.GetForm();

            BillOpenParameter billOpenParameter = new BillOpenParameter(form.Id, meta.GetLayoutInfo().Id);

            billOpenParameter = new BillOpenParameter(form.Id, string.Empty);

            billOpenParameter.Context = ctx;

            billOpenParameter.ServiceName = form.FormServiceName;

            billOpenParameter.PageId = Guid.NewGuid().ToString();

            billOpenParameter.FormMetaData = meta;

            billOpenParameter.LayoutId = meta.GetLayoutInfo().Id;

            billOpenParameter.Status = OperationStatus.ADDNEW;

            billOpenParameter.PkValue = null;

            billOpenParameter.CreateFrom = CreateFrom.Default;

            billOpenParameter.ParentId = 0;

            billOpenParameter.GroupId = "";

            //billOpenParameter.DefaultBillTypeId = null;

            billOpenParameter.DefaultBusinessFlowId = null;

            //设置参数，主业务组织修改时，不提示，直接创建新单

            billOpenParameter.SetCustomParameter("ShowConfirmDialogWhenChangeOrg", false);

            // PLM 项目用 FModelFlag 区分模板/实例（1=项目模板，0=项目实例）。
            // 标准“新建项目”入口(CopyProjectFromTemplateService)传 modelFlag=false、plm_param_IsTemplate=0，
            // “新建项目模板”(CreateProjectTemplateService)传 true/1；模拟视图必须显式传实例参数。
            billOpenParameter.SetCustomParameter("modelFlag", false);
            billOpenParameter.SetCustomParameter("plm_param_IsTemplate", 0);

            List<AbstractDynamicFormPlugIn> value = form.CreateFormPlugIns();

            billOpenParameter.SetCustomParameter(FormConst.PlugIns, value);



            //初始化视图

            ((IDynamicFormViewService)billViewService).Initialize(billOpenParameter, formServiceProvider);



            //表单视图

            IBillView bill_view = (IBillView)billViewService;



            //创建新的模型数据

            bill_view.CreateNewModelData();



            //主动触发插件的OnLoad事件

            DynamicFormViewPlugInProxy proxy = bill_view.GetService<DynamicFormViewPlugInProxy>();

            proxy.FireOnLoad();



            return bill_view;

        }

    }
}
