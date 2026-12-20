namespace Foxoft
{
    partial class FormSalesBonusPlanList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormSalesBonusPlanList));
            ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            btnNew = new DevExpress.XtraBars.BarButtonItem();
            btnEdit = new DevExpress.XtraBars.BarButtonItem();
            btnDelete = new DevExpress.XtraBars.BarButtonItem();
            btnRefresh = new DevExpress.XtraBars.BarButtonItem();
            ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            gridControl1 = new MyGridControl();
            gridView1 = new MyGridView();
            colPlanName = new DevExpress.XtraGrid.Columns.GridColumn();
            colCalcMethod = new DevExpress.XtraGrid.Columns.GridColumn();
            colTriggerType = new DevExpress.XtraGrid.Columns.GridColumn();
            colPeriodType = new DevExpress.XtraGrid.Columns.GridColumn();
            colRate = new DevExpress.XtraGrid.Columns.GridColumn();
            colFixedAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            colIsActive = new DevExpress.XtraGrid.Columns.GridColumn();
            colAssignmentCount = new DevExpress.XtraGrid.Columns.GridColumn();
            colDescription = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)ribbon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            SuspendLayout();
            // 
            // ribbon
            // 
            ribbon.ExpandCollapseItem.Id = 0;
            ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbon.ExpandCollapseItem, btnNew, btnEdit, btnDelete, btnRefresh });
            ribbon.Location = new Point(0, 0);
            ribbon.MaxItemId = 6;
            ribbon.Name = "ribbon";
            ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPage1 });
            ribbon.Size = new Size(1100, 158);
            // 
            // btnNew
            // 
            btnNew.Caption = Properties.Resources.Common_New;
            btnNew.Id = 1;
            btnNew.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnNew.ImageOptions.SvgImage");
            btnNew.Name = "btnNew";
            // 
            // btnEdit
            // 
            btnEdit.Caption = Properties.Resources.Common_Edit;
            btnEdit.Id = 2;
            btnEdit.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnEdit.ImageOptions.SvgImage");
            btnEdit.Name = "btnEdit";
            // 
            // btnDelete
            // 
            btnDelete.Caption = Properties.Resources.Common_Delete;
            btnDelete.Id = 3;
            btnDelete.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnDelete.ImageOptions.SvgImage");
            btnDelete.Name = "btnDelete";
            // 
            // btnRefresh
            // 
            btnRefresh.Caption = Properties.Resources.Common_Refresh;
            btnRefresh.Id = 4;
            btnRefresh.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnRefresh.ImageOptions.SvgImage");
            btnRefresh.Name = "btnRefresh";
            // 
            // ribbonPage1
            // 
            ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroup1 });
            ribbonPage1.Name = "ribbonPage1";
            ribbonPage1.Text = Properties.Resources.ERP_ACE_HumanResource;
            // 
            // ribbonPageGroup1
            // 
            ribbonPageGroup1.ItemLinks.Add(btnNew);
            ribbonPageGroup1.ItemLinks.Add(btnEdit);
            ribbonPageGroup1.ItemLinks.Add(btnDelete);
            ribbonPageGroup1.ItemLinks.Add(btnRefresh);
            ribbonPageGroup1.Name = "ribbonPageGroup1";
            ribbonPageGroup1.Text = Properties.Resources.Form_SalesBonusPlanList_Caption;
            // 
            // gridControl1
            // 
            gridControl1.Dock = DockStyle.Fill;
            gridControl1.Location = new Point(0, 158);
            gridControl1.MainView = gridView1;
            gridControl1.MenuManager = ribbon;
            gridControl1.Name = "gridControl1";
            gridControl1.Size = new Size(1100, 542);
            gridControl1.TabIndex = 1;
            gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colPlanName, colCalcMethod, colTriggerType, colPeriodType, colRate, colFixedAmount, colIsActive, colAssignmentCount, colDescription });
            gridView1.GridControl = gridControl1;
            gridView1.Name = "gridView1";
            gridView1.OptionsBehavior.Editable = false;
            gridView1.OptionsView.ColumnAutoWidth = false;
            gridView1.OptionsView.ShowAutoFilterRow = true;
            gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // colPlanName
            // 
            colPlanName.Caption = Properties.Resources.Entity_SalesBonusPlan_PlanName;
            colPlanName.FieldName = "PlanName";
            colPlanName.Name = "colPlanName";
            colPlanName.Visible = true;
            colPlanName.VisibleIndex = 0;
            colPlanName.Width = 200;
            // 
            // colCalcMethod
            // 
            colCalcMethod.Caption = Properties.Resources.Entity_SalesBonusPlan_CalcMethod;
            colCalcMethod.FieldName = "CalcMethodText";
            colCalcMethod.Name = "colCalcMethod";
            colCalcMethod.Visible = true;
            colCalcMethod.VisibleIndex = 1;
            colCalcMethod.Width = 220;
            // 
            // colTriggerType
            // 
            colTriggerType.Caption = Properties.Resources.Entity_SalesBonusPlan_TriggerType;
            colTriggerType.FieldName = "TriggerTypeText";
            colTriggerType.Name = "colTriggerType";
            colTriggerType.Visible = true;
            colTriggerType.VisibleIndex = 2;
            colTriggerType.Width = 180;
            // 
            // colPeriodType
            // 
            colPeriodType.Caption = Properties.Resources.Entity_SalesBonusPlan_PeriodType;
            colPeriodType.FieldName = "PeriodTypeText";
            colPeriodType.Name = "colPeriodType";
            colPeriodType.Visible = true;
            colPeriodType.VisibleIndex = 3;
            colPeriodType.Width = 90;
            // 
            // colRate
            // 
            colRate.Caption = Properties.Resources.Entity_SalesBonusPlan_Rate;
            colRate.DisplayFormat.FormatString = "n4";
            colRate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colRate.FieldName = "Rate";
            colRate.Name = "colRate";
            colRate.Visible = true;
            colRate.VisibleIndex = 4;
            colRate.Width = 90;
            // 
            // colFixedAmount
            // 
            colFixedAmount.Caption = Properties.Resources.Entity_SalesBonusPlan_FixedAmount;
            colFixedAmount.DisplayFormat.FormatString = "n2";
            colFixedAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colFixedAmount.FieldName = "FixedAmount";
            colFixedAmount.Name = "colFixedAmount";
            colFixedAmount.Visible = true;
            colFixedAmount.VisibleIndex = 5;
            colFixedAmount.Width = 90;
            // 
            // colIsActive
            // 
            colIsActive.Caption = Properties.Resources.Entity_SalesBonusPlan_IsActive;
            colIsActive.FieldName = "IsActive";
            colIsActive.Name = "colIsActive";
            colIsActive.Visible = true;
            colIsActive.VisibleIndex = 6;
            colIsActive.Width = 60;
            // 
            // colAssignmentCount
            // 
            colAssignmentCount.Caption = Properties.Resources.Form_SalesBonusPlanList_AssignmentCount;
            colAssignmentCount.FieldName = "AssignmentCount";
            colAssignmentCount.Name = "colAssignmentCount";
            colAssignmentCount.Visible = true;
            colAssignmentCount.VisibleIndex = 7;
            colAssignmentCount.Width = 110;
            // 
            // colDescription
            // 
            colDescription.Caption = Properties.Resources.Entity_SalesBonusPlan_Description;
            colDescription.FieldName = "Description";
            colDescription.Name = "colDescription";
            colDescription.Visible = true;
            colDescription.VisibleIndex = 8;
            colDescription.Width = 250;
            // 
            // FormSalesBonusPlanList
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 700);
            Controls.Add(gridControl1);
            Controls.Add(ribbon);
            Name = "FormSalesBonusPlanList";
            Ribbon = ribbon;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sales Bonus Plans";
            ((System.ComponentModel.ISupportInitialize)ribbon).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraBars.BarButtonItem btnNew;
        private DevExpress.XtraBars.BarButtonItem btnEdit;
        private DevExpress.XtraBars.BarButtonItem btnDelete;
        private DevExpress.XtraBars.BarButtonItem btnRefresh;
        private DevExpress.XtraBars.BarButtonItem btnClose;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private MyGridControl gridControl1;
        private MyGridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn colPlanName;
        private DevExpress.XtraGrid.Columns.GridColumn colCalcMethod;
        private DevExpress.XtraGrid.Columns.GridColumn colTriggerType;
        private DevExpress.XtraGrid.Columns.GridColumn colPeriodType;
        private DevExpress.XtraGrid.Columns.GridColumn colRate;
        private DevExpress.XtraGrid.Columns.GridColumn colFixedAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colIsActive;
        private DevExpress.XtraGrid.Columns.GridColumn colAssignmentCount;
        private DevExpress.XtraGrid.Columns.GridColumn colDescription;
    }
}
