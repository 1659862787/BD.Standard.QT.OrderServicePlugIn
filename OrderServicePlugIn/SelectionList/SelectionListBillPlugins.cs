using Kingdee.BOS.Core.Bill.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using System;
using System.ComponentModel;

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

        public override void AfterBarItemClick(AfterBarItemClickEventArgs e)
        {
            base.AfterBarItemClick(e);

            //FormMetadata meta = (FormMetadata)MetaDataServiceHelper.Load(Context, "ka346a0db806c425bb2c537f9fc85f561");//
            //IDynamicFormView view = OpenWebView(meta, Context, Id);
            //IImportView importView = view as IImportView;
            ////if (importView == null)
            ////   return;
            //importView.AddViewSession();
            //string templateID = "8850a9f0-32ed-4148-a6d9-af87dcdfa514";


            //string pdfExportFileName = GetTdAttachmentName(view,
            //                    new string[] { Convert.ToString(id) },
            //                    new string[] { templateID });
            //string fileName = GetFileName(pdfExportFileName);
            //string physicalPath = PathUtils.GetPhysicalPath(KeyConst.TEMPFILEPATH, fileName);
            //importView.RemoveViewSession();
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
                    this.Model.SetItemValueByID("F_masterials", this.masterialId, e.Row);
                    this.Model.SetItemValueByID("F_qtys", this.qty, e.Row);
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
                //case "FExpandedRow"://展开所有行
                //    for (int i = 0; i < this.View.Model.GetEntryRowCount("F_QEBI_Entity_4t6"); i++)
                //    {
                //        this.View.GetControl<TreeEntryGrid>("F_QEBI_Entity_4t6").ExpandedRow(i);
                //    }
                //    break;
                //case "FCollapsedRow"://折叠所有行
                //    for (int i = 0; i < this.View.Model.GetEntryRowCount("F_QEBI_Entity_4t6"); i++)
                //    {
                //        this.View.GetControl<TreeEntryGrid>("F_QEBI_Entity_4t6").CollapsedRow(i);
                //    }
                //    break;



                default:
                    break;
            }
        }

    }
}


//F_Project  项目
//F_Projector         项目负责人
//F_CustomerName      客户名称
//F_version          版本
//F_CheckBox1          是否需要核价
//F_CheckBox2          价格是否齐套
//F_request          客户特殊要求
//F_Explanation      配置说明
//F_revision          修订说明  



//F_masterial    物料
//F_masterials  父物料
//F_ora_Level  层级
//F_qty   数量
//F_qtys   父数量


