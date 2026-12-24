using Foxoft.Models;
using Foxoft.Properties;

namespace Foxoft
{
    partial class FormPaymentDetail
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private void ApplyBonusPaymentLayout()
        {
            Text = Resources.ERP_ACE_BonusPaymentDetail;
            colCashRegisterCode.Visible = false;
            colCashRegisterCode.OptionsColumn.ShowInCustomizationForm = false;
            colCashRegisterCode.OptionsColumn.AllowEdit = false;
            colPaymentMethodId.OptionsColumn.AllowEdit = false;
        }

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPaymentDetail));
            DevExpress.XtraEditors.Controls.EditorButtonImageOptions editorButtonImageOptions1 = new DevExpress.XtraEditors.Controls.EditorButtonImageOptions();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject1 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject2 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject3 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject4 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.XtraEditors.Controls.EditorButtonImageOptions editorButtonImageOptions2 = new DevExpress.XtraEditors.Controls.EditorButtonImageOptions();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject5 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject6 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject7 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject8 = new DevExpress.Utils.SerializableAppearanceObject();
            ribbonControl1 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            bBI_DeletePayment = new DevExpress.XtraBars.BarButtonItem();
            bBI_SaveAndClose = new DevExpress.XtraBars.BarButtonItem();
            bBI_SendWhatsapp = new DevExpress.XtraBars.BarButtonItem();
            bBI_NewPayment = new DevExpress.XtraBars.BarButtonItem();
            bBI_CopyPayment = new DevExpress.XtraBars.BarButtonItem();
            BBI_Info = new DevExpress.XtraBars.BarButtonItem();
            BSI_Reports = new DevExpress.XtraBars.BarSubItem();
            BBI_EditPayment = new DevExpress.XtraBars.BarButtonItem();
            bBI_reportPreview = new DevExpress.XtraBars.BarButtonItem();
            BBI_ReportPrintFast = new DevExpress.XtraBars.BarButtonItem();
            popupMenuPrinters = new DevExpress.XtraBars.PopupMenu(components);
            BBI_Previous = new DevExpress.XtraBars.BarButtonItem();
            BBI_Next = new DevExpress.XtraBars.BarButtonItem();
            BSI_RelatedDocuments = new DevExpress.XtraBars.BarSubItem();
            ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonPageGroup2 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            RPG_Report = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonPageGroup3 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonPageGroup4 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            popupMenuReports = new DevExpress.XtraBars.PopupMenu(components);
            dataLayoutControl1 = new DevExpress.XtraDataLayout.DataLayoutControl();
            checkEdit_IsSent = new DevExpress.XtraEditors.CheckEdit();
            trPaymentHeadersBindingSource = new BindingSource(components);
            lbl_CurrAccDesc = new DevExpress.XtraEditors.LabelControl();
            gC_PaymentLine = new MyGridControl();
            trPaymentLinesBindingSource = new BindingSource(components);
            gV_PaymentLine = new MyGridView();
            colPaymentLineId = new DevExpress.XtraGrid.Columns.GridColumn();
            colPaymentHeaderId = new DevExpress.XtraGrid.Columns.GridColumn();
            colPaymentTypeCode = new DevExpress.XtraGrid.Columns.GridColumn();
            repoLUE_PaymentTypeCode = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            colReceivePayment = new DevExpress.XtraGrid.Columns.GridColumn();
            repoCalcEdit_ReceivePayment = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            colMakePayment = new DevExpress.XtraGrid.Columns.GridColumn();
            repoCalcEdit_MakePayment = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            colPayment = new DevExpress.XtraGrid.Columns.GridColumn();
            colPaymentLoc = new DevExpress.XtraGrid.Columns.GridColumn();
            colCurrencyCode = new DevExpress.XtraGrid.Columns.GridColumn();
            colLineDescription = new DevExpress.XtraGrid.Columns.GridColumn();
            colExchangeRate = new DevExpress.XtraGrid.Columns.GridColumn();
            colCashRegisterCode = new DevExpress.XtraGrid.Columns.GridColumn();
            repoBtnEdit_CashregisterCode = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            colCreatedUserName = new DevExpress.XtraGrid.Columns.GridColumn();
            colCreatedDate = new DevExpress.XtraGrid.Columns.GridColumn();
            colLastUpdatedUserName = new DevExpress.XtraGrid.Columns.GridColumn();
            colLastUpdatedDate = new DevExpress.XtraGrid.Columns.GridColumn();
            colPaymentMethodId = new DevExpress.XtraGrid.Columns.GridColumn();
            colRunningTotalBefore = new DevExpress.XtraGrid.Columns.GridColumn();
            colRunningTotal = new DevExpress.XtraGrid.Columns.GridColumn();
            OperationDateDateEdit = new DevExpress.XtraEditors.DateEdit();
            OperationTimeTimeSpanEdit = new DevExpress.XtraEditors.TimeSpanEdit();
            DescriptionTextEdit = new DevExpress.XtraEditors.TextEdit();
            LUE_StoreCode = new DevExpress.XtraEditors.LookUpEdit();
            btnEdit_CurrAccCode = new DevExpress.XtraEditors.ButtonEdit();
            btnEdit_DocNum = new DevExpress.XtraEditors.ButtonEdit();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            LCG_Payment = new DevExpress.XtraLayout.LayoutControlGroup();
            ItemForOperationTime = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForCurrAccCode = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForDescription = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForOperationDate = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForDocumentNumber = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForStoreCode = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem6 = new DevExpress.XtraLayout.LayoutControlItem();
            svgImageCollection1 = new DevExpress.Utils.SvgImageCollection(components);
            alertControl1 = new DevExpress.XtraBars.Alerter.AlertControl(components);
            ((System.ComponentModel.ISupportInitialize)ribbonControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)popupMenuPrinters).BeginInit();
            ((System.ComponentModel.ISupportInitialize)popupMenuReports).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataLayoutControl1).BeginInit();
            dataLayoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)checkEdit_IsSent.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trPaymentHeadersBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gC_PaymentLine).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trPaymentLinesBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gV_PaymentLine).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoLUE_PaymentTypeCode).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoCalcEdit_ReceivePayment).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoCalcEdit_MakePayment).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoBtnEdit_CashregisterCode).BeginInit();
            ((System.ComponentModel.ISupportInitialize)OperationDateDateEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)OperationDateDateEdit.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)OperationTimeTimeSpanEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DescriptionTextEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LUE_StoreCode.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnEdit_CurrAccCode.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnEdit_DocNum.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCG_Payment).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForOperationTime).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForCurrAccCode).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForDescription).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForOperationDate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForDocumentNumber).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForStoreCode).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)svgImageCollection1).BeginInit();
            SuspendLayout();
            // 
            // ribbonControl1
            // 
            ribbonControl1.ExpandCollapseItem.Id = 0;
            ribbonControl1.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbonControl1.ExpandCollapseItem, bBI_DeletePayment, bBI_SaveAndClose, bBI_SendWhatsapp, bBI_NewPayment, bBI_CopyPayment, BBI_Info, BSI_Reports, BBI_EditPayment, bBI_reportPreview, BBI_ReportPrintFast, BBI_Previous, BBI_Next, BSI_RelatedDocuments });
            ribbonControl1.Location = new Point(0, 0);
            ribbonControl1.MaxItemId = 22;
            ribbonControl1.Name = "ribbonControl1";
            ribbonControl1.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPage1 });
            ribbonControl1.Size = new Size(899, 158);
            ribbonControl1.StatusBar = ribbonStatusBar;
            // 
            // bBI_DeletePayment
            // 
            bBI_DeletePayment.Caption = Resources.Form_PaymentDetail_Button_DeletePayment;
            bBI_DeletePayment.Id = 1;
            bBI_DeletePayment.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bBI_DeletePayment.ImageOptions.SvgImage");
            bBI_DeletePayment.Name = "bBI_DeletePayment";
            bBI_DeletePayment.ItemClick += bBI_DeletePayment_ItemClick;
            // 
            // bBI_SaveAndClose
            // 
            bBI_SaveAndClose.Caption = Resources.Form_PaymentDetail_Button_SaveAndClose;
            bBI_SaveAndClose.Id = 2;
            bBI_SaveAndClose.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bBI_SaveAndClose.ImageOptions.SvgImage");
            bBI_SaveAndClose.ItemShortcut = new DevExpress.XtraBars.BarShortcut(Keys.F12);
            bBI_SaveAndClose.Name = "bBI_SaveAndClose";
            bBI_SaveAndClose.ItemClick += bBI_SaveAndClose_ItemClick;
            // 
            // bBI_SendWhatsapp
            // 
            bBI_SendWhatsapp.Caption = Resources.Form_PaymentDetail_Button_SendWhatsapp;
            bBI_SendWhatsapp.Id = 3;
            bBI_SendWhatsapp.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bBI_SendWhatsapp.ImageOptions.SvgImage");
            bBI_SendWhatsapp.Name = "bBI_SendWhatsapp";
            bBI_SendWhatsapp.ItemClick += bBI_SendWhatsapp_ItemClick;
            // 
            // bBI_NewPayment
            // 
            bBI_NewPayment.Caption = Resources.Form_PaymentDetail_Button_NewPayment;
            bBI_NewPayment.Id = 5;
            bBI_NewPayment.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bBI_NewPayment.ImageOptions.SvgImage");
            bBI_NewPayment.ItemShortcut = new DevExpress.XtraBars.BarShortcut(Keys.Control | Keys.N);
            bBI_NewPayment.Name = "bBI_NewPayment";
            bBI_NewPayment.ItemClick += bBI_NewPayment_ItemClick;
            // 
            // bBI_CopyPayment
            // 
            bBI_CopyPayment.Caption = Resources.Form_PaymentDetail_Button_CopyPayment;
            bBI_CopyPayment.Id = 6;
            bBI_CopyPayment.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bBI_CopyPayment.ImageOptions.SvgImage");
            bBI_CopyPayment.Name = "bBI_CopyPayment";
            bBI_CopyPayment.ItemClick += bBI_CopyPayment_ItemClick;
            // 
            // BBI_Info
            // 
            BBI_Info.Caption = Resources.Form_PaymentDetail_Button_Info;
            BBI_Info.Id = 10;
            BBI_Info.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("BBI_Info.ImageOptions.SvgImage");
            BBI_Info.Name = "BBI_Info";
            BBI_Info.ItemClick += BBI_Info_ItemClick;
            // 
            // BSI_Reports
            // 
            BSI_Reports.Caption = Resources.Form_PaymentDetail_RibbonGroup_Report;
            BSI_Reports.Id = 15;
            BSI_Reports.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("BSI_Reports.ImageOptions.SvgImage");
            BSI_Reports.Name = "BSI_Reports";
            // 
            // BBI_EditPayment
            // 
            BBI_EditPayment.Caption = Resources.Form_PaymentDetail_Button_EditPayment;
            BBI_EditPayment.Id = 16;
            BBI_EditPayment.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("BBI_EditPayment.ImageOptions.SvgImage");
            BBI_EditPayment.Name = "BBI_EditPayment";
            BBI_EditPayment.ItemClick += BBI_EditPayment_ItemClick_1;
            // 
            // bBI_reportPreview
            // 
            bBI_reportPreview.Caption = "Hesabat";
            bBI_reportPreview.Id = 17;
            bBI_reportPreview.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bBI_reportPreview.ImageOptions.SvgImage");
            bBI_reportPreview.Name = "bBI_reportPreview";
            bBI_reportPreview.ItemClick += bBI_reportPreview_ItemClick;
            // 
            // BBI_ReportPrintFast
            // 
            BBI_ReportPrintFast.ButtonStyle = DevExpress.XtraBars.BarButtonStyle.DropDown;
            BBI_ReportPrintFast.Caption = Resources.Common_PrintFast;
            BBI_ReportPrintFast.DropDownControl = popupMenuPrinters;
            BBI_ReportPrintFast.Id = 20;
            BBI_ReportPrintFast.ImageOptions.ImageUri.Uri = "Print";
            BBI_ReportPrintFast.Name = "BBI_ReportPrintFast";
            BBI_ReportPrintFast.ItemClick += BBI_ReportPrintFast_ItemClick;
            // 
            // popupMenuPrinters
            // 
            popupMenuPrinters.Name = "popupMenuPrinters";
            popupMenuPrinters.Ribbon = ribbonControl1;
            popupMenuPrinters.BeforePopup += popupMenuPrinters_BeforePopup;
            // 
            // BBI_Previous
            // 
            BBI_Previous.Caption = Resources.Common_Previous;
            BBI_Previous.Id = 18;
            BBI_Previous.ImageOptions.ImageUri.Uri = "Previous";
            BBI_Previous.Name = "BBI_Previous";
            BBI_Previous.ItemClick += BBI_Previous_ItemClick;
            // 
            // BBI_Next
            // 
            BBI_Next.Caption = Resources.Common_Next;
            BBI_Next.Id = 19;
            BBI_Next.ImageOptions.ImageUri.Uri = "Next";
            BBI_Next.Name = "BBI_Next";
            BBI_Next.ItemClick += BBI_Next_ItemClick;
            // 
            // BSI_RelatedDocuments
            // 
            BSI_RelatedDocuments.Caption = Resources.Form_PaymentDetail_RelatedDocuments;
            BSI_RelatedDocuments.Id = 21;
            BSI_RelatedDocuments.ImageOptions.ImageUri.Uri = "ConvertTo";
            BSI_RelatedDocuments.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("BSI_RelatedDocuments.ImageOptions.SvgImage");
            BSI_RelatedDocuments.Name = "BSI_RelatedDocuments";
            // 
            // ribbonPage1
            // 
            ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroup1, ribbonPageGroup2, RPG_Report, ribbonPageGroup3, ribbonPageGroup4 });
            ribbonPage1.Name = "ribbonPage1";
            ribbonPage1.Text = Resources.Form_PaymentDetail_RibbonPage_Main;
            // 
            // ribbonPageGroup1
            // 
            ribbonPageGroup1.ItemLinks.Add(bBI_SaveAndClose);
            ribbonPageGroup1.ItemLinks.Add(bBI_NewPayment);
            ribbonPageGroup1.ItemLinks.Add(bBI_DeletePayment);
            ribbonPageGroup1.Name = "ribbonPageGroup1";
            ribbonPageGroup1.Text = Resources.Form_PaymentDetail_RibbonGroup_Payment;
            // 
            // ribbonPageGroup2
            // 
            ribbonPageGroup2.ItemLinks.Add(bBI_reportPreview);
            ribbonPageGroup2.ItemLinks.Add(BBI_ReportPrintFast);
            ribbonPageGroup2.Name = "ribbonPageGroup2";
            ribbonPageGroup2.Text = Resources.Form_PaymentDetail_RibbonGroup_Tools;
            // 
            // RPG_Report
            // 
            RPG_Report.ItemLinks.Add(bBI_SendWhatsapp);
            RPG_Report.ItemLinks.Add(BSI_Reports);
            RPG_Report.Name = "RPG_Report";
            RPG_Report.Text = "Export";
            // 
            // ribbonPageGroup3
            // 
            ribbonPageGroup3.Alignment = DevExpress.XtraBars.Ribbon.RibbonPageGroupAlignment.Far;
            ribbonPageGroup3.ItemLinks.Add(BBI_Info);
            ribbonPageGroup3.Name = "ribbonPageGroup3";
            ribbonPageGroup3.Text = Resources.Form_PaymentDetail_RibbonGroup_Info;
            // 
            // ribbonPageGroup4
            // 
            ribbonPageGroup4.ItemLinks.Add(BBI_EditPayment);
            ribbonPageGroup4.ItemLinks.Add(BSI_RelatedDocuments);
            ribbonPageGroup4.Name = "ribbonPageGroup4";
            ribbonPageGroup4.Text = Resources.Form_PaymentDetail_RibbonGroup_Control;
            // 
            // ribbonStatusBar
            // 
            ribbonStatusBar.Location = new Point(0, 554);
            ribbonStatusBar.Name = "ribbonStatusBar";
            ribbonStatusBar.Ribbon = ribbonControl1;
            ribbonStatusBar.Size = new Size(899, 24);
            // 
            // popupMenuReports
            // 
            popupMenuReports.Name = "popupMenuReports";
            popupMenuReports.Ribbon = ribbonControl1;
            popupMenuReports.BeforePopup += popupMenuReports_BeforePopup;
            // 
            // dataLayoutControl1
            // 
            dataLayoutControl1.Controls.Add(checkEdit_IsSent);
            dataLayoutControl1.Controls.Add(lbl_CurrAccDesc);
            dataLayoutControl1.Controls.Add(gC_PaymentLine);
            dataLayoutControl1.Controls.Add(OperationDateDateEdit);
            dataLayoutControl1.Controls.Add(OperationTimeTimeSpanEdit);
            dataLayoutControl1.Controls.Add(DescriptionTextEdit);
            dataLayoutControl1.Controls.Add(LUE_StoreCode);
            dataLayoutControl1.Controls.Add(btnEdit_CurrAccCode);
            dataLayoutControl1.Controls.Add(btnEdit_DocNum);
            dataLayoutControl1.DataSource = trPaymentHeadersBindingSource;
            dataLayoutControl1.Dock = DockStyle.Fill;
            dataLayoutControl1.Location = new Point(0, 158);
            dataLayoutControl1.Name = "dataLayoutControl1";
            dataLayoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new Rectangle(947, 263, 650, 400);
            dataLayoutControl1.Root = Root;
            dataLayoutControl1.Size = new Size(899, 396);
            dataLayoutControl1.TabIndex = 2;
            dataLayoutControl1.Text = "dataLayoutControl1";
            // 
            // checkEdit_IsSent
            // 
            checkEdit_IsSent.DataBindings.Add(new Binding("EditValue", trPaymentHeadersBindingSource, "IsSent", true));
            checkEdit_IsSent.Enabled = false;
            checkEdit_IsSent.Location = new Point(12, 364);
            checkEdit_IsSent.Name = "checkEdit_IsSent";
            checkEdit_IsSent.Properties.Caption = Resources.Entity_PaymentHeader_IsSent;
            checkEdit_IsSent.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Default;
            checkEdit_IsSent.Size = new Size(875, 20);
            checkEdit_IsSent.StyleController = dataLayoutControl1;
            checkEdit_IsSent.TabIndex = 6;
            // 
            // trPaymentHeadersBindingSource
            // 
            trPaymentHeadersBindingSource.AddingNew += trPaymentHeadersBindingSource_AddingNew;
            trPaymentHeadersBindingSource.CurrentItemChanged += trPaymentHeadersBindingSource_CurrentItemChanged;
            // 
            // lbl_CurrAccDesc
            // 
            lbl_CurrAccDesc.Location = new Point(640, 12);
            lbl_CurrAccDesc.Name = "lbl_CurrAccDesc";
            lbl_CurrAccDesc.Size = new Size(247, 20);
            lbl_CurrAccDesc.StyleController = dataLayoutControl1;
            lbl_CurrAccDesc.TabIndex = 1;
            // 
            // gC_PaymentLine
            // 
            gC_PaymentLine.DataSource = trPaymentLinesBindingSource;
            gC_PaymentLine.Location = new Point(12, 84);
            gC_PaymentLine.MainView = gV_PaymentLine;
            gC_PaymentLine.MenuManager = ribbonControl1;
            gC_PaymentLine.Name = "gC_PaymentLine";
            gC_PaymentLine.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { repoCalcEdit_ReceivePayment, repoCalcEdit_MakePayment, repoBtnEdit_CashregisterCode, repoLUE_PaymentTypeCode });
            gC_PaymentLine.Size = new Size(875, 276);
            gC_PaymentLine.TabIndex = 6;
            gC_PaymentLine.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gV_PaymentLine });
            gC_PaymentLine.KeyDown += gC_PaymentLine_KeyDown;
            // 
            // gV_PaymentLine
            // 
            gV_PaymentLine.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colPaymentLineId, colPaymentHeaderId, colPaymentTypeCode, colReceivePayment, colMakePayment, colPayment, colPaymentLoc, colCurrencyCode, colLineDescription, colExchangeRate, colCashRegisterCode, colCreatedUserName, colCreatedDate, colLastUpdatedUserName, colLastUpdatedDate, colPaymentMethodId, colRunningTotalBefore, colRunningTotal });
            gV_PaymentLine.CustomizationFormBounds = new Rectangle(760, 390, 264, 272);
            gV_PaymentLine.GridControl = gC_PaymentLine;
            gV_PaymentLine.Name = "gV_PaymentLine";
            gV_PaymentLine.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.True;
            gV_PaymentLine.OptionsNavigation.AutoFocusNewRow = true;
            gV_PaymentLine.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            gV_PaymentLine.OptionsView.ShowFooter = true;
            gV_PaymentLine.OptionsView.ShowGroupPanel = false;
            gV_PaymentLine.InitNewRow += gV_PaymentLine_InitNewRow;
            gV_PaymentLine.ShownEditor += gV_PaymentLine_ShownEditor;
            gV_PaymentLine.FocusedRowChanged += gV_PaymentLine_FocusedRowChanged;
            gV_PaymentLine.CellValueChanged += gV_PaymentLine_CellValueChanged;
            gV_PaymentLine.CellValueChanging += gV_PaymentLine_CellValueChanging;
            gV_PaymentLine.RowDeleted += gV_PaymentLine_RowDeleted;
            gV_PaymentLine.RowUpdated += gV_PaymentLine_RowUpdated;
            gV_PaymentLine.CustomUnboundColumnData += gV_PaymentLine_CustomUnboundColumnData;
            // 
            // colPaymentLineId
            // 
            colPaymentLineId.FieldName = "PaymentLineId";
            colPaymentLineId.Name = "colPaymentLineId";
            // 
            // colPaymentHeaderId
            // 
            colPaymentHeaderId.FieldName = "PaymentHeaderId";
            colPaymentHeaderId.Name = "colPaymentHeaderId";
            // 
            // colPaymentTypeCode
            // 
            colPaymentTypeCode.ColumnEdit = repoLUE_PaymentTypeCode;
            colPaymentTypeCode.FieldName = "PaymentTypeCode";
            colPaymentTypeCode.Name = "colPaymentTypeCode";
            colPaymentTypeCode.Visible = true;
            colPaymentTypeCode.VisibleIndex = 0;
            colPaymentTypeCode.Width = 136;
            // 
            // repoLUE_PaymentTypeCode
            // 
            repoLUE_PaymentTypeCode.AutoHeight = false;
            repoLUE_PaymentTypeCode.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            repoLUE_PaymentTypeCode.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            repoLUE_PaymentTypeCode.DisplayMember = "PaymentTypeDesc";
            repoLUE_PaymentTypeCode.Name = "repoLUE_PaymentTypeCode";
            repoLUE_PaymentTypeCode.NullText = "";
            repoLUE_PaymentTypeCode.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.Contains;
            repoLUE_PaymentTypeCode.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoComplete;
            repoLUE_PaymentTypeCode.ValueMember = "PaymentTypeCode";
            // 
            // colReceivePayment
            // 
            colReceivePayment.ColumnEdit = repoCalcEdit_ReceivePayment;
            colReceivePayment.FieldName = "ReceivePayment";
            colReceivePayment.Name = "colReceivePayment";
            colReceivePayment.Visible = true;
            colReceivePayment.VisibleIndex = 1;
            colReceivePayment.Width = 106;
            // 
            // repoCalcEdit_ReceivePayment
            // 
            repoCalcEdit_ReceivePayment.AutoHeight = false;
            repoCalcEdit_ReceivePayment.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            repoCalcEdit_ReceivePayment.Name = "repoCalcEdit_ReceivePayment";
            // 
            // colMakePayment
            // 
            colMakePayment.ColumnEdit = repoCalcEdit_MakePayment;
            colMakePayment.FieldName = "MakePayment";
            colMakePayment.Name = "colMakePayment";
            colMakePayment.Visible = true;
            colMakePayment.VisibleIndex = 2;
            colMakePayment.Width = 93;
            // 
            // repoCalcEdit_MakePayment
            // 
            repoCalcEdit_MakePayment.AutoHeight = false;
            repoCalcEdit_MakePayment.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            repoCalcEdit_MakePayment.Name = "repoCalcEdit_MakePayment";
            // 
            // colPayment
            // 
            colPayment.ColumnEdit = repoCalcEdit_ReceivePayment;
            colPayment.FieldName = "Payment";
            colPayment.Name = "colPayment";
            colPayment.Width = 136;
            // 
            // colPaymentLoc
            // 
            colPaymentLoc.ColumnEdit = repoCalcEdit_MakePayment;
            colPaymentLoc.FieldName = "PaymentLoc";
            colPaymentLoc.Name = "colPaymentLoc";
            // 
            // colCurrencyCode
            // 
            colCurrencyCode.FieldName = "CurrencyCode";
            colCurrencyCode.Name = "colCurrencyCode";
            colCurrencyCode.Visible = true;
            colCurrencyCode.VisibleIndex = 3;
            colCurrencyCode.Width = 155;
            // 
            // colLineDescription
            // 
            colLineDescription.FieldName = "LineDescription";
            colLineDescription.Name = "colLineDescription";
            colLineDescription.Visible = true;
            colLineDescription.VisibleIndex = 6;
            colLineDescription.Width = 98;
            // 
            // colExchangeRate
            // 
            colExchangeRate.FieldName = "ExchangeRate";
            colExchangeRate.Name = "colExchangeRate";
            colExchangeRate.Visible = true;
            colExchangeRate.VisibleIndex = 4;
            colExchangeRate.Width = 157;
            // 
            // colCashRegisterCode
            // 
            colCashRegisterCode.ColumnEdit = repoBtnEdit_CashregisterCode;
            colCashRegisterCode.FieldName = "CashRegisterCode";
            colCashRegisterCode.Name = "colCashRegisterCode";
            colCashRegisterCode.Visible = true;
            colCashRegisterCode.VisibleIndex = 5;
            colCashRegisterCode.Width = 118;
            // 
            // repoBtnEdit_CashregisterCode
            // 
            repoBtnEdit_CashregisterCode.AutoHeight = false;
            repoBtnEdit_CashregisterCode.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
            repoBtnEdit_CashregisterCode.Name = "repoBtnEdit_CashregisterCode";
            repoBtnEdit_CashregisterCode.ButtonPressed += repoBtnEdit_CashregisterCode_ButtonPressed;
            // 
            // colCreatedUserName
            // 
            colCreatedUserName.FieldName = "CreatedUserName";
            colCreatedUserName.Name = "colCreatedUserName";
            // 
            // colCreatedDate
            // 
            colCreatedDate.FieldName = "CreatedDate";
            colCreatedDate.Name = "colCreatedDate";
            // 
            // colLastUpdatedUserName
            // 
            colLastUpdatedUserName.FieldName = "LastUpdatedUserName";
            colLastUpdatedUserName.Name = "colLastUpdatedUserName";
            // 
            // colLastUpdatedDate
            // 
            colLastUpdatedDate.FieldName = "LastUpdatedDate";
            colLastUpdatedDate.Name = "colLastUpdatedDate";
            // 
            // colPaymentMethodId
            // 
            colPaymentMethodId.FieldName = "PaymentMethodId";
            colPaymentMethodId.Name = "colPaymentMethodId";
            // 
            // colRunningTotalBefore
            // 
            colRunningTotalBefore.Caption = Resources.Form_PaymentDetail_Label_CurrAccBalanceBefore;
            colRunningTotalBefore.ColumnEdit = repoCalcEdit_MakePayment;
            colRunningTotalBefore.FieldName = "colRunningTotalBefore";
            colRunningTotalBefore.Name = "colRunningTotalBefore";
            colRunningTotalBefore.OptionsColumn.AllowEdit = false;
            colRunningTotalBefore.OptionsColumn.ReadOnly = true;
            colRunningTotalBefore.UnboundDataType = typeof(decimal);
            colRunningTotalBefore.Visible = true;
            colRunningTotalBefore.VisibleIndex = 7;
            // 
            // colRunningTotal
            // 
            colRunningTotal.Caption = Resources.Form_PaymentDetail_Label_CurrAccBalanceAfter;
            colRunningTotal.ColumnEdit = repoCalcEdit_MakePayment;
            colRunningTotal.FieldName = "colRunningTotal";
            colRunningTotal.Name = "colRunningTotal";
            colRunningTotal.OptionsColumn.AllowEdit = false;
            colRunningTotal.OptionsColumn.ReadOnly = true;
            colRunningTotal.UnboundDataType = typeof(decimal);
            colRunningTotal.Visible = true;
            colRunningTotal.VisibleIndex = 8;
            // 
            // OperationDateDateEdit
            // 
            OperationDateDateEdit.DataBindings.Add(new Binding("EditValue", trPaymentHeadersBindingSource, "OperationDate", true));
            OperationDateDateEdit.EditValue = null;
            OperationDateDateEdit.Location = new Point(147, 36);
            OperationDateDateEdit.MenuManager = ribbonControl1;
            OperationDateDateEdit.Name = "OperationDateDateEdit";
            OperationDateDateEdit.Properties.AllowMouseWheel = false;
            OperationDateDateEdit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            OperationDateDateEdit.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            OperationDateDateEdit.Size = new Size(300, 20);
            OperationDateDateEdit.StyleController = dataLayoutControl1;
            OperationDateDateEdit.TabIndex = 3;
            OperationDateDateEdit.EditValueChanged += OperationDateDateEdit_EditValueChanged;
            OperationDateDateEdit.KeyDown += dataLayout_KeyDown;
            // 
            // OperationTimeTimeSpanEdit
            // 
            OperationTimeTimeSpanEdit.DataBindings.Add(new Binding("EditValue", trPaymentHeadersBindingSource, "OperationTime", true));
            OperationTimeTimeSpanEdit.EditValue = TimeSpan.Parse("00:00:00");
            OperationTimeTimeSpanEdit.Location = new Point(147, 60);
            OperationTimeTimeSpanEdit.MenuManager = ribbonControl1;
            OperationTimeTimeSpanEdit.Name = "OperationTimeTimeSpanEdit";
            OperationTimeTimeSpanEdit.Properties.AllowMouseWheel = false;
            OperationTimeTimeSpanEdit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            OperationTimeTimeSpanEdit.Size = new Size(300, 20);
            OperationTimeTimeSpanEdit.StyleController = dataLayoutControl1;
            OperationTimeTimeSpanEdit.TabIndex = 5;
            OperationTimeTimeSpanEdit.EditValueChanged += OperationTimeTimeSpanEdit_EditValueChanged;
            OperationTimeTimeSpanEdit.KeyDown += dataLayout_KeyDown;
            // 
            // DescriptionTextEdit
            // 
            DescriptionTextEdit.DataBindings.Add(new Binding("EditValue", trPaymentHeadersBindingSource, "Description", true));
            DescriptionTextEdit.Location = new Point(586, 60);
            DescriptionTextEdit.MenuManager = ribbonControl1;
            DescriptionTextEdit.Name = "DescriptionTextEdit";
            DescriptionTextEdit.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            DescriptionTextEdit.Size = new Size(301, 20);
            DescriptionTextEdit.StyleController = dataLayoutControl1;
            DescriptionTextEdit.TabIndex = 4;
            DescriptionTextEdit.KeyDown += dataLayout_KeyDown;
            // 
            // LUE_StoreCode
            // 
            LUE_StoreCode.DataBindings.Add(new Binding("EditValue", trPaymentHeadersBindingSource, "StoreCode", true));
            LUE_StoreCode.Location = new Point(586, 36);
            LUE_StoreCode.MenuManager = ribbonControl1;
            LUE_StoreCode.Name = "LUE_StoreCode";
            LUE_StoreCode.Properties.AllowMouseWheel = false;
            LUE_StoreCode.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            LUE_StoreCode.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            LUE_StoreCode.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("CurrAccCode", "Name1"), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("CurrAccDesc", "Name2") });
            LUE_StoreCode.Properties.DisplayMember = "CurrAccDesc";
            LUE_StoreCode.Properties.NullText = "";
            LUE_StoreCode.Properties.ValueMember = "CurrAccCode";
            LUE_StoreCode.Size = new Size(301, 20);
            LUE_StoreCode.StyleController = dataLayoutControl1;
            LUE_StoreCode.TabIndex = 7;
            LUE_StoreCode.PopupFilter += LUE_StoreCode_PopupFilter;
            LUE_StoreCode.KeyDown += dataLayout_KeyDown;
            // 
            // btnEdit_CurrAccCode
            // 
            btnEdit_CurrAccCode.DataBindings.Add(new Binding("EditValue", trPaymentHeadersBindingSource, "CurrAccCode", true));
            btnEdit_CurrAccCode.Location = new Point(586, 12);
            btnEdit_CurrAccCode.MenuManager = ribbonControl1;
            btnEdit_CurrAccCode.Name = "btnEdit_CurrAccCode";
            btnEdit_CurrAccCode.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
            btnEdit_CurrAccCode.Size = new Size(50, 20);
            btnEdit_CurrAccCode.StyleController = dataLayoutControl1;
            btnEdit_CurrAccCode.TabIndex = 2;
            btnEdit_CurrAccCode.ButtonClick += CurrAccCodeButtonEdit_ButtonClick;
            btnEdit_CurrAccCode.InvalidValue += btnEdit_CurrAccCode_InvalidValue;
            btnEdit_CurrAccCode.EditValueChanged += btnEdit_CurrAccCode_EditValueChanged;
            btnEdit_CurrAccCode.KeyDown += dataLayout_KeyDown;
            btnEdit_CurrAccCode.Validating += btnEdit_CurrAccCode_Validating;
            // 
            // btnEdit_DocNum
            // 
            btnEdit_DocNum.DataBindings.Add(new Binding("EditValue", trPaymentHeadersBindingSource, "DocumentNumber", true));
            btnEdit_DocNum.Location = new Point(147, 12);
            btnEdit_DocNum.MenuManager = ribbonControl1;
            btnEdit_DocNum.Name = "btnEdit_DocNum";
            btnEdit_DocNum.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            btnEdit_DocNum.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Left, Resources.Common_Previous, -1, true, true, true, editorButtonImageOptions1, new DevExpress.Utils.KeyShortcut(Keys.None), serializableAppearanceObject1, serializableAppearanceObject2, serializableAppearanceObject3, serializableAppearanceObject4, "", null, null, DevExpress.Utils.ToolTipAnchor.Default), new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Right, Resources.Common_Next, -1, true, true, false, editorButtonImageOptions2, new DevExpress.Utils.KeyShortcut(Keys.None), serializableAppearanceObject5, serializableAppearanceObject6, serializableAppearanceObject7, serializableAppearanceObject8, "", null, null, DevExpress.Utils.ToolTipAnchor.Default), new DevExpress.XtraEditors.Controls.EditorButton() });
            btnEdit_DocNum.Size = new Size(300, 20);
            btnEdit_DocNum.StyleController = dataLayoutControl1;
            btnEdit_DocNum.TabIndex = 0;
            btnEdit_DocNum.ButtonPressed += btnEdit_DocNum_ButtonPressed;
            btnEdit_DocNum.KeyDown += dataLayout_KeyDown;
            // 
            // Root
            // 
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            Root.GroupBordersVisible = false;
            Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { LCG_Payment });
            Root.Name = "Root";
            Root.Size = new Size(899, 396);
            Root.TextVisible = false;
            // 
            // LCG_Payment
            // 
            LCG_Payment.AllowDrawBackground = false;
            LCG_Payment.GroupBordersVisible = false;
            LCG_Payment.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { ItemForOperationTime, ItemForCurrAccCode, layoutControlItem1, ItemForDescription, ItemForOperationDate, ItemForDocumentNumber, layoutControlItem3, ItemForStoreCode, layoutControlItem6 });
            LCG_Payment.Location = new Point(0, 0);
            LCG_Payment.Name = "LCG_Payment";
            LCG_Payment.Size = new Size(879, 376);
            // 
            // ItemForOperationTime
            // 
            ItemForOperationTime.Control = OperationTimeTimeSpanEdit;
            ItemForOperationTime.Location = new Point(0, 48);
            ItemForOperationTime.Name = "ItemForOperationTime";
            ItemForOperationTime.Size = new Size(439, 24);
            ItemForOperationTime.TextSize = new Size(123, 13);
            // 
            // ItemForCurrAccCode
            // 
            ItemForCurrAccCode.Control = btnEdit_CurrAccCode;
            ItemForCurrAccCode.Location = new Point(439, 0);
            ItemForCurrAccCode.Name = "ItemForCurrAccCode";
            ItemForCurrAccCode.Size = new Size(189, 24);
            ItemForCurrAccCode.TextSize = new Size(123, 13);
            // 
            // layoutControlItem1
            // 
            layoutControlItem1.Control = gC_PaymentLine;
            layoutControlItem1.Location = new Point(0, 72);
            layoutControlItem1.Name = "layoutControlItem1";
            layoutControlItem1.Size = new Size(879, 280);
            layoutControlItem1.TextVisible = false;
            // 
            // ItemForDescription
            // 
            ItemForDescription.Control = DescriptionTextEdit;
            ItemForDescription.Location = new Point(439, 48);
            ItemForDescription.Name = "ItemForDescription";
            ItemForDescription.Size = new Size(440, 24);
            ItemForDescription.TextSize = new Size(123, 13);
            // 
            // ItemForOperationDate
            // 
            ItemForOperationDate.Control = OperationDateDateEdit;
            ItemForOperationDate.Location = new Point(0, 24);
            ItemForOperationDate.Name = "ItemForOperationDate";
            ItemForOperationDate.Size = new Size(439, 24);
            ItemForOperationDate.TextSize = new Size(123, 13);
            // 
            // ItemForDocumentNumber
            // 
            ItemForDocumentNumber.Control = btnEdit_DocNum;
            ItemForDocumentNumber.Location = new Point(0, 0);
            ItemForDocumentNumber.Name = "ItemForDocumentNumber";
            ItemForDocumentNumber.Size = new Size(439, 24);
            ItemForDocumentNumber.TextSize = new Size(123, 13);
            // 
            // layoutControlItem3
            // 
            layoutControlItem3.Control = lbl_CurrAccDesc;
            layoutControlItem3.Location = new Point(628, 0);
            layoutControlItem3.MinSize = new Size(67, 17);
            layoutControlItem3.Name = "layoutControlItem3";
            layoutControlItem3.Size = new Size(251, 24);
            layoutControlItem3.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutControlItem3.TextVisible = false;
            // 
            // ItemForStoreCode
            // 
            ItemForStoreCode.Control = LUE_StoreCode;
            ItemForStoreCode.Location = new Point(439, 24);
            ItemForStoreCode.Name = "ItemForStoreCode";
            ItemForStoreCode.Size = new Size(440, 24);
            ItemForStoreCode.TextSize = new Size(123, 13);
            // 
            // layoutControlItem6
            // 
            layoutControlItem6.Control = checkEdit_IsSent;
            layoutControlItem6.Location = new Point(0, 352);
            layoutControlItem6.Name = "layoutControlItem6";
            layoutControlItem6.Size = new Size(879, 24);
            layoutControlItem6.TextVisible = false;
            // 
            // svgImageCollection1
            // 
            svgImageCollection1.Add("report", "image://svgimages/business objects/bo_report.svg");
            svgImageCollection1.Add("add", "image://svgimages/icon builder/actions_add.svg");
            svgImageCollection1.Add("print", "image://svgimages/print/print.svg");
            svgImageCollection1.Add("relatedInvoice", "image://svgimages/business objects/bo_invoice.svg");
            svgImageCollection1.Add("whatsapp_unsend", (DevExpress.Utils.Svg.SvgImage)resources.GetObject("svgImageCollection1.whatsapp_unsend"));
            svgImageCollection1.Add("whatsapp_sent", (DevExpress.Utils.Svg.SvgImage)resources.GetObject("svgImageCollection1.whatsapp_sent"));
            // 
            // FormPaymentDetail
            // 
            AllowFormGlass = DevExpress.Utils.DefaultBoolean.True;
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(899, 578);
            Controls.Add(dataLayoutControl1);
            Controls.Add(ribbonStatusBar);
            Controls.Add(ribbonControl1);
            Name = "FormPaymentDetail";
            Ribbon = ribbonControl1;
            StatusBar = ribbonStatusBar;
            Text = "Payment";
            ((System.ComponentModel.ISupportInitialize)ribbonControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)popupMenuPrinters).EndInit();
            ((System.ComponentModel.ISupportInitialize)popupMenuReports).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataLayoutControl1).EndInit();
            dataLayoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)checkEdit_IsSent.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)trPaymentHeadersBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)gC_PaymentLine).EndInit();
            ((System.ComponentModel.ISupportInitialize)trPaymentLinesBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)gV_PaymentLine).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoLUE_PaymentTypeCode).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoCalcEdit_ReceivePayment).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoCalcEdit_MakePayment).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoBtnEdit_CashregisterCode).EndInit();
            ((System.ComponentModel.ISupportInitialize)OperationDateDateEdit.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)OperationDateDateEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)OperationTimeTimeSpanEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)DescriptionTextEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)LUE_StoreCode.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnEdit_CurrAccCode.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnEdit_DocNum.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCG_Payment).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForOperationTime).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForCurrAccCode).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForDescription).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForOperationDate).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForDocumentNumber).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem3).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForStoreCode).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem6).EndInit();
            ((System.ComponentModel.ISupportInitialize)svgImageCollection1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl1;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
        private DevExpress.XtraDataLayout.DataLayoutControl dataLayoutControl1;
        private System.Windows.Forms.BindingSource trPaymentHeadersBindingSource;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraEditors.DateEdit OperationDateDateEdit;
        private DevExpress.XtraEditors.TimeSpanEdit OperationTimeTimeSpanEdit;
        private DevExpress.XtraEditors.TextEdit DescriptionTextEdit;
        private DevExpress.XtraLayout.LayoutControlGroup LCG_Payment;
        private DevExpress.XtraLayout.LayoutControlItem ItemForOperationTime;
        private DevExpress.XtraLayout.LayoutControlItem ItemForDescription;
        private DevExpress.XtraLayout.LayoutControlItem ItemForCurrAccCode;
        private DevExpress.XtraLayout.LayoutControlItem ItemForOperationDate;
        private MyGridControl gC_PaymentLine;
        private System.Windows.Forms.BindingSource trPaymentLinesBindingSource;
        private MyGridView gV_PaymentLine;
        private DevExpress.XtraGrid.Columns.GridColumn colPaymentLineId;
        private DevExpress.XtraGrid.Columns.GridColumn colPaymentHeaderId;
        private DevExpress.XtraGrid.Columns.GridColumn colPaymentTypeCode;
        private DevExpress.XtraGrid.Columns.GridColumn colPayment;
        private DevExpress.XtraGrid.Columns.GridColumn colLineDescription;
        private DevExpress.XtraGrid.Columns.GridColumn colCurrencyCode;
        private DevExpress.XtraGrid.Columns.GridColumn colExchangeRate;
        private DevExpress.XtraGrid.Columns.GridColumn colCreatedUserName;
        private DevExpress.XtraGrid.Columns.GridColumn colCreatedDate;
        private DevExpress.XtraGrid.Columns.GridColumn colLastUpdatedUserName;
        private DevExpress.XtraGrid.Columns.GridColumn colLastUpdatedDate;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraBars.BarButtonItem bBI_DeletePayment;
        private DevExpress.XtraEditors.LookUpEdit LUE_StoreCode;
        private DevExpress.XtraLayout.LayoutControlItem ItemForStoreCode;
        private DevExpress.XtraEditors.ButtonEdit btnEdit_CurrAccCode;
        private DevExpress.XtraGrid.Columns.GridColumn colPaymentLoc;
        private DevExpress.XtraGrid.Columns.GridColumn colCashRegisterCode;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repoLUE_PaymentTypeCode;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repoBtnEdit_CashregisterCode;
        private DevExpress.XtraLayout.LayoutControlItem ItemForDocumentNumber;
        private DevExpress.XtraBars.BarButtonItem bBI_SaveAndClose;
        private DevExpress.XtraGrid.Columns.GridColumn colReceivePayment;
        private DevExpress.XtraGrid.Columns.GridColumn colMakePayment;
        private DevExpress.XtraEditors.ButtonEdit btnEdit_DocNum;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit repoCalcEdit_ReceivePayment;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit repoCalcEdit_MakePayment;
        private DevExpress.XtraEditors.LabelControl lbl_CurrAccDesc;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraBars.BarButtonItem bBI_SendWhatsapp;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup2;
        private DevExpress.XtraBars.BarButtonItem bBI_NewPayment;
        private DevExpress.XtraBars.BarButtonItem bBI_CopyPayment;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup RPG_Report;
        private DevExpress.XtraEditors.CheckEdit checkEdit_IsSent;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem6;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup3;
        private DevExpress.XtraBars.BarButtonItem BBI_Info;
        private DevExpress.XtraGrid.Columns.GridColumn colPaymentMethodId;
        private DevExpress.Utils.SvgImageCollection svgImageCollection1;
        private DevExpress.XtraGrid.Columns.GridColumn colRunningTotal;
        private DevExpress.XtraGrid.Columns.GridColumn colRunningTotalBefore;
        private DevExpress.XtraBars.PopupMenu popupMenuReports;
        private DevExpress.XtraBars.BarSubItem BSI_Reports;
        private DevExpress.XtraBars.BarButtonItem BBI_EditPayment;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup4;
        private DevExpress.XtraBars.BarButtonItem bBI_reportPreview;
        private DevExpress.XtraBars.Alerter.AlertControl alertControl1;
        private DevExpress.XtraBars.BarButtonItem BBI_Previous;
        private DevExpress.XtraBars.BarButtonItem BBI_Next;
        private DevExpress.XtraBars.BarButtonItem BBI_ReportPrintFast;
        private DevExpress.XtraBars.PopupMenu popupMenuPrinters;
        private DevExpress.XtraBars.BarSubItem BSI_RelatedDocuments;
    }
}
