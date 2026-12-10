namespace Foxoft
{
    partial class FormSalesBonusPlanEdit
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
            this.layout = new DevExpress.XtraLayout.LayoutControl();
            this.txtPlanName = new DevExpress.XtraEditors.TextEdit();
            this.txtDescription = new DevExpress.XtraEditors.TextEdit();
            this.lkpCalcMethod = new DevExpress.XtraEditors.LookUpEdit();
            this.lkpTriggerType = new DevExpress.XtraEditors.LookUpEdit();
            this.lkpTierMode = new DevExpress.XtraEditors.LookUpEdit();
            this.lkpPeriodType = new DevExpress.XtraEditors.LookUpEdit();
            this.spinRate = new DevExpress.XtraEditors.SpinEdit();
            this.spinFixedAmount = new DevExpress.XtraEditors.SpinEdit();
            this.spinTargetAmount = new DevExpress.XtraEditors.SpinEdit();
            this.spinTargetMinAchievement = new DevExpress.XtraEditors.SpinEdit();
            this.spinMinBaseAmount = new DevExpress.XtraEditors.SpinEdit();
            this.spinMaxBonusAmount = new DevExpress.XtraEditors.SpinEdit();
            this.txtProcessCodes = new DevExpress.XtraEditors.TextEdit();
            this.chkIsActive = new DevExpress.XtraEditors.CheckEdit();
            this.gridSalesPersons = new MyGridControl();
            this.viewSalesPersons = new MyGridView();
            this.lblTierHint = new DevExpress.XtraEditors.LabelControl();
            this.gridTiers = new MyGridControl();
            this.viewTiers = new MyGridView();
            this.colTierFrom = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTierTo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTierRate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTierFixed = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnAddTier = new DevExpress.XtraEditors.SimpleButton();
            this.btnRemoveTier = new DevExpress.XtraEditors.SimpleButton();
            this.gridProducts = new MyGridControl();
            this.viewProducts = new MyGridView();
            this.colProductCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProductDesc = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProductRate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnAddProduct = new DevExpress.XtraEditors.SimpleButton();
            this.btnRemoveProduct = new DevExpress.XtraEditors.SimpleButton();
            this.gridCategories = new MyGridControl();
            this.viewCategories = new MyGridView();
            this.colCategoryCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCategoryDesc = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCategoryRate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnAddCategory = new DevExpress.XtraEditors.SimpleButton();
            this.btnRemoveCategory = new DevExpress.XtraEditors.SimpleButton();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            this.btnCancel = new DevExpress.XtraEditors.SimpleButton();

            ((System.ComponentModel.ISupportInitialize)(this.layout)).BeginInit();
            this.layout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtPlanName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDescription.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpCalcMethod.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpTriggerType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpTierMode.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpPeriodType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinRate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinFixedAmount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinTargetAmount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinTargetMinAchievement.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinMinBaseAmount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinMaxBonusAmount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtProcessCodes.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSalesPersons)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewSalesPersons)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridTiers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewTiers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridCategories)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewCategories)).BeginInit();
            this.SuspendLayout();

            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            var root = new DevExpress.XtraLayout.LayoutControlGroup { EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True };

            // enum lookups
            this.lkpCalcMethod.Properties.DisplayMember = "Text";
            this.lkpCalcMethod.Properties.ValueMember = "Value";
            this.lkpCalcMethod.Properties.NullText = "";
            this.lkpCalcMethod.Properties.ShowHeader = false;
            this.lkpCalcMethod.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.lkpCalcMethod.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            this.lkpCalcMethod.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Text", "") });
            this.lkpCalcMethod.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;

            this.lkpTriggerType.Properties.DisplayMember = "Text";
            this.lkpTriggerType.Properties.ValueMember = "Value";
            this.lkpTriggerType.Properties.NullText = "";
            this.lkpTriggerType.Properties.ShowHeader = false;
            this.lkpTriggerType.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.lkpTriggerType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            this.lkpTriggerType.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Text", "") });
            this.lkpTriggerType.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;

            this.lkpTierMode.Properties.DisplayMember = "Text";
            this.lkpTierMode.Properties.ValueMember = "Value";
            this.lkpTierMode.Properties.NullText = "";
            this.lkpTierMode.Properties.ShowHeader = false;
            this.lkpTierMode.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.lkpTierMode.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            this.lkpTierMode.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Text", "") });
            this.lkpTierMode.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;

            this.lkpPeriodType.Properties.DisplayMember = "Text";
            this.lkpPeriodType.Properties.ValueMember = "Value";
            this.lkpPeriodType.Properties.NullText = "";
            this.lkpPeriodType.Properties.ShowHeader = false;
            this.lkpPeriodType.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.lkpPeriodType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            this.lkpPeriodType.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Text", "") });
            this.lkpPeriodType.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;

            // numeric editors
            this.spinRate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spinRate.Properties.DisplayFormat.FormatString = "n4";
            this.spinRate.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spinRate.Properties.EditFormat.FormatString = "n4";
            this.spinRate.Properties.Mask.EditMask = "n4";
            this.spinRate.Properties.MinValue = 0m;
            this.spinRate.Properties.MaxValue = 1000000m;
            this.spinRate.Properties.Increment = 0.5m;

            this.spinFixedAmount.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spinFixedAmount.Properties.DisplayFormat.FormatString = "n2";
            this.spinFixedAmount.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spinFixedAmount.Properties.EditFormat.FormatString = "n2";
            this.spinFixedAmount.Properties.Mask.EditMask = "n2";
            this.spinFixedAmount.Properties.MinValue = -100000000m;
            this.spinFixedAmount.Properties.MaxValue = 100000000m;
            this.spinFixedAmount.Properties.Increment = 1m;

            this.spinTargetAmount.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spinTargetAmount.Properties.DisplayFormat.FormatString = "n2";
            this.spinTargetAmount.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spinTargetAmount.Properties.EditFormat.FormatString = "n2";
            this.spinTargetAmount.Properties.Mask.EditMask = "n2";
            this.spinTargetAmount.Properties.MinValue = 0m;
            this.spinTargetAmount.Properties.MaxValue = 1000000000m;
            this.spinTargetAmount.Properties.Increment = 1m;

            this.spinTargetMinAchievement.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spinTargetMinAchievement.Properties.DisplayFormat.FormatString = "n2";
            this.spinTargetMinAchievement.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spinTargetMinAchievement.Properties.EditFormat.FormatString = "n2";
            this.spinTargetMinAchievement.Properties.Mask.EditMask = "n2";
            this.spinTargetMinAchievement.Properties.MinValue = 0m;
            this.spinTargetMinAchievement.Properties.MaxValue = 1000m;
            this.spinTargetMinAchievement.Properties.Increment = 1m;

            this.spinMinBaseAmount.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spinMinBaseAmount.Properties.DisplayFormat.FormatString = "n2";
            this.spinMinBaseAmount.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spinMinBaseAmount.Properties.EditFormat.FormatString = "n2";
            this.spinMinBaseAmount.Properties.Mask.EditMask = "n2";
            this.spinMinBaseAmount.Properties.MinValue = 0m;
            this.spinMinBaseAmount.Properties.MaxValue = 1000000000m;
            this.spinMinBaseAmount.Properties.Increment = 1m;

            this.spinMaxBonusAmount.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spinMaxBonusAmount.Properties.DisplayFormat.FormatString = "n2";
            this.spinMaxBonusAmount.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spinMaxBonusAmount.Properties.EditFormat.FormatString = "n2";
            this.spinMaxBonusAmount.Properties.Mask.EditMask = "n2";
            this.spinMaxBonusAmount.Properties.MinValue = 0m;
            this.spinMaxBonusAmount.Properties.MaxValue = 1000000000m;
            this.spinMaxBonusAmount.Properties.Increment = 1m;
            this.spinMaxBonusAmount.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            this.spinMaxBonusAmount.Properties.NullText = "";

            this.chkIsActive.Text = Foxoft.Properties.Resources.Entity_SalesBonusPlan_IsActive;

            this.lblTierHint.Text = Foxoft.Properties.Resources.Form_SalesBonusPlanEdit_TierHint;
            this.lblTierHint.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblTierHint.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;

            // tiers grid
            this.gridTiers.MainView = this.viewTiers;
            this.gridTiers.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.viewTiers });
            this.viewTiers.GridControl = this.gridTiers;
            this.viewTiers.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { this.colTierFrom, this.colTierTo, this.colTierRate, this.colTierFixed });
            this.viewTiers.OptionsBehavior.Editable = true;
            this.viewTiers.OptionsView.ShowGroupPanel = false;
            this.viewTiers.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None;
            this.viewTiers.OptionsView.ColumnAutoWidth = true;

            this.colTierFrom.Caption = Foxoft.Properties.Resources.Entity_SalesBonusPlanTier_FromValue;
            this.colTierFrom.FieldName = "FromValue";
            this.colTierFrom.Name = "colTierFrom";
            this.colTierFrom.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colTierFrom.DisplayFormat.FormatString = "n2";
            this.colTierFrom.Visible = true;
            this.colTierFrom.VisibleIndex = 0;

            this.colTierTo.Caption = Foxoft.Properties.Resources.Entity_SalesBonusPlanTier_ToValue;
            this.colTierTo.FieldName = "ToValue";
            this.colTierTo.Name = "colTierTo";
            this.colTierTo.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colTierTo.DisplayFormat.FormatString = "n2";
            this.colTierTo.Visible = true;
            this.colTierTo.VisibleIndex = 1;

            this.colTierRate.Caption = Foxoft.Properties.Resources.Entity_SalesBonusPlanTier_Rate;
            this.colTierRate.FieldName = "Rate";
            this.colTierRate.Name = "colTierRate";
            this.colTierRate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colTierRate.DisplayFormat.FormatString = "n4";
            this.colTierRate.Visible = true;
            this.colTierRate.VisibleIndex = 2;

            this.colTierFixed.Caption = Foxoft.Properties.Resources.Entity_SalesBonusPlanTier_FixedAmount;
            this.colTierFixed.FieldName = "FixedAmount";
            this.colTierFixed.Name = "colTierFixed";
            this.colTierFixed.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colTierFixed.DisplayFormat.FormatString = "n2";
            this.colTierFixed.Visible = true;
            this.colTierFixed.VisibleIndex = 3;

            this.btnAddTier.Text = Foxoft.Properties.Resources.Common_New;
            this.btnRemoveTier.Text = Foxoft.Properties.Resources.Common_Delete;

            // products grid
            this.gridProducts.MainView = this.viewProducts;
            this.gridProducts.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.viewProducts });
            this.viewProducts.GridControl = this.gridProducts;
            this.viewProducts.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { this.colProductCode, this.colProductDesc, this.colProductRate });
            this.viewProducts.OptionsBehavior.Editable = true;
            this.viewProducts.OptionsView.ShowGroupPanel = false;
            this.viewProducts.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None;
            this.viewProducts.OptionsView.ColumnAutoWidth = true;

            this.colProductCode.Caption = Foxoft.Properties.Resources.Entity_Product_Code;
            this.colProductCode.FieldName = "ProductCode";
            this.colProductCode.Name = "colProductCode";
            this.colProductCode.OptionsColumn.AllowEdit = false;
            this.colProductCode.Visible = true;
            this.colProductCode.VisibleIndex = 0;

            this.colProductDesc.Caption = Foxoft.Properties.Resources.Entity_Product_Desc;
            this.colProductDesc.FieldName = "ProductDesc";
            this.colProductDesc.Name = "colProductDesc";
            this.colProductDesc.OptionsColumn.AllowEdit = false;
            this.colProductDesc.Visible = true;
            this.colProductDesc.VisibleIndex = 1;

            this.colProductRate.Caption = Foxoft.Properties.Resources.Entity_SalesBonusPlan_RateOverride;
            this.colProductRate.FieldName = "RateOverride";
            this.colProductRate.Name = "colProductRate";
            this.colProductRate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colProductRate.DisplayFormat.FormatString = "n4";
            this.colProductRate.Visible = true;
            this.colProductRate.VisibleIndex = 2;

            this.btnAddProduct.Text = Foxoft.Properties.Resources.Common_New;
            this.btnRemoveProduct.Text = Foxoft.Properties.Resources.Common_Delete;

            // categories grid
            this.gridCategories.MainView = this.viewCategories;
            this.gridCategories.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.viewCategories });
            this.viewCategories.GridControl = this.gridCategories;
            this.viewCategories.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { this.colCategoryCode, this.colCategoryDesc, this.colCategoryRate });
            this.viewCategories.OptionsBehavior.Editable = true;
            this.viewCategories.OptionsView.ShowGroupPanel = false;
            this.viewCategories.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None;
            this.viewCategories.OptionsView.ColumnAutoWidth = true;

            this.colCategoryCode.Caption = Foxoft.Properties.Resources.Entity_Hierarchy_Code;
            this.colCategoryCode.FieldName = "HierarchyCode";
            this.colCategoryCode.Name = "colCategoryCode";
            this.colCategoryCode.OptionsColumn.AllowEdit = false;
            this.colCategoryCode.Visible = true;
            this.colCategoryCode.VisibleIndex = 0;

            this.colCategoryDesc.Caption = Foxoft.Properties.Resources.Entity_Hierarchy_Desc;
            this.colCategoryDesc.FieldName = "HierarchyDesc";
            this.colCategoryDesc.Name = "colCategoryDesc";
            this.colCategoryDesc.OptionsColumn.AllowEdit = false;
            this.colCategoryDesc.Visible = true;
            this.colCategoryDesc.VisibleIndex = 1;

            this.colCategoryRate.Caption = Foxoft.Properties.Resources.Entity_SalesBonusPlan_RateOverride;
            this.colCategoryRate.FieldName = "RateOverride";
            this.colCategoryRate.Name = "colCategoryRate";
            this.colCategoryRate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colCategoryRate.DisplayFormat.FormatString = "n4";
            this.colCategoryRate.Visible = true;
            this.colCategoryRate.VisibleIndex = 2;

            this.btnAddCategory.Text = Foxoft.Properties.Resources.Common_New;
            this.btnRemoveCategory.Text = Foxoft.Properties.Resources.Common_Delete;

            this.btnSave.Text = Foxoft.Properties.Resources.Common_Save;
            this.btnCancel.Text = Foxoft.Properties.Resources.Common_Cancel;

            // layout
            this.layout.Root = root;
            this.layout.AddItem(Foxoft.Properties.Resources.Entity_SalesBonusPlan_PlanName, this.txtPlanName);
            this.layout.AddItem(Foxoft.Properties.Resources.Entity_SalesBonusPlan_Description, this.txtDescription);
            this.layout.AddItem(Foxoft.Properties.Resources.Entity_SalesBonusPlan_CalcMethod, this.lkpCalcMethod);
            this.layout.AddItem(Foxoft.Properties.Resources.Entity_SalesBonusPlan_TriggerType, this.lkpTriggerType);
            this.layout.AddItem(Foxoft.Properties.Resources.Entity_SalesBonusPlan_TierMode, this.lkpTierMode);
            this.layout.AddItem(Foxoft.Properties.Resources.Entity_SalesBonusPlan_PeriodType, this.lkpPeriodType);
            this.layout.AddItem(Foxoft.Properties.Resources.Entity_SalesBonusPlan_Rate, this.spinRate);
            this.layout.AddItem(Foxoft.Properties.Resources.Entity_SalesBonusPlan_FixedAmount, this.spinFixedAmount);
            this.layout.AddItem(Foxoft.Properties.Resources.Entity_SalesBonusPlan_TargetAmount, this.spinTargetAmount);
            this.layout.AddItem(Foxoft.Properties.Resources.Entity_SalesBonusPlan_TargetMinAchievementPercent, this.spinTargetMinAchievement);
            this.layout.AddItem(Foxoft.Properties.Resources.Entity_SalesBonusPlan_MinBaseAmount, this.spinMinBaseAmount);
            this.layout.AddItem(Foxoft.Properties.Resources.Entity_SalesBonusPlan_MaxBonusAmount, this.spinMaxBonusAmount);
            this.layout.AddItem(Foxoft.Properties.Resources.Entity_SalesBonusPlan_ProcessCodes, this.txtProcessCodes);
            this.layout.AddItem("", this.chkIsActive).TextVisible = false;

            var tabbed = root.AddTabbedGroup();

            var tabSalesPersons = tabbed.AddTabPage();
            tabSalesPersons.Text = Foxoft.Properties.Resources.Form_SalesBonusPlanEdit_SalesPersonsGroup;
            this.gridSalesPersons.MainView = this.viewSalesPersons;
            this.gridSalesPersons.ViewCollection.Add(this.viewSalesPersons);
            this.viewSalesPersons.OptionsView.ShowGroupPanel = false;
            this.viewSalesPersons.OptionsBehavior.AutoPopulateColumns = false;
            this.viewSalesPersons.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.MouseDown;
            this.viewSalesPersons.ShowingEditor += ViewSalesPersons_ShowingEditor;

            var selectedColumn = this.viewSalesPersons.Columns.AddVisible(nameof(SalesPersonRow.Selected), Foxoft.Properties.Resources.Common_Select);
            selectedColumn.Width = 50;
            var sellerColumn = this.viewSalesPersons.Columns.AddVisible(nameof(SalesPersonRow.SalesPerson), Foxoft.Properties.Resources.Entity_SalesBonusAssignment_SalesPersonCode);
            sellerColumn.OptionsColumn.AllowEdit = false;
            sellerColumn.Width = 230;

            var startEditor = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
            startEditor.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            var endEditor = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
            endEditor.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            endEditor.NullText = "";
            var targetEditor = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            targetEditor.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            targetEditor.NullText = "";
            targetEditor.MinValue = 0m;
            targetEditor.MaxValue = 1000000000m;
            targetEditor.Mask.EditMask = "n2";
            this.gridSalesPersons.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { startEditor, endEditor, targetEditor });

            var startColumn = this.viewSalesPersons.Columns.AddVisible(nameof(SalesPersonRow.StartDate), Foxoft.Properties.Resources.Entity_SalesBonusAssignment_StartDate);
            startColumn.ColumnEdit = startEditor;
            startColumn.Width = 110;
            var endColumn = this.viewSalesPersons.Columns.AddVisible(nameof(SalesPersonRow.EndDate), Foxoft.Properties.Resources.Entity_SalesBonusAssignment_EndDate);
            endColumn.ColumnEdit = endEditor;
            endColumn.Width = 110;
            var targetColumn = this.viewSalesPersons.Columns.AddVisible(nameof(SalesPersonRow.TargetAmount), Foxoft.Properties.Resources.Entity_SalesBonusAssignment_TargetAmount);
            targetColumn.ColumnEdit = targetEditor;
            targetColumn.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            targetColumn.DisplayFormat.FormatString = "n2";
            targetColumn.Width = 170;
            tabSalesPersons.AddItem("", this.gridSalesPersons).TextVisible = false;

            var tabTiers = tabbed.AddTabPage();
            tabTiers.Text = Foxoft.Properties.Resources.Form_SalesBonusPlanEdit_TiersGroup;
            tabTiers.AddItem("", this.lblTierHint).TextVisible = false;
            var tierBtnGroup = tabTiers.AddGroup();
            tierBtnGroup.GroupBordersVisible = false;
            tierBtnGroup.AddItem("", this.btnAddTier).TextVisible = false;
            tierBtnGroup.AddItem("", this.btnRemoveTier).TextVisible = false;
            tabTiers.AddItem("", this.gridTiers).TextVisible = false;

            var tabProducts = tabbed.AddTabPage();
            tabProducts.Text = Foxoft.Properties.Resources.Form_SalesBonusPlanEdit_ProductsGroup;
            var productBtnGroup = tabProducts.AddGroup();
            productBtnGroup.GroupBordersVisible = false;
            productBtnGroup.AddItem("", this.btnAddProduct).TextVisible = false;
            productBtnGroup.AddItem("", this.btnRemoveProduct).TextVisible = false;
            tabProducts.AddItem("", this.gridProducts).TextVisible = false;

            var tabCategories = tabbed.AddTabPage();
            tabCategories.Text = Foxoft.Properties.Resources.Form_SalesBonusPlanEdit_CategoriesGroup;
            var categoryBtnGroup = tabCategories.AddGroup();
            categoryBtnGroup.GroupBordersVisible = false;
            categoryBtnGroup.AddItem("", this.btnAddCategory).TextVisible = false;
            categoryBtnGroup.AddItem("", this.btnRemoveCategory).TextVisible = false;
            tabCategories.AddItem("", this.gridCategories).TextVisible = false;

            var btnGroup = root.AddGroup();
            btnGroup.GroupBordersVisible = false;
            btnGroup.AddItem("", this.btnSave).TextVisible = false;
            btnGroup.AddItem("", this.btnCancel).TextVisible = false;

            this.Controls.Add(this.layout);

            // FormSalesBonusPlanEdit
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 820);
            this.Name = "FormSalesBonusPlanEdit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "";

            ((System.ComponentModel.ISupportInitialize)(this.layout)).EndInit();
            this.layout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtPlanName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDescription.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpCalcMethod.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpTriggerType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpTierMode.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpPeriodType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinRate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinFixedAmount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinTargetAmount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinTargetMinAchievement.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinMinBaseAmount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinMaxBonusAmount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtProcessCodes.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSalesPersons)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewSalesPersons)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridTiers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewTiers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridCategories)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewCategories)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layout;
        private DevExpress.XtraEditors.TextEdit txtPlanName;
        private DevExpress.XtraEditors.TextEdit txtDescription;
        private DevExpress.XtraEditors.LookUpEdit lkpCalcMethod;
        private DevExpress.XtraEditors.LookUpEdit lkpTriggerType;
        private DevExpress.XtraEditors.LookUpEdit lkpTierMode;
        private DevExpress.XtraEditors.LookUpEdit lkpPeriodType;
        private DevExpress.XtraEditors.SpinEdit spinRate;
        private DevExpress.XtraEditors.SpinEdit spinFixedAmount;
        private DevExpress.XtraEditors.SpinEdit spinTargetAmount;
        private DevExpress.XtraEditors.SpinEdit spinTargetMinAchievement;
        private DevExpress.XtraEditors.SpinEdit spinMinBaseAmount;
        private DevExpress.XtraEditors.SpinEdit spinMaxBonusAmount;
        private DevExpress.XtraEditors.TextEdit txtProcessCodes;
        private DevExpress.XtraEditors.CheckEdit chkIsActive;
        private MyGridControl gridSalesPersons;
        private MyGridView viewSalesPersons;
        private DevExpress.XtraEditors.LabelControl lblTierHint;
        private MyGridControl gridTiers;
        private MyGridView viewTiers;
        private DevExpress.XtraGrid.Columns.GridColumn colTierFrom;
        private DevExpress.XtraGrid.Columns.GridColumn colTierTo;
        private DevExpress.XtraGrid.Columns.GridColumn colTierRate;
        private DevExpress.XtraGrid.Columns.GridColumn colTierFixed;
        private DevExpress.XtraEditors.SimpleButton btnAddTier;
        private DevExpress.XtraEditors.SimpleButton btnRemoveTier;
        private MyGridControl gridProducts;
        private MyGridView viewProducts;
        private DevExpress.XtraGrid.Columns.GridColumn colProductCode;
        private DevExpress.XtraGrid.Columns.GridColumn colProductDesc;
        private DevExpress.XtraGrid.Columns.GridColumn colProductRate;
        private DevExpress.XtraEditors.SimpleButton btnAddProduct;
        private DevExpress.XtraEditors.SimpleButton btnRemoveProduct;
        private MyGridControl gridCategories;
        private MyGridView viewCategories;
        private DevExpress.XtraGrid.Columns.GridColumn colCategoryCode;
        private DevExpress.XtraGrid.Columns.GridColumn colCategoryDesc;
        private DevExpress.XtraGrid.Columns.GridColumn colCategoryRate;
        private DevExpress.XtraEditors.SimpleButton btnAddCategory;
        private DevExpress.XtraEditors.SimpleButton btnRemoveCategory;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
    }
}
