
using DevExpress.XtraBars;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using Foxoft.Models;
using Foxoft.Properties;
using System;

namespace Foxoft
{
    partial class FormInvoice
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormInvoice));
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
            BBI_Previous = new BarButtonItem();
            BBI_Next = new BarButtonItem();
            behaviorManager1 = new DevExpress.Utils.Behaviors.BehaviorManager(components);
            trInvoiceLinesBindingSource = new BindingSource(components);
            dataLayoutControl1 = new DevExpress.XtraDataLayout.DataLayoutControl();
            DeliveryDateDateEdit = new DevExpress.XtraEditors.DateEdit();
            trInvoiceHeadersBindingSource = new BindingSource(components);
            txt_LoyaltyEarn = new DevExpress.XtraEditors.TextEdit();
            ribbonControl1 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            bBI_Save = new BarButtonItem();
            popupMenu1 = new PopupMenu(components);
            bBI_SaveAndNew = new BarButtonItem();
            bBI_SaveAndQuit = new BarButtonItem();
            bBI_Payment = new BarButtonItem();
            bBI_New = new BarButtonItem();
            bBI_reportPreview = new BarButtonItem();
            bBI_DeleteInvoice = new BarButtonItem();
            bBI_PaymentDelete = new BarButtonItem();
            bBI_CopyInvoice = new BarButtonItem();
            bBI_Whatsapp = new BarButtonItem();
            BBI_EditInvoice = new BarButtonItem();
            BBI_exportXLSX = new BarButtonItem();
            BBI_ImportExcel = new BarButtonItem();
            addInvoiceWizard = new BarButtonItem();
            BBI_ReportPrintFast = new BarButtonItem();
            popupMenuPrinters = new PopupMenu(components);
            barButtonItem3 = new BarButtonItem();
            btn_info = new BarButtonItem();
            BBI_picture = new BarButtonItem();
            barButtonItem2 = new BarButtonItem();
            BBI_InvoiceExpenses = new BarButtonItem();
            BCI_ShowPicture = new BarCheckItem();
            BCI_ShowPrint = new BarCheckItem();
            BCI_ShowCopy = new BarCheckItem();
            barButtonItem6 = new BarButtonItem();
            BSI_Reports = new BarSubItem();
            barButtonItem4 = new BarButtonItem();
            barButtonItem5 = new BarButtonItem();
            BBI_InstallmentGuarantorAdd = new BarButtonItem();
            BBI_InvoiceDiscount = new BarButtonItem();
            BBI_Salesman = new BarButtonItem();
            BBI_SumSameProducts = new BarButtonItem();
            BBI_CountingStock = new BarButtonItem();
            BBI_LoyaltyCardInput = new BarButtonItem();
            bBI_CampaignApply = new BarButtonItem();
            bBI_CampaignLog = new BarButtonItem();
            BBI_PromoCodeCampaign = new BarButtonItem();
            bBI_CampaignDelete = new BarButtonItem();
            bBI_OpenPayments = new BarButtonItem();
            BSI_RelatedInvoices = new BarSubItem();
            ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            RPG_Invoice = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            RPG_Payment = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            RPG_Print = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            RPG_Export = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            RPG_Control = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonPageGroup8 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            RPG_Installment = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            RPG_Tools = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            RPG_Campaign = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonPage2 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            RibbonPageGroup5 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonPageGroup9 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            repoTxtEdit_TwilioInstance = new RepositoryItemTextEdit();
            repoTxtEdit_TwilioToken = new RepositoryItemTextEdit();
            repo = new RepositoryItemCheckedComboBoxEdit();
            repoCBE_PrinterName = new RepositoryItemComboBox();
            gC_InstallmentGarantor = new MyGridControl();
            trInstallmentGuarantorsBindingSource = new BindingSource(components);
            gV_InstallmentGarantor = new MyGridView();
            colInstallmentGarantorId = new GridColumn();
            ColCurrAccCode = new GridColumn();
            CurrAccDesc = new GridColumn();
            colInstallmentGarantorDelete = new GridColumn();
            repoBtnEdit_InstallmentGarantorDelete = new RepositoryItemButtonEdit();
            txtEdit_Installment_Commission = new DevExpress.XtraEditors.TextEdit();
            LUE_InstallmentPlan = new DevExpress.XtraEditors.LookUpEdit();
            lbl_InvoicePaidLoyaltySum = new DevExpress.XtraEditors.LabelControl();
            lbl_InvoicePaidCashlessSum = new DevExpress.XtraEditors.LabelControl();
            lbl_InvoicePaidCashSum = new DevExpress.XtraEditors.LabelControl();
            lbl_InvoicePaidLoyaltySumTxt = new DevExpress.XtraEditors.LabelControl();
            lbl_InvoicePaidCashlessSumTxt = new DevExpress.XtraEditors.LabelControl();
            lbl_InvoicePaidCashSumTxt = new DevExpress.XtraEditors.LabelControl();
            lbl_InvoicePaidTotalSum = new DevExpress.XtraEditors.LabelControl();
            lbl_InstallmentTotalSum = new DevExpress.XtraEditors.LabelControl();
            lbl_InstallmentCommissionSum = new DevExpress.XtraEditors.LabelControl();
            lbl_InstallmentSum = new DevExpress.XtraEditors.LabelControl();
            lbl_InstallmentSumTxt = new DevExpress.XtraEditors.LabelControl();
            lbl_InstallmentCommissionSumTxt = new DevExpress.XtraEditors.LabelControl();
            lbl_CurrAccDesc = new DevExpress.XtraEditors.LabelControl();
            lbl_InstallmentTotalSumTxt = new DevExpress.XtraEditors.LabelControl();
            lbl_InvoicePaidTotalSumTxt = new DevExpress.XtraEditors.LabelControl();
            checkEdit_IsSent = new DevExpress.XtraEditors.CheckEdit();
            checkEdit_IsReturn = new DevExpress.XtraEditors.CheckEdit();
            DocumentDateDateEdit = new DevExpress.XtraEditors.DateEdit();
            DocumentTimeTimeSpanEdit = new DevExpress.XtraEditors.TimeSpanEdit();
            CustomsDocumentNumberTextEdit = new DevExpress.XtraEditors.TextEdit();
            btnEdit_DocNum = new DevExpress.XtraEditors.ButtonEdit();
            memoEdit_Desc = new DevExpress.XtraEditors.MemoEdit();
            btnEdit_CurrAccCode = new DevExpress.XtraEditors.ButtonEdit();
            lUE_StoreCode = new DevExpress.XtraEditors.LookUpEdit();
            lUE_WarehouseCode = new DevExpress.XtraEditors.LookUpEdit();
            lUE_ToWarehouseCode = new DevExpress.XtraEditors.LookUpEdit();
            txtEdit_PrintCount = new DevExpress.XtraEditors.TextEdit();
            gC_InvoiceLine = new MyGridControl();
            gV_InvoiceLine = new MyGridView();
            col_InvoiceLineId = new GridColumn();
            col_InvoiceHeaderId = new GridColumn();
            col_ProductCode = new GridColumn();
            repoBtnEdit_ProductCode = new RepositoryItemButtonEdit();
            colBalance = new GridColumn();
            colQty = new GridColumn();
            colQtyIn = new GridColumn();
            colQtyOut = new GridColumn();
            colPriceLoc = new GridColumn();
            repoCalcEdit_PriceLoc = new RepositoryItemCalcEdit();
            col_Price = new GridColumn();
            repoCalcEdit_Price = new RepositoryItemCalcEdit();
            colPurchasePrice = new GridColumn();
            colWholesalePrice = new GridColumn();
            colRetailPrice = new GridColumn();
            colCurrencyCode = new GridColumn();
            repoLUE_CurrencyCode = new RepositoryItemLookUpEdit();
            colExchangeRate = new GridColumn();
            col_Amount = new GridColumn();
            col_PosDiscount = new GridColumn();
            col_NetAmount = new GridColumn();
            col_LineDesc = new GridColumn();
            col_SalesPersonCode = new GridColumn();
            repoBtnEdit_SalesPersonCode = new RepositoryItemButtonEdit();
            col_ProductDesc = new GridColumn();
            colAmountLoc = new GridColumn();
            colNetAmountLoc = new GridColumn();
            colBenefit = new GridColumn();
            colBarcode = new GridColumn();
            colCreatedDate = new GridColumn();
            colCreatedUserName = new GridColumn();
            colLastUpdatedDate = new GridColumn();
            colLastUpdatedUserName = new GridColumn();
            colProductCost = new GridColumn();
            colSerialNumberCode = new GridColumn();
            repoBtnEdit_SerialNumberCode = new RepositoryItemButtonEdit();
            colUnitOfMeasureId = new GridColumn();
            repoLUE_UnitOfMeasure = new RepositoryItemLookUpEdit();
            col_TotalBenefit = new GridColumn();
            colWorkerCode = new GridColumn();
            repoBtnEdit_WorkerCode = new RepositoryItemButtonEdit();
            colCashRegisterCode = new GridColumn();
            repoBtnEdit_CashRegisterCode = new RepositoryItemButtonEdit();
            colDiscountCampaign = new GridColumn();
            colDiscountCampaignLoc = new GridColumn();
            repoBtnEdit_UnitOfMeasure = new RepositoryItemButtonEdit();
            DateEdit_InstallmentDate = new DevExpress.XtraEditors.DateEdit();
            TrInstallmentTextEdit = new DevExpress.XtraEditors.TextEdit();
            txtEdit_Installment_InterestRate = new DevExpress.XtraEditors.TextEdit();
            ItemForTrInstallment = new DevExpress.XtraLayout.LayoutControlItem();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            LCG_Invoice = new DevExpress.XtraLayout.LayoutControlGroup();
            LCI_GvProductList = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForDocumentNumber = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForCurrAccCode = new DevExpress.XtraLayout.LayoutControlItem();
            splitterItem1 = new DevExpress.XtraLayout.SplitterItem();
            splitterItem2 = new DevExpress.XtraLayout.SplitterItem();
            emptySpaceItem3 = new DevExpress.XtraLayout.EmptySpaceItem();
            emptySpaceItem4 = new DevExpress.XtraLayout.EmptySpaceItem();
            LCG_InfoInstallment = new DevExpress.XtraLayout.LayoutControlGroup();
            LCI_InstallmentSum = new DevExpress.XtraLayout.LayoutControlItem();
            LCI_InstallmentCommissionSum = new DevExpress.XtraLayout.LayoutControlItem();
            LCI_InstallmentTotalSum = new DevExpress.XtraLayout.LayoutControlItem();
            LCI_InstallmentCommissionSumTxt = new DevExpress.XtraLayout.LayoutControlItem();
            LCI_InstallmentSumTxt = new DevExpress.XtraLayout.LayoutControlItem();
            LCI_InstallmentTotalSumTxt = new DevExpress.XtraLayout.LayoutControlItem();
            LCG_InfoPayment = new DevExpress.XtraLayout.LayoutControlGroup();
            LCI_InvoicePaidSum = new DevExpress.XtraLayout.LayoutControlItem();
            LCI_InvoicePaidCashSum = new DevExpress.XtraLayout.LayoutControlItem();
            LCI_InvoicePaidSumTxt = new DevExpress.XtraLayout.LayoutControlItem();
            LCI_InvoicePaidCashlessSumTxt = new DevExpress.XtraLayout.LayoutControlItem();
            LCI_InvoicePaidCashSumTxt = new DevExpress.XtraLayout.LayoutControlItem();
            LCI_InvoicePaidCashlessSum = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            LCI_LoyaltySumTxt = new DevExpress.XtraLayout.LayoutControlItem();
            LCI_CurrAccDesc = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForStoreCode = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForCustomsDocumentNumber = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForDocumentDate = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForDocumentTime = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForToWarehouseCode = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForWarehouseCode = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForDescription = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForIsReturn = new DevExpress.XtraLayout.LayoutControlItem();
            lCI_printCount = new DevExpress.XtraLayout.LayoutControlItem();
            lCI_IsSent = new DevExpress.XtraLayout.LayoutControlItem();
            emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            LCG_Installment = new DevExpress.XtraLayout.LayoutControlGroup();
            LCI_InstallmentPlan = new DevExpress.XtraLayout.LayoutControlItem();
            LCI_InstallmentDate = new DevExpress.XtraLayout.LayoutControlItem();
            LCI_InstallmentGarantors = new DevExpress.XtraLayout.LayoutControlItem();
            LCI_InstallmentCommission = new DevExpress.XtraLayout.LayoutControlItem();
            LCI_InterestRate = new DevExpress.XtraLayout.LayoutControlItem();
            LCI_LoyaltyEarn = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForDeliveryDate = new DevExpress.XtraLayout.LayoutControlItem();
            svgImageCollection1 = new DevExpress.Utils.SvgImageCollection(components);
            popupMenuInfoPayment = new PopupMenu(components);
            BBI_ModifyInvoice = new BarButtonItem();
            adorneruıManager1 = new DevExpress.Utils.VisualEffects.AdornerUIManager(components);
            alertControl1 = new DevExpress.XtraBars.Alerter.AlertControl(components);
            dxErrorProvider1 = new DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)behaviorManager1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trInvoiceLinesBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataLayoutControl1).BeginInit();
            dataLayoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DeliveryDateDateEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DeliveryDateDateEdit.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trInvoiceHeadersBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txt_LoyaltyEarn.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ribbonControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)popupMenu1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)popupMenuPrinters).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoTxtEdit_TwilioInstance).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoTxtEdit_TwilioToken).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoCBE_PrinterName).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gC_InstallmentGarantor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trInstallmentGuarantorsBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gV_InstallmentGarantor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoBtnEdit_InstallmentGarantorDelete).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtEdit_Installment_Commission.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LUE_InstallmentPlan.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)checkEdit_IsSent.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)checkEdit_IsReturn.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DocumentDateDateEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DocumentDateDateEdit.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DocumentTimeTimeSpanEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)CustomsDocumentNumberTextEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnEdit_DocNum.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memoEdit_Desc.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnEdit_CurrAccCode.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lUE_StoreCode.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lUE_WarehouseCode.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lUE_ToWarehouseCode.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtEdit_PrintCount.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gC_InvoiceLine).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gV_InvoiceLine).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoBtnEdit_ProductCode).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoCalcEdit_PriceLoc).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoCalcEdit_Price).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoLUE_CurrencyCode).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoBtnEdit_SalesPersonCode).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoBtnEdit_SerialNumberCode).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoLUE_UnitOfMeasure).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoBtnEdit_WorkerCode).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoBtnEdit_CashRegisterCode).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoBtnEdit_UnitOfMeasure).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DateEdit_InstallmentDate.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DateEdit_InstallmentDate.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TrInstallmentTextEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtEdit_Installment_InterestRate.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForTrInstallment).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCG_Invoice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_GvProductList).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForDocumentNumber).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForCurrAccCode).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitterItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitterItem2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCG_InfoInstallment).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InstallmentSum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InstallmentCommissionSum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InstallmentTotalSum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InstallmentCommissionSumTxt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InstallmentSumTxt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InstallmentTotalSumTxt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCG_InfoPayment).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InvoicePaidSum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InvoicePaidCashSum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InvoicePaidSumTxt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InvoicePaidCashlessSumTxt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InvoicePaidCashSumTxt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InvoicePaidCashlessSum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_LoyaltySumTxt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_CurrAccDesc).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForStoreCode).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForCustomsDocumentNumber).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForDocumentDate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForDocumentTime).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForToWarehouseCode).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForWarehouseCode).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForDescription).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForIsReturn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lCI_printCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lCI_IsSent).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCG_Installment).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InstallmentPlan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InstallmentDate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InstallmentGarantors).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InstallmentCommission).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InterestRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_LoyaltyEarn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForDeliveryDate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)svgImageCollection1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)popupMenuInfoPayment).BeginInit();
            ((System.ComponentModel.ISupportInitialize)adorneruıManager1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dxErrorProvider1).BeginInit();
            SuspendLayout();
            // 
            // BBI_Previous
            // 
            BBI_Previous.Caption = Resources.FormInvoice_Previous;
            BBI_Previous.Id = 73;
            BBI_Previous.ImageOptions.ImageUri.Uri = "Previous";
            BBI_Previous.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("BBI_Previous.ImageOptions.SvgImage");
            BBI_Previous.Name = "BBI_Previous";
            BBI_Previous.ItemClick += BBI_Previous_ItemClick;
            // 
            // BBI_Next
            // 
            BBI_Next.Caption = Resources.FormInvoice_Next;
            BBI_Next.Id = 74;
            BBI_Next.ImageOptions.ImageUri.Uri = "Next";
            BBI_Next.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("BBI_Next.ImageOptions.SvgImage");
            BBI_Next.Name = "BBI_Next";
            BBI_Next.ItemClick += BBI_Next_ItemClick;
            // 
            // trInvoiceLinesBindingSource
            // 
            trInvoiceLinesBindingSource.DataSource = typeof(TrInvoiceLine);
            // 
            // dataLayoutControl1
            // 
            dataLayoutControl1.Controls.Add(DeliveryDateDateEdit);
            dataLayoutControl1.Controls.Add(txt_LoyaltyEarn);
            dataLayoutControl1.Controls.Add(gC_InstallmentGarantor);
            dataLayoutControl1.Controls.Add(txtEdit_Installment_Commission);
            dataLayoutControl1.Controls.Add(LUE_InstallmentPlan);
            dataLayoutControl1.Controls.Add(lbl_InvoicePaidLoyaltySum);
            dataLayoutControl1.Controls.Add(lbl_InvoicePaidCashlessSum);
            dataLayoutControl1.Controls.Add(lbl_InvoicePaidCashSum);
            dataLayoutControl1.Controls.Add(lbl_InvoicePaidLoyaltySumTxt);
            dataLayoutControl1.Controls.Add(lbl_InvoicePaidCashlessSumTxt);
            dataLayoutControl1.Controls.Add(lbl_InvoicePaidCashSumTxt);
            dataLayoutControl1.Controls.Add(lbl_InvoicePaidTotalSum);
            dataLayoutControl1.Controls.Add(lbl_InstallmentTotalSum);
            dataLayoutControl1.Controls.Add(lbl_InstallmentCommissionSum);
            dataLayoutControl1.Controls.Add(lbl_InstallmentSum);
            dataLayoutControl1.Controls.Add(lbl_InstallmentSumTxt);
            dataLayoutControl1.Controls.Add(lbl_InstallmentCommissionSumTxt);
            dataLayoutControl1.Controls.Add(lbl_CurrAccDesc);
            dataLayoutControl1.Controls.Add(lbl_InstallmentTotalSumTxt);
            dataLayoutControl1.Controls.Add(lbl_InvoicePaidTotalSumTxt);
            dataLayoutControl1.Controls.Add(checkEdit_IsSent);
            dataLayoutControl1.Controls.Add(checkEdit_IsReturn);
            dataLayoutControl1.Controls.Add(DocumentDateDateEdit);
            dataLayoutControl1.Controls.Add(DocumentTimeTimeSpanEdit);
            dataLayoutControl1.Controls.Add(CustomsDocumentNumberTextEdit);
            dataLayoutControl1.Controls.Add(btnEdit_DocNum);
            dataLayoutControl1.Controls.Add(memoEdit_Desc);
            dataLayoutControl1.Controls.Add(btnEdit_CurrAccCode);
            dataLayoutControl1.Controls.Add(lUE_StoreCode);
            dataLayoutControl1.Controls.Add(lUE_WarehouseCode);
            dataLayoutControl1.Controls.Add(lUE_ToWarehouseCode);
            dataLayoutControl1.Controls.Add(txtEdit_PrintCount);
            dataLayoutControl1.Controls.Add(gC_InvoiceLine);
            dataLayoutControl1.Controls.Add(DateEdit_InstallmentDate);
            dataLayoutControl1.Controls.Add(TrInstallmentTextEdit);
            dataLayoutControl1.Controls.Add(txtEdit_Installment_InterestRate);
            dataLayoutControl1.DataSource = trInvoiceHeadersBindingSource;
            dataLayoutControl1.Dock = DockStyle.Fill;
            dataLayoutControl1.HiddenItems.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { ItemForTrInstallment });
            dataLayoutControl1.Location = new Point(0, 158);
            dataLayoutControl1.Name = "dataLayoutControl1";
            dataLayoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new Rectangle(670, 403, 650, 400);
            dataLayoutControl1.Root = Root;
            dataLayoutControl1.Size = new Size(1698, 474);
            dataLayoutControl1.TabIndex = 4;
            dataLayoutControl1.Text = "dataLayoutControl1";
            dataLayoutControl1.Changed += dataLayoutControl1_Changed;
            // 
            // DeliveryDateDateEdit
            // 
            DeliveryDateDateEdit.DataBindings.Add(new Binding("EditValue", trInvoiceHeadersBindingSource, "DeliveryDate", true));
            DeliveryDateDateEdit.EditValue = null;
            DeliveryDateDateEdit.Location = new Point(969, 108);
            DeliveryDateDateEdit.Name = "DeliveryDateDateEdit";
            DeliveryDateDateEdit.Properties.AllowMouseWheel = false;
            DeliveryDateDateEdit.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            DeliveryDateDateEdit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            DeliveryDateDateEdit.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            DeliveryDateDateEdit.Size = new Size(717, 20);
            DeliveryDateDateEdit.StyleController = dataLayoutControl1;
            DeliveryDateDateEdit.TabIndex = 20;
            DeliveryDateDateEdit.KeyDown += dataLayoutControls_KeyDown;
            // 
            // trInvoiceHeadersBindingSource
            // 
            trInvoiceHeadersBindingSource.DataSource = typeof(TrInvoiceHeader);
            trInvoiceHeadersBindingSource.AddingNew += trInvoiceHeadersBindingSource_AddingNew;
            trInvoiceHeadersBindingSource.CurrentItemChanged += trInvoiceHeadersBindingSource_CurrentItemChanged;
            // 
            // txt_LoyaltyEarn
            // 
            txt_LoyaltyEarn.Enabled = false;
            txt_LoyaltyEarn.Location = new Point(465, 386);
            txt_LoyaltyEarn.MenuManager = ribbonControl1;
            txt_LoyaltyEarn.Name = "txt_LoyaltyEarn";
            txt_LoyaltyEarn.Size = new Size(156, 20);
            txt_LoyaltyEarn.StyleController = dataLayoutControl1;
            txt_LoyaltyEarn.TabIndex = 6;
            // 
            // ribbonControl1
            // 
            ribbonControl1.ExpandCollapseItem.Id = 0;
            ribbonControl1.Items.AddRange(new BarItem[] { ribbonControl1.ExpandCollapseItem, bBI_Save, bBI_SaveAndNew, bBI_Payment, bBI_New, bBI_reportPreview, bBI_DeleteInvoice, bBI_PaymentDelete, bBI_SaveAndQuit, bBI_CopyInvoice, bBI_Whatsapp, BBI_EditInvoice, BBI_exportXLSX, BBI_ImportExcel, addInvoiceWizard, BBI_ReportPrintFast, barButtonItem3, btn_info, BBI_picture, barButtonItem2, BBI_InvoiceExpenses, BCI_ShowPicture, BCI_ShowPrint, BCI_ShowCopy, barButtonItem6, BSI_Reports, barButtonItem4, barButtonItem5, BBI_InstallmentGuarantorAdd, BBI_InvoiceDiscount, BBI_Salesman, BBI_SumSameProducts, BBI_CountingStock, BBI_LoyaltyCardInput, bBI_CampaignApply, bBI_CampaignLog, BBI_PromoCodeCampaign, bBI_CampaignDelete, BBI_Previous, BBI_Next, bBI_OpenPayments, BSI_RelatedInvoices });
            ribbonControl1.Location = new Point(0, 0);
            ribbonControl1.MaxItemId = 78;
            ribbonControl1.Name = "ribbonControl1";
            ribbonControl1.OptionsTouch.ShowTouchUISelectorInQAT = true;
            ribbonControl1.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPage1, ribbonPage2 });
            ribbonControl1.RepositoryItems.AddRange(new RepositoryItem[] { repoTxtEdit_TwilioInstance, repoTxtEdit_TwilioToken, repo, repoCBE_PrinterName });
            ribbonControl1.Size = new Size(1698, 158);
            // 
            // bBI_Save
            // 
            bBI_Save.ButtonStyle = BarButtonStyle.DropDown;
            bBI_Save.Caption = Resources.FormInvoice_Save;
            bBI_Save.DropDownControl = popupMenu1;
            bBI_Save.Id = 1;
            bBI_Save.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bBI_Save.ImageOptions.SvgImage");
            bBI_Save.Name = "bBI_Save";
            bBI_Save.ItemClick += bBI_Save_ItemClick;
            // 
            // popupMenu1
            // 
            popupMenu1.ItemLinks.Add(bBI_SaveAndNew);
            popupMenu1.ItemLinks.Add(bBI_SaveAndQuit);
            popupMenu1.Name = "popupMenu1";
            popupMenu1.Ribbon = ribbonControl1;
            // 
            // bBI_SaveAndNew
            // 
            bBI_SaveAndNew.Caption = Resources.FormInvoice_SaveAndNew;
            bBI_SaveAndNew.Id = 2;
            bBI_SaveAndNew.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bBI_SaveAndNew.ImageOptions.SvgImage");
            bBI_SaveAndNew.Name = "bBI_SaveAndNew";
            bBI_SaveAndNew.ItemClick += bBI_SaveAndNew_ItemClick;
            // 
            // bBI_SaveAndQuit
            // 
            bBI_SaveAndQuit.Caption = Resources.FormInvoice_SaveAndQuit;
            bBI_SaveAndQuit.Id = 13;
            bBI_SaveAndQuit.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bBI_SaveAndQuit.ImageOptions.SvgImage");
            bBI_SaveAndQuit.ItemShortcut = new BarShortcut(Keys.F12);
            bBI_SaveAndQuit.Name = "bBI_SaveAndQuit";
            bBI_SaveAndQuit.ItemClick += bBI_SaveAndQuit_ItemClick;
            // 
            // bBI_Payment
            // 
            bBI_Payment.Caption = Resources.FormInvoice_Payment;
            bBI_Payment.Id = 5;
            bBI_Payment.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bBI_Payment.ImageOptions.SvgImage");
            bBI_Payment.Name = "bBI_Payment";
            bBI_Payment.Visibility = BarItemVisibility.Never;
            bBI_Payment.ItemClick += bBI_Payment_ItemClick;
            // 
            // bBI_New
            // 
            bBI_New.Caption = Resources.FormInvoice_New;
            bBI_New.Id = 9;
            bBI_New.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bBI_New.ImageOptions.SvgImage");
            bBI_New.ItemShortcut = new BarShortcut(Keys.Control | Keys.N);
            bBI_New.Name = "bBI_New";
            bBI_New.ItemClick += bBI_New_ItemClick;
            // 
            // bBI_reportPreview
            // 
            bBI_reportPreview.Caption = Resources.FormInvoice_ReportPreview;
            bBI_reportPreview.Id = 10;
            bBI_reportPreview.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bBI_reportPreview.ImageOptions.SvgImage");
            bBI_reportPreview.Name = "bBI_reportPreview";
            bBI_reportPreview.ItemClick += bBI_reportPreview_ItemClick;
            // 
            // bBI_DeleteInvoice
            // 
            bBI_DeleteInvoice.Caption = Resources.FormInvoice_DeleteInvoice;
            bBI_DeleteInvoice.Id = 11;
            bBI_DeleteInvoice.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bBI_DeleteInvoice.ImageOptions.SvgImage");
            bBI_DeleteInvoice.Name = "bBI_DeleteInvoice";
            bBI_DeleteInvoice.ItemClick += bBI_DeleteInvoice_ItemClick;
            // 
            // bBI_PaymentDelete
            // 
            bBI_PaymentDelete.Caption = Resources.FormInvoice_PaymentDelete;
            bBI_PaymentDelete.Id = 12;
            bBI_PaymentDelete.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bBI_PaymentDelete.ImageOptions.SvgImage");
            bBI_PaymentDelete.Name = "bBI_PaymentDelete";
            bBI_PaymentDelete.ItemClick += bBI_PaymentDelete_ItemClick;
            // 
            // bBI_CopyInvoice
            // 
            bBI_CopyInvoice.Caption = Resources.FormInvoice_CopyInvoice;
            bBI_CopyInvoice.Id = 17;
            bBI_CopyInvoice.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bBI_CopyInvoice.ImageOptions.SvgImage");
            bBI_CopyInvoice.Name = "bBI_CopyInvoice";
            bBI_CopyInvoice.ItemClick += bBI_CopyInvoice_ItemClick;
            // 
            // bBI_Whatsapp
            // 
            bBI_Whatsapp.Caption = Resources.FormInvoice_WhatsappSend;
            bBI_Whatsapp.Id = 18;
            bBI_Whatsapp.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bBI_Whatsapp.ImageOptions.SvgImage");
            bBI_Whatsapp.Name = "bBI_Whatsapp";
            bBI_Whatsapp.ItemClick += bBI_Whatsapp_ItemClick;
            // 
            // BBI_EditInvoice
            // 
            BBI_EditInvoice.Caption = Resources.FormInvoice_EditInvoice;
            BBI_EditInvoice.Id = 19;
            BBI_EditInvoice.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("BBI_EditInvoice.ImageOptions.SvgImage");
            BBI_EditInvoice.Name = "BBI_EditInvoice";
            BBI_EditInvoice.ItemClick += BBI_ModifyInvoice_ItemClick;
            // 
            // BBI_exportXLSX
            // 
            BBI_exportXLSX.Caption = Resources.FormInvoice_ExportToExcel;
            BBI_exportXLSX.Id = 22;
            BBI_exportXLSX.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("BBI_exportXLSX.ImageOptions.SvgImage");
            BBI_exportXLSX.Name = "BBI_exportXLSX";
            BBI_exportXLSX.ItemClick += BBI_exportXLSX_ItemClick;
            // 
            // BBI_ImportExcel
            // 
            BBI_ImportExcel.Caption = Resources.FormInvoice_ImportFromExcel;
            BBI_ImportExcel.Id = 23;
            BBI_ImportExcel.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("BBI_ImportExcel.ImageOptions.SvgImage");
            BBI_ImportExcel.Name = "BBI_ImportExcel";
            BBI_ImportExcel.ItemClick += BBI_ImportExcel_ItemClick;
            // 
            // addInvoiceWizard
            // 
            addInvoiceWizard.Caption = Resources.FormInvoice_AddInvoiceWizard;
            addInvoiceWizard.Id = 77;
            addInvoiceWizard.ImageOptions.Image = (Image)resources.GetObject("addInvoiceWizard.ImageOptions.Image");
            addInvoiceWizard.ImageOptions.LargeImage = (Image)resources.GetObject("addInvoiceWizard.ImageOptions.LargeImage");
            addInvoiceWizard.Name = "addInvoiceWizard";
            addInvoiceWizard.ItemClick += addInvoiceWizard_ItemClick;
            // 
            // BBI_ReportPrintFast
            // 
            BBI_ReportPrintFast.ButtonStyle = BarButtonStyle.DropDown;
            BBI_ReportPrintFast.Caption = Resources.FormInvoice_FastPrint;
            BBI_ReportPrintFast.DropDownControl = popupMenuPrinters;
            BBI_ReportPrintFast.Id = 30;
            BBI_ReportPrintFast.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("BBI_ReportPrintFast.ImageOptions.SvgImage");
            BBI_ReportPrintFast.Name = "BBI_ReportPrintFast";
            BBI_ReportPrintFast.ItemClick += BBI_ReportPrintFast_ItemClick;
            // 
            // popupMenuPrinters
            // 
            popupMenuPrinters.Name = "popupMenuPrinters";
            popupMenuPrinters.Ribbon = ribbonControl1;
            popupMenuPrinters.BeforePopup += popupMenuPrinters_BeforePopup;
            // 
            // barButtonItem3
            // 
            barButtonItem3.Caption = Resources.FormInvoice_Test1;
            barButtonItem3.Id = 36;
            barButtonItem3.Name = "barButtonItem3";
            barButtonItem3.ItemClick += barButtonItem3_ItemClick;
            // 
            // btn_info
            // 
            btn_info.Caption = Resources.FormInvoice_Info;
            btn_info.Id = 39;
            btn_info.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btn_info.ImageOptions.SvgImage");
            btn_info.Name = "btn_info";
            btn_info.ItemClick += Btn_info_ItemClick;
            // 
            // BBI_picture
            // 
            BBI_picture.Caption = Resources.FormInvoice_Pictures;
            BBI_picture.Id = 40;
            BBI_picture.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("BBI_picture.ImageOptions.SvgImage");
            BBI_picture.Name = "BBI_picture";
            BBI_picture.ItemClick += BBI_picture_ItemClick;
            // 
            // barButtonItem2
            // 
            barButtonItem2.Caption = Resources.FormInvoice_Test2;
            barButtonItem2.Id = 42;
            barButtonItem2.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("barButtonItem2.ImageOptions.SvgImage");
            barButtonItem2.Name = "barButtonItem2";
            barButtonItem2.ItemClick += barButtonItem2_ItemClick_1;
            // 
            // BBI_InvoiceExpenses
            // 
            BBI_InvoiceExpenses.Caption = Resources.FormInvoice_InvoiceExpenses;
            BBI_InvoiceExpenses.Id = 45;
            BBI_InvoiceExpenses.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("BBI_InvoiceExpenses.ImageOptions.SvgImage");
            BBI_InvoiceExpenses.Name = "BBI_InvoiceExpenses";
            BBI_InvoiceExpenses.ItemClick += BBI_InvoiceExpenses_ItemClick;
            // 
            // BCI_ShowPicture
            // 
            BCI_ShowPicture.Caption = Resources.FormInvoice_ShowPicture;
            BCI_ShowPicture.CheckBoxVisibility = CheckBoxVisibility.BeforeText;
            BCI_ShowPicture.Id = 46;
            BCI_ShowPicture.Name = "BCI_ShowPicture";
            BCI_ShowPicture.CheckedChanged += BCI_CheckedChanged;
            // 
            // BCI_ShowPrint
            // 
            BCI_ShowPrint.Caption = Resources.FormInvoice_ShowPrint;
            BCI_ShowPrint.CheckBoxVisibility = CheckBoxVisibility.BeforeText;
            BCI_ShowPrint.Id = 47;
            BCI_ShowPrint.Name = "BCI_ShowPrint";
            BCI_ShowPrint.CheckedChanged += BCI_CheckedChanged;
            // 
            // BCI_ShowCopy
            // 
            BCI_ShowCopy.Caption = Resources.FormInvoice_ShowCopy;
            BCI_ShowCopy.CheckBoxVisibility = CheckBoxVisibility.BeforeText;
            BCI_ShowCopy.Id = 49;
            BCI_ShowCopy.Name = "BCI_ShowCopy";
            BCI_ShowCopy.CheckedChanged += BCI_CheckedChanged;
            // 
            // barButtonItem6
            // 
            barButtonItem6.Caption = "barButtonItem6";
            barButtonItem6.Id = 55;
            barButtonItem6.Name = "barButtonItem6";
            // 
            // BSI_Reports
            // 
            BSI_Reports.Caption = Resources.ERP_BSI_Reports;
            BSI_Reports.Id = 58;
            BSI_Reports.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("BSI_Reports.ImageOptions.SvgImage");
            BSI_Reports.Name = "BSI_Reports";
            // 
            // barButtonItem4
            // 
            barButtonItem4.Caption = "barButtonItem4";
            barButtonItem4.Id = 60;
            barButtonItem4.Name = "barButtonItem4";
            // 
            // barButtonItem5
            // 
            barButtonItem5.Caption = "barButtonItem5";
            barButtonItem5.Id = 61;
            barButtonItem5.Name = "barButtonItem5";
            // 
            // BBI_InstallmentGuarantorAdd
            // 
            BBI_InstallmentGuarantorAdd.Caption = Resources.FormInvoice_AddInstallmentGuarantor;
            BBI_InstallmentGuarantorAdd.Id = 62;
            BBI_InstallmentGuarantorAdd.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("BBI_InstallmentGuarantorAdd.ImageOptions.SvgImage");
            BBI_InstallmentGuarantorAdd.Name = "BBI_InstallmentGuarantorAdd";
            BBI_InstallmentGuarantorAdd.ItemClick += BBI_InstallmentGuarantorAdd_ItemClick;
            // 
            // BBI_InvoiceDiscount
            // 
            BBI_InvoiceDiscount.Caption = Resources.FormInvoice_InvoiceDiscount;
            BBI_InvoiceDiscount.Id = 63;
            BBI_InvoiceDiscount.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("BBI_InvoiceDiscount.ImageOptions.SvgImage");
            BBI_InvoiceDiscount.Name = "BBI_InvoiceDiscount";
            BBI_InvoiceDiscount.ItemClick += BBI_InvoiceDiscount_ItemClick;
            // 
            // BBI_Salesman
            // 
            BBI_Salesman.Caption = Resources.FormInvoice_Salesman;
            BBI_Salesman.Id = 64;
            BBI_Salesman.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("BBI_Salesman.ImageOptions.SvgImage");
            BBI_Salesman.Name = "BBI_Salesman";
            BBI_Salesman.ItemClick += BBI_Salesman_ItemClick;
            // 
            // BBI_SumSameProducts
            // 
            BBI_SumSameProducts.Caption = Resources.Form_Invoice_SumSameProducts;
            BBI_SumSameProducts.Id = 66;
            BBI_SumSameProducts.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("BBI_SumSameProducts.ImageOptions.SvgImage");
            BBI_SumSameProducts.Name = "BBI_SumSameProducts";
            BBI_SumSameProducts.ItemClick += BBI_SumSameProducts_ItemClick;
            // 
            // BBI_CountingStock
            // 
            BBI_CountingStock.Caption = Resources.Form_Invoice_BBI_ApplyCountingStock;
            BBI_CountingStock.Id = 67;
            BBI_CountingStock.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("BBI_CountingStock.ImageOptions.SvgImage");
            BBI_CountingStock.Name = "BBI_CountingStock";
            BBI_CountingStock.Visibility = BarItemVisibility.Never;
            BBI_CountingStock.ItemClick += BBI_CountingStock_ItemClick;
            // 
            // BBI_LoyaltyCardInput
            // 
            BBI_LoyaltyCardInput.Caption = "Loyalty Card";
            BBI_LoyaltyCardInput.Id = 68;
            BBI_LoyaltyCardInput.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("BBI_LoyaltyCardInput.ImageOptions.SvgImage");
            BBI_LoyaltyCardInput.Name = "BBI_LoyaltyCardInput";
            BBI_LoyaltyCardInput.ItemClick += BBI_LoyaltyCardInput_ItemClick;
            // 
            // bBI_CampaignApply
            // 
            bBI_CampaignApply.Caption = "Kampaniya Tətbiq Et";
            bBI_CampaignApply.Id = 69;
            bBI_CampaignApply.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bBI_CampaignApply.ImageOptions.SvgImage");
            bBI_CampaignApply.Name = "bBI_CampaignApply";
            bBI_CampaignApply.ItemClick += bBI_CampaignApply_ItemClick;
            // 
            // bBI_CampaignLog
            // 
            bBI_CampaignLog.Caption = "Kampaniya Log";
            bBI_CampaignLog.Id = 70;
            bBI_CampaignLog.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bBI_CampaignLog.ImageOptions.SvgImage");
            bBI_CampaignLog.Name = "bBI_CampaignLog";
            bBI_CampaignLog.ItemClick += bBI_CampaignLog_ItemClick;
            // 
            // BBI_PromoCodeCampaign
            // 
            BBI_PromoCodeCampaign.Caption = "Promo Kod";
            BBI_PromoCodeCampaign.Id = 71;
            BBI_PromoCodeCampaign.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("BBI_PromoCodeCampaign.ImageOptions.SvgImage");
            BBI_PromoCodeCampaign.Name = "BBI_PromoCodeCampaign";
            BBI_PromoCodeCampaign.ItemClick += BBI_PromoCodeCampaign_ItemClick;
            // 
            // bBI_CampaignDelete
            // 
            bBI_CampaignDelete.Caption = "Kampaniyanı Sil";
            bBI_CampaignDelete.Id = 72;
            bBI_CampaignDelete.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bBI_CampaignDelete.ImageOptions.SvgImage");
            bBI_CampaignDelete.Name = "bBI_CampaignDelete";
            bBI_CampaignDelete.ItemClick += bBI_CampaignDelete_ItemClick;
            // 
            // bBI_OpenPayments
            // 
            bBI_OpenPayments.Caption = Resources.FormInvoice_OpenPayments;
            bBI_OpenPayments.Id = 75;
            bBI_OpenPayments.ImageOptions.ImageUri.Uri = "Currency";
            bBI_OpenPayments.Name = "bBI_OpenPayments";
            bBI_OpenPayments.ItemClick += bBI_OpenPayments_ItemClick;
            // 
            // BSI_RelatedInvoices
            // 
            BSI_RelatedInvoices.Caption = Resources.Form_Invoice_RelatedInvoices;
            BSI_RelatedInvoices.Id = 76;
            BSI_RelatedInvoices.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("BSI_RelatedInvoices.ImageOptions.SvgImage");
            BSI_RelatedInvoices.Name = "BSI_RelatedInvoices";
            // 
            // ribbonPage1
            // 
            ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { RPG_Invoice, RPG_Payment, RPG_Print, RPG_Export, RPG_Control, ribbonPageGroup8, RPG_Installment, RPG_Tools, RPG_Campaign });
            ribbonPage1.Name = "ribbonPage1";
            ribbonPage1.Text = Resources.FormInvoice_RibbonPage_Invoice;
            // 
            // RPG_Invoice
            // 
            RPG_Invoice.ItemLinks.Add(bBI_Save);
            RPG_Invoice.ItemLinks.Add(bBI_New);
            RPG_Invoice.ItemLinks.Add(bBI_DeleteInvoice);
            RPG_Invoice.Name = "RPG_Invoice";
            RPG_Invoice.Text = Resources.FormInvoice_RibbonGroup_InvoiceOperations;
            // 
            // RPG_Payment
            // 
            RPG_Payment.ItemLinks.Add(bBI_Payment);
            RPG_Payment.ItemLinks.Add(bBI_PaymentDelete);
            RPG_Payment.Name = "RPG_Payment";
            RPG_Payment.Text = Resources.FormInvoice_RibbonGroup_Payment;
            // 
            // RPG_Print
            // 
            RPG_Print.ItemLinks.Add(bBI_reportPreview);
            RPG_Print.ItemLinks.Add(BBI_ReportPrintFast);
            RPG_Print.ItemLinks.Add(bBI_CopyInvoice);
            RPG_Print.Name = "RPG_Print";
            RPG_Print.Text = Resources.FormInvoice_RibbonGroup_Print;
            // 
            // RPG_Export
            // 
            RPG_Export.ItemLinks.Add(bBI_Whatsapp);
            RPG_Export.ItemLinks.Add(BSI_Reports);
            RPG_Export.Name = "RPG_Export";
            RPG_Export.Text = "Export";
            // 
            // RPG_Control
            // 
            RPG_Control.ItemLinks.Add(BBI_EditInvoice);
            RPG_Control.ItemLinks.Add(BBI_InvoiceExpenses);
            RPG_Control.ItemLinks.Add(BSI_RelatedInvoices);
            RPG_Control.Name = "RPG_Control";
            RPG_Control.Text = Resources.FormInvoice_RibbonGroup_Control;
            // 
            // ribbonPageGroup8
            // 
            ribbonPageGroup8.Alignment = DevExpress.XtraBars.Ribbon.RibbonPageGroupAlignment.Far;
            ribbonPageGroup8.ItemLinks.Add(btn_info);
            ribbonPageGroup8.Name = "ribbonPageGroup8";
            ribbonPageGroup8.Text = Resources.FormInvoice_RibbonGroup_Info;
            // 
            // RPG_Installment
            // 
            RPG_Installment.ItemLinks.Add(BBI_InstallmentGuarantorAdd);
            RPG_Installment.Name = "RPG_Installment";
            RPG_Installment.Text = Resources.FormInvoice_RibbonGroup_Installment;
            RPG_Installment.Visible = false;
            // 
            // RPG_Tools
            // 
            RPG_Tools.ItemLinks.Add(BBI_picture);
            RPG_Tools.ItemLinks.Add(BBI_InvoiceDiscount);
            RPG_Tools.ItemLinks.Add(BBI_Salesman);
            RPG_Tools.ItemLinks.Add(BBI_SumSameProducts);
            RPG_Tools.ItemLinks.Add(BBI_CountingStock);
            RPG_Tools.Name = "RPG_Tools";
            RPG_Tools.Text = Resources.FormInvoice_RibbonGroup_Tools;
            // 
            // RPG_Campaign
            // 
            RPG_Campaign.ItemLinks.Add(BBI_LoyaltyCardInput);
            RPG_Campaign.ItemLinks.Add(bBI_CampaignApply);
            RPG_Campaign.ItemLinks.Add(bBI_CampaignLog);
            RPG_Campaign.ItemLinks.Add(bBI_CampaignDelete);
            RPG_Campaign.ItemLinks.Add(BBI_PromoCodeCampaign);
            RPG_Campaign.Name = "RPG_Campaign";
            RPG_Campaign.Text = "Campaign";
            // 
            // ribbonPage2
            // 
            ribbonPage2.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { RibbonPageGroup5, ribbonPageGroup9, ribbonPageGroup1 });
            ribbonPage2.Name = "ribbonPage2";
            ribbonPage2.Text = Resources.FormInvoice_RibbonPage_Settings;
            // 
            // RibbonPageGroup5
            // 
            RibbonPageGroup5.ItemLinks.Add(BBI_ImportExcel);
            RibbonPageGroup5.ItemLinks.Add(BBI_exportXLSX);
            RibbonPageGroup5.Name = "RibbonPageGroup5";
            RibbonPageGroup5.Text = Resources.FormInvoice_RibbonGroup_Report;
            // 
            // ribbonPageGroup9
            // 
            ribbonPageGroup9.ItemLinks.Add(addInvoiceWizard);
            ribbonPageGroup9.ItemLinks.Add(barButtonItem2);
            ribbonPageGroup9.Name = "ribbonPageGroup9";
            ribbonPageGroup9.Text = Resources.FormInvoice_RibbonGroup_Tools;
            // 
            // ribbonPageGroup1
            // 
            ribbonPageGroup1.ItemLinks.Add(BCI_ShowPicture);
            ribbonPageGroup1.ItemLinks.Add(BCI_ShowPrint);
            ribbonPageGroup1.ItemLinks.Add(BCI_ShowCopy);
            ribbonPageGroup1.Name = "ribbonPageGroup1";
            ribbonPageGroup1.Text = Resources.FormInvoice_RibbonGroup_Show;
            // 
            // repoTxtEdit_TwilioInstance
            // 
            repoTxtEdit_TwilioInstance.AutoHeight = false;
            repoTxtEdit_TwilioInstance.Name = "repoTxtEdit_TwilioInstance";
            // 
            // repoTxtEdit_TwilioToken
            // 
            repoTxtEdit_TwilioToken.AutoHeight = false;
            repoTxtEdit_TwilioToken.Name = "repoTxtEdit_TwilioToken";
            // 
            // repo
            // 
            repo.AutoHeight = false;
            repo.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            repo.Name = "repo";
            // 
            // repoCBE_PrinterName
            // 
            repoCBE_PrinterName.AutoHeight = false;
            repoCBE_PrinterName.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            repoCBE_PrinterName.Name = "repoCBE_PrinterName";
            repoCBE_PrinterName.EditValueChanged += repoCBE_PrinterName_EditValueChanged;
            // 
            // gC_InstallmentGarantor
            // 
            gC_InstallmentGarantor.DataSource = trInstallmentGuarantorsBindingSource;
            gC_InstallmentGarantor.Location = new Point(969, 144);
            gC_InstallmentGarantor.MainView = gV_InstallmentGarantor;
            gC_InstallmentGarantor.MenuManager = ribbonControl1;
            gC_InstallmentGarantor.Name = "gC_InstallmentGarantor";
            gC_InstallmentGarantor.RepositoryItems.AddRange(new RepositoryItem[] { repoBtnEdit_InstallmentGarantorDelete });
            gC_InstallmentGarantor.Size = new Size(705, 92);
            gC_InstallmentGarantor.TabIndex = 11;
            gC_InstallmentGarantor.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gV_InstallmentGarantor });
            // 
            // trInstallmentGuarantorsBindingSource
            // 
            trInstallmentGuarantorsBindingSource.DataSource = typeof(TrInstallmentGuarantor);
            // 
            // gV_InstallmentGarantor
            // 
            gV_InstallmentGarantor.Columns.AddRange(new GridColumn[] { colInstallmentGarantorId, ColCurrAccCode, CurrAccDesc, colInstallmentGarantorDelete });
            gV_InstallmentGarantor.GridControl = gC_InstallmentGarantor;
            gV_InstallmentGarantor.Name = "gV_InstallmentGarantor";
            gV_InstallmentGarantor.OptionsView.ShowColumnHeaders = false;
            gV_InstallmentGarantor.OptionsView.ShowGroupPanel = false;
            gV_InstallmentGarantor.OptionsView.ShowIndicator = false;
            gV_InstallmentGarantor.CustomUnboundColumnData += gV_InstallmentGarantor_CustomUnboundColumnData;
            // 
            // colInstallmentGarantorId
            // 
            colInstallmentGarantorId.Caption = Resources.Entity_InstallmentGuarantor_Id;
            colInstallmentGarantorId.FieldName = "InstallmentGarantorId";
            colInstallmentGarantorId.Name = "colInstallmentGarantorId";
            // 
            // ColCurrAccCode
            // 
            ColCurrAccCode.Caption = Resources.FormInvoice_InstallmentGuarantor_CurrAccCode;
            ColCurrAccCode.FieldName = "CurrAccCode";
            ColCurrAccCode.Name = "ColCurrAccCode";
            ColCurrAccCode.Visible = true;
            ColCurrAccCode.VisibleIndex = 0;
            ColCurrAccCode.Width = 186;
            // 
            // CurrAccDesc
            // 
            CurrAccDesc.Caption = Resources.Entity_CurrAcc_CurrAccDesc;
            CurrAccDesc.FieldName = "CurrAccDesc";
            CurrAccDesc.Name = "CurrAccDesc";
            CurrAccDesc.UnboundDataType = typeof(string);
            CurrAccDesc.Visible = true;
            CurrAccDesc.VisibleIndex = 1;
            CurrAccDesc.Width = 186;
            // 
            // colInstallmentGarantorDelete
            // 
            colInstallmentGarantorDelete.Caption = Resources.Common_Delete;
            colInstallmentGarantorDelete.ColumnEdit = repoBtnEdit_InstallmentGarantorDelete;
            colInstallmentGarantorDelete.FieldName = "colInstallmentGarantorDelete";
            colInstallmentGarantorDelete.MaxWidth = 20;
            colInstallmentGarantorDelete.Name = "colInstallmentGarantorDelete";
            colInstallmentGarantorDelete.UnboundDataType = typeof(object);
            colInstallmentGarantorDelete.Visible = true;
            colInstallmentGarantorDelete.VisibleIndex = 2;
            colInstallmentGarantorDelete.Width = 20;
            // 
            // repoBtnEdit_InstallmentGarantorDelete
            // 
            repoBtnEdit_InstallmentGarantorDelete.AutoHeight = false;
            repoBtnEdit_InstallmentGarantorDelete.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete) });
            repoBtnEdit_InstallmentGarantorDelete.Name = "repoBtnEdit_InstallmentGarantorDelete";
            repoBtnEdit_InstallmentGarantorDelete.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            repoBtnEdit_InstallmentGarantorDelete.ButtonClick += repoBtnEdit_InstallmentGarantorDelete_ButtonClick;
            // 
            // txtEdit_Installment_Commission
            // 
            txtEdit_Installment_Commission.DataBindings.Add(new Binding("EditValue", trInvoiceHeadersBindingSource, "TrInstallment.Commission", true));
            txtEdit_Installment_Commission.Location = new Point(143, 192);
            txtEdit_Installment_Commission.MenuManager = ribbonControl1;
            txtEdit_Installment_Commission.Name = "txtEdit_Installment_Commission";
            txtEdit_Installment_Commission.Size = new Size(703, 20);
            txtEdit_Installment_Commission.StyleController = dataLayoutControl1;
            txtEdit_Installment_Commission.TabIndex = 13;
            // 
            // LUE_InstallmentPlan
            // 
            LUE_InstallmentPlan.DataBindings.Add(new Binding("EditValue", trInvoiceHeadersBindingSource, "TrInstallment.InstallmentPlanCode", true));
            LUE_InstallmentPlan.Location = new Point(143, 144);
            LUE_InstallmentPlan.MenuManager = ribbonControl1;
            LUE_InstallmentPlan.Name = "LUE_InstallmentPlan";
            LUE_InstallmentPlan.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            LUE_InstallmentPlan.Properties.DisplayMember = "InstallmentPlanDesc";
            LUE_InstallmentPlan.Properties.NullText = "";
            LUE_InstallmentPlan.Properties.ValueMember = "InstallmentPlanCode";
            LUE_InstallmentPlan.Size = new Size(703, 20);
            LUE_InstallmentPlan.StyleController = dataLayoutControl1;
            LUE_InstallmentPlan.TabIndex = 10;
            LUE_InstallmentPlan.EditValueChanged += LUE_InstallmentPlan_EditValueChanged;
            // 
            // lbl_InvoicePaidLoyaltySum
            // 
            lbl_InvoicePaidLoyaltySum.Appearance.Font = new Font("Tahoma", 10F);
            lbl_InvoicePaidLoyaltySum.Appearance.Options.UseFont = true;
            lbl_InvoicePaidLoyaltySum.Location = new Point(1254, 414);
            lbl_InvoicePaidLoyaltySum.Margin = new Padding(3, 2, 3, 2);
            lbl_InvoicePaidLoyaltySum.Name = "lbl_InvoicePaidLoyaltySum";
            lbl_InvoicePaidLoyaltySum.Size = new Size(52, 16);
            lbl_InvoicePaidLoyaltySum.StyleController = dataLayoutControl1;
            lbl_InvoicePaidLoyaltySum.TabIndex = 1;
            lbl_InvoicePaidLoyaltySum.Text = "0.00 AZN";
            lbl_InvoicePaidLoyaltySum.MouseUp += LCG_InfoPayment_MouseUp;
            // 
            // lbl_InvoicePaidCashlessSum
            // 
            lbl_InvoicePaidCashlessSum.Appearance.Font = new Font("Tahoma", 10F);
            lbl_InvoicePaidCashlessSum.Appearance.Options.UseFont = true;
            lbl_InvoicePaidCashlessSum.Location = new Point(1254, 394);
            lbl_InvoicePaidCashlessSum.Margin = new Padding(3, 2, 3, 2);
            lbl_InvoicePaidCashlessSum.Name = "lbl_InvoicePaidCashlessSum";
            lbl_InvoicePaidCashlessSum.Size = new Size(52, 16);
            lbl_InvoicePaidCashlessSum.StyleController = dataLayoutControl1;
            lbl_InvoicePaidCashlessSum.TabIndex = 1;
            lbl_InvoicePaidCashlessSum.Text = "0.00 AZN";
            lbl_InvoicePaidCashlessSum.MouseUp += LCG_InfoPayment_MouseUp;
            // 
            // lbl_InvoicePaidCashSum
            // 
            lbl_InvoicePaidCashSum.Appearance.Font = new Font("Tahoma", 10F);
            lbl_InvoicePaidCashSum.Appearance.Options.UseFont = true;
            lbl_InvoicePaidCashSum.Location = new Point(1254, 374);
            lbl_InvoicePaidCashSum.Margin = new Padding(3, 2, 3, 2);
            lbl_InvoicePaidCashSum.Name = "lbl_InvoicePaidCashSum";
            lbl_InvoicePaidCashSum.Size = new Size(52, 16);
            lbl_InvoicePaidCashSum.StyleController = dataLayoutControl1;
            lbl_InvoicePaidCashSum.TabIndex = 1;
            lbl_InvoicePaidCashSum.Text = "0.00 AZN";
            lbl_InvoicePaidCashSum.MouseUp += LCG_InfoPayment_MouseUp;
            // 
            // lbl_InvoicePaidLoyaltySumTxt
            // 
            lbl_InvoicePaidLoyaltySumTxt.Appearance.Font = new Font("Tahoma", 10F);
            lbl_InvoicePaidLoyaltySumTxt.Appearance.Options.UseFont = true;
            lbl_InvoicePaidLoyaltySumTxt.Location = new Point(1207, 414);
            lbl_InvoicePaidLoyaltySumTxt.Margin = new Padding(3, 2, 3, 2);
            lbl_InvoicePaidLoyaltySumTxt.Name = "lbl_InvoicePaidLoyaltySumTxt";
            lbl_InvoicePaidLoyaltySumTxt.Size = new Size(43, 16);
            lbl_InvoicePaidLoyaltySumTxt.StyleController = dataLayoutControl1;
            lbl_InvoicePaidLoyaltySumTxt.TabIndex = 1;
            lbl_InvoicePaidLoyaltySumTxt.Text = "Bonus: ";
            lbl_InvoicePaidLoyaltySumTxt.MouseUp += LCG_InfoPayment_MouseUp;
            // 
            // lbl_InvoicePaidCashlessSumTxt
            // 
            lbl_InvoicePaidCashlessSumTxt.Appearance.Font = new Font("Tahoma", 10F);
            lbl_InvoicePaidCashlessSumTxt.Appearance.Options.UseFont = true;
            lbl_InvoicePaidCashlessSumTxt.Location = new Point(1191, 394);
            lbl_InvoicePaidCashlessSumTxt.Margin = new Padding(3, 2, 3, 2);
            lbl_InvoicePaidCashlessSumTxt.Name = "lbl_InvoicePaidCashlessSumTxt";
            lbl_InvoicePaidCashlessSumTxt.Size = new Size(59, 16);
            lbl_InvoicePaidCashlessSumTxt.StyleController = dataLayoutControl1;
            lbl_InvoicePaidCashlessSumTxt.TabIndex = 1;
            lbl_InvoicePaidCashlessSumTxt.Text = "Cashless: ";
            lbl_InvoicePaidCashlessSumTxt.MouseUp += LCG_InfoPayment_MouseUp;
            // 
            // lbl_InvoicePaidCashSumTxt
            // 
            lbl_InvoicePaidCashSumTxt.Appearance.Font = new Font("Tahoma", 10F);
            lbl_InvoicePaidCashSumTxt.Appearance.Options.UseFont = true;
            lbl_InvoicePaidCashSumTxt.Location = new Point(1213, 374);
            lbl_InvoicePaidCashSumTxt.Margin = new Padding(3, 2, 3, 2);
            lbl_InvoicePaidCashSumTxt.Name = "lbl_InvoicePaidCashSumTxt";
            lbl_InvoicePaidCashSumTxt.Size = new Size(37, 16);
            lbl_InvoicePaidCashSumTxt.StyleController = dataLayoutControl1;
            lbl_InvoicePaidCashSumTxt.TabIndex = 1;
            lbl_InvoicePaidCashSumTxt.Text = "Cash: ";
            lbl_InvoicePaidCashSumTxt.MouseUp += LCG_InfoPayment_MouseUp;
            // 
            // lbl_InvoicePaidTotalSum
            // 
            lbl_InvoicePaidTotalSum.Appearance.Font = new Font("Tahoma", 10F);
            lbl_InvoicePaidTotalSum.Appearance.Options.UseFont = true;
            lbl_InvoicePaidTotalSum.Location = new Point(1254, 434);
            lbl_InvoicePaidTotalSum.Name = "lbl_InvoicePaidTotalSum";
            lbl_InvoicePaidTotalSum.Size = new Size(52, 16);
            lbl_InvoicePaidTotalSum.StyleController = dataLayoutControl1;
            lbl_InvoicePaidTotalSum.TabIndex = 1;
            lbl_InvoicePaidTotalSum.Text = "0.00 AZN";
            lbl_InvoicePaidTotalSum.MouseUp += LCG_InfoPayment_MouseUp;
            // 
            // lbl_InstallmentTotalSum
            // 
            lbl_InstallmentTotalSum.Appearance.Font = new Font("Tahoma", 10F);
            lbl_InstallmentTotalSum.Appearance.Options.UseFont = true;
            lbl_InstallmentTotalSum.Location = new Point(903, 414);
            lbl_InstallmentTotalSum.Name = "lbl_InstallmentTotalSum";
            lbl_InstallmentTotalSum.Size = new Size(52, 16);
            lbl_InstallmentTotalSum.StyleController = dataLayoutControl1;
            lbl_InstallmentTotalSum.TabIndex = 1;
            lbl_InstallmentTotalSum.Text = "0.00 AZN";
            // 
            // lbl_InstallmentCommissionSum
            // 
            lbl_InstallmentCommissionSum.Appearance.Font = new Font("Tahoma", 10F);
            lbl_InstallmentCommissionSum.Appearance.Options.UseFont = true;
            lbl_InstallmentCommissionSum.Location = new Point(903, 394);
            lbl_InstallmentCommissionSum.Name = "lbl_InstallmentCommissionSum";
            lbl_InstallmentCommissionSum.Size = new Size(52, 16);
            lbl_InstallmentCommissionSum.StyleController = dataLayoutControl1;
            lbl_InstallmentCommissionSum.TabIndex = 1;
            lbl_InstallmentCommissionSum.Text = "0.00 AZN";
            // 
            // lbl_InstallmentSum
            // 
            lbl_InstallmentSum.Appearance.Font = new Font("Tahoma", 10F);
            lbl_InstallmentSum.Appearance.Options.UseFont = true;
            lbl_InstallmentSum.Location = new Point(903, 374);
            lbl_InstallmentSum.Name = "lbl_InstallmentSum";
            lbl_InstallmentSum.Size = new Size(52, 16);
            lbl_InstallmentSum.StyleController = dataLayoutControl1;
            lbl_InstallmentSum.TabIndex = 1;
            lbl_InstallmentSum.Text = "0.00 AZN";
            // 
            // lbl_InstallmentSumTxt
            // 
            lbl_InstallmentSumTxt.Appearance.Font = new Font("Tahoma", 10F);
            lbl_InstallmentSumTxt.Appearance.Options.UseFont = true;
            lbl_InstallmentSumTxt.Location = new Point(827, 374);
            lbl_InstallmentSumTxt.Name = "lbl_InstallmentSumTxt";
            lbl_InstallmentSumTxt.Size = new Size(72, 16);
            lbl_InstallmentSumTxt.StyleController = dataLayoutControl1;
            lbl_InstallmentSumTxt.TabIndex = 1;
            lbl_InstallmentSumTxt.Text = "Installment: ";
            // 
            // lbl_InstallmentCommissionSumTxt
            // 
            lbl_InstallmentCommissionSumTxt.Appearance.Font = new Font("Tahoma", 10F);
            lbl_InstallmentCommissionSumTxt.Appearance.Options.UseFont = true;
            lbl_InstallmentCommissionSumTxt.Location = new Point(821, 394);
            lbl_InstallmentCommissionSumTxt.Name = "lbl_InstallmentCommissionSumTxt";
            lbl_InstallmentCommissionSumTxt.Size = new Size(78, 16);
            lbl_InstallmentCommissionSumTxt.StyleController = dataLayoutControl1;
            lbl_InstallmentCommissionSumTxt.TabIndex = 1;
            lbl_InstallmentCommissionSumTxt.Text = "Commission: ";
            // 
            // lbl_CurrAccDesc
            // 
            lbl_CurrAccDesc.Location = new Point(1152, 12);
            lbl_CurrAccDesc.Name = "lbl_CurrAccDesc";
            lbl_CurrAccDesc.Size = new Size(534, 20);
            lbl_CurrAccDesc.StyleController = dataLayoutControl1;
            lbl_CurrAccDesc.TabIndex = 1;
            // 
            // lbl_InstallmentTotalSumTxt
            // 
            lbl_InstallmentTotalSumTxt.Appearance.Font = new Font("Tahoma", 10F);
            lbl_InstallmentTotalSumTxt.Appearance.Options.UseFont = true;
            lbl_InstallmentTotalSumTxt.Location = new Point(794, 414);
            lbl_InstallmentTotalSumTxt.Name = "lbl_InstallmentTotalSumTxt";
            lbl_InstallmentTotalSumTxt.Size = new Size(105, 16);
            lbl_InstallmentTotalSumTxt.StyleController = dataLayoutControl1;
            lbl_InstallmentTotalSumTxt.TabIndex = 1;
            lbl_InstallmentTotalSumTxt.Text = "Total Installment: ";
            // 
            // lbl_InvoicePaidTotalSumTxt
            // 
            lbl_InvoicePaidTotalSumTxt.Appearance.Font = new Font("Tahoma", 10F);
            lbl_InvoicePaidTotalSumTxt.Appearance.Options.UseFont = true;
            lbl_InvoicePaidTotalSumTxt.Appearance.Options.UseTextOptions = true;
            lbl_InvoicePaidTotalSumTxt.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            lbl_InvoicePaidTotalSumTxt.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom;
            lbl_InvoicePaidTotalSumTxt.Location = new Point(1217, 434);
            lbl_InvoicePaidTotalSumTxt.Name = "lbl_InvoicePaidTotalSumTxt";
            lbl_InvoicePaidTotalSumTxt.Size = new Size(33, 16);
            lbl_InvoicePaidTotalSumTxt.StyleController = dataLayoutControl1;
            lbl_InvoicePaidTotalSumTxt.TabIndex = 1;
            lbl_InvoicePaidTotalSumTxt.Text = "Paid: ";
            lbl_InvoicePaidTotalSumTxt.MouseUp += LCG_InfoPayment_MouseUp;
            // 
            // checkEdit_IsSent
            // 
            checkEdit_IsSent.DataBindings.Add(new Binding("EditValue", trInvoiceHeadersBindingSource, "IsSent", true));
            checkEdit_IsSent.Enabled = false;
            checkEdit_IsSent.Location = new Point(179, 362);
            checkEdit_IsSent.Name = "checkEdit_IsSent";
            checkEdit_IsSent.Properties.Caption = Resources.Entity_InvoiceHeader_IsSent;
            checkEdit_IsSent.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Default;
            checkEdit_IsSent.Size = new Size(163, 20);
            checkEdit_IsSent.StyleController = dataLayoutControl1;
            checkEdit_IsSent.TabIndex = 17;
            // 
            // checkEdit_IsReturn
            // 
            checkEdit_IsReturn.DataBindings.Add(new Binding("EditValue", trInvoiceHeadersBindingSource, "IsReturn", true));
            checkEdit_IsReturn.Enabled = false;
            checkEdit_IsReturn.Location = new Point(12, 362);
            checkEdit_IsReturn.Name = "checkEdit_IsReturn";
            checkEdit_IsReturn.Properties.Appearance.Options.UseForeColor = true;
            checkEdit_IsReturn.Properties.Caption = Resources.Entity_InvoiceHeader_IsReturn;
            checkEdit_IsReturn.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Default;
            checkEdit_IsReturn.Size = new Size(163, 20);
            checkEdit_IsReturn.StyleController = dataLayoutControl1;
            checkEdit_IsReturn.TabIndex = 16;
            // 
            // DocumentDateDateEdit
            // 
            DocumentDateDateEdit.DataBindings.Add(new Binding("EditValue", trInvoiceHeadersBindingSource, "DocumentDate", true));
            DocumentDateDateEdit.EditValue = null;
            DocumentDateDateEdit.Location = new Point(131, 60);
            DocumentDateDateEdit.Name = "DocumentDateDateEdit";
            DocumentDateDateEdit.Properties.AllowMouseWheel = false;
            DocumentDateDateEdit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            DocumentDateDateEdit.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            DocumentDateDateEdit.Size = new Size(427, 20);
            DocumentDateDateEdit.StyleController = dataLayoutControl1;
            DocumentDateDateEdit.TabIndex = 5;
            DocumentDateDateEdit.KeyDown += dataLayoutControls_KeyDown;
            // 
            // DocumentTimeTimeSpanEdit
            // 
            DocumentTimeTimeSpanEdit.DataBindings.Add(new Binding("EditValue", trInvoiceHeadersBindingSource, "DocumentTime", true));
            DocumentTimeTimeSpanEdit.EditValue = TimeSpan.Parse("00:00:00");
            DocumentTimeTimeSpanEdit.Location = new Point(562, 60);
            DocumentTimeTimeSpanEdit.Name = "DocumentTimeTimeSpanEdit";
            DocumentTimeTimeSpanEdit.Properties.AllowMouseWheel = false;
            DocumentTimeTimeSpanEdit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            DocumentTimeTimeSpanEdit.Size = new Size(284, 20);
            DocumentTimeTimeSpanEdit.StyleController = dataLayoutControl1;
            DocumentTimeTimeSpanEdit.TabIndex = 6;
            DocumentTimeTimeSpanEdit.KeyDown += dataLayoutControls_KeyDown;
            // 
            // CustomsDocumentNumberTextEdit
            // 
            CustomsDocumentNumberTextEdit.DataBindings.Add(new Binding("EditValue", trInvoiceHeadersBindingSource, "CustomsDocumentNumber", true));
            CustomsDocumentNumberTextEdit.Location = new Point(131, 36);
            CustomsDocumentNumberTextEdit.Name = "CustomsDocumentNumberTextEdit";
            CustomsDocumentNumberTextEdit.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            CustomsDocumentNumberTextEdit.Size = new Size(715, 20);
            CustomsDocumentNumberTextEdit.StyleController = dataLayoutControl1;
            CustomsDocumentNumberTextEdit.TabIndex = 3;
            CustomsDocumentNumberTextEdit.KeyDown += dataLayoutControls_KeyDown;
            // 
            // btnEdit_DocNum
            // 
            btnEdit_DocNum.DataBindings.Add(new Binding("EditValue", trInvoiceHeadersBindingSource, "DocumentNumber", true));
            btnEdit_DocNum.Location = new Point(131, 12);
            btnEdit_DocNum.Name = "btnEdit_DocNum";
            btnEdit_DocNum.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            btnEdit_DocNum.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Left, Resources.FormInvoice_Previous, -1, true, true, true, editorButtonImageOptions1, new DevExpress.Utils.KeyShortcut(Keys.None), serializableAppearanceObject1, serializableAppearanceObject2, serializableAppearanceObject3, serializableAppearanceObject4, "", null, null, DevExpress.Utils.ToolTipAnchor.Default), new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Right, Resources.FormInvoice_Next, -1, true, true, false, editorButtonImageOptions2, new DevExpress.Utils.KeyShortcut(Keys.None), serializableAppearanceObject5, serializableAppearanceObject6, serializableAppearanceObject7, serializableAppearanceObject8, "", null, null, DevExpress.Utils.ToolTipAnchor.Default), new DevExpress.XtraEditors.Controls.EditorButton() });
            btnEdit_DocNum.Size = new Size(715, 20);
            btnEdit_DocNum.StyleController = dataLayoutControl1;
            btnEdit_DocNum.TabIndex = 0;
            btnEdit_DocNum.ButtonPressed += btnEdit_DocNum_ButtonPressed;
            btnEdit_DocNum.KeyDown += dataLayoutControls_KeyDown;
            // 
            // memoEdit_Desc
            // 
            memoEdit_Desc.DataBindings.Add(new Binding("EditValue", trInvoiceHeadersBindingSource, "Description", true));
            memoEdit_Desc.Location = new Point(131, 84);
            memoEdit_Desc.Name = "memoEdit_Desc";
            memoEdit_Desc.Properties.AllowMouseWheel = false;
            memoEdit_Desc.Size = new Size(715, 44);
            memoEdit_Desc.StyleController = dataLayoutControl1;
            memoEdit_Desc.TabIndex = 8;
            memoEdit_Desc.KeyDown += dataLayoutControls_KeyDown;
            // 
            // btnEdit_CurrAccCode
            // 
            btnEdit_CurrAccCode.DataBindings.Add(new Binding("EditValue", trInvoiceHeadersBindingSource, "CurrAccCode", true));
            btnEdit_CurrAccCode.Location = new Point(969, 12);
            btnEdit_CurrAccCode.Name = "btnEdit_CurrAccCode";
            btnEdit_CurrAccCode.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
            btnEdit_CurrAccCode.Size = new Size(179, 20);
            btnEdit_CurrAccCode.StyleController = dataLayoutControl1;
            btnEdit_CurrAccCode.TabIndex = 2;
            btnEdit_CurrAccCode.ButtonClick += btnEdit_CurrAccCode_ButtonClick;
            btnEdit_CurrAccCode.InvalidValue += btnEdit_CurrAccCode_InvalidValue;
            btnEdit_CurrAccCode.EditValueChanged += btnEdit_CurrAccCode_EditValueChanged;
            btnEdit_CurrAccCode.EditValueChanging += btnEdit_CurrAccCode_EditValueChanging;
            btnEdit_CurrAccCode.KeyDown += dataLayoutControls_KeyDown;
            btnEdit_CurrAccCode.Validating += btnEdit_CurrAccCode_Validating;
            // 
            // lUE_StoreCode
            // 
            lUE_StoreCode.DataBindings.Add(new Binding("EditValue", trInvoiceHeadersBindingSource, "StoreCode", true));
            lUE_StoreCode.Location = new Point(969, 60);
            lUE_StoreCode.Name = "lUE_StoreCode";
            lUE_StoreCode.Properties.AllowMouseWheel = false;
            lUE_StoreCode.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            lUE_StoreCode.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lUE_StoreCode.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("CurrAccCode", "Mağaza Kodu"), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("CurrAccDesc", "Mağaza Adı") });
            lUE_StoreCode.Properties.DisplayMember = "CurrAccDesc";
            lUE_StoreCode.Properties.NullText = "";
            lUE_StoreCode.Properties.ShowHeader = false;
            lUE_StoreCode.Properties.ValueMember = "CurrAccCode";
            lUE_StoreCode.Size = new Size(717, 20);
            lUE_StoreCode.StyleController = dataLayoutControl1;
            lUE_StoreCode.TabIndex = 7;
            lUE_StoreCode.PopupFilter += lUE_StoreCode_PopupFilter;
            lUE_StoreCode.EditValueChanged += lUE_StoreCode_EditValueChanged;
            lUE_StoreCode.KeyDown += dataLayoutControls_KeyDown;
            // 
            // lUE_WarehouseCode
            // 
            lUE_WarehouseCode.DataBindings.Add(new Binding("EditValue", trInvoiceHeadersBindingSource, "WarehouseCode", true));
            lUE_WarehouseCode.Location = new Point(969, 84);
            lUE_WarehouseCode.Name = "lUE_WarehouseCode";
            lUE_WarehouseCode.Properties.AllowMouseWheel = false;
            lUE_WarehouseCode.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            lUE_WarehouseCode.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lUE_WarehouseCode.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("WarehouseCode", "Depo Kodu"), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("WarehouseDesc", "Depo Adı") });
            lUE_WarehouseCode.Properties.DisplayMember = "WarehouseDesc";
            lUE_WarehouseCode.Properties.NullText = "";
            lUE_WarehouseCode.Properties.ShowHeader = false;
            lUE_WarehouseCode.Properties.ValueMember = "WarehouseCode";
            lUE_WarehouseCode.Size = new Size(717, 20);
            lUE_WarehouseCode.StyleController = dataLayoutControl1;
            lUE_WarehouseCode.TabIndex = 9;
            lUE_WarehouseCode.PopupFilter += lUE_WarehouseCode_PopupFilter;
            lUE_WarehouseCode.InvalidValue += lUE_WarehouseCode_InvalidValue;
            lUE_WarehouseCode.EditValueChanged += lUE_WarehouseCode_EditValueChanged;
            lUE_WarehouseCode.KeyDown += dataLayoutControls_KeyDown;
            lUE_WarehouseCode.Validating += lUE_WarehouseCode_Validating;
            // 
            // lUE_ToWarehouseCode
            // 
            lUE_ToWarehouseCode.DataBindings.Add(new Binding("EditValue", trInvoiceHeadersBindingSource, "ToWarehouseCode", true));
            lUE_ToWarehouseCode.Location = new Point(969, 36);
            lUE_ToWarehouseCode.MenuManager = ribbonControl1;
            lUE_ToWarehouseCode.Name = "lUE_ToWarehouseCode";
            lUE_ToWarehouseCode.Properties.AllowMouseWheel = false;
            lUE_ToWarehouseCode.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lUE_ToWarehouseCode.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("WarehouseCode", "Depo Kodu"), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("WarehouseDesc", "Depo Adı") });
            lUE_ToWarehouseCode.Properties.DisplayMember = "WarehouseDesc";
            lUE_ToWarehouseCode.Properties.NullText = "";
            lUE_ToWarehouseCode.Properties.ValueMember = "WarehouseCode";
            lUE_ToWarehouseCode.Size = new Size(717, 20);
            lUE_ToWarehouseCode.StyleController = dataLayoutControl1;
            lUE_ToWarehouseCode.TabIndex = 4;
            lUE_ToWarehouseCode.PopupFilter += lUE_ToWarehouseCode_PopupFilter;
            lUE_ToWarehouseCode.EditValueChanged += lUE_ToWarehouseCode_EditValueChanged;
            // 
            // txtEdit_PrintCount
            // 
            txtEdit_PrintCount.DataBindings.Add(new Binding("EditValue", trInvoiceHeadersBindingSource, "PrintCount", true));
            txtEdit_PrintCount.Enabled = false;
            txtEdit_PrintCount.Location = new Point(405, 362);
            txtEdit_PrintCount.MenuManager = ribbonControl1;
            txtEdit_PrintCount.Name = "txtEdit_PrintCount";
            txtEdit_PrintCount.Properties.Appearance.Options.UseFont = true;
            txtEdit_PrintCount.Properties.Appearance.Options.UseTextOptions = true;
            txtEdit_PrintCount.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            txtEdit_PrintCount.Size = new Size(216, 20);
            txtEdit_PrintCount.StyleController = dataLayoutControl1;
            txtEdit_PrintCount.TabIndex = 18;
            // 
            // gC_InvoiceLine
            // 
            gC_InvoiceLine.DataSource = trInvoiceLinesBindingSource;
            gC_InvoiceLine.Location = new Point(12, 252);
            gC_InvoiceLine.MainView = gV_InvoiceLine;
            gC_InvoiceLine.Name = "gC_InvoiceLine";
            gC_InvoiceLine.RepositoryItems.AddRange(new RepositoryItem[] { repoBtnEdit_ProductCode, repoBtnEdit_SalesPersonCode, repoCalcEdit_Price, repoLUE_CurrencyCode, repoCalcEdit_PriceLoc, repoBtnEdit_SerialNumberCode, repoBtnEdit_UnitOfMeasure, repoLUE_UnitOfMeasure, repoBtnEdit_WorkerCode, repoBtnEdit_CashRegisterCode });
            gC_InvoiceLine.Size = new Size(1674, 106);
            gC_InvoiceLine.TabIndex = 15;
            gC_InvoiceLine.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gV_InvoiceLine });
            gC_InvoiceLine.EditorKeyDown += gC_InvoiceLine_KeyDown;
            gC_InvoiceLine.KeyDown += gC_InvoiceLine_KeyDown;
            // 
            // gV_InvoiceLine
            // 
            gV_InvoiceLine.Columns.AddRange(new GridColumn[] { col_InvoiceLineId, col_InvoiceHeaderId, col_ProductCode, colBalance, colQty, colQtyIn, colQtyOut, colPriceLoc, col_Price, colPurchasePrice, colWholesalePrice, colRetailPrice, colCurrencyCode, colExchangeRate, col_Amount, col_PosDiscount, col_NetAmount, col_LineDesc, col_SalesPersonCode, col_ProductDesc, colAmountLoc, colNetAmountLoc, colBenefit, colBarcode, colCreatedDate, colCreatedUserName, colLastUpdatedDate, colLastUpdatedUserName, colProductCost, colSerialNumberCode, colUnitOfMeasureId, col_TotalBenefit, colWorkerCode, colCashRegisterCode, colDiscountCampaign, colDiscountCampaignLoc });
            gV_InvoiceLine.CustomizationFormBounds = new Rectangle(760, 184, 264, 272);
            gV_InvoiceLine.GridControl = gC_InvoiceLine;
            gV_InvoiceLine.Name = "gV_InvoiceLine";
            gV_InvoiceLine.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.True;
            gV_InvoiceLine.OptionsSelection.MultiSelect = true;
            gV_InvoiceLine.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.False;
            gV_InvoiceLine.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            gV_InvoiceLine.OptionsView.ShowFooter = true;
            gV_InvoiceLine.OptionsView.ShowGroupPanel = false;
            gV_InvoiceLine.CustomDrawRowIndicator += gV_InvoiceLine_CustomDrawRowIndicator;
            gV_InvoiceLine.RowCountChanged += UpdateInvoiceLineNumbers;
            gV_InvoiceLine.RowCellStyle += gV_InvoiceLine_RowCellStyle;
            gV_InvoiceLine.RowStyle += gV_InvoiceLine_RowStyle;
            gV_InvoiceLine.CustomRowCellEdit += gV_InvoiceLine_CustomRowCellEdit;
            gV_InvoiceLine.PopupMenuShowing += gV_InvoiceLine_PopupMenuShowing;
            gV_InvoiceLine.ShowingEditor += gV_InvoiceLine_ShowingEditor;
            gV_InvoiceLine.InitNewRow += gV_InvoiceLine_InitNewRow;
            gV_InvoiceLine.HiddenEditor += gV_InvoiceLine_HiddenEditor;
            gV_InvoiceLine.ShownEditor += gV_InvoiceLine_ShownEditor;
            gV_InvoiceLine.FocusedRowChanged += gV_InvoiceLine_FocusedRowChanged;
            gV_InvoiceLine.CellValueChanged += gV_InvoiceLine_CellValueChanged;
            gV_InvoiceLine.CellValueChanging += gV_InvoiceLine_CellValueChanging;
            gV_InvoiceLine.InvalidRowException += gV_InvoiceLine_InvalidRowException;
            gV_InvoiceLine.RowDeleting += gV_InvoiceLine_RowDeleting;
            gV_InvoiceLine.RowDeleted += gV_InvoiceLine_RowDeleted;
            gV_InvoiceLine.ValidateRow += gV_InvoiceLine_ValidateRow;
            gV_InvoiceLine.RowUpdated += gV_InvoiceLine_RowUpdated;
            gV_InvoiceLine.CustomUnboundColumnData += gV_InvoiceLine_CustomUnboundColumnData;
            gV_InvoiceLine.CustomColumnDisplayText += gV_InvoiceLine_CustomColumnDisplayText;
            gV_InvoiceLine.KeyDown += gV_InvoiceLine_KeyDown;
            gV_InvoiceLine.DoubleClick += gV_InvoiceLine_DoubleClick;
            gV_InvoiceLine.ValidatingEditor += gV_InvoiceLine_ValidatingEditor;
            gV_InvoiceLine.InvalidValueException += gV_InvoiceLine_InvalidValueException;
            // 
            // col_InvoiceLineId
            // 
            col_InvoiceLineId.FieldName = "InvoiceLineId";
            col_InvoiceLineId.Name = "col_InvoiceLineId";
            col_InvoiceLineId.OptionsEditForm.StartNewRow = true;
            // 
            // col_InvoiceHeaderId
            // 
            col_InvoiceHeaderId.FieldName = "InvoiceHeaderId";
            col_InvoiceHeaderId.Name = "col_InvoiceHeaderId";
            // 
            // col_ProductCode
            // 
            col_ProductCode.ColumnEdit = repoBtnEdit_ProductCode;
            col_ProductCode.FieldName = "ProductCode";
            col_ProductCode.Name = "col_ProductCode";
            col_ProductCode.Visible = true;
            col_ProductCode.VisibleIndex = 0;
            col_ProductCode.Width = 83;
            // 
            // repoBtnEdit_ProductCode
            // 
            repoBtnEdit_ProductCode.AutoHeight = false;
            repoBtnEdit_ProductCode.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
            repoBtnEdit_ProductCode.Name = "repoBtnEdit_ProductCode";
            repoBtnEdit_ProductCode.ButtonPressed += repoBtnEdit_ProductCode_ButtonPressed;
            // 
            // colBalance
            // 
            colBalance.FieldName = "DcProduct.Balance";
            colBalance.Name = "colBalance";
            colBalance.OptionsColumn.AllowEdit = false;
            colBalance.OptionsColumn.ReadOnly = true;
            colBalance.UnboundDataType = typeof(decimal);
            colBalance.Width = 116;
            // 
            // colQty
            // 
            colQty.DisplayFormat.FormatString = "#,##0.####";
            colQty.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colQty.FieldName = "Qty";
            colQty.Name = "colQty";
            colQty.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] { new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Qty", "{0:#,##0.####}") });
            colQty.Visible = true;
            colQty.VisibleIndex = 2;
            colQty.Width = 41;
            // 
            // colQtyIn
            // 
            colQtyIn.DisplayFormat.FormatString = "#,##0.####";
            colQtyIn.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colQtyIn.FieldName = "QtyIn";
            colQtyIn.Name = "colQtyIn";
            colQtyIn.OptionsColumn.AllowEdit = false;
            colQtyIn.Width = 89;
            // 
            // colQtyOut
            // 
            colQtyOut.DisplayFormat.FormatString = "#,##0.####";
            colQtyOut.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colQtyOut.FieldName = "QtyOut";
            colQtyOut.Name = "colQtyOut";
            colQtyOut.OptionsColumn.AllowEdit = false;
            colQtyOut.Width = 89;
            // 
            // colPriceLoc
            // 
            colPriceLoc.ColumnEdit = repoCalcEdit_PriceLoc;
            colPriceLoc.FieldName = "PriceLoc";
            colPriceLoc.Name = "colPriceLoc";
            // 
            // repoCalcEdit_PriceLoc
            // 
            repoCalcEdit_PriceLoc.AutoHeight = false;
            repoCalcEdit_PriceLoc.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            repoCalcEdit_PriceLoc.Name = "repoCalcEdit_PriceLoc";
            // 
            // col_Price
            // 
            col_Price.ColumnEdit = repoCalcEdit_Price;
            col_Price.DisplayFormat.FormatString = "{0:n2}";
            col_Price.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            col_Price.FieldName = "Price";
            col_Price.Name = "col_Price";
            col_Price.Visible = true;
            col_Price.VisibleIndex = 4;
            col_Price.Width = 57;
            // 
            // repoCalcEdit_Price
            // 
            repoCalcEdit_Price.AutoHeight = false;
            repoCalcEdit_Price.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            repoCalcEdit_Price.MaskSettings.Set("mask", "");
            repoCalcEdit_Price.MaskSettings.Set("valueType", typeof(decimal));
            repoCalcEdit_Price.MaskSettings.Set("culture", null);
            repoCalcEdit_Price.MaskSettings.Set("autoHideDecimalSeparator", null);
            repoCalcEdit_Price.Name = "repoCalcEdit_Price";
            // 
            // colPurchasePrice
            // 
            colPurchasePrice.ColumnEdit = repoCalcEdit_Price;
            colPurchasePrice.DisplayFormat.FormatString = "{0:n2}";
            colPurchasePrice.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colPurchasePrice.FieldName = "PurchasePrice";
            colPurchasePrice.Name = "colPurchasePrice";
            // 
            // colWholesalePrice
            // 
            colWholesalePrice.ColumnEdit = repoCalcEdit_Price;
            colWholesalePrice.DisplayFormat.FormatString = "{0:n2}";
            colWholesalePrice.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colWholesalePrice.FieldName = "WholesalePrice";
            colWholesalePrice.Name = "colWholesalePrice";
            // 
            // colRetailPrice
            // 
            colRetailPrice.ColumnEdit = repoCalcEdit_Price;
            colRetailPrice.DisplayFormat.FormatString = "{0:n2}";
            colRetailPrice.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colRetailPrice.FieldName = "RetailPrice";
            colRetailPrice.Name = "colRetailPrice";
            // 
            // colCurrencyCode
            // 
            colCurrencyCode.ColumnEdit = repoLUE_CurrencyCode;
            colCurrencyCode.FieldName = "CurrencyCode";
            colCurrencyCode.Name = "colCurrencyCode";
            colCurrencyCode.Visible = true;
            colCurrencyCode.VisibleIndex = 5;
            colCurrencyCode.Width = 59;
            // 
            // repoLUE_CurrencyCode
            // 
            repoLUE_CurrencyCode.AutoHeight = false;
            repoLUE_CurrencyCode.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            repoLUE_CurrencyCode.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            repoLUE_CurrencyCode.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("CurrencyCode", ""), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("CurrencyDesc", "") });
            repoLUE_CurrencyCode.DisplayMember = "CurrencyDesc";
            repoLUE_CurrencyCode.Name = "repoLUE_CurrencyCode";
            repoLUE_CurrencyCode.NullText = "";
            repoLUE_CurrencyCode.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.Contains;
            repoLUE_CurrencyCode.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoComplete;
            repoLUE_CurrencyCode.ShowFooter = false;
            repoLUE_CurrencyCode.ShowHeader = false;
            repoLUE_CurrencyCode.ValueMember = "CurrencyCode";
            repoLUE_CurrencyCode.EditValueChanged += repoLUE_CurrencyCode_EditValueChanged;
            // 
            // colExchangeRate
            // 
            colExchangeRate.FieldName = "ExchangeRate";
            colExchangeRate.Name = "colExchangeRate";
            colExchangeRate.Width = 57;
            // 
            // col_Amount
            // 
            col_Amount.DisplayFormat.FormatString = "{0:n2}";
            col_Amount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            col_Amount.FieldName = "Amount";
            col_Amount.Name = "col_Amount";
            col_Amount.OptionsColumn.AllowEdit = false;
            col_Amount.Width = 89;
            // 
            // col_PosDiscount
            // 
            col_PosDiscount.DisplayFormat.FormatString = "{0:n2}";
            col_PosDiscount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            col_PosDiscount.FieldName = "PosDiscount";
            col_PosDiscount.Name = "col_PosDiscount";
            col_PosDiscount.Visible = true;
            col_PosDiscount.VisibleIndex = 6;
            col_PosDiscount.Width = 89;
            // 
            // col_NetAmount
            // 
            col_NetAmount.DisplayFormat.FormatString = "{0:n2}";
            col_NetAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            col_NetAmount.FieldName = "NetAmount";
            col_NetAmount.Name = "col_NetAmount";
            col_NetAmount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] { new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "NetAmount", "{0:n2}") });
            col_NetAmount.Visible = true;
            col_NetAmount.VisibleIndex = 8;
            col_NetAmount.Width = 69;
            // 
            // col_LineDesc
            // 
            col_LineDesc.FieldName = "LineDescription";
            col_LineDesc.Name = "col_LineDesc";
            col_LineDesc.Visible = true;
            col_LineDesc.VisibleIndex = 11;
            col_LineDesc.Width = 97;
            // 
            // col_SalesPersonCode
            // 
            col_SalesPersonCode.ColumnEdit = repoBtnEdit_SalesPersonCode;
            col_SalesPersonCode.FieldName = "SalesPersonCode";
            col_SalesPersonCode.Name = "col_SalesPersonCode";
            // 
            // repoBtnEdit_SalesPersonCode
            // 
            repoBtnEdit_SalesPersonCode.AutoHeight = false;
            repoBtnEdit_SalesPersonCode.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
            repoBtnEdit_SalesPersonCode.Name = "repoBtnEdit_SalesPersonCode";
            repoBtnEdit_SalesPersonCode.ButtonPressed += repoBtnEdit_SalesPersonCode_ButtonPressed;
            // 
            // col_ProductDesc
            // 
            col_ProductDesc.FieldName = "DcProduct.ProductDesc";
            col_ProductDesc.MinWidth = 100;
            col_ProductDesc.Name = "col_ProductDesc";
            col_ProductDesc.OptionsColumn.AllowEdit = false;
            col_ProductDesc.UnboundDataType = typeof(string);
            col_ProductDesc.Visible = true;
            col_ProductDesc.VisibleIndex = 1;
            col_ProductDesc.Width = 225;
            // 
            // colAmountLoc
            // 
            colAmountLoc.FieldName = "AmountLoc";
            colAmountLoc.Name = "colAmountLoc";
            colAmountLoc.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] { new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "AmountLoc", "{0:n2}") });
            // 
            // colNetAmountLoc
            // 
            colNetAmountLoc.DisplayFormat.FormatString = "{0:n2}";
            colNetAmountLoc.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colNetAmountLoc.FieldName = "NetAmountLoc";
            colNetAmountLoc.Name = "colNetAmountLoc";
            colNetAmountLoc.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] { new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "NetAmountLoc", "{0:n2}") });
            // 
            // colBenefit
            // 
            colBenefit.DisplayFormat.FormatString = "{0:n2}";
            colBenefit.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colBenefit.FieldName = "Benefit";
            colBenefit.Name = "colBenefit";
            colBenefit.Width = 71;
            // 
            // colBarcode
            // 
            colBarcode.FieldName = "Barcode";
            colBarcode.Name = "colBarcode";
            // 
            // colCreatedDate
            // 
            colCreatedDate.FieldName = "CreatedDate";
            colCreatedDate.Name = "colCreatedDate";
            // 
            // colCreatedUserName
            // 
            colCreatedUserName.FieldName = "CreatedUserName";
            colCreatedUserName.Name = "colCreatedUserName";
            colCreatedUserName.OptionsColumn.ReadOnly = true;
            // 
            // colLastUpdatedDate
            // 
            colLastUpdatedDate.FieldName = "LastUpdatedDate";
            colLastUpdatedDate.Name = "colLastUpdatedDate";
            // 
            // colLastUpdatedUserName
            // 
            colLastUpdatedUserName.FieldName = "LastUpdatedUserName";
            colLastUpdatedUserName.Name = "colLastUpdatedUserName";
            // 
            // colProductCost
            // 
            colProductCost.FieldName = "ProductCost";
            colProductCost.Name = "colProductCost";
            // 
            // colSerialNumberCode
            // 
            colSerialNumberCode.ColumnEdit = repoBtnEdit_SerialNumberCode;
            colSerialNumberCode.FieldName = "SerialNumberCode";
            colSerialNumberCode.Name = "colSerialNumberCode";
            colSerialNumberCode.Width = 88;
            // 
            // repoBtnEdit_SerialNumberCode
            // 
            repoBtnEdit_SerialNumberCode.AutoHeight = false;
            repoBtnEdit_SerialNumberCode.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
            repoBtnEdit_SerialNumberCode.Name = "repoBtnEdit_SerialNumberCode";
            repoBtnEdit_SerialNumberCode.ButtonPressed += repoBtnEdit_SerialNumberCode_ButtonPressed;
            // 
            // colUnitOfMeasureId
            // 
            colUnitOfMeasureId.ColumnEdit = repoLUE_UnitOfMeasure;
            colUnitOfMeasureId.FieldName = "UnitOfMeasureId";
            colUnitOfMeasureId.Name = "colUnitOfMeasureId";
            colUnitOfMeasureId.Visible = true;
            colUnitOfMeasureId.VisibleIndex = 3;
            // 
            // repoLUE_UnitOfMeasure
            // 
            repoLUE_UnitOfMeasure.AutoHeight = false;
            repoLUE_UnitOfMeasure.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            repoLUE_UnitOfMeasure.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("ConversionRate", ""), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("UnitOfMeasureId", ""), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("UnitOfMeasureDesc", "") });
            repoLUE_UnitOfMeasure.DisplayMember = "UnitOfMeasureDesc";
            repoLUE_UnitOfMeasure.Name = "repoLUE_UnitOfMeasure";
            repoLUE_UnitOfMeasure.NullText = "";
            repoLUE_UnitOfMeasure.ValueMember = "UnitOfMeasureId";
            repoLUE_UnitOfMeasure.PopupFilter += repoLUE_UnitOfMeasure_PopupFilter;
            // 
            // col_TotalBenefit
            // 
            col_TotalBenefit.FieldName = "TotalBenefit";
            col_TotalBenefit.Name = "col_TotalBenefit";
            // 
            // colWorkerCode
            // 
            colWorkerCode.ColumnEdit = repoBtnEdit_WorkerCode;
            colWorkerCode.FieldName = "WorkerCode";
            colWorkerCode.Name = "colWorkerCode";
            // 
            // repoBtnEdit_WorkerCode
            // 
            repoBtnEdit_WorkerCode.AutoHeight = false;
            repoBtnEdit_WorkerCode.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
            repoBtnEdit_WorkerCode.Name = "repoBtnEdit_WorkerCode";
            repoBtnEdit_WorkerCode.ButtonPressed += repoBtnEdit_WorkerCode_ButtonPressed;
            // 
            // colCashRegisterCode
            // 
            colCashRegisterCode.Caption = "Cash Register";
            colCashRegisterCode.ColumnEdit = repoBtnEdit_CashRegisterCode;
            colCashRegisterCode.FieldName = nameof(TrInvoiceLine.CashRegisterCode);
            colCashRegisterCode.Name = "colCashRegisterCode";
            colCashRegisterCode.Visible = true;
            colCashRegisterCode.VisibleIndex = 7;
            // 
            // repoBtnEdit_CashRegisterCode
            // 
            repoBtnEdit_CashRegisterCode.AutoHeight = false;
            repoBtnEdit_CashRegisterCode.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
            repoBtnEdit_CashRegisterCode.Name = "repoBtnEdit_CashRegisterCode";
            repoBtnEdit_CashRegisterCode.ButtonClick += repoBtnEdit_CashRegisterCode_ButtonClick;
            // 
            // colDiscountCampaign
            // 
            colDiscountCampaign.Caption = "Kampaniya endirimi";
            colDiscountCampaign.DisplayFormat.FormatString = "n2";
            colDiscountCampaign.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colDiscountCampaign.FieldName = "DiscountCampaign";
            colDiscountCampaign.Name = "colDiscountCampaign";
            colDiscountCampaign.OptionsColumn.AllowEdit = false;
            colDiscountCampaign.OptionsColumn.ReadOnly = true;
            colDiscountCampaign.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] { new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "DiscountCampaign", "{0:n2}") });
            colDiscountCampaign.Visible = true;
            colDiscountCampaign.VisibleIndex = 9;
            // 
            // colDiscountCampaignLoc
            // 
            colDiscountCampaignLoc.FieldName = "DiscountCampaignLoc";
            colDiscountCampaignLoc.Name = "colDiscountCampaignLoc";
            colDiscountCampaignLoc.Visible = true;
            colDiscountCampaignLoc.VisibleIndex = 10;
            // 
            // repoBtnEdit_UnitOfMeasure
            // 
            repoBtnEdit_UnitOfMeasure.AutoHeight = false;
            repoBtnEdit_UnitOfMeasure.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
            repoBtnEdit_UnitOfMeasure.Name = "repoBtnEdit_UnitOfMeasure";
            repoBtnEdit_UnitOfMeasure.ButtonPressed += repoBtnEdit_UnitOfMeasure_ButtonPressed;
            // 
            // DateEdit_InstallmentDate
            // 
            DateEdit_InstallmentDate.DataBindings.Add(new Binding("EditValue", trInvoiceHeadersBindingSource, "TrInstallment.InstallmentDate", true));
            DateEdit_InstallmentDate.EditValue = null;
            DateEdit_InstallmentDate.Location = new Point(143, 168);
            DateEdit_InstallmentDate.MenuManager = ribbonControl1;
            DateEdit_InstallmentDate.Name = "DateEdit_InstallmentDate";
            DateEdit_InstallmentDate.Properties.AllowMouseWheel = false;
            DateEdit_InstallmentDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            DateEdit_InstallmentDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            DateEdit_InstallmentDate.Size = new Size(703, 20);
            DateEdit_InstallmentDate.StyleController = dataLayoutControl1;
            DateEdit_InstallmentDate.TabIndex = 12;
            DateEdit_InstallmentDate.KeyDown += dataLayoutControls_KeyDown;
            // 
            // TrInstallmentTextEdit
            // 
            TrInstallmentTextEdit.DataBindings.Add(new Binding("EditValue", trInvoiceHeadersBindingSource, "TrInstallment.InstallmentId", true));
            TrInstallmentTextEdit.Location = new Point(131, 228);
            TrInstallmentTextEdit.MenuManager = ribbonControl1;
            TrInstallmentTextEdit.Name = "TrInstallmentTextEdit";
            TrInstallmentTextEdit.Size = new Size(1003, 20);
            TrInstallmentTextEdit.StyleController = dataLayoutControl1;
            TrInstallmentTextEdit.TabIndex = 1;
            // 
            // txtEdit_Installment_InterestRate
            // 
            txtEdit_Installment_InterestRate.DataBindings.Add(new Binding("EditValue", trInvoiceHeadersBindingSource, "TrInstallment.InterestRate", true));
            txtEdit_Installment_InterestRate.Location = new Point(143, 216);
            txtEdit_Installment_InterestRate.MenuManager = ribbonControl1;
            txtEdit_Installment_InterestRate.Name = "txtEdit_Installment_InterestRate";
            txtEdit_Installment_InterestRate.Size = new Size(703, 20);
            txtEdit_Installment_InterestRate.StyleController = dataLayoutControl1;
            txtEdit_Installment_InterestRate.TabIndex = 14;
            // 
            // ItemForTrInstallment
            // 
            ItemForTrInstallment.Control = TrInstallmentTextEdit;
            ItemForTrInstallment.Location = new Point(0, 216);
            ItemForTrInstallment.Name = "item0";
            ItemForTrInstallment.Size = new Size(1126, 24);
            ItemForTrInstallment.TextSize = new Size(98, 13);
            // 
            // Root
            // 
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            Root.GroupBordersVisible = false;
            Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { LCG_Invoice });
            Root.Name = "Root";
            Root.Size = new Size(1698, 474);
            Root.TextVisible = false;
            // 
            // LCG_Invoice
            // 
            LCG_Invoice.AllowDrawBackground = false;
            LCG_Invoice.GroupBordersVisible = false;
            LCG_Invoice.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { LCI_GvProductList, ItemForDocumentNumber, ItemForCurrAccCode, splitterItem1, splitterItem2, emptySpaceItem3, emptySpaceItem4, LCG_InfoInstallment, LCG_InfoPayment, LCI_CurrAccDesc, ItemForStoreCode, ItemForCustomsDocumentNumber, ItemForDocumentDate, ItemForDocumentTime, ItemForToWarehouseCode, ItemForWarehouseCode, ItemForDescription, ItemForIsReturn, lCI_printCount, lCI_IsSent, emptySpaceItem2, LCG_Installment, LCI_LoyaltyEarn, ItemForDeliveryDate });
            LCG_Invoice.Location = new Point(0, 0);
            LCG_Invoice.Name = "LCG_Invoice";
            LCG_Invoice.Size = new Size(1678, 454);
            // 
            // LCI_GvProductList
            // 
            LCI_GvProductList.Control = gC_InvoiceLine;
            LCI_GvProductList.Location = new Point(0, 240);
            LCI_GvProductList.Name = "LCI_GvProductList";
            LCI_GvProductList.Size = new Size(1678, 110);
            LCI_GvProductList.TextVisible = false;
            // 
            // ItemForDocumentNumber
            // 
            ItemForDocumentNumber.Control = btnEdit_DocNum;
            ItemForDocumentNumber.Location = new Point(0, 0);
            ItemForDocumentNumber.Name = "ItemForDocumentNumber";
            ItemForDocumentNumber.Size = new Size(838, 24);
            ItemForDocumentNumber.TextSize = new Size(107, 13);
            // 
            // ItemForCurrAccCode
            // 
            ItemForCurrAccCode.Control = btnEdit_CurrAccCode;
            ItemForCurrAccCode.Location = new Point(838, 0);
            ItemForCurrAccCode.Name = "ItemForCurrAccCode";
            ItemForCurrAccCode.Size = new Size(302, 24);
            ItemForCurrAccCode.TextSize = new Size(107, 13);
            // 
            // splitterItem1
            // 
            splitterItem1.Location = new Point(760, 350);
            splitterItem1.Name = "splitterItem1";
            splitterItem1.Size = new Size(10, 104);
            // 
            // splitterItem2
            // 
            splitterItem2.Location = new Point(1157, 350);
            splitterItem2.Name = "splitterItem2";
            splitterItem2.Size = new Size(10, 104);
            // 
            // emptySpaceItem3
            // 
            emptySpaceItem3.Location = new Point(959, 350);
            emptySpaceItem3.Name = "emptySpaceItem3";
            emptySpaceItem3.Size = new Size(198, 104);
            // 
            // emptySpaceItem4
            // 
            emptySpaceItem4.Location = new Point(1310, 350);
            emptySpaceItem4.Name = "emptySpaceItem4";
            emptySpaceItem4.Size = new Size(368, 104);
            // 
            // LCG_InfoInstallment
            // 
            LCG_InfoInstallment.CustomizationFormText = "Kredit";
            LCG_InfoInstallment.GroupStyle = DevExpress.Utils.GroupStyle.Light;
            LCG_InfoInstallment.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { LCI_InstallmentSum, LCI_InstallmentCommissionSum, LCI_InstallmentTotalSum, LCI_InstallmentCommissionSumTxt, LCI_InstallmentSumTxt, LCI_InstallmentTotalSumTxt });
            LCG_InfoInstallment.Location = new Point(770, 350);
            LCG_InfoInstallment.Name = "LCG_InfoInstallment";
            LCG_InfoInstallment.OptionsItemText.TextToControlDistance = 0;
            LCG_InfoInstallment.Size = new Size(189, 104);
            LCG_InfoInstallment.Text = Resources.FormInvoice_Group_InstallmentInfo;
            LCG_InfoInstallment.TextLocation = DevExpress.Utils.Locations.Left;
            LCG_InfoInstallment.TextVisible = false;
            LCG_InfoInstallment.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // LCI_InstallmentSum
            // 
            LCI_InstallmentSum.ContentHorzAlignment = DevExpress.Utils.HorzAlignment.Far;
            LCI_InstallmentSum.Control = lbl_InstallmentSum;
            LCI_InstallmentSum.Location = new Point(109, 0);
            LCI_InstallmentSum.Name = "LCI_InstallmentSum";
            LCI_InstallmentSum.Size = new Size(56, 20);
            LCI_InstallmentSum.TextVisible = false;
            // 
            // LCI_InstallmentCommissionSum
            // 
            LCI_InstallmentCommissionSum.ContentHorzAlignment = DevExpress.Utils.HorzAlignment.Far;
            LCI_InstallmentCommissionSum.Control = lbl_InstallmentCommissionSum;
            LCI_InstallmentCommissionSum.Location = new Point(109, 20);
            LCI_InstallmentCommissionSum.Name = "LCI_InstallmentCommissionSum";
            LCI_InstallmentCommissionSum.Size = new Size(56, 20);
            LCI_InstallmentCommissionSum.TextVisible = false;
            // 
            // LCI_InstallmentTotalSum
            // 
            LCI_InstallmentTotalSum.ContentHorzAlignment = DevExpress.Utils.HorzAlignment.Far;
            LCI_InstallmentTotalSum.Control = lbl_InstallmentTotalSum;
            LCI_InstallmentTotalSum.Location = new Point(109, 40);
            LCI_InstallmentTotalSum.Name = "LCI_InstallmentTotalSum";
            LCI_InstallmentTotalSum.Size = new Size(56, 40);
            LCI_InstallmentTotalSum.TextVisible = false;
            // 
            // LCI_InstallmentCommissionSumTxt
            // 
            LCI_InstallmentCommissionSumTxt.ContentHorzAlignment = DevExpress.Utils.HorzAlignment.Far;
            LCI_InstallmentCommissionSumTxt.Control = lbl_InstallmentCommissionSumTxt;
            LCI_InstallmentCommissionSumTxt.Location = new Point(0, 20);
            LCI_InstallmentCommissionSumTxt.Name = "LCI_InstallmentCommissionSumTxt";
            LCI_InstallmentCommissionSumTxt.Size = new Size(109, 20);
            LCI_InstallmentCommissionSumTxt.TextVisible = false;
            // 
            // LCI_InstallmentSumTxt
            // 
            LCI_InstallmentSumTxt.ContentHorzAlignment = DevExpress.Utils.HorzAlignment.Far;
            LCI_InstallmentSumTxt.Control = lbl_InstallmentSumTxt;
            LCI_InstallmentSumTxt.Location = new Point(0, 0);
            LCI_InstallmentSumTxt.Name = "LCI_InstallmentSumTxt";
            LCI_InstallmentSumTxt.Size = new Size(109, 20);
            LCI_InstallmentSumTxt.TextVisible = false;
            // 
            // LCI_InstallmentTotalSumTxt
            // 
            LCI_InstallmentTotalSumTxt.ContentHorzAlignment = DevExpress.Utils.HorzAlignment.Far;
            LCI_InstallmentTotalSumTxt.Control = lbl_InstallmentTotalSumTxt;
            LCI_InstallmentTotalSumTxt.Location = new Point(0, 40);
            LCI_InstallmentTotalSumTxt.Name = "LCI_InstallmentTotalSumTxt";
            LCI_InstallmentTotalSumTxt.Size = new Size(109, 40);
            LCI_InstallmentTotalSumTxt.TextVisible = false;
            // 
            // LCG_InfoPayment
            // 
            LCG_InfoPayment.GroupStyle = DevExpress.Utils.GroupStyle.Light;
            LCG_InfoPayment.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { LCI_InvoicePaidSum, LCI_InvoicePaidCashSum, LCI_InvoicePaidSumTxt, LCI_InvoicePaidCashlessSumTxt, LCI_InvoicePaidCashSumTxt, LCI_InvoicePaidCashlessSum, layoutControlItem1, LCI_LoyaltySumTxt });
            LCG_InfoPayment.Location = new Point(1167, 350);
            LCG_InfoPayment.Name = "LCG_InfoPayment";
            LCG_InfoPayment.Size = new Size(143, 104);
            LCG_InfoPayment.Text = Resources.FormInvoice_Group_PaymentInfo;
            LCG_InfoPayment.TextLocation = DevExpress.Utils.Locations.Left;
            LCG_InfoPayment.TextVisible = false;
            LCG_InfoPayment.MouseUp += LCG_InfoPayment_MouseUp;
            // 
            // LCI_InvoicePaidSum
            // 
            LCI_InvoicePaidSum.ContentHorzAlignment = DevExpress.Utils.HorzAlignment.Far;
            LCI_InvoicePaidSum.ContentVertAlignment = DevExpress.Utils.VertAlignment.Bottom;
            LCI_InvoicePaidSum.Control = lbl_InvoicePaidTotalSum;
            LCI_InvoicePaidSum.Location = new Point(63, 60);
            LCI_InvoicePaidSum.Name = "LCI_InvoicePaidSum";
            LCI_InvoicePaidSum.Size = new Size(56, 20);
            LCI_InvoicePaidSum.Text = "0.00";
            LCI_InvoicePaidSum.TextVisible = false;
            LCI_InvoicePaidSum.MouseUp += LCG_InfoPayment_MouseUp;
            // 
            // LCI_InvoicePaidCashSum
            // 
            LCI_InvoicePaidCashSum.ContentHorzAlignment = DevExpress.Utils.HorzAlignment.Far;
            LCI_InvoicePaidCashSum.Control = lbl_InvoicePaidCashSum;
            LCI_InvoicePaidCashSum.Location = new Point(63, 0);
            LCI_InvoicePaidCashSum.Name = "LCI_InvoicePaidCashSum";
            LCI_InvoicePaidCashSum.Size = new Size(56, 20);
            LCI_InvoicePaidCashSum.TextVisible = false;
            LCI_InvoicePaidCashSum.MouseUp += LCG_InfoPayment_MouseUp;
            // 
            // LCI_InvoicePaidSumTxt
            // 
            LCI_InvoicePaidSumTxt.ContentHorzAlignment = DevExpress.Utils.HorzAlignment.Far;
            LCI_InvoicePaidSumTxt.Control = lbl_InvoicePaidTotalSumTxt;
            LCI_InvoicePaidSumTxt.Location = new Point(0, 60);
            LCI_InvoicePaidSumTxt.Name = "LCI_InvoicePaidSumTxt";
            LCI_InvoicePaidSumTxt.Size = new Size(63, 20);
            LCI_InvoicePaidSumTxt.TextVisible = false;
            LCI_InvoicePaidSumTxt.MouseUp += LCG_InfoPayment_MouseUp;
            // 
            // LCI_InvoicePaidCashlessSumTxt
            // 
            LCI_InvoicePaidCashlessSumTxt.ContentHorzAlignment = DevExpress.Utils.HorzAlignment.Far;
            LCI_InvoicePaidCashlessSumTxt.Control = lbl_InvoicePaidCashlessSumTxt;
            LCI_InvoicePaidCashlessSumTxt.Location = new Point(0, 20);
            LCI_InvoicePaidCashlessSumTxt.Name = "LCI_InvoicePaidCashlessSumTxt";
            LCI_InvoicePaidCashlessSumTxt.Size = new Size(63, 20);
            LCI_InvoicePaidCashlessSumTxt.TextVisible = false;
            LCI_InvoicePaidCashlessSumTxt.MouseUp += LCG_InfoPayment_MouseUp;
            // 
            // LCI_InvoicePaidCashSumTxt
            // 
            LCI_InvoicePaidCashSumTxt.ContentHorzAlignment = DevExpress.Utils.HorzAlignment.Far;
            LCI_InvoicePaidCashSumTxt.Control = lbl_InvoicePaidCashSumTxt;
            LCI_InvoicePaidCashSumTxt.Location = new Point(0, 0);
            LCI_InvoicePaidCashSumTxt.Name = "LCI_InvoicePaidCashSumTxt";
            LCI_InvoicePaidCashSumTxt.Size = new Size(63, 20);
            LCI_InvoicePaidCashSumTxt.TextVisible = false;
            LCI_InvoicePaidCashSumTxt.MouseUp += LCG_InfoPayment_MouseUp;
            // 
            // LCI_InvoicePaidCashlessSum
            // 
            LCI_InvoicePaidCashlessSum.ContentHorzAlignment = DevExpress.Utils.HorzAlignment.Far;
            LCI_InvoicePaidCashlessSum.Control = lbl_InvoicePaidCashlessSum;
            LCI_InvoicePaidCashlessSum.Location = new Point(63, 20);
            LCI_InvoicePaidCashlessSum.Name = "LCI_InvoicePaidCashlessSum";
            LCI_InvoicePaidCashlessSum.Size = new Size(56, 20);
            LCI_InvoicePaidCashlessSum.TextVisible = false;
            LCI_InvoicePaidCashlessSum.MouseUp += LCG_InfoPayment_MouseUp;
            // 
            // layoutControlItem1
            // 
            layoutControlItem1.ContentHorzAlignment = DevExpress.Utils.HorzAlignment.Far;
            layoutControlItem1.Control = lbl_InvoicePaidLoyaltySum;
            layoutControlItem1.Location = new Point(63, 40);
            layoutControlItem1.Name = "layoutControlItem1";
            layoutControlItem1.Size = new Size(56, 20);
            layoutControlItem1.TextVisible = false;
            layoutControlItem1.MouseUp += LCG_InfoPayment_MouseUp;
            // 
            // LCI_LoyaltySumTxt
            // 
            LCI_LoyaltySumTxt.ContentHorzAlignment = DevExpress.Utils.HorzAlignment.Far;
            LCI_LoyaltySumTxt.Control = lbl_InvoicePaidLoyaltySumTxt;
            LCI_LoyaltySumTxt.Location = new Point(0, 40);
            LCI_LoyaltySumTxt.Name = "LCI_LoyaltySumTxt";
            LCI_LoyaltySumTxt.Size = new Size(63, 20);
            LCI_LoyaltySumTxt.TextVisible = false;
            LCI_LoyaltySumTxt.MouseUp += LCG_InfoPayment_MouseUp;
            // 
            // LCI_CurrAccDesc
            // 
            LCI_CurrAccDesc.Control = lbl_CurrAccDesc;
            LCI_CurrAccDesc.Location = new Point(1140, 0);
            LCI_CurrAccDesc.MinSize = new Size(67, 17);
            LCI_CurrAccDesc.Name = "LCI_CurrAccDesc";
            LCI_CurrAccDesc.Size = new Size(538, 24);
            LCI_CurrAccDesc.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            LCI_CurrAccDesc.Text = Resources.Entity_CurrAcc_CurrAccDesc;
            LCI_CurrAccDesc.TextVisible = false;
            // 
            // ItemForStoreCode
            // 
            ItemForStoreCode.Control = lUE_StoreCode;
            ItemForStoreCode.Location = new Point(838, 48);
            ItemForStoreCode.Name = "ItemForStoreCode";
            ItemForStoreCode.Size = new Size(840, 24);
            ItemForStoreCode.TextSize = new Size(107, 13);
            // 
            // ItemForCustomsDocumentNumber
            // 
            ItemForCustomsDocumentNumber.Control = CustomsDocumentNumberTextEdit;
            ItemForCustomsDocumentNumber.Location = new Point(0, 24);
            ItemForCustomsDocumentNumber.Name = "ItemForCustomsDocumentNumber";
            ItemForCustomsDocumentNumber.Size = new Size(838, 24);
            ItemForCustomsDocumentNumber.TextSize = new Size(107, 13);
            // 
            // ItemForDocumentDate
            // 
            ItemForDocumentDate.Control = DocumentDateDateEdit;
            ItemForDocumentDate.Location = new Point(0, 48);
            ItemForDocumentDate.Name = "ItemForDocumentDate";
            ItemForDocumentDate.Size = new Size(550, 24);
            ItemForDocumentDate.TextSize = new Size(107, 13);
            // 
            // ItemForDocumentTime
            // 
            ItemForDocumentTime.Control = DocumentTimeTimeSpanEdit;
            ItemForDocumentTime.Location = new Point(550, 48);
            ItemForDocumentTime.Name = "ItemForDocumentTime";
            ItemForDocumentTime.Size = new Size(288, 24);
            ItemForDocumentTime.TextVisible = false;
            // 
            // ItemForToWarehouseCode
            // 
            ItemForToWarehouseCode.Control = lUE_ToWarehouseCode;
            ItemForToWarehouseCode.Location = new Point(838, 24);
            ItemForToWarehouseCode.Name = "ItemForToWarehouseCode";
            ItemForToWarehouseCode.Size = new Size(840, 24);
            ItemForToWarehouseCode.TextSize = new Size(107, 13);
            // 
            // ItemForWarehouseCode
            // 
            ItemForWarehouseCode.Control = lUE_WarehouseCode;
            ItemForWarehouseCode.Location = new Point(838, 72);
            ItemForWarehouseCode.Name = "ItemForWarehouseCode";
            ItemForWarehouseCode.Size = new Size(840, 24);
            ItemForWarehouseCode.TextSize = new Size(107, 13);
            // 
            // ItemForDescription
            // 
            ItemForDescription.Control = memoEdit_Desc;
            ItemForDescription.Location = new Point(0, 72);
            ItemForDescription.Name = "ItemForDescription";
            ItemForDescription.Size = new Size(838, 48);
            ItemForDescription.TextSize = new Size(107, 13);
            // 
            // ItemForIsReturn
            // 
            ItemForIsReturn.Control = checkEdit_IsReturn;
            ItemForIsReturn.Location = new Point(0, 350);
            ItemForIsReturn.Name = "ItemForIsReturn";
            ItemForIsReturn.Size = new Size(167, 104);
            ItemForIsReturn.TextVisible = false;
            // 
            // lCI_printCount
            // 
            lCI_printCount.Control = txtEdit_PrintCount;
            lCI_printCount.Location = new Point(334, 350);
            lCI_printCount.Name = "lCI_printCount";
            lCI_printCount.Size = new Size(279, 24);
            lCI_printCount.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            lCI_printCount.TextSize = new Size(54, 13);
            lCI_printCount.TextToControlDistance = 5;
            // 
            // lCI_IsSent
            // 
            lCI_IsSent.Control = checkEdit_IsSent;
            lCI_IsSent.Location = new Point(167, 350);
            lCI_IsSent.Name = "lCI_IsSent";
            lCI_IsSent.Size = new Size(167, 104);
            lCI_IsSent.TextVisible = false;
            // 
            // emptySpaceItem2
            // 
            emptySpaceItem2.Location = new Point(613, 350);
            emptySpaceItem2.Name = "emptySpaceItem2";
            emptySpaceItem2.Size = new Size(147, 104);
            // 
            // LCG_Installment
            // 
            LCG_Installment.GroupStyle = DevExpress.Utils.GroupStyle.Light;
            LCG_Installment.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { LCI_InstallmentPlan, LCI_InstallmentDate, LCI_InstallmentGarantors, LCI_InstallmentCommission, LCI_InterestRate });
            LCG_Installment.Location = new Point(0, 120);
            LCG_Installment.Name = "LCG_Installment";
            LCG_Installment.Size = new Size(1678, 120);
            LCG_Installment.Text = Resources.FormInvoice_Group_Installment;
            LCG_Installment.TextLocation = DevExpress.Utils.Locations.Left;
            LCG_Installment.TextVisible = false;
            LCG_Installment.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // LCI_InstallmentPlan
            // 
            LCI_InstallmentPlan.Control = LUE_InstallmentPlan;
            LCI_InstallmentPlan.Location = new Point(0, 0);
            LCI_InstallmentPlan.Name = "LCI_InstallmentPlan";
            LCI_InstallmentPlan.Size = new Size(826, 24);
            LCI_InstallmentPlan.Text = Resources.Entity_Installment_PlanCode;
            LCI_InstallmentPlan.TextSize = new Size(107, 13);
            // 
            // LCI_InstallmentDate
            // 
            LCI_InstallmentDate.Control = DateEdit_InstallmentDate;
            LCI_InstallmentDate.Location = new Point(0, 24);
            LCI_InstallmentDate.Name = "LCI_InstallmentDate";
            LCI_InstallmentDate.Size = new Size(826, 24);
            LCI_InstallmentDate.Text = Resources.Entity_Installment_Date;
            LCI_InstallmentDate.TextSize = new Size(107, 13);
            // 
            // LCI_InstallmentGarantors
            // 
            LCI_InstallmentGarantors.Control = gC_InstallmentGarantor;
            LCI_InstallmentGarantors.Location = new Point(826, 0);
            LCI_InstallmentGarantors.Name = "LCI_InstallmentGarantors";
            LCI_InstallmentGarantors.Size = new Size(828, 96);
            LCI_InstallmentGarantors.Text = Resources.FormInvoice_InstallmentGuarantors;
            LCI_InstallmentGarantors.TextSize = new Size(107, 13);
            // 
            // LCI_InstallmentCommission
            // 
            LCI_InstallmentCommission.Control = txtEdit_Installment_Commission;
            LCI_InstallmentCommission.Location = new Point(0, 48);
            LCI_InstallmentCommission.Name = "LCI_InstallmentCommission";
            LCI_InstallmentCommission.Size = new Size(826, 24);
            LCI_InstallmentCommission.Text = Resources.Entity_Installment_Commission;
            LCI_InstallmentCommission.TextSize = new Size(107, 13);
            // 
            // LCI_InterestRate
            // 
            LCI_InterestRate.Control = txtEdit_Installment_InterestRate;
            LCI_InterestRate.Location = new Point(0, 72);
            LCI_InterestRate.Name = "ItemForTrInstallment";
            LCI_InterestRate.Size = new Size(826, 24);
            LCI_InterestRate.Text = Resources.Entity_Installment_InterestRate;
            LCI_InterestRate.TextSize = new Size(107, 13);
            // 
            // LCI_LoyaltyEarn
            // 
            LCI_LoyaltyEarn.Control = txt_LoyaltyEarn;
            LCI_LoyaltyEarn.CustomizationFormText = "Qazanilan Bonus";
            LCI_LoyaltyEarn.Location = new Point(334, 374);
            LCI_LoyaltyEarn.Name = "LCI_LoyaltyEarn";
            LCI_LoyaltyEarn.Size = new Size(279, 80);
            LCI_LoyaltyEarn.Text = "Qazanilan Bonus";
            LCI_LoyaltyEarn.TextSize = new Size(107, 13);
            // 
            // ItemForDeliveryDate
            // 
            ItemForDeliveryDate.Control = DeliveryDateDateEdit;
            ItemForDeliveryDate.Location = new Point(838, 96);
            ItemForDeliveryDate.Name = "ItemForDeliveryDate";
            ItemForDeliveryDate.Size = new Size(840, 24);
            ItemForDeliveryDate.TextSize = new Size(107, 13);
            // 
            // svgImageCollection1
            // 
            svgImageCollection1.Add("print", "image://svgimages/print/print.svg");
            svgImageCollection1.Add("report", "image://svgimages/business objects/bo_report.svg");
            svgImageCollection1.Add("setting", "image://svgimages/dashboards/scatterchartlabeloptions.svg");
            svgImageCollection1.Add("DeleteInvoiceIS", (DevExpress.Utils.Svg.SvgImage)resources.GetObject("svgImageCollection1.DeleteInvoiceIS"));
            svgImageCollection1.Add("DeletePayment", (DevExpress.Utils.Svg.SvgImage)resources.GetObject("svgImageCollection1.DeletePayment"));
            svgImageCollection1.Add("DeleteExpenses", (DevExpress.Utils.Svg.SvgImage)resources.GetObject("svgImageCollection1.DeleteExpenses"));
            svgImageCollection1.Add("DeleteInvoice", (DevExpress.Utils.Svg.SvgImage)resources.GetObject("svgImageCollection1.DeleteInvoice"));
            svgImageCollection1.Add("relatedInvoice", "image://svgimages/business objects/bo_invoice.svg");
            svgImageCollection1.Add("relatedReturn", "image://svgimages/icon builder/actions_rollback.svg");
            svgImageCollection1.Add("relatedDelivery", "image://svgimages/outlook inspired/shipmenttransit.svg");
            svgImageCollection1.Add("whatsapp_unsend", (DevExpress.Utils.Svg.SvgImage)resources.GetObject("svgImageCollection1.whatsapp_unsend"));
            svgImageCollection1.Add("whatsapp_sent", (DevExpress.Utils.Svg.SvgImage)resources.GetObject("svgImageCollection1.whatsapp_sent"));
            // 
            // popupMenuInfoPayment
            // 
            popupMenuInfoPayment.ItemLinks.Add(bBI_OpenPayments);
            popupMenuInfoPayment.Name = "popupMenuInfoPayment";
            popupMenuInfoPayment.Ribbon = ribbonControl1;
            // 
            // BBI_ModifyInvoice
            // 
            BBI_ModifyInvoice.Name = "BBI_ModifyInvoice";
            // 
            // adorneruıManager1
            // 
            adorneruıManager1.Owner = this;
            // 
            // alertControl1
            // 
            alertControl1.AutoFormDelay = 3000;
            alertControl1.FormDisplaySpeed = DevExpress.XtraBars.Alerter.AlertFormDisplaySpeed.Fast;
            // 
            // dxErrorProvider1
            // 
            dxErrorProvider1.ContainerControl = this;
            // 
            // FormInvoice
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnablePreventFocusChange;
            ClientSize = new Size(1698, 632);
            Controls.Add(dataLayoutControl1);
            Controls.Add(ribbonControl1);
            Name = "FormInvoice";
            Ribbon = ribbonControl1;
            Text = "Faktura";
            WindowState = FormWindowState.Maximized;
            Activated += UpdateInvoiceLineNumbers;
            FormClosing += FormInvoice_FormClosing;
            Load += FormInvoice_Load;
            Shown += FormInvoice_Shown;
            ((System.ComponentModel.ISupportInitialize)behaviorManager1).EndInit();
            ((System.ComponentModel.ISupportInitialize)trInvoiceLinesBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataLayoutControl1).EndInit();
            dataLayoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DeliveryDateDateEdit.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)DeliveryDateDateEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)trInvoiceHeadersBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)txt_LoyaltyEarn.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)ribbonControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)popupMenu1).EndInit();
            ((System.ComponentModel.ISupportInitialize)popupMenuPrinters).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoTxtEdit_TwilioInstance).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoTxtEdit_TwilioToken).EndInit();
            ((System.ComponentModel.ISupportInitialize)repo).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoCBE_PrinterName).EndInit();
            ((System.ComponentModel.ISupportInitialize)gC_InstallmentGarantor).EndInit();
            ((System.ComponentModel.ISupportInitialize)trInstallmentGuarantorsBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)gV_InstallmentGarantor).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoBtnEdit_InstallmentGarantorDelete).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtEdit_Installment_Commission.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)LUE_InstallmentPlan.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)checkEdit_IsSent.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)checkEdit_IsReturn.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)DocumentDateDateEdit.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)DocumentDateDateEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)DocumentTimeTimeSpanEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)CustomsDocumentNumberTextEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnEdit_DocNum.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)memoEdit_Desc.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnEdit_CurrAccCode.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lUE_StoreCode.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lUE_WarehouseCode.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lUE_ToWarehouseCode.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtEdit_PrintCount.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)gC_InvoiceLine).EndInit();
            ((System.ComponentModel.ISupportInitialize)gV_InvoiceLine).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoBtnEdit_ProductCode).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoCalcEdit_PriceLoc).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoCalcEdit_Price).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoLUE_CurrencyCode).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoBtnEdit_SalesPersonCode).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoBtnEdit_SerialNumberCode).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoLUE_UnitOfMeasure).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoBtnEdit_WorkerCode).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoBtnEdit_CashRegisterCode).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoBtnEdit_UnitOfMeasure).EndInit();
            ((System.ComponentModel.ISupportInitialize)DateEdit_InstallmentDate.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)DateEdit_InstallmentDate.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)TrInstallmentTextEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtEdit_Installment_InterestRate.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForTrInstallment).EndInit();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCG_Invoice).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_GvProductList).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForDocumentNumber).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForCurrAccCode).EndInit();
            ((System.ComponentModel.ISupportInitialize)splitterItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)splitterItem2).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem3).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem4).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCG_InfoInstallment).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InstallmentSum).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InstallmentCommissionSum).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InstallmentTotalSum).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InstallmentCommissionSumTxt).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InstallmentSumTxt).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InstallmentTotalSumTxt).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCG_InfoPayment).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InvoicePaidSum).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InvoicePaidCashSum).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InvoicePaidSumTxt).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InvoicePaidCashlessSumTxt).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InvoicePaidCashSumTxt).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InvoicePaidCashlessSum).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_LoyaltySumTxt).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_CurrAccDesc).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForStoreCode).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForCustomsDocumentNumber).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForDocumentDate).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForDocumentTime).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForToWarehouseCode).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForWarehouseCode).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForDescription).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForIsReturn).EndInit();
            ((System.ComponentModel.ISupportInitialize)lCI_printCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)lCI_IsSent).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem2).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCG_Installment).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InstallmentPlan).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InstallmentDate).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InstallmentGarantors).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InstallmentCommission).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InterestRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_LoyaltyEarn).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForDeliveryDate).EndInit();
            ((System.ComponentModel.ISupportInitialize)svgImageCollection1).EndInit();
            ((System.ComponentModel.ISupportInitialize)popupMenuInfoPayment).EndInit();
            ((System.ComponentModel.ISupportInitialize)adorneruıManager1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dxErrorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }


        #endregion

        private (bool Visible, int Width)? _originalInvoiceLineIndicator;

        private void ConfigureInvoiceLineIndicator(bool showNumbers)
        {
            if (showNumbers)
            {
                _originalInvoiceLineIndicator ??= (gV_InvoiceLine.OptionsView.ShowIndicator, gV_InvoiceLine.IndicatorWidth);
                gV_InvoiceLine.OptionsView.ShowIndicator = true;
                string maxNumber = gV_InvoiceLine.DataRowCount.ToString("D1");
                int textWidth = TextRenderer.MeasureText(maxNumber, gV_InvoiceLine.PaintAppearance.HeaderPanel.Font).Width;
                gV_InvoiceLine.IndicatorWidth = textWidth + gC_InvoiceLine.LogicalToDeviceUnits(22);
            }
            else if (_originalInvoiceLineIndicator is { } original)
            {
                gV_InvoiceLine.OptionsView.ShowIndicator = original.Visible;
                gV_InvoiceLine.IndicatorWidth = original.Width;
                _originalInvoiceLineIndicator = null;
            }
        }

        private DevExpress.Utils.Behaviors.BehaviorManager behaviorManager1;
        private System.Windows.Forms.BindingSource trInvoiceLinesBindingSource;
        private DevExpress.XtraDataLayout.DataLayoutControl dataLayoutControl1;
        private System.Windows.Forms.BindingSource trInvoiceHeadersBindingSource;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraEditors.CheckEdit checkEdit_IsReturn;
        private DevExpress.XtraEditors.DateEdit DocumentDateDateEdit;
        private DevExpress.XtraEditors.TimeSpanEdit DocumentTimeTimeSpanEdit;
        private DevExpress.XtraEditors.TextEdit CustomsDocumentNumberTextEdit;
        private DevExpress.XtraLayout.LayoutControlGroup LCG_Invoice;
        private DevExpress.XtraLayout.LayoutControlItem ItemForIsReturn;
        private DevExpress.XtraLayout.LayoutControlItem ItemForDocumentDate;
        private DevExpress.XtraLayout.LayoutControlItem ItemForDocumentTime;
        private DevExpress.XtraLayout.LayoutControlItem ItemForDescription;
        private DevExpress.XtraLayout.LayoutControlItem ItemForCurrAccCode;
        private DevExpress.XtraLayout.LayoutControlItem ItemForStoreCode;
        private DevExpress.XtraLayout.LayoutControlItem ItemForWarehouseCode;
        private DevExpress.XtraLayout.LayoutControlItem ItemForCustomsDocumentNumber;
        private MyGridControl gC_InvoiceLine;
        private MyGridView gV_InvoiceLine;
        private DevExpress.XtraGrid.Columns.GridColumn col_InvoiceLineId;
        private DevExpress.XtraGrid.Columns.GridColumn col_InvoiceHeaderId;
        private DevExpress.XtraGrid.Columns.GridColumn col_ProductCode;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repoBtnEdit_ProductCode;
        private DevExpress.XtraGrid.Columns.GridColumn col_Price;
        private DevExpress.XtraGrid.Columns.GridColumn colPurchasePrice;
        private DevExpress.XtraGrid.Columns.GridColumn colWholesalePrice;
        private DevExpress.XtraGrid.Columns.GridColumn colRetailPrice;
        private DevExpress.XtraGrid.Columns.GridColumn col_Amount;
        private DevExpress.XtraGrid.Columns.GridColumn col_PosDiscount;
        private DevExpress.XtraGrid.Columns.GridColumn col_NetAmount;
        private DevExpress.XtraGrid.Columns.GridColumn col_LineDesc;
        private DevExpress.XtraLayout.LayoutControlItem LCI_GvProductList;
        private DevExpress.XtraEditors.ButtonEdit btnEdit_DocNum;
        private DevExpress.XtraEditors.MemoEdit memoEdit_Desc;
        private DevExpress.XtraLayout.LayoutControlItem ItemForDocumentNumber;
        private DevExpress.XtraEditors.ButtonEdit btnEdit_CurrAccCode;
        private DevExpress.XtraEditors.LookUpEdit lUE_StoreCode;
        private DevExpress.XtraEditors.LookUpEdit lUE_WarehouseCode;
        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl1;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.BarButtonItem bBI_Save;
        private DevExpress.XtraBars.BarButtonItem bBI_SaveAndNew;
        private DevExpress.XtraGrid.Columns.GridColumn col_SalesPersonCode;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repoBtnEdit_SalesPersonCode;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup RPG_Print;
        private DevExpress.XtraBars.BarButtonItem bBI_Payment;
        private DevExpress.XtraLayout.LayoutControlItem LCI_InvoicePaidSum;
        private DevExpress.XtraGrid.Columns.GridColumn colQtyIn;
        private DevExpress.XtraGrid.Columns.GridColumn colQtyOut;
        private DevExpress.XtraBars.BarButtonItem bBI_New;
        private DevExpress.XtraBars.BarButtonItem bBI_reportPreview;
        private DevExpress.XtraGrid.Columns.GridColumn colCreatedDate;
        private DevExpress.XtraGrid.Columns.GridColumn col_ProductDesc;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit repoCalcEdit_Price;
        private DevExpress.XtraBars.BarButtonItem bBI_DeleteInvoice;
        private DevExpress.XtraGrid.Columns.GridColumn colCurrencyCode;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repoLUE_CurrencyCode;
        private DevExpress.XtraGrid.Columns.GridColumn colExchangeRate;
        private DevExpress.XtraGrid.Columns.GridColumn colPriceLoc;
        private DevExpress.XtraGrid.Columns.GridColumn colAmountLoc;
        private DevExpress.XtraGrid.Columns.GridColumn colNetAmountLoc;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit repoCalcEdit_PriceLoc;
        private DevExpress.XtraBars.BarButtonItem bBI_SaveAndQuit;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup RPG_Invoice;
        private DevExpress.XtraGrid.Columns.GridColumn colCreatedUserName;
        private DevExpress.XtraGrid.Columns.GridColumn colQty;
        private DevExpress.XtraEditors.LabelControl lbl_CurrAccDesc;
        private DevExpress.XtraLayout.LayoutControlItem LCI_CurrAccDesc;
        private DevExpress.Utils.VisualEffects.AdornerUIManager adorneruıManager1;
        private DevExpress.XtraGrid.Columns.GridColumn colBalance;
        private DevExpress.XtraGrid.Columns.GridColumn colBenefit;
        private DevExpress.XtraBars.BarButtonItem bBI_CopyInvoice;
        private DevExpress.XtraBars.BarButtonItem bBI_Whatsapp;
        private DevExpress.XtraLayout.LayoutControlItem ItemForToWarehouseCode;
        private DevExpress.XtraEditors.LookUpEdit lUE_ToWarehouseCode;
        private DevExpress.XtraBars.BarButtonItem BBI_ModifyInvoice;
        private DevExpress.XtraGrid.Columns.GridColumn colBarcode;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage2;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup RibbonPageGroup5;
        private DevExpress.XtraBars.BarButtonItem BBI_exportXLSX;
        private DevExpress.XtraBars.BarButtonItem BBI_ImportExcel;
        private DevExpress.XtraBars.BarButtonItem addInvoiceWizard;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repoTxtEdit_TwilioInstance;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repoTxtEdit_TwilioToken;
        private DevExpress.XtraEditors.CheckEdit checkEdit_IsSent;
        private DevExpress.XtraBars.BarButtonItem BBI_ReportPrintFast;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckedComboBoxEdit repo;
        private DevExpress.XtraEditors.Repository.RepositoryItemComboBox repoCBE_PrinterName;
        private DevExpress.XtraEditors.TextEdit txtEdit_PrintCount;
        private DevExpress.XtraLayout.LayoutControlItem lCI_printCount;
        private DevExpress.XtraLayout.LayoutControlItem lCI_IsSent;
        private DevExpress.XtraBars.BarButtonItem barButtonItem3;
        private DevExpress.XtraLayout.SplitterItem splitterItem1;
        private DevExpress.XtraBars.BarButtonItem btn_info;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup8;
        private DevExpress.XtraBars.BarButtonItem BBI_picture;
        private DevExpress.XtraBars.BarButtonItem barButtonItem2;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup9;
        private DevExpress.XtraBars.Alerter.AlertControl alertControl1;
        private DevExpress.Utils.SvgImageCollection svgImageCollection1;
        private DevExpress.XtraGrid.Columns.GridColumn colLastUpdatedDate;
        private DevExpress.XtraGrid.Columns.GridColumn colLastUpdatedUserName;
        private DevExpress.XtraBars.BarButtonItem BBI_InvoiceExpenses;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup RPG_Payment;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup RPG_Control;
        private DevExpress.XtraGrid.Columns.GridColumn colProductCost;
        private DevExpress.XtraBars.BarCheckItem BCI_ShowPicture;
        private DevExpress.XtraBars.BarCheckItem BCI_ShowPrint;
        private DevExpress.XtraBars.BarCheckItem BCI_ShowCopy;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repoBtnEdit_SerialNumberCode;
        private DevExpress.XtraGrid.Columns.GridColumn colSerialNumberCode;
        private DevExpress.XtraBars.BarButtonItem barButtonItem6;
        private BarSubItem BSI_Reports;
        private PopupMenu popupMenuPrinters;
        private PopupMenu popupMenuInfoPayment;
        private BarButtonItem bBI_OpenPayments;
        private DevExpress.XtraGrid.Columns.GridColumn colUnitOfMeasureId;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repoBtnEdit_UnitOfMeasure;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repoLUE_UnitOfMeasure;
        private DevExpress.XtraEditors.LabelControl lbl_InstallmentSum;
        private DevExpress.XtraLayout.LayoutControlItem LCI_InstallmentTotalSumTxt;
        private DevExpress.XtraLayout.SplitterItem splitterItem2;
        private DevExpress.XtraLayout.LayoutControlItem LCI_InstallmentCommissionSumTxt;
        private DevExpress.XtraLayout.LayoutControlItem LCI_InstallmentSumTxt;
        private DevExpress.XtraLayout.LayoutControlItem LCI_InstallmentSum;
        private DevExpress.XtraLayout.LayoutControlItem LCI_InstallmentCommissionSum;
        private DevExpress.XtraLayout.LayoutControlItem LCI_InstallmentTotalSum;
        private DevExpress.XtraLayout.LayoutControlItem LCI_InvoicePaidSumTxt;
        private DevExpress.XtraEditors.LabelControl lbl_InstallmentTotalSum;
        private DevExpress.XtraEditors.LabelControl lbl_InstallmentCommissionSum;
        private DevExpress.XtraEditors.LabelControl lbl_InstallmentSumTxt;
        private DevExpress.XtraEditors.LabelControl lbl_InstallmentCommissionSumTxt;
        private DevExpress.XtraEditors.LabelControl lbl_InstallmentTotalSumTxt;
        private DevExpress.XtraLayout.LayoutControlItem LCI_InvoicePaidCashSumTxt;
        private DevExpress.XtraLayout.LayoutControlItem LCI_InvoicePaidCashlessSumTxt;
        private DevExpress.XtraEditors.LabelControl lbl_InvoicePaidTotalSum;
        private DevExpress.XtraEditors.LabelControl lbl_InvoicePaidTotalSumTxt;
        private DevExpress.XtraEditors.LabelControl lbl_InvoicePaidCashlessSumTxt;
        private DevExpress.XtraEditors.LabelControl lbl_InvoicePaidCashSumTxt;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem3;
        private DevExpress.XtraLayout.LayoutControlItem LCI_InvoicePaidCashSum;
        private DevExpress.XtraLayout.LayoutControlItem LCI_InvoicePaidCashlessSum;
        private DevExpress.XtraEditors.LabelControl lbl_InvoicePaidCashlessSum;
        private DevExpress.XtraEditors.LabelControl lbl_InvoicePaidCashSum;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem4;
        private DevExpress.XtraLayout.LayoutControlGroup LCG_InfoInstallment;
        private DevExpress.XtraLayout.LayoutControlGroup LCG_InfoPayment;
        private GridColumn col_TotalBenefit;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup RPG_Installment;
        private BarButtonItem bBI_PaymentDelete;
        private BarButtonItem barButtonItem4;
        private PopupMenu popupMenu1;
        private BarButtonItem barButtonItem5;
        private BarButtonItem BBI_EditInvoice;
        private GridColumn colWorkerCode;
        private GridColumn colCashRegisterCode;
        private RepositoryItemButtonEdit repoBtnEdit_CashRegisterCode;
        private RepositoryItemButtonEdit repoBtnEdit_WorkerCode;
        private DevExpress.XtraEditors.TextEdit txtEdit_Installment_Commission;
        private DevExpress.XtraEditors.LookUpEdit LUE_InstallmentPlan;
        private DevExpress.XtraLayout.LayoutControlItem LCI_InstallmentPlan;
        private DevExpress.XtraLayout.LayoutControlItem LCI_InstallmentCommission;
        private DevExpress.XtraLayout.LayoutControlGroup LCG_Installment;
        private DevExpress.XtraLayout.LayoutControlItem LCI_InstallmentDate;
        private DevExpress.XtraEditors.DateEdit DateEdit_InstallmentDate;
        private MyGridControl gC_InstallmentGarantor;
        private MyGridView gV_InstallmentGarantor;
        private DevExpress.XtraLayout.LayoutControlItem LCI_InstallmentGarantors;
        private GridColumn colInstallmentGarantorId;
        private GridColumn ColCurrAccCode;
        private GridColumn CurrAccDesc;
        private GridColumn colInstallmentGarantorDelete;
        private RepositoryItemButtonEdit repoBtnEdit_InstallmentGarantorDelete;
        private BarButtonItem BBI_InstallmentGuarantorAdd;
        private BindingSource trInstallmentGuarantorsBindingSource;
        private DevExpress.XtraEditors.TextEdit TrInstallmentTextEdit;
        private DevExpress.XtraLayout.LayoutControlItem ItemForTrInstallment;
        private DevExpress.XtraEditors.TextEdit txtEdit_Installment_InterestRate;
        private DevExpress.XtraLayout.LayoutControlItem LCI_InterestRate;
        private BarButtonItem BBI_InvoiceDiscount;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup RPG_Tools;
        private BarButtonItem BBI_Salesman;
        private DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider dxErrorProvider1;
        private BarButtonItem BBI_SumSameProducts;
        private BarButtonItem BBI_CountingStock;
        private BarButtonItem BBI_LoyaltyCardInput;
        private DevExpress.XtraEditors.LabelControl lbl_InvoicePaidLoyaltySum;
        private DevExpress.XtraEditors.LabelControl lbl_InvoicePaidLoyaltySumTxt;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem LCI_LoyaltySumTxt;
        private DevExpress.XtraLayout.LayoutControlItem LCI_LoyaltyEarn;
        private DevExpress.XtraEditors.TextEdit txt_LoyaltyEarn;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup RPG_Export;
        private BarButtonItem bBI_CampaignApply;
        private BarButtonItem bBI_CampaignLog;
        private GridColumn colDiscountCampaign;
        private GridColumn colDiscountCampaignLoc;
        private BarButtonItem BBI_PromoCodeCampaign;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup RPG_Campaign;
        private BarButtonItem bBI_CampaignDelete;
        private BarButtonItem BBI_Previous;
        private BarButtonItem BBI_Next;
        private DevExpress.XtraEditors.DateEdit DeliveryDateDateEdit;
        private DevExpress.XtraLayout.LayoutControlItem ItemForDeliveryDate;
        private BarSubItem BSI_RelatedInvoices;
    }
}
