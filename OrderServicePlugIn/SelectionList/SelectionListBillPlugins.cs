using BD.Standard.FOM.Program.Utils;
using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.BusinessEntity.BusinessFlow;
using Kingdee.BOS.Core;
using Kingdee.BOS.Core.Bill;
using Kingdee.BOS.Core.Bill.PlugIn;
using Kingdee.BOS.Core.DynamicForm;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.Import;
using Kingdee.BOS.Core.List;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Core.Metadata.FormElement;
using Kingdee.BOS.Core.NotePrint;
using Kingdee.BOS.FileServer.Core;
using Kingdee.BOS.FileServer.Core.Object;
using Kingdee.BOS.FileServer.ProxyService;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS.Util;
using Kingdee.BOS.Web.Printing;
using System;
using System.ComponentModel;
using System.IO;

namespace BD.Standard.QT.OrderServicePlugIn.SelectionList
{
    [Kingdee.BOS.Util.HotUpdate]
    [Description("选型清单表单插件")]
    public class SelectionListBillPlugins : AbstractBillPlugIn
    {
        private int level = 0;//层级
        private string parentRowId = "";//父项ID
        private string masterialId = "";//父项物料ID
        private decimal qty = 0;//父项物料数量

        Logger logger = new Logger(@"C:\BdStandPlugin\SelectionList", DateTime.Now.ToString("yyyy-MM-dd") + ".txt");
        public override void AfterBarItemClick(AfterBarItemClickEventArgs e)
        {
            base.AfterBarItemClick(e);
            if (e.BarItemKey== "FchangeSelect")
            {
                string fsrcfid = this.View.Model.GetValue("Fsrcid").ToString();
                var listShowParameter = new ListShowParameter();
                listShowParameter.FormId = "UNW_SelectionList";
                listShowParameter.PageId = Guid.NewGuid().ToString();
                listShowParameter.ParentPageId = this.View.PageId;
                listShowParameter.OpenStyle.ShowType = ShowType.Floating;
                listShowParameter.HideListMenu = false;
                listShowParameter.IsShowQuickFilter = true;
                listShowParameter.MultiSelect = false;
                listShowParameter.IsShowUsed = false;
                listShowParameter.IsShowApproved = false;
                // 给列表设置固定过滤条件
                listShowParameter.ListFilterParameter.Filter = string.Format($"Fsrcid='{fsrcfid}'");

                this.View.ShowForm(listShowParameter);
            }
           
        }
        public override void AfterDoOperation(AfterDoOperationEventArgs e)
        {
            base.AfterDoOperation(e);
            
            if (e.Operation.Operation.EqualsIgnoreCase("Save"))
            {
                try
                {
                    // 未勾选 F_CheckBox1 时不做后续处理
                    if (!Convert.ToBoolean(this.View.Model.GetValue("F_CheckBox1")))
                    {
                        return;
                    }

                    // 1. 检查是否启用文件服务器（管理中心配置）
                    if (!Kingdee.BOS.ServiceHelper.FileServer.FileServerHelper.UsedFileServer(this.Context))
                    {
                        this.View.ShowMessage("未启用文件服务器，无法上传附件。");
                        return;
                    }
                    object Id = this.View.Model.DataObject["ID"];
                    DynamicObjectCollection Configs = DBUtils.ExecuteDynamicObject(this.Context, "exec QT_PluginConfig 'SelectionList'");
                    string templateID = Convert.ToString(Configs[0]["templateID"]);
                    //string templateID = "87af0bc0-46a4-4bcd-a564-14bbc49ff6ed";  //开发
                    //string templateID = "c013819d-b834-4864-8459-5ee93862edbd";  //测试环境1203
                    //string templateID = "b1735abd-9344-49b1-a2b7-782aa262adfa";  //001

                    string pdfExportFileName = GetTdAttachmentName(this.View,
                                        new string[] { Convert.ToString(Id) },
                                        new string[] { templateID });
                    string exportFileName = GetFileName(pdfExportFileName);
                    string physicalPath = PathUtils.GetPhysicalPath(KeyConst.TEMPFILEPATH, exportFileName);

                    // 自定义附件名称：yyyyMMdd-客户名称-项目名称-选型清单-版本.pdf（扩展名保持 .pdf）
                    DynamicObject customerObj = this.View.Model.GetValue("FCustomer") as DynamicObject; // 客户（基础资料）
                    string customerName = customerObj == null ? "" : Convert.ToString(customerObj["Name"]);
                    DynamicObject projectObj = this.View.Model.GetValue("FProject") as DynamicObject; // 项目（基础资料）
                    string projectName = projectObj == null ? "" : Convert.ToString(projectObj["Name"]);
                    string version = Convert.ToString(this.View.Model.GetValue("Fversion")); // 版本

                    string fileName = string.Format("{0}-{1}-{2}-选型清单-{3}.pdf",
                        DateTime.Now.ToString("yyyyMMdd"), customerName, projectName, version);
                    // 去掉文件名中的非法字符（如客户/项目名称中带 / : * ? 等）
                    foreach (char invalidChar in Path.GetInvalidFileNameChars())
                    {
                        fileName = fileName.Replace(invalidChar, '_');
                    }

                    // 2. 取文件字节，来源按你的业务改：服务器路径/接口返回/临时文件等
                    //string fileName = "合同扫描件.pdf";
                    byte[] dataBuff = System.IO.File.ReadAllBytes(physicalPath);
                    var result = this.UploadToFileServer(fileName, dataBuff); // 同上 helper
                    if (result.Success)
                    {
                        // 保存前赋值，值会进入本次保存的数据包，随保存一起落库
                        this.View.Model.SetValue("Ffile", result.FileId);
                        this.View.UpdateView("Ffile");
                    }
                    //选型清单原型单据id,转换携带，贯穿整个变更单据
                    if (this.View.Model.GetValue("Fsrcid").ToString().IsNullOrEmptyOrWhiteSpace())
                    {
                        this.View.Model.SetValue("Fsrcid", Id);
                    }
                     
                   
                }
                catch (Exception ex)
                {
                    this.View.ShowErrMessage(ex.Message);
                }
                
            }
        }

            
  

        /// <summary>分段上传到文件服务器（官方示例：每段4096字节）</summary>
        private FileUploadResult UploadToFileServer(string fileName, byte[] dataBuff)
        {
            var service = new UpDownloadService();
            int len = 0;
            string fileId = null;   // 首段传 null，之后复用返回的 FileId 标识同一文件
            while (len < dataBuff.Length)
            {
                int less = (dataBuff.Length - len) >= 4096 ? 4096 : (dataBuff.Length - len);
                byte[] buff = new byte[less];
                Array.Copy(dataBuff, len, buff, 0, less);
                len += less;
                using (var ms = new System.IO.MemoryStream(buff))
                {
                    var tFile = new TFileInfo
                    {
                        FileId = fileId,
                        FileName = fileName,
                        CTX = this.Context,
                        Last = len >= dataBuff.Length,   // 是否最后一段
                        Stream = ms
                    };
                    var result = service.UploadAttachment(tFile);
                    fileId = result.FileId;
                    if (!result.Success) return result;
                }
            }
            return new FileUploadResult { Success = true, FileId = fileId };
        }


        private bool IsPrimaryValueEmpty(object pk)
        {
            return pk == null || pk.ToString() == "0" || string.IsNullOrWhiteSpace(pk.ToString());
        }

        public override void AfterCreateNewEntryRow(CreateNewEntryEventArgs e)
        {
            base.AfterCreateNewEntryRow(e);
            if (e.Entity.EntryName == "FTreeEntity")
            {
                this.View.Model.SetValue("FRowId", SequentialGuid.NewGuid().ToString(), e.Row);
                this.View.Model.SetValue("F_ora_Level", this.level, e.Row);
                this.View.Model.SetValue("FROWEXPANDTYPE", 0, e.Row);
                this.View.Model.SetValue("FPARENTROWID", SequentialGuid.NewGuid().ToString(), e.Row);

                if (this.level > 0)
                {
                    this.Model.SetValue("FPARENTROWID", this.parentRowId, e.Row);
                    this.Model.SetItemValueByID("F_masterial", this.masterialId, e.Row);
                    this.Model.SetItemValueByID("F_qty", this.qty, e.Row);
                    //子项行时禁用父物料和父数量字段
                    this.View.GetFieldEditor("F_masterial", e.Row).Enabled = false;
                    this.View.GetFieldEditor("F_qty", e.Row).Enabled = false;
                }
                else{
                    //父项行时禁用子物料和子数量字段
                    this.View.GetFieldEditor("F_masterials", e.Row).Enabled = false;
                    this.View.GetFieldEditor("F_qtys", e.Row).Enabled = false;
                }
            }
            this.View.UpdateView("FTreeEntity");
        }


        public override void EntryBarItemClick(BarItemClickEventArgs e)
        {
            base.EntryBarItemClick(e);
            int currentRowIndex = this.View.Model.GetEntryCurrentRowIndex("FTreeEntity");
            this.level = Convert.ToInt32(this.View.Model.GetValue("F_ora_Level", currentRowIndex));//当前层级
            switch (e.BarItemKey)
            {
                case "FNewRow"://新增行
                    this.level = 0;
                    this.parentRowId = "";
                    break;

                case "FSameItem"://新增同项
                    if (this.level == 0)
                    {
                        this.parentRowId = "";
                    }
                    else
                    {
                        this.parentRowId = this.View.Model.GetValue("FPARENTROWID", currentRowIndex).ToString();
                        if ((DynamicObject)this.View.Model.GetValue("F_masterial", currentRowIndex) == null)
                        {
                            this.View.ShowErrMessage("上级节点没有物料，请先选择物料！");
                            e.Cancel = true;
                            break;
                        }
                        this.masterialId = ((DynamicObject)this.View.Model.GetValue("F_masterial", currentRowIndex))[0].ToString();
                    }
                    break;

                case "FChildItem"://新增子项

                    if (this.level == 0)
                    {
                        this.level++;
                        this.parentRowId = this.View.Model.GetValue("FROWID", currentRowIndex).ToString();
                        if ((DynamicObject)this.View.Model.GetValue("F_masterial", currentRowIndex) == null)
                        {
                            this.View.ShowErrMessage("上级节点没有物料，请先选择物料！");
                            e.Cancel = true;
                            break;
                        }
                        this.masterialId = ((DynamicObject)this.View.Model.GetValue("F_masterial", currentRowIndex))[0].ToString();
                        this.qty = Convert.ToDecimal(this.View.Model.GetValue("F_qty", currentRowIndex));
                    }
                    else
                    {
                        this.View.ShowErrMessage("只能新增一级子项，请选择一级节点！");
                        e.Cancel = true;
                    }
                    break;
                default:
                    break;
            }
        }


        public static string GetTdAttachmentName(IDynamicFormView formView, string[] Ids, string[] templateIds)
        {
            string pdfExportFileName = "";
            try
            {
                System.Type orRegister = TypesContainer.GetOrRegister("Kingdee.BOS.Web.Printing.NoteExportService,Kingdee.BOS.Web");
                object obj = Activator.CreateInstance(orRegister);
                NoteExportService noteExportService = new NoteExportService();
                //MethodInfo method = obj.GetType().GetMethod("GetExportFiles");
                string[] array = noteExportService.GetExportFiles(formView, Ids, templateIds, 2, (int)ExportType.ByContent);

                if (array != null && array.Length > 0)
                {
                    pdfExportFileName = array[0];
                }
            }
            catch (System.Exception ex)
            {
                formView.ShowErrMessage(ex.Message, "", MessageBoxType.Notice);
            }
            return pdfExportFileName;
        }
        public static string GetFileName(string url)
        {
            string urlcontent = string.Empty;
            string[] array = url.Split(new char[]
            {
         '/'
            });
            if (array.Length > 0)
            {
                urlcontent = array[array.Length - 1];
            }
            return PathUtils.UrlDecode(urlcontent);
        }

        public IDynamicFormView OpenWebView(FormMetadata meta, Context context,
             object PkId = null)
        {
            BusinessInfo info = meta.BusinessInfo;
            Form form = info.GetForm();
            BillOpenParameter param = new BillOpenParameter("BAS_PreBaseDataFive", null);
            param.SetCustomParameter("formID", form.Id);
            //根据主键是否为空 置为新增或修改状态
            param.InitStatus = OperationStatus.EDIT;
            param.Status = OperationStatus.EDIT;
            param.PageId = Guid.NewGuid().ToString();
            param.SetCustomParameter("Status", OperationStatus.EDIT);
            param.SetCustomParameter("InitStatus", OperationStatus.EDIT);
            param.SetCustomParameter("PlugIns", form.CreateFormPlugIns());  //插件实例模型
                                                                            //修改主业务组织无须用户确认
            param.SetCustomParameter("ShowConformDialogWhenChangeOrg", false);

            param.Context = context;
            param.FormMetaData = meta;
            param.LayoutId = param.FormMetaData.GetLayoutInfo().Id;
            param.PkValue = !IsPrimaryValueEmpty(PkId) ? PkId : null;//单据主键内码FID
            IResourceServiceProvider provider = form.GetFormServiceProvider();
            //普通的动态表单模式DynamicFormView
            //IDynamicFormView?billview??= provider.GetService(typeof(IDynamicFormView)) as IDynamicFormView;
            //这里模拟为引入模式的WebView，否则遇到交互的时候会有问题，移动端目前无法直接交互
            Type type = Type.GetType("Kingdee.BOS.Web.Import.ImportBillView,Kingdee.BOS.Web");
            IDynamicFormView billview = (IDynamicFormView)Activator.CreateInstance(type);
            (billview as IBillViewService).Initialize(param, provider);//初始化?
            (billview as IBillViewService).LoadData();
            //加载单据数据?
            //如果是普通DynamicFormView时，LoadData的时候会加网控，要清除。
            //引入模式View不需要? ? ? ? ? ? ? ?
            // (billview? as IBillView).CommitNetworkCtrl();
            return billview;
        }
    }
}




