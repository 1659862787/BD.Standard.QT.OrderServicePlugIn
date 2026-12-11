ALTER proc [dbo].[QT_PluginConfig]
@formid varchar(100)
as

--参数描述【文档上传与浏览】
--@formid  单据表单ID
--@FentryFormId  对应明细表的标识
--@Field  对应明细表中的附件字段
--@Upload  上传按钮标识
--@Browse  浏览按钮标识
--@Operationid  浏览方式

--参数描述【联查配置】
--@srcFormid  来源单据表单ID
--@tarFormid  目标单据表单ID

--参数描述【删除操作】
--@orprformid  ORPR单据表单ID，只有产品需求和临时子任务保存才会使用
--@deleteOperation  删除ORPR类型 0：表头 1：明细


begin
--原始需求
if @formid like '160%'
	begin
		select 'F_QT_CPXQ_DJT' FentryFormId,'F_QT_CPXQ_BM' Field,'Upload' Upload,'Browse' [Browse] ,'BrowsePDF' Operationid,'161000000000000000042A7057893E9682F' tarFormid,'0' deleteOperation
	end
--产品需求
if @formid like '161%'
	begin
		select 'F_QT_YSXQ_DJT' FentryFormId,'F_QT_YSXQ_BM' Field,'Upload' Upload,'Browse' [Browse] ,'BrowsePDF' Operationid,'164000000000000000008927F64C72DBDAD' orprformid,'1' deleteOperation
	end
--变更试装
if @formid like '165%'
	begin
		select 'F_XVSR_Entity_0vx' FentryFormId,'F_XVSR_Base_kdg' Field,'Upload' Upload,'Browse' [Browse] ,'BrowsePDF' Operationid
	end
--测试管理
if @formid like '163%'
	begin
		select 'F_QT_CSGL_DJT' FentryFormId,'F_QT_CSGL_BM' Field,'Upload' Upload,'Browse' [Browse] ,'BrowsePDF' Operationid
	end
--临时任务
if @formid like '166%'
	begin
		select 'F_QT_LSRW_DJT' FentryFormId,'F_QT_LSRW_BM' Field,'Upload' Upload,'Browse' [Browse] ,'BrowsePDF' Operationid,'0' deleteOperation
	end
--临时子任务
if @formid like '167%'
	begin
		select 'F_QT_LSZRW_DJT' FentryFormId,'F_QT_LSZRW_BM' Field,'Upload' Upload,'Browse' [Browse] ,'BrowsePDF' Operationid,'1680000000000000000F4E0B1B371CCC3AD' orprformid,'1' deleteOperation
	end
--问题管理
if @formid like '162%'
	begin
		select 'F_QT_WTGL_DJT' FentryFormId,'F_QT_WTGL_BM' Field,'Upload' Upload,'Browse' [Browse] ,'BrowsePDF' Operationid
	end
--研发打样
if @formid like '169%'
	begin
		select 'F_QT_YFDY_DJT' FentryFormId,'F_QT_YFDY_BM' Field,'Upload' Upload,'Browse' [Browse] ,'BrowsePDF' Operationid
	end

--纷享销客接口默认配置
--@Filters  查询过滤条件（JSON 数组），支持占位符 {sinceMs}/{since}（按 Days 计算的毫秒时间戳）
--          默认：近期变更 + 是否需要技术支持=是。该字段为布尔(true_or_false)，过滤值必须传 JSON 布尔 true，不能传 "是"/"否" 字符串
if @formid='Fxiaoke'
	begin
		select
			'FSAID_1326402' AppId,
			'63592bc0a7e841d99802aeb9c60babbb' AppSecret,
			'9DCEFF169F3F9A4B4358584A04692F86' PermanentCode,
			'836455_sandbox' Ea,
			'1000' EmployeeId,
			'https://open.fxiaoke.com' BaseUrl,
			7 Days,
			'NewOpportunityObj' ObjectApiName,
		    '1' OrgNumber,

			'_id,name,field_WUea0__c__r,owner,owner__r,field_zSGw3__c,field_7w1z8__c__r,field_wG4r2__c__r,product_category_1__c__r,field_0nfko__c,related_end_customer__c__r,solution_level__c,solution_level__c__r,field_AsAya__c__r,field_501TK__c__r,field_9Z36r__c__r,field_GLn54__c,field_GLn54__c__r,estimated_solution_process__c,last_modified_time,create_time,life_status__r,sales_status__r,lock_status,lock_status__r,plm_project_type__c,plm_b_project_type__c,plm_c_project_type__c' Fields,
			--'[{"field_name":"last_modified_time","operator":"GTE","field_values":[{sinceMs}]},{"field_name":"field_GLn54__c","operator":"EQ","field_values":[""9cyZ1cdbr]}]' Filters
			'[{"field_name":"last_modified_time","operator":"GTE","field_values":[{sinceMs}]}]' Filters
	end
--纷享销客项目单据属性配置
--@formid  单据表单ID
--其余列名与单据字段标识保持一致，插件按“列名=字段标识”自动赋值（formid 除外）
if @formid='Project'
	begin
		select
			1 CreateOrgId_Id,
			545691 ResDir_ID,
			547341 CalendarId_ID
	end
--选型清单：套打模板 + 纷享销客回写 + 保存后下推
--@templateID        套打模板 id
--@CrmFieldName      回写纷享销客项目对象(NewOpportunityObj)字段 apiName，例如 'field_GLn54__c'
--@CrmFieldValue     回写值，支持 {ProjectCode} 占位符
--@TargetFormId      下推目标单据 FormId（必填）
--@RuleKey           转换规则 Id/Key，为空时取默认规则
--@MaterialTextField 物料上用于判断是否有数据的文本字段标识（必填）
if @formid='SelectionList'
	begin
		select
			'87af0bc0-46a4-4bcd-a564-14bbc49ff6ed' templateID,
			'' CrmFieldName,        -- TODO 填写要修改的字段 apiName
			'' CrmFieldValue,       -- TODO 填写目标值

			'' TargetFormId,        -- TODO 填写下推目标单据 FormId
			'' RuleKey,             -- 可空，空则取默认转换规则
			'' MaterialTextField    -- TODO 填写物料文本字段标识
	end


end