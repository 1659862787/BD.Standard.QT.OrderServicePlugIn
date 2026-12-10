using BD.Standard.FOM.Program.Utils;
using Kingdee.BOS;
using Kingdee.BOS.App;
using Kingdee.BOS.App.Data;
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
                //string parsed = HandleResult(ctx,logger, result, config.Fields);



                //IBillView billView = CreateMaterialView();
                //billView.Model.SetItemValueByNumber("FResDir", "3",0);
                //billView.Model.SetItemValueByNumber("FCalendarId", "PLMCal0000004", 0);
                //billView.Model.SetItemValueByNumber("NAME", "12324", 0);
                //billView.Model.SetItemValueByNumber("CODE", "12324", 0);
                //OperateOption saveOption = OperateOption.Create();
                //this.SaveMaterial(billView, saveOption);

                IBillViewService billViewService;

                IBillView billView = CreateView(this._context, "1080100000000000000AF9B8E9CCA5C5F32", out billViewService);
                // 后台模拟视图只触发 OnLoad，不触发 AfterBindData，插件 InitCtrStatus 不会执行，
                // FModelFlag 会保留元数据默认值 1（模板）；这里显式置 0，确保保存为项目实例。
                billView.Model.SetValue("FModelFlag", 0);
                billView.Model.SetItemValueByID("FCreatorId", _context.UserId,0);
                billView.Model.SetItemValueByNumber("ResDir", "3", 0);
                billView.Model.SetItemValueByNumber("CalendarId", "PLMCal0000004", 0);
                // 执行计划定时调度时，上下文用户是执行计划的执行人（并非当前登录用户），且上下文没有当前登录组织；
                // SetItemValueByID 走视图查询加载基础资料，会按当前组织校验查询权限，因此报“没有权限”。
                // 改为数据服务层直接加载分类对象（不做权限校验）后整体赋值，测试与定时调度均可正常执行。
                var categoryField = (Kingdee.BOS.Core.Metadata.FieldElement.BaseDataField)billView.BillBusinessInfo.GetField("FCategoryID");
                long categoryId = Convert.ToInt64("1080100000000000000AF9B8E9CCA5C5F32".Substring(0, 19));
                DynamicObject categoryObj = BusinessDataServiceHelper.LoadSingle(this._context, categoryId, categoryField.RefFormDynamicObjectType);
                if (categoryObj == null)
                {
                    // 分类为空时继续保存会生成 FCATEGORYID=0 的项目，后续 ProjectSave/DomainObjectManager
                    // 会报 "load domain category error:0,fid error:xxx"，必须中止而不是静默跳过。
                    throw new Exception("未找到项目分类基础资料，内码：" + categoryId + "，请确认该分类存在（T_PLM_CFG_CATEGORY）");
                }
                billView.Model.SetValue("FCategoryID", categoryObj, 0);

                billView.Model.SetValue("FNAME", "12324", 0);
                billView.Model.SetValue("CODE", "12324", 0);

                //this.SaveMaterial(billView, saveOption);
                //IBillModel model = billView.Model;
                OperateOption saveOption = OperateOption.Create();
                IOperationResult operationResult = billView.Model.Save();
                List<Kingdee.BOS.Core.Validation.ValidationErrorInfo> validationErrors = operationResult.ValidationErrors;
                object value = validationErrors;
                foreach (var item in validationErrors)
                {
                    logger.WriteLog("ERROR: " + item.Message);
                }
                if (operationResult.IsSuccess)
                {
                    foreach (var item in operationResult.OperateResult)
                    {
                        logger.WriteLog("项目保存成功，内码：" + item.PKValue);
                    }
                }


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
                    Dictionary<string, string> personMap = new Dictionary<string, string>();
                    personMap.Add("A", field_AsAya__c__r);
                    personMap.Add("B", field_501TK__c__r);
                    personMap.Add("C", field_9Z36r__c__r);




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

                    foreach (var kvp in personMap)
                    {
                        if (!string.IsNullOrWhiteSpace(kvp.Value))
                        {
                            logger.WriteLog("创建项目单据：" + name + "_" + kvp.Key);
                            CreateBill(ctx, logger, name, field_zSGw3__c + "_" + kvp.Key, field_WUea0__c__r, field_7w1z8__c__r, field_wG4r2__c__r, field_0nfko__c, related_end_customer__c__r, solution_level__c__r, product_category_1__c__r, kvp.Value, estimated_solution_process__c);
                        }
                    }
                }
            }

            return output.ToString();
        }


        private void CreateBill(Context ctx, Logger logger, string name, string field_zSGw3__c, string field_WUea0__c__r, string field_7w1z8__c__r, string field_wG4r2__c__r, string field_0nfko__c, string related_end_customer__c__r, string solution_level__c__r, string product_category_1__c__r, string person, int estimated_solution_process__c)
        {
            // 单据属性统一维护在存储过程 QT_PluginConfig 'Project' 中：
            // formid 用于加载元数据，其余列按“列名 = 单据字段标识”逐项赋值
            DynamicObjectCollection projectConfigs = DBUtils.ExecuteDynamicObject(ctx, "exec QT_PluginConfig 'Project'");
            if (projectConfigs == null || projectConfigs.Count == 0)
            {
                logger.WriteLog("未获取到 Project 配置（exec QT_PluginConfig 'Project'）");
                return;
            }

            DynamicObject project = projectConfigs[0];
            string formId = Convert.ToString(project["formid"]);
            if (string.IsNullOrWhiteSpace(formId))
            {
                logger.WriteLog("Project 配置缺少 formid");
                return;
            }

            var saveSrv = ServiceHelper.GetService<ISaveService>();
            FormMetadata meta = MetaDataServiceHelper.Load(ctx, formId) as FormMetadata;
            if (meta == null)
            {
                logger.WriteLog("未找到对应的单据元数据：" + formId);
                return;
            }

            DynamicObject model = (DynamicObject)meta.BusinessInfo.GetDynamicObjectType().CreateInstance();
            var datas = new List<DynamicObject>();
            if (model == null)
            {
                logger.WriteLog("未找到对应的单据数据对象");
                return;
            }
            int personid = DBUtils.ExecuteScalar<Int32>(ctx, $"select top 1 FUSERID from  T_SEC_USER where FNAME='{person}' and FFORBIDSTATUS='A' ", 0);

            model["CategoryID_Id"] = Convert.ToInt64(formId.Substring(0, 19));
            model["CREATORID_Id"] = ctx.UserId;

            #region 调整内容
            // 排除 formid，其余配置列以 model[列名] = 数据的形式赋值
            foreach (var configProp in project.DynamicObjectType.Properties)
            {
                string fieldKey = configProp.Name;
                if (string.Equals(fieldKey, "formid", StringComparison.OrdinalIgnoreCase)) continue;

                object value = project[fieldKey];
                if (value == null || value == DBNull.Value) continue;

                if (!model.DynamicObjectType.Properties.ContainsKey(fieldKey))
                {
                    logger.WriteLog("单据不存在字段 [" + fieldKey + "]，已跳过");
                    continue;
                }
                var targetProp = model.DynamicObjectType.Properties[fieldKey];

                try
                {
                    Type targetType = targetProp.PropertyType;
                    if (targetType != null && targetType.IsGenericType
                        && targetType.GetGenericTypeDefinition() == typeof(Nullable<>))
                    {
                        targetType = Nullable.GetUnderlyingType(targetType);
                    }
                    if (targetType != null && !targetType.IsInstanceOfType(value))
                    {
                        value = Convert.ChangeType(value, targetType);
                    }
                    model[fieldKey] = value;
                }
                catch (Exception ex)
                {
                    logger.WriteLog("Project 配置字段 [" + fieldKey + "] 赋值失败，已跳过：" + ex.Message);
                }
            }
            #endregion 调整内容


            #region CRM数据赋值

            model["Code"] = field_zSGw3__c;
            model["Name"] = name;
            //model["F_QT_WB1"] = field_WUea0__c__r;
            //model["F_QT_WB2"] = field_7w1z8__c__r;
            //model["F_QT_WB3"] = field_wG4r2__c__r;
            //model["F_QT_WB4"] = field_0nfko__c;
            //model["F_QT_WB5"] = related_end_customer__c__r;
            //model["F_QT_WB6"] = solution_level__c__r;
            //model["F_QT_PRODUCT_TYPE"] = product_category_1__c__r;
            //model["F_QT_JCZL2_Id"] = personid;
            //model["F_QT_SHELF_LIFE_YEAR"] = estimated_solution_process__c;


            #endregion CRM数据赋值

            datas.Add(model);
            //IOperationResult operationResult = saveSrv.Save(ctx, meta.BusinessInfo, datas.ToArray());
            IOperationResult operationResult = BusinessDataServiceHelper.Save(ctx, meta.BusinessInfo, datas.ToArray());
           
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


        //private IBillView CreateMaterialView()
        //{
        //    // 读取物料的元数据
        //    FormMetadata meta = MetaDataServiceHelper.Load(_context, "1080100000000000000AF9B8E9CCA5C5F32") as FormMetadata;
        //    Form form = meta.BusinessInfo.GetForm();
        //    // 创建用于引入数据的单据view
        //    Type type = Type.GetType("Kingdee.BOS.Web.Import.ImportBillView,Kingdee.BOS.Web");
        //    var billView = (IDynamicFormViewService)Activator.CreateInstance(type);
        //    // 开始初始化billView：
        //    // 创建视图加载参数对象，指定各种参数，如FormId, 视图(LayoutId)等
        //    BillOpenParameter openParam = CreateOpenParameter(meta);
        //    // 动态领域模型服务提供类，通过此类，构建MVC实例
        //    var provider = form.GetFormServiceProvider();
        //    billView.Initialize(openParam, provider);
        //    return billView as IBillView;
        //}

        //private BillOpenParameter CreateOpenParameter(FormMetadata meta)
        //{
        //    Form form = meta.BusinessInfo.GetForm();
        //    // 指定FormId, LayoutId
        //    BillOpenParameter openParam = new BillOpenParameter(form.Id, meta.GetLayoutInfo().Id);
        //    // 数据库上下文
        //    openParam.Context = this._context;
        //    // 本单据模型使用的MVC框架
        //    openParam.ServiceName = form.FormServiceName;
        //    // 随机产生一个不重复的PageId，作为视图的标识
        //    openParam.PageId = Guid.NewGuid().ToString();
        //    // 元数据
        //    openParam.FormMetaData = meta;
        //    // 界面状态：新增 (修改、查看)
        //    openParam.Status = OperationStatus.ADDNEW;
        //    // 单据主键：本案例演示新建物料，不需要设置主键
        //    openParam.PkValue = null;
        //    // 界面创建目的：普通无特殊目的 （为工作流、为下推、为复制等）
        //    openParam.CreateFrom = CreateFrom.Default;
        //    // 基础资料分组维度：基础资料允许添加多个分组字段，每个分组字段会有一个分组维度
        //    // 具体分组维度Id，请参阅 form.FormGroups 属性
        //    openParam.GroupId = "";
        //    // 基础资料分组：如果需要为新建的基础资料指定所在分组，请设置此属性
        //    openParam.ParentId = 0;
        //    // 单据类型
        //    openParam.DefaultBillTypeId = "";
        //    // 业务流程
        //    openParam.DefaultBusinessFlowId = "";
        //    // 主业务组织改变时，不用弹出提示界面
        //    openParam.SetCustomParameter("ShowConfirmDialogWhenChangeOrg", false);
        //    // 插件
        //    var plugs = form.CreateFormPlugIns();
        //    openParam.SetCustomParameter(FormConst.PlugIns, plugs);
        //    PreOpenFormEventArgs args = new PreOpenFormEventArgs(this._context, openParam);
        //    foreach (var plug in plugs)
        //    {// 触发插件PreOpenForm事件，供插件确认是否允许打开界面
        //        plug.PreOpenForm(args);
        //    }
        //    if (args.Cancel == true)
        //    {// 插件不允许打开界面
        //     // 本案例不理会插件的诉求，继续....
        //    }
        //    // 返回
        //    return openParam;
        //}

        //private void SaveMaterial(IBillView billView, OperateOption saveOption)
        //{
        //    IOperationResult operationResult = billView.Model.Save();

        //    //Form form = billView.BillBusinessInfo.GetForm();
        //    //if (form.FormIdDynamicProperty != null)
        //    //{
        //    //    form.FormIdDynamicProperty.SetValue(billView.Model.DataObject, form.Id);
        //    //}
        //    // 调用保存操作
        //    IOperationResult saveResult = BusinessDataServiceHelper.Save(
        //    this._context,
        //    billView.BillBusinessInfo,
        //    billView.Model.DataObject,
        //    saveOption,
        //    "Save");
        //    // 显示处理结果
        //    if (saveResult == null)
        //    {

        //        return;
        //    }
        //    else if (saveResult.IsSuccess == true)
        //    {// 保存成功，直接显示
        //        return;
        //    }
        //    else if (saveResult.InteractionContext != null
        //    && saveResult.InteractionContext.Option.GetInteractionFlag().Count > 0)
        //    {// 保存失败，需要用户确认问题
        //        //InteractionUtil.DoInteraction(this.View, saveResult, saveOption,
        //        //new Action((
        //        //formResult, opResult, option) =>
        //        //{
        //        //    // 用户确认完毕，重新调用保存处理
        //        //    this.SaveMaterial(billView, option);
        //        //}));
        //    }
        //    // 保存失败，显示错误信息
        //    if (saveResult.IsShowMessage)
        //    {
        //        saveResult.MergeValidateErrors();

        //        return;
        //    }
        //}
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
