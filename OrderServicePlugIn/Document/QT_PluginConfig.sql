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

--参数描述【纷享销客接口】
--@formid  传 'Fxiaoke' 时返回纷享销客接口默认配置
--@Ea  企业账号（如 836455_sandbox，传纯数字会报 10008）
--@EmployeeId  员工ID（人员 → 账号信息里的员工ID，不是手机号/工号）


begin
--原始需求
if @formid='160000000000000000097BB8DF6C38FAA7B'
	begin
		select 'F_QT_CPXQ_DJT' FentryFormId,'F_QT_CPXQ_BM' Field,'Upload' Upload,'Browse' [Browse] ,'BrowsePDF' Operationid,'' srcFormid,'161000000000000000042A7057893E9682F' tarFormid,'0' deleteOperation
	end
--产品需求
if @formid='161000000000000000042A7057893E9682F'
	begin
		select 'F_QT_YSXQ_DJT' FentryFormId,'F_QT_YSXQ_BM' Field,'Upload' Upload,'Browse' [Browse] ,'BrowsePDF' Operationid,'160000000000000000097BB8DF6C38FAA7B' srcFormid,'' tarFormid,'164000000000000000008927F64C72DBDAD' orprformid,'1' deleteOperation
	end
--变更试装
if @formid='1650000000000000000DAFA4848E4E6332E'
	begin
		select 'F_XVSR_Entity_0vx' FentryFormId,'F_XVSR_Base_kdg' Field,'Upload' Upload,'Browse' [Browse] ,'BrowsePDF' Operationid
	end
--测试管理
if @formid='1630000000000000000170FBED6A23EF988'
	begin
		select 'F_QT_CSGL_DJT' FentryFormId,'F_QT_CSGL_BM' Field,'Upload' Upload,'Browse' [Browse] ,'BrowsePDF' Operationid
	end
--临时任务
if @formid='1660000000000000000B40B50F3A5350669'
	begin
		select 'F_QT_LSRW_DJT' FentryFormId,'F_QT_LSRW_BM' Field,'Upload' Upload,'Browse' [Browse] ,'BrowsePDF' Operationid,'' srcFormid,'1670000000000000000D01C49E6963347E6' tarFormid,'0' deleteOperation
	end
--临时子任务
if @formid='1670000000000000000D01C49E6963347E6'
	begin
		select 'F_QT_LSZRW_DJT' FentryFormId,'F_QT_LSZRW_BM' Field,'Upload' Upload,'Browse' [Browse] ,'BrowsePDF' Operationid,'1660000000000000000B40B50F3A5350669' srcFormid,'' tarFormid,'1680000000000000000F4E0B1B371CCC3AD' orprformid,'1' deleteOperation
	end
--问题管理
if @formid='16200000000000000000D64846E43B0AE38'
	begin
		select 'F_QT_WTGL_DJT' FentryFormId,'F_QT_WTGL_BM' Field,'Upload' Upload,'Browse' [Browse] ,'BrowsePDF' Operationid
	end
--研发打样
if @formid='1690000000000000000302CB9FC3A5B7E57'
	begin
		select 'F_QT_YFDY_DJT' FentryFormId,'F_QT_YFDY_BM' Field,'Upload' Upload,'Browse' [Browse] ,'BrowsePDF' Operationid
	end
--纷享销客接口默认配置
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
			'_id,name,field_zSGw3__c,amount,sales_stage,sales_stage__r,sales_status,sales_status__r,customer_project_stage__c,customer_project_stage__c__r,owner,owner__r,account_id,account_id__r,close_date,life_status,record_type,last_modified_time,last_modified_by,create_time' Fields
	end
end