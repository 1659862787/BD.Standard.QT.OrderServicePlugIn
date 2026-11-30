using BD.Standard.FOM.Program.Utils;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using Kingdee.K3.PLM.Business.PlugIn;
using Kingdee.K3.PLM.Common.Core.Utility;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace BD.Standard.QT.OrderServicePlugIn.Document
{
    [HotUpdate]
    [Description("上传与浏览文档")]
    public class UploadOrBrowse : AbstractPLMBillPlugIn
    {
        public override void EntryBarItemClick(BarItemClickEventArgs e)
        {
            Logger logger = new Logger(@"C:\BdStandPlugin\Document", DateTime.Now.ToString("yyyy-MM-dd") + ".txt");

            base.EntryBarItemClick(e);
            List<string> list = new List<string>();
            var formId = this.View.BusinessInfo.GetForm().Id;
            logger.WriteLog("formId：" + formId + "e.BarItemKey.ToString()" + e.BarItemKey.ToString());
            //得到当前点击菜单对应的标识
            DynamicObjectCollection formList = DBUtils.ExecuteDynamicObject(this.Context, string.Format($"exec QT_PluginConfig '{formId}'"));
            if (formList == null || formList.Count == 0)
            {
                this.View.ShowMessage("未找到对应的单据配置");
                return;
            }

            if (formList.Count > 0)
            {
                DynamicObject config = formList[0];
                string entryKey = Convert.ToString(config["FentryFormId"]);
                string fieldKey = Convert.ToString(config["Field"]);
                string Operationid = Convert.ToString(config["Operationid"]);

                if (string.IsNullOrWhiteSpace(entryKey) || string.IsNullOrWhiteSpace(fieldKey))
                {
                    this.View.ShowMessage("单据配置不完整");
                    return;
                }
                list.Clear(); // 先清空旧的收集器

                if (config["Upload"].ToString().EqualsIgnoreCase(e.BarItemKey.ToString()))
                {
                    int existingRowCount = this.View.Model.GetEntryRowCount(entryKey);
                    for (int i = 0; i < existingRowCount; i++)
                    {
                        DynamicObject existingValue = (DynamicObject)this.View.Model.GetValue(fieldKey, i);
                        if (existingValue == null)
                            continue;

                        string fid = existingValue["id"].ToString();

                        if (fid != null && !string.IsNullOrWhiteSpace(fid))
                        {
                            list.Add(fid.ToString().Trim());
                        }
                    }

                    var param = new DynamicFormShowParameter();
                    param.OpenStyle.ShowType = ShowType.Modal;//改为model才能接收回调
                    param.PageId = PLMGuid.NewGuidString().ToString();
                    param.FormId = "PLM_STD_DOCUMENT_IMPORT";
                    //param.Caption = "";
                    this.View.ShowForm(param, (fr) =>
                    {
                        if (fr.ReturnData != null)
                        {
                            var returnData = (Dictionary<int, List<DynamicObject>>)fr.ReturnData;
                            // 3. 遍历字典所有 Key 和 Value
                            foreach (var item in returnData)
                            {
                                // 获取 Key（int 类型）
                                int key = item.Key;
                                // 获取 Value（List<DynamicObject>）
                                List<DynamicObject> dynamicList = item.Value;
                                // 4. 遍历列表里的每一个 DynamicObject
                                foreach (DynamicObject obj in dynamicList)
                                {
                                    // 赋值
                                    if (obj[0] != null)
                                    {
                                        list.Add(obj[0].ToString());
                                    }
                                }
                            }
                            // 
                            logger.WriteLog("list" + list.Count);
                            if (list.Count > 0)
                            {  // 1. 从后往前清空单据体所有行（不用担心丢数据，因为已保存的数据已经在 list 里了）
                                int rowCount = this.View.Model.GetEntryRowCount(entryKey);
                                for (int j = rowCount - 1; j >= 0; j--)
                                {
                                    this.View.Model.DeleteEntryRow(entryKey, j);
                                }

                                for (int i = 0; i < list.Count; i++)
                                {
                                    // 将真实的数量作为 index 传入（插入到末尾） 
                                    this.View.Model.CreateNewEntryRow(entryKey);
                                    int realCount = this.View.Model.GetEntryRowCount(entryKey);

                                    string docCode = list[i].ToString();
                                    //   plugin.PLMView.CurrentView.Model.SetItemValueByNumber("F_LXGY_FJBM", docCode, realCount);
                                    this.View.Model.SetItemValueByID(fieldKey, docCode, realCount - 1);
                                }

                            }
                        }

                    });
                }


                if (config["Browse"].ToString().EqualsIgnoreCase(e.BarItemKey.ToString()))
                {

                    // 3. 获取当前选中行，并校验范围
                    int row = this.Model.GetEntryCurrentRowIndex(entryKey);
                    if (row < 0 || row >= this.Model.GetEntryRowCount(entryKey))
                    {
                        this.View.ShowMessage("请先选择要浏览的文档行");
                        return;
                    }

                    // 4. 取附件字段值，判空（核心崩点：该行没附件时 GetValue 返回 null）
                    DynamicObject existingValue = this.Model.GetValue(fieldKey, row) as DynamicObject;
                    if (existingValue == null)
                    {
                        this.View.ShowMessage("当前行没有文档附件");
                        return;
                    }

                    // 5. 取 id 并判空 + 安全转换
                    object idObj = existingValue["id"];
                    long fid;
                    if (idObj == null || idObj == DBNull.Value || !long.TryParse(idObj.ToString(), out fid))
                    {
                        this.View.ShowMessage("文档附件 id 无效");
                        return;
                    }

                    // 6. 调用浏览 PDF 操作
                    List<long> rows = new List<long> { fid };
                    CrossOperationHelper.CrossDoOperation(this, Operationid, rows);


                }




            }

        }


    }
}
