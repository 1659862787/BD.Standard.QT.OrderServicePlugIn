using BD.Standard.FOM.Program.Utils;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Orm.Metadata.DataEntity;
using Kingdee.K3.PLM.CFG.Common.Interface.Base;
using Kingdee.K3.PLM.CFG.Common.Interface.EventArgument;
using Kingdee.K3.PLM.Common.Core.BOSBridge;
using Kingdee.K3.PLM.Common.Core.ServiceHelper;
using Kingdee.K3.PLM.Common.Core.Utility;
using Kingdee.K3.PLM.STD.Common.BusinessEntity.Project;
using Microsoft.SqlServer.Server;
using Newtonsoft.Json.Linq;
using System;
using System.Data;

namespace ISV.QT.Common.BusinessEntity
{
    [OperationAttribute(Description = "项目保存操作",CategoryId1 =(long)StandardCategoryType.Project)]
    public class TaskSave : IDirectSaveOperation
    {
        //public void AfterSave(PLMContext ctx, DynamicObject obj, OperationEventArgs e, bool isMustValidate = true)
        //{
        //    PLMDBUtils pLMDBUtils = new PLMDBUtils();
        //    DynamicObjectCollection dy = pLMDBUtils.ExecuteDynamicObject(ctx, "select* from T_PLM_PDM_BASE_T WHERE FPROJECT=" + obj[0]);
        //    Logger logger = new Logger(@"C:\BdStandPlugin\Fxiaoke", DateTime.Now.ToString("yyyy-MM-dd") + ".txt");
        //    if (dy.Count == 0)
        //    {
        //        long ProjectTemp_Id = Convert.ToInt64(obj["ProjectTemp_Id"]);

        //        string json = "{\"UID\":" + obj[0] + ",\"Tasks\":[{\"UID\":\"DBB486D7-4CC1-4569-BCA4-E9952224E037\",\"ID\":1,\"Name\":\"A\",\"Type\":0,\"CreateDate\":\"2026-12-09T10:45:12\",\"OutlineNumber\":\"1\",\"OutlineLevel\":1,\"Start\":\"2026-12-09T08:00:00\",\"Finish\":\"2026-12-14T18:00:00\",\"Duration\":32,\"DurationFormat\":21,\"ActualDuration\":0,\"PercentComplete\":0,\"ConstraintType\":4,\"ConstraintDate\":\"2026-12-09T08:00:00\",\"Summary\":0,\"Milestone\":0,\"Critical\":0,\"Notes\":\"\",\"Principal\":\"\",\"ParentTaskUID\":-1,\"Weight\":0,\"Work\":\"32.00\",\"AUTHTSKPROPVIEW\":true,\"AUTHTSKPROPEDIT\":true,\"Category\":\"Task\",\"__status\":\"add\",\"__orderTime\":\"850139886001\",\"IsSubproject\":0,\"Estimated\":1},{\"UID\":\"A0371989-C662-4E57-BAA3-7ECFEFC1E132\",\"ID\":2,\"Name\":\"B\",\"Type\":0,\"CreateDate\":\"2026-12-09T10:45:12\",\"OutlineNumber\":\"2\",\"OutlineLevel\":1,\"Start\":\"2026-12-09T08:00:00\",\"Finish\":\"2026-12-11T18:00:00\",\"Duration\":24,\"DurationFormat\":21,\"ActualDuration\":0,\"PercentComplete\":0,\"ConstraintType\":4,\"ConstraintDate\":\"2026-12-09T08:00:00\",\"Summary\":0,\"Milestone\":0,\"Critical\":0,\"Notes\":\"\",\"Principal\":\"张\",\"ParentTaskUID\":-1,\"Weight\":0,\"Work\":\"24.00\",\"AUTHTSKPROPVIEW\":true,\"AUTHTSKPROPEDIT\":true,\"Category\":\"Task\",\"__status\":\"add\",\"__orderTime\":\"850139886002\",\"IsSubproject\":0,\"Estimated\":1}]}";

        //        string v = ProjectManager.Instance.ProjectSave(ctx, json);
        //        logger.WriteLog("项目保存操作返回结果：" + v);
        //        return;
        //    }
        //}

        /// <summary>
        /// 查询模板项目全部任务的存储过程。
        /// 存储过程返回的列别名即 Tasks 中各 JSON 标识，代码中不再维护字段映射。
        /// </summary>
        public void AfterSave(PLMContext ctx, DynamicObject obj, OperationEventArgs e, bool isMustValidate = true)
        {
            PLMDBUtils pLMDBUtils = new PLMDBUtils();
            DynamicObjectCollection dy = pLMDBUtils.ExecuteDynamicObject(ctx, "select* from T_PLM_PDM_BASE_T WHERE FPROJECT=" + obj[0]);
            Logger logger = new Logger(@"C:\BdStandPlugin\Fxiaoke", DateTime.Now.ToString("yyyy-MM-dd") + ".txt");
            if (dy.Count == 0)
            {
                long ProjectTemp_Id = Convert.ToInt64(obj["ProjectTemp_Id"]);

                //判断是否CRM对接PLM项目业务类型C相关
                string CategoryID = Convert.ToString(obj["CategoryID_Id"]);
                if (ProjectTemp_Id > 0 && CategoryID.Substring(0, 6).ToString().Equals("108030"))
                {
                    DynamicObjectCollection templateTasks = pLMDBUtils.ExecuteDynamicObject(
                        ctx, $"EXEC dbo.P_ISV_QT_GET_PROJECT_TASKS {ProjectTemp_Id}");

                    if (templateTasks.Count == 0)
                    {
                        return;
                    }

                    String prjData = BuildProjectTaskJson(Convert.ToInt64(obj[0]), templateTasks).ToString();

                    string v = ProjectManager.Instance.ProjectSave(ctx, prjData);
                    logger.WriteLog("项目保存操作返回结果：" + v);
                    return;
                }
            }
        }
        /// <summary>
        /// 将存储过程结果集转换为 ProjectSave 需要的 JSON。
        /// 结果集的列名直接作为 Tasks 中每个 JSON 对象的标识。
        /// </summary>
        private static JObject BuildProjectTaskJson(long projectId, DynamicObjectCollection rows)
        {
            JArray tasks = new JArray();

            foreach (DynamicObject row in rows)
            {
                JObject task = new JObject();

                foreach (DynamicProperty property in row.DynamicObjectType.Properties)
                {
                    task[property.Name] = ToJToken(row[property.Name], property.PropertyType);
                }

                tasks.Add(task);
            }

            // 第一层 UID 赋值保持不变
            return new JObject
            {
                ["UID"] = projectId,
                ["Tasks"] = tasks
            };
        }

        /// <summary>
        /// 按列的实际类型转换为 JSON 值，不依赖具体字段名。
        /// </summary>
        private static JToken ToJToken(object value, Type propertyType)
        {
            if (value == null || value == DBNull.Value)
            {
                return new JValue((object)null);
            }

            Type type = Nullable.GetUnderlyingType(propertyType) ?? propertyType;

            if (type == typeof(DateTime))
            {
                return Convert.ToDateTime(value).ToString("yyyy-MM-ddTHH:mm:ss");
            }

            if (type == typeof(bool))
            {
                return Convert.ToBoolean(value);
            }

            if (type == typeof(decimal) || type == typeof(double) || type == typeof(float))
            {
                return Convert.ToDecimal(value);
            }

            if (type == typeof(int) || type == typeof(long) || type == typeof(short) || type == typeof(byte))
            {
                return Convert.ToInt64(value);
            }

            return Convert.ToString(value);
        }

        public void BeforeSave(PLMContext ctx, DynamicObject obj, OperationEventArgs e, bool isMustValidate = true)
        {
        }

        public bool Validate(PLMContext ctx, DynamicObject obj, OperationEventArgs e)
        {
            return true;
        }
    }
}
