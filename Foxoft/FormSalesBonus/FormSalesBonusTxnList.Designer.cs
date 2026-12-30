using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;

namespace Foxoft
{
    partial class FormSalesBonusTxnList
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormSalesBonusTxnList));
            ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            btnRefresh = new DevExpress.XtraBars.BarButtonItem();
            btnCalculate = new DevExpress.XtraBars.BarButtonItem();
            btnAdjustment = new DevExpress.XtraBars.BarButtonItem();
            btnDelete = new DevExpress.XtraBars.BarButtonItem();
            btnDetails = new DevExpress.XtraBars.BarButtonItem();
            bBI_gridOptions = new DevExpress.XtraBars.BarButtonItem();
            ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            layoutFilter = new DevExpress.XtraLayout.LayoutControl();
            dtFrom = new DevExpress.XtraEditors.DateEdit();
            dtTo = new DevExpress.XtraEditors.DateEdit();
            btnSalesPerson = new DevExpress.XtraEditors.ButtonEdit();
            lkpPlan = new DevExpress.XtraEditors.LookUpEdit();
            chkOnlyPending = new DevExpress.XtraEditors.CheckEdit();
            filterRoot = new DevExpress.XtraLayout.LayoutControlGroup();
            layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
            gridItem = new LayoutControlItem();
            gridControl1 = new MyGridControl();
            gridView1 = new MyGridView();
            colDocumentDate = new DevExpress.XtraGrid.Columns.GridColumn();
            colTxnType = new DevExpress.XtraGrid.Columns.GridColumn();
            colSalesPersonCode = new DevExpress.XtraGrid.Columns.GridColumn();
            colSalesPersonName = new DevExpress.XtraGrid.Columns.GridColumn();
            colPlanName = new DevExpress.XtraGrid.Columns.GridColumn();
            colPeriod = new DevExpress.XtraGrid.Columns.GridColumn();
            colBaseAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            colRate = new DevExpress.XtraGrid.Columns.GridColumn();
            colAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            colInvoice = new DevExpress.XtraGrid.Columns.GridColumn();
            colPayment = new DevExpress.XtraGrid.Columns.GridColumn();
            colPayrollStatus = new DevExpress.XtraGrid.Columns.GridColumn();
            colNote = new DevExpress.XtraGrid.Columns.GridColumn();
            colCreatedUserName = new DevExpress.XtraGrid.Columns.GridColumn();
            colCreatedDate = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)ribbon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutFilter).BeginInit();
            layoutFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtFrom.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtFrom.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtTo.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtTo.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnSalesPerson.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lkpPlan.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chkOnlyPending.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)filterRoot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridItem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            SuspendLayout();
            // 
            // ribbon
            // 
            ribbon.ExpandCollapseItem.Id = 0;
            ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbon.ExpandCollapseItem, btnRefresh, btnCalculate, btnAdjustment, btnDelete, btnDetails, bBI_gridOptions });
            ribbon.Location = new Point(0, 0);
            ribbon.MaxItemId = 8;
            ribbon.Name = "ribbon";
            ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPage1 });
            ribbon.Size = new Size(1200, 158);
            // 
            // btnRefresh
            // 
            btnRefresh.Caption = Properties.Resources.Common_Refresh;
            btnRefresh.Id = 1;
            btnRefresh.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnRefresh.ImageOptions.SvgImage");
            btnRefresh.Name = "btnRefresh";
            // 
            // btnCalculate
            // 
            btnCalculate.Caption = Properties.Resources.Form_SalesBonusTxnList_Calculate;
            btnCalculate.Id = 2;
            btnCalculate.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnCalculate.ImageOptions.SvgImage");
            btnCalculate.Name = "btnCalculate";
            // 
            // btnAdjustment
            // 
            btnAdjustment.Caption = Properties.Resources.Form_SalesBonusTxnList_Adjustment;
            btnAdjustment.Id = 3;
            btnAdjustment.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnAdjustment.ImageOptions.SvgImage");
            btnAdjustment.Name = "btnAdjustment";
            // 
            // btnDelete
            // 
            btnDelete.Caption = Properties.Resources.Common_Delete;
            btnDelete.Id = 6;
            btnDelete.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnDelete.ImageOptions.SvgImage");
            btnDelete.Name = "btnDelete";
            btnDelete.ItemClick += BtnDelete_ItemClick;
            // 
            // btnDetails
            // 
            btnDetails.Caption = Properties.Resources.Form_SalesBonusTxnList_Details;
            btnDetails.Id = 4;
            btnDetails.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnDetails.ImageOptions.SvgImage");
            btnDetails.Name = "btnDetails";
            // 
            // bBI_gridOptions
            // 
            bBI_gridOptions.Caption = Properties.Resources.Common_GridDesign;
            bBI_gridOptions.Id = 7;
            bBI_gridOptions.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bBI_gridOptions.ImageOptions.SvgImage");
            bBI_gridOptions.Name = "bBI_gridOptions";
            bBI_gridOptions.ItemClick += bBI_gridOptions_ItemClick;
            // 
            // ribbonPage1
            // 
            ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroup1 });
            ribbonPage1.Name = "ribbonPage1";
            ribbonPage1.Text = Properties.Resources.ERP_ACE_HumanResource;
            // 
            // ribbonPageGroup1
            // 
            ribbonPageGroup1.ItemLinks.Add(btnRefresh);
            ribbonPageGroup1.ItemLinks.Add(btnCalculate);
            ribbonPageGroup1.ItemLinks.Add(btnAdjustment);
            ribbonPageGroup1.ItemLinks.Add(btnDetails);
            ribbonPageGroup1.ItemLinks.Add(btnDelete);
            ribbonPageGroup1.ItemLinks.Add(bBI_gridOptions);
            ribbonPageGroup1.Name = "ribbonPageGroup1";
            ribbonPageGroup1.Text = Properties.Resources.Form_SalesBonusTxnList_Caption;
            // 
            // layoutFilter
            // 
            layoutFilter.Controls.Add(dtFrom);
            layoutFilter.Controls.Add(dtTo);
            layoutFilter.Controls.Add(btnSalesPerson);
            layoutFilter.Controls.Add(lkpPlan);
            layoutFilter.Controls.Add(chkOnlyPending);
            layoutFilter.Controls.Add(gridControl1);
            layoutFilter.Dock = DockStyle.Fill;
            layoutFilter.Location = new Point(0, 158);
            layoutFilter.Name = "layoutFilter";
            layoutFilter.Root = filterRoot;
            layoutFilter.Size = new Size(1200, 562);
            layoutFilter.TabIndex = 3;
            // 
            // dtFrom
            // 
            dtFrom.Name = "dtFrom";
            dtFrom.MinimumSize = new Size(80, 0);
            dtFrom.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtFrom.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtFrom.StyleController = layoutFilter;
            dtFrom.TabIndex = 4;
            // 
            // dtTo
            // 
            dtTo.Name = "dtTo";
            dtTo.MinimumSize = new Size(80, 0);
            dtTo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtTo.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtTo.StyleController = layoutFilter;
            dtTo.TabIndex = 5;
            // 
            // btnSalesPerson
            // 
            btnSalesPerson.Name = "btnSalesPerson";
            btnSalesPerson.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(), new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete) });
            btnSalesPerson.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            btnSalesPerson.StyleController = layoutFilter;
            btnSalesPerson.TabIndex = 6;
            // 
            // lkpPlan
            // 
            lkpPlan.Name = "lkpPlan";
            lkpPlan.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            lkpPlan.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete) });
            lkpPlan.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("PlanName", "") });
            lkpPlan.Properties.DisplayMember = "PlanName";
            lkpPlan.Properties.NullText = "";
            lkpPlan.Properties.ShowHeader = false;
            lkpPlan.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            lkpPlan.Properties.ValueMember = "SalesBonusPlanId";
            lkpPlan.StyleController = layoutFilter;
            lkpPlan.TabIndex = 7;
            // 
            // chkOnlyPending
            // 
            chkOnlyPending.Name = "chkOnlyPending";
            chkOnlyPending.Properties.Appearance.Options.UseTextOptions = true;
            chkOnlyPending.Properties.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            chkOnlyPending.Properties.AutoHeight = false;
            chkOnlyPending.Properties.Caption = Properties.Resources.Form_SalesBonusTxnList_OnlyPending;
            chkOnlyPending.StyleController = layoutFilter;
            chkOnlyPending.TabIndex = 8;
            // 
            // filterRoot
            // 
            filterRoot.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            filterRoot.GroupBordersVisible = false;
            filterRoot.LayoutMode = LayoutMode.Table;
            filterRoot.Name = "filterRoot";
            filterRoot.OptionsTableLayoutGroup.ColumnDefinitions.Clear();
            filterRoot.OptionsTableLayoutGroup.ColumnDefinitions.AddRange(new ColumnDefinition[]
            {
                new ColumnDefinition { SizeType = SizeType.Percent, Width = 35 },
                new ColumnDefinition { SizeType = SizeType.Percent, Width = 35 },
                new ColumnDefinition { SizeType = SizeType.Percent, Width = 30 }
            });
            filterRoot.OptionsTableLayoutGroup.RowDefinitions.Clear();
            filterRoot.OptionsTableLayoutGroup.RowDefinitions.AddRange(new RowDefinition[]
            {
                new RowDefinition { SizeType = SizeType.AutoSize },
                new RowDefinition { SizeType = SizeType.AutoSize },
                new RowDefinition { SizeType = SizeType.Percent, Height = 100 }
            });
            filterRoot.Items.AddRange(new BaseLayoutItem[] { layoutControlItem1, layoutControlItem2, layoutControlItem3, layoutControlItem4, layoutControlItem5, gridItem });
            // 
            // layoutControlItem1
            // 
            layoutControlItem1.Control = dtFrom;
            layoutControlItem1.Name = "layoutControlItem1";
            layoutControlItem1.Text = Properties.Resources.Form_SalesBonusTxnList_DateFrom;
            // 
            // layoutControlItem2
            // 
            layoutControlItem2.Control = dtTo;
            layoutControlItem2.Name = "layoutControlItem2";
            layoutControlItem2.OptionsTableLayoutItem.ColumnIndex = 1;
            layoutControlItem2.Spacing = new DevExpress.XtraLayout.Utils.Padding(6, 0, 0, 0);
            layoutControlItem2.Text = Properties.Resources.Form_SalesBonusTxnList_DateTo;
            // 
            // layoutControlItem3
            // 
            layoutControlItem3.Control = btnSalesPerson;
            layoutControlItem3.Name = "layoutControlItem3";
            layoutControlItem3.OptionsTableLayoutItem.RowIndex = 1;
            layoutControlItem3.Text = Properties.Resources.Entity_SalesBonusAssignment_SalesPersonCode;
            // 
            // layoutControlItem4
            // 
            layoutControlItem4.Control = lkpPlan;
            layoutControlItem4.Name = "layoutControlItem4";
            layoutControlItem4.OptionsTableLayoutItem.ColumnIndex = 1;
            layoutControlItem4.OptionsTableLayoutItem.RowIndex = 1;
            layoutControlItem4.Spacing = new DevExpress.XtraLayout.Utils.Padding(6, 0, 0, 0);
            layoutControlItem4.Text = Properties.Resources.Entity_SalesBonusAssignment_PlanId;
            // 
            // layoutControlItem5
            // 
            layoutControlItem5.Control = chkOnlyPending;
            layoutControlItem5.Name = "layoutControlItem5";
            layoutControlItem5.SizeConstraintsType = SizeConstraintsType.Custom;
            layoutControlItem5.MinSize = new Size(128, 1);
            layoutControlItem5.OptionsTableLayoutItem.ColumnIndex = 2;
            layoutControlItem5.OptionsTableLayoutItem.RowSpan = 2;
            layoutControlItem5.Spacing = new DevExpress.XtraLayout.Utils.Padding(10, 0, 0, 0);
            layoutControlItem5.TextVisible = false;
            //
            // gridItem
            //
            gridItem.Control = gridControl1;
            gridItem.Name = "gridItem";
            gridItem.OptionsTableLayoutItem.RowIndex = 2;
            gridItem.OptionsTableLayoutItem.ColumnSpan = 3;
            gridItem.Spacing = new DevExpress.XtraLayout.Utils.Padding(0, 0, 6, 0);
            gridItem.TextVisible = false;
            // 
            // gridControl1
            // 
            gridControl1.MainView = gridView1;
            gridControl1.MenuManager = ribbon;
            gridControl1.MinimumSize = new Size(0, 100);
            gridControl1.Name = "gridControl1";
            gridControl1.TabIndex = 9;
            gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colDocumentDate, colTxnType, colSalesPersonCode, colSalesPersonName, colPlanName, colPeriod, colBaseAmount, colRate, colAmount, colInvoice, colPayment, colPayrollStatus, colNote, colCreatedUserName, colCreatedDate });
            gridView1.GridControl = gridControl1;
            gridView1.Name = "gridView1";
            gridView1.OptionsSelection.MultiSelect = true;
            gridView1.OptionsView.ColumnAutoWidth = false;
            gridView1.OptionsView.ShowAutoFilterRow = true;
            gridView1.OptionsView.ShowFooter = true;
            // 
            // colDocumentDate
            // 
            colDocumentDate.Caption = Properties.Resources.Entity_SalesBonusTxn_DocumentDate;
            colDocumentDate.FieldName = "DocumentDate";
            colDocumentDate.Name = "colDocumentDate";
            colDocumentDate.Visible = true;
            colDocumentDate.VisibleIndex = 0;
            colDocumentDate.Width = 90;
            // 
            // colTxnType
            // 
            colTxnType.Caption = Properties.Resources.Entity_SalesBonusTxn_TxnType;
            colTxnType.FieldName = "TxnTypeText";
            colTxnType.Name = "colTxnType";
            colTxnType.Visible = true;
            colTxnType.VisibleIndex = 1;
            colTxnType.Width = 110;
            // 
            // colSalesPersonCode
            // 
            colSalesPersonCode.Caption = Properties.Resources.Entity_SalesBonusAssignment_SalesPersonCode;
            colSalesPersonCode.FieldName = "SalesPersonCode";
            colSalesPersonCode.Name = "colSalesPersonCode";
            colSalesPersonCode.Visible = true;
            colSalesPersonCode.VisibleIndex = 2;
            colSalesPersonCode.Width = 100;
            // 
            // colSalesPersonName
            // 
            colSalesPersonName.Caption = Properties.Resources.Common_EmployeeName;
            colSalesPersonName.FieldName = "SalesPersonName";
            colSalesPersonName.Name = "colSalesPersonName";
            colSalesPersonName.Visible = true;
            colSalesPersonName.VisibleIndex = 3;
            colSalesPersonName.Width = 160;
            // 
            // colPlanName
            // 
            colPlanName.Caption = Properties.Resources.Entity_SalesBonusAssignment_PlanId;
            colPlanName.FieldName = "PlanName";
            colPlanName.Name = "colPlanName";
            colPlanName.Visible = true;
            colPlanName.VisibleIndex = 4;
            colPlanName.Width = 160;
            // 
            // colPeriod
            // 
            colPeriod.Caption = Properties.Resources.Entity_SalesBonusTxn_Period;
            colPeriod.FieldName = "PeriodText";
            colPeriod.Name = "colPeriod";
            colPeriod.Visible = true;
            colPeriod.VisibleIndex = 5;
            colPeriod.Width = 80;
            // 
            // colBaseAmount
            // 
            colBaseAmount.Caption = Properties.Resources.Entity_SalesBonusTxn_BaseAmount;
            colBaseAmount.DisplayFormat.FormatString = "n4";
            colBaseAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colBaseAmount.FieldName = "BaseAmount";
            colBaseAmount.Name = "colBaseAmount";
            colBaseAmount.Visible = true;
            colBaseAmount.VisibleIndex = 6;
            colBaseAmount.Width = 110;
            // 
            // colRate
            // 
            colRate.Caption = Properties.Resources.Entity_SalesBonusTxn_Rate;
            colRate.DisplayFormat.FormatString = "n4";
            colRate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colRate.FieldName = "Rate";
            colRate.Name = "colRate";
            colRate.Visible = true;
            colRate.VisibleIndex = 7;
            colRate.Width = 80;
            // 
            // colAmount
            // 
            colAmount.Caption = Properties.Resources.Entity_SalesBonusTxn_Amount;
            colAmount.DisplayFormat.FormatString = "n4";
            colAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colAmount.FieldName = "Amount";
            colAmount.Name = "colAmount";
            colAmount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] { new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Amount", "{0:n4}") });
            colAmount.Visible = true;
            colAmount.VisibleIndex = 8;
            colAmount.Width = 110;
            // 
            // colInvoice
            // 
            colInvoice.Caption = Properties.Resources.Entity_SalesBonusTxn_InvoiceDocumentNumber;
            colInvoice.FieldName = "InvoiceDocumentNumber";
            colInvoice.Name = "colInvoice";
            colInvoice.Visible = true;
            colInvoice.VisibleIndex = 9;
            colInvoice.Width = 110;
            // 
            // colPayment
            // 
            colPayment.Caption = Properties.Resources.Entity_SalesBonusTxn_PaymentDocumentNumber;
            colPayment.FieldName = "PaymentDocumentNumber";
            colPayment.Name = "colPayment";
            colPayment.Visible = true;
            colPayment.VisibleIndex = 10;
            colPayment.Width = 110;
            // 
            // colPayrollStatus
            // 
            colPayrollStatus.Caption = Properties.Resources.Entity_SalesBonusTxn_PayrollStatus;
            colPayrollStatus.FieldName = "PayrollStatusText";
            colPayrollStatus.Name = "colPayrollStatus";
            colPayrollStatus.Visible = true;
            colPayrollStatus.VisibleIndex = 11;
            colPayrollStatus.Width = 150;
            // 
            // colNote
            // 
            colNote.Caption = Properties.Resources.Entity_SalesBonusTxn_Note;
            colNote.FieldName = "Note";
            colNote.Name = "colNote";
            colNote.Visible = true;
            colNote.VisibleIndex = 12;
            colNote.Width = 200;
            // 
            // colCreatedUserName
            // 
            colCreatedUserName.Caption = Properties.Resources.Entity_Base_CreatedUserName;
            colCreatedUserName.FieldName = "CreatedUserName";
            colCreatedUserName.Name = "colCreatedUserName";
            colCreatedUserName.Visible = true;
            colCreatedUserName.VisibleIndex = 13;
            colCreatedUserName.Width = 100;
            // 
            // colCreatedDate
            // 
            colCreatedDate.Caption = Properties.Resources.Entity_Base_CreatedDate;
            colCreatedDate.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            colCreatedDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colCreatedDate.FieldName = "CreatedDate";
            colCreatedDate.Name = "colCreatedDate";
            colCreatedDate.Visible = true;
            colCreatedDate.VisibleIndex = 14;
            colCreatedDate.Width = 120;
            // 
            // FormSalesBonusTxnList
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 720);
            Controls.Add(layoutFilter);
            Controls.Add(ribbon);
            Name = "FormSalesBonusTxnList";
            Ribbon = ribbon;
            StartPosition = FormStartPosition.CenterScreen;
            Text = Properties.Resources.Form_SalesBonusTxnList_Caption;
            ((System.ComponentModel.ISupportInitialize)ribbon).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutFilter).EndInit();
            layoutFilter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtFrom.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtFrom.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtTo.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtTo.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnSalesPerson.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lkpPlan.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)chkOnlyPending.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)filterRoot).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem3).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem4).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem5).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridItem).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraBars.BarButtonItem btnRefresh;
        private DevExpress.XtraBars.BarButtonItem btnCalculate;
        private DevExpress.XtraBars.BarButtonItem btnAdjustment;
        private DevExpress.XtraBars.BarButtonItem btnDelete;
        private DevExpress.XtraBars.BarButtonItem btnDetails;
        private DevExpress.XtraBars.BarButtonItem bBI_gridOptions;
        private DevExpress.XtraBars.BarButtonItem btnClose;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraLayout.LayoutControl layoutFilter;
        private DevExpress.XtraEditors.DateEdit dtFrom;
        private DevExpress.XtraEditors.DateEdit dtTo;
        private DevExpress.XtraEditors.ButtonEdit btnSalesPerson;
        private DevExpress.XtraEditors.LookUpEdit lkpPlan;
        private DevExpress.XtraEditors.CheckEdit chkOnlyPending;
        private MyGridControl gridControl1;
        private MyGridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn colDocumentDate;
        private DevExpress.XtraGrid.Columns.GridColumn colTxnType;
        private DevExpress.XtraGrid.Columns.GridColumn colSalesPersonCode;
        private DevExpress.XtraGrid.Columns.GridColumn colSalesPersonName;
        private DevExpress.XtraGrid.Columns.GridColumn colPlanName;
        private DevExpress.XtraGrid.Columns.GridColumn colPeriod;
        private DevExpress.XtraGrid.Columns.GridColumn colBaseAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colRate;
        private DevExpress.XtraGrid.Columns.GridColumn colAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colInvoice;
        private DevExpress.XtraGrid.Columns.GridColumn colPayment;
        private DevExpress.XtraGrid.Columns.GridColumn colPayrollStatus;
        private DevExpress.XtraGrid.Columns.GridColumn colNote;
        private DevExpress.XtraGrid.Columns.GridColumn colCreatedUserName;
        private DevExpress.XtraGrid.Columns.GridColumn colCreatedDate;
        private DevExpress.XtraLayout.LayoutControlGroup filterRoot;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem5;
        private LayoutControlItem gridItem;
    }
}
