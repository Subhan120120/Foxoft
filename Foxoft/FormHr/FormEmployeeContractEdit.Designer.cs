using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using Foxoft.Properties;
using System.ComponentModel;

namespace Foxoft
{
    partial class FormEmployeeContractEdit
    {
        private IContainer components;
        private DXErrorProvider errorProvider;
        private LayoutControl layout;
        private ButtonEdit btnEmployee;
        private TextEdit txtEmployeeName;
        private TextEdit txtContractNumber;
        private LookUpEdit lkpType;
        private DateEdit dtStart;
        private DateEdit dtEnd;
        private LabelControl lblValidation;
        private SimpleButton btnAddAddendum;
        private SimpleButton btnEditAddendum;
        private SimpleButton btnDeleteAddendum;
        private MyGridControl gridAddenda;
        private SimpleButton btnSave;
        private SimpleButton btnCancel;
        private MyGridView viewAddenda;
        private LayoutControlGroup root;
        private LayoutControlGroup addendaGroup;
        private LayoutControlGroup footerGroup;
        private EmptySpaceItem addendaSpacer;
        private EmptySpaceItem footerSpacer;
        private LayoutControlItem employeeItem;
        private LayoutControlItem employeeNameItem;
        private LayoutControlItem numberItem;
        private LayoutControlItem typeItem;
        private LayoutControlItem startItem;
        private LayoutControlItem endItem;
        private LayoutControlItem validationItem;
        private LayoutControlItem addItem;
        private LayoutControlItem editItem;
        private LayoutControlItem deleteItem;
        private LayoutControlItem gridItem;
        private LayoutControlItem saveItem;
        private LayoutControlItem cancelItem;
        private GridColumn colAddendumNumber;
        private GridColumn colStartDate;
        private GridColumn colEndDate;
        private GridColumn colBaseSalary;
        private GridColumn colCurrencyCode;
        private GridColumn colDescription;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();
            errorProvider = new DXErrorProvider(components);
            layout = new LayoutControl();
            btnEmployee = new ButtonEdit();
            txtEmployeeName = new TextEdit();
            txtContractNumber = new TextEdit();
            lkpType = new LookUpEdit();
            dtStart = new DateEdit();
            dtEnd = new DateEdit();
            lblValidation = new LabelControl();
            btnAddAddendum = new SimpleButton();
            btnEditAddendum = new SimpleButton();
            btnDeleteAddendum = new SimpleButton();
            gridAddenda = new MyGridControl();
            btnSave = new SimpleButton();
            btnCancel = new SimpleButton();
            viewAddenda = new MyGridView();
            root = new LayoutControlGroup();
            addendaGroup = new LayoutControlGroup();
            footerGroup = new LayoutControlGroup();
            addendaSpacer = new EmptySpaceItem();
            footerSpacer = new EmptySpaceItem();
            employeeItem = new LayoutControlItem();
            employeeNameItem = new LayoutControlItem();
            numberItem = new LayoutControlItem();
            typeItem = new LayoutControlItem();
            startItem = new LayoutControlItem();
            endItem = new LayoutControlItem();
            validationItem = new LayoutControlItem();
            addItem = new LayoutControlItem();
            editItem = new LayoutControlItem();
            deleteItem = new LayoutControlItem();
            gridItem = new LayoutControlItem();
            saveItem = new LayoutControlItem();
            cancelItem = new LayoutControlItem();
            colAddendumNumber = new GridColumn();
            colStartDate = new GridColumn();
            colEndDate = new GridColumn();
            colBaseSalary = new GridColumn();
            colCurrencyCode = new GridColumn();
            colDescription = new GridColumn();

            ((ISupportInitialize)layout).BeginInit();
            ((ISupportInitialize)btnEmployee.Properties).BeginInit();
            ((ISupportInitialize)txtEmployeeName.Properties).BeginInit();
            ((ISupportInitialize)txtContractNumber.Properties).BeginInit();
            ((ISupportInitialize)lkpType.Properties).BeginInit();
            ((ISupportInitialize)dtStart.Properties).BeginInit();
            ((ISupportInitialize)dtStart.Properties.CalendarTimeProperties).BeginInit();
            ((ISupportInitialize)dtEnd.Properties).BeginInit();
            ((ISupportInitialize)dtEnd.Properties.CalendarTimeProperties).BeginInit();
            ((ISupportInitialize)gridAddenda).BeginInit();
            ((ISupportInitialize)viewAddenda).BeginInit();
            ((ISupportInitialize)errorProvider).BeginInit();
            ((ISupportInitialize)root).BeginInit();
            ((ISupportInitialize)addendaGroup).BeginInit();
            ((ISupportInitialize)footerGroup).BeginInit();
            ((ISupportInitialize)employeeItem).BeginInit();
            ((ISupportInitialize)employeeNameItem).BeginInit();
            ((ISupportInitialize)numberItem).BeginInit();
            ((ISupportInitialize)typeItem).BeginInit();
            ((ISupportInitialize)startItem).BeginInit();
            ((ISupportInitialize)endItem).BeginInit();
            ((ISupportInitialize)validationItem).BeginInit();
            ((ISupportInitialize)addItem).BeginInit();
            ((ISupportInitialize)editItem).BeginInit();
            ((ISupportInitialize)deleteItem).BeginInit();
            ((ISupportInitialize)gridItem).BeginInit();
            ((ISupportInitialize)saveItem).BeginInit();
            ((ISupportInitialize)cancelItem).BeginInit();
            layout.SuspendLayout();
            SuspendLayout();

            errorProvider.ContainerControl = this;
            layout.Name = "layout";
            layout.Dock = DockStyle.Fill;
            layout.Root = root;
            layout.Controls.AddRange(new Control[]
            {
                btnEmployee, txtEmployeeName, txtContractNumber, lkpType, dtStart, dtEnd, lblValidation,
                btnAddAddendum, btnEditAddendum, btnDeleteAddendum, gridAddenda, btnSave, btnCancel
            });

            btnEmployee.Name = "btnEmployee";
            btnEmployee.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            btnEmployee.Properties.Buttons.AddRange(new EditorButton[] { new EditorButton(ButtonPredefines.Ellipsis) });
            btnEmployee.ButtonClick += BtnEmployee_ButtonClick;
            btnEmployee.EditValueChanged += ContractField_EditValueChanged;

            txtEmployeeName.Name = "txtEmployeeName";
            txtEmployeeName.Properties.ReadOnly = true;
            txtEmployeeName.TabStop = false;

            txtContractNumber.Name = "txtContractNumber";
            txtContractNumber.EditValueChanged += ContractField_EditValueChanged;

            lkpType.Name = "lkpType";
            lkpType.Properties.Buttons.AddRange(new EditorButton[] { new EditorButton(ButtonPredefines.Combo) });
            lkpType.Properties.Columns.AddRange(new LookUpColumnInfo[]
            {
                new LookUpColumnInfo("TypeCode", Resources.Entity_DcEmploymentType_TypeCode),
                new LookUpColumnInfo("TypeName", Resources.Entity_DcEmploymentType_TypeName)
            });
            lkpType.Properties.DisplayMember = "TypeName";
            lkpType.Properties.ValueMember = "Id";
            lkpType.Properties.NullText = "";
            lkpType.Properties.TextEditStyle = TextEditStyles.Standard;
            lkpType.Properties.SearchMode = SearchMode.AutoFilter;
            lkpType.EditValueChanged += ContractField_EditValueChanged;

            dtStart.Name = "dtStart";
            dtStart.Properties.AllowNullInput = DefaultBoolean.True;
            dtStart.Properties.Buttons.AddRange(new EditorButton[] { new EditorButton(ButtonPredefines.Combo) });
            dtStart.Properties.CalendarTimeProperties.Buttons.AddRange(new EditorButton[] { new EditorButton(ButtonPredefines.Combo) });
            dtStart.EditValueChanged += ContractField_EditValueChanged;

            dtEnd.Name = "dtEnd";
            dtEnd.Properties.AllowNullInput = DefaultBoolean.True;
            dtEnd.Properties.Buttons.AddRange(new EditorButton[] { new EditorButton(ButtonPredefines.Combo) });
            dtEnd.Properties.CalendarTimeProperties.Buttons.AddRange(new EditorButton[] { new EditorButton(ButtonPredefines.Combo) });
            dtEnd.EditValueChanged += ContractField_EditValueChanged;

            lblValidation.Name = "lblValidation";
            lblValidation.AutoSizeMode = LabelAutoSizeMode.Vertical;
            lblValidation.Appearance.ForeColor = DXSkinColors.ForeColors.Critical;
            lblValidation.Appearance.Options.UseForeColor = true;
            lblValidation.Text = "";

            btnAddAddendum.Name = "btnAddAddendum";
            btnAddAddendum.Text = Resources.Form_EmployeeContractList_AddAddendum;
            btnAddAddendum.AutoSize = true;
            btnAddAddendum.MinimumSize = new Size(85, 0);
            btnAddAddendum.Click += BtnAddAddendum_Click;

            btnEditAddendum.Name = "btnEditAddendum";
            btnEditAddendum.Text = Resources.Common_Edit;
            btnEditAddendum.AutoSize = true;
            btnEditAddendum.MinimumSize = new Size(85, 0);
            btnEditAddendum.Enabled = false;
            btnEditAddendum.Click += BtnEditAddendum_Click;

            btnDeleteAddendum.Name = "btnDeleteAddendum";
            btnDeleteAddendum.Text = Resources.Common_Delete;
            btnDeleteAddendum.AutoSize = true;
            btnDeleteAddendum.MinimumSize = new Size(85, 0);
            btnDeleteAddendum.Enabled = false;
            btnDeleteAddendum.Click += BtnDeleteAddendum_Click;

            btnSave.Name = "btnSave";
            btnSave.Text = Resources.Common_Save;
            btnSave.AutoSize = true;
            btnSave.MinimumSize = new Size(100, 0);
            btnSave.Click += BtnSave_Click;

            btnCancel.Name = "btnCancel";
            btnCancel.Text = Resources.Common_Cancel;
            btnCancel.AutoSize = true;
            btnCancel.MinimumSize = new Size(100, 0);
            btnCancel.CausesValidation = false;
            btnCancel.DialogResult = DialogResult.Cancel;

            gridAddenda.Name = "gridAddenda";
            gridAddenda.MainView = viewAddenda;
            gridAddenda.ViewCollection.AddRange(new BaseView[] { viewAddenda });
            viewAddenda.Name = "viewAddenda";
            viewAddenda.ViewCaption = Resources.Form_EmployeeContractEdit_SaveFirstToAddAddendum;
            viewAddenda.GridControl = gridAddenda;
            viewAddenda.OptionsBehavior.AutoPopulateColumns = false;
            viewAddenda.OptionsBehavior.Editable = false;
            viewAddenda.OptionsView.ShowGroupPanel = false;
            viewAddenda.Columns.AddRange(new GridColumn[] { colAddendumNumber, colStartDate, colEndDate, colBaseSalary, colCurrencyCode, colDescription });
            viewAddenda.RowClick += ViewAddenda_RowClick;
            viewAddenda.FocusedRowChanged += ViewAddenda_FocusedRowChanged;

            colAddendumNumber.Name = "colAddendumNumber";
            colAddendumNumber.FieldName = "AddendumNumber";
            colAddendumNumber.Caption = Resources.Entity_TrEmployeeContractAddendum_AddendumNumber;
            colAddendumNumber.Visible = true;
            colAddendumNumber.VisibleIndex = 0;
            colStartDate.Name = "colStartDate";
            colStartDate.FieldName = "StartDate";
            colStartDate.Caption = Resources.Entity_TrEmployeeContractAddendum_StartDate;
            colStartDate.Visible = true;
            colStartDate.VisibleIndex = 1;
            colEndDate.Name = "colEndDate";
            colEndDate.FieldName = "EndDate";
            colEndDate.Caption = Resources.Entity_TrEmployeeContractAddendum_EndDate;
            colEndDate.Visible = true;
            colEndDate.VisibleIndex = 2;
            colBaseSalary.Name = "colBaseSalary";
            colBaseSalary.FieldName = "BaseSalary";
            colBaseSalary.Caption = Resources.Entity_TrEmployeeContractAddendum_BaseSalary;
            colBaseSalary.Visible = true;
            colBaseSalary.VisibleIndex = 3;
            colCurrencyCode.Name = "colCurrencyCode";
            colCurrencyCode.FieldName = "CurrencyCode";
            colCurrencyCode.Caption = Resources.Entity_TrEmployeeContract_CurrencyCode;
            colCurrencyCode.Visible = true;
            colCurrencyCode.VisibleIndex = 4;
            colDescription.Name = "colDescription";
            colDescription.FieldName = "Description";
            colDescription.Caption = Resources.Entity_TrEmployeeContractAddendum_Description;
            colDescription.Visible = true;
            colDescription.VisibleIndex = 5;
            colDescription.Width = 180;

            root.Name = "root";
            root.LayoutMode = LayoutMode.Table;
            root.OptionsTableLayoutGroup.ColumnDefinitions.Clear();
            root.OptionsTableLayoutGroup.ColumnDefinitions.AddRange(new ColumnDefinition[]
            {
                new ColumnDefinition { SizeType = SizeType.Percent, Width = 50 },
                new ColumnDefinition { SizeType = SizeType.Percent, Width = 50 }
            });
            root.OptionsTableLayoutGroup.RowDefinitions.Clear();
            root.OptionsTableLayoutGroup.RowDefinitions.AddRange(new RowDefinition[]
            {
                new RowDefinition { SizeType = SizeType.AutoSize },
                new RowDefinition { SizeType = SizeType.AutoSize },
                new RowDefinition { SizeType = SizeType.AutoSize },
                new RowDefinition { SizeType = SizeType.AutoSize },
                new RowDefinition { SizeType = SizeType.Percent, Height = 100 },
                new RowDefinition { SizeType = SizeType.AutoSize }
            });
            root.Items.AddRange(new BaseLayoutItem[] { employeeItem, employeeNameItem, numberItem, typeItem, startItem, endItem, validationItem, addendaGroup, footerGroup });
            root.GroupBordersVisible = false;
            root.EnableIndentsWithoutBorders = DefaultBoolean.True;

            addendaGroup.Name = "addendaGroup";
            addendaGroup.LayoutMode = LayoutMode.Table;
            addendaGroup.OptionsTableLayoutGroup.ColumnDefinitions.Clear();
            addendaGroup.OptionsTableLayoutGroup.ColumnDefinitions.AddRange(new ColumnDefinition[]
            {
                new ColumnDefinition { SizeType = SizeType.Absolute, Width = 128 },
                new ColumnDefinition { SizeType = SizeType.Absolute, Width = 92 },
                new ColumnDefinition { SizeType = SizeType.Absolute, Width = 92 },
                new ColumnDefinition { SizeType = SizeType.Percent, Width = 100 }
            });
            addendaGroup.OptionsTableLayoutGroup.RowDefinitions.Clear();
            addendaGroup.OptionsTableLayoutGroup.RowDefinitions.AddRange(new RowDefinition[]
            {
                new RowDefinition { SizeType = SizeType.AutoSize },
                new RowDefinition { SizeType = SizeType.Percent, Height = 100 }
            });
            addendaGroup.Items.AddRange(new BaseLayoutItem[] { addItem, editItem, deleteItem, addendaSpacer, gridItem });
            addendaGroup.Text = Resources.Form_EmployeeContractEdit_AddendaGroup;
            addendaGroup.OptionsTableLayoutItem.RowIndex = 4;
            addendaGroup.OptionsTableLayoutItem.ColumnSpan = 2;

            footerGroup.Name = "footerGroup";
            footerGroup.LayoutMode = LayoutMode.Table;
            footerGroup.OptionsTableLayoutGroup.ColumnDefinitions.Clear();
            footerGroup.OptionsTableLayoutGroup.ColumnDefinitions.AddRange(new ColumnDefinition[]
            {
                new ColumnDefinition { SizeType = SizeType.Percent, Width = 100 },
                new ColumnDefinition { SizeType = SizeType.Absolute, Width = 112 },
                new ColumnDefinition { SizeType = SizeType.Absolute, Width = 112 }
            });
            footerGroup.OptionsTableLayoutGroup.RowDefinitions.Clear();
            footerGroup.OptionsTableLayoutGroup.RowDefinitions.AddRange(new RowDefinition[]
            {
                new RowDefinition { SizeType = SizeType.AutoSize }
            });
            footerGroup.Items.AddRange(new BaseLayoutItem[] { footerSpacer, saveItem, cancelItem });
            footerGroup.GroupBordersVisible = false;
            footerGroup.OptionsTableLayoutItem.RowIndex = 5;
            footerGroup.OptionsTableLayoutItem.ColumnSpan = 2;

            addendaSpacer.Name = "addendaSpacer";
            addendaSpacer.OptionsTableLayoutItem.ColumnIndex = 3;
            footerSpacer.Name = "footerSpacer";

            employeeItem.Name = "employeeItem";
            employeeItem.Control = btnEmployee;
            employeeItem.Text = Resources.Entity_TrEmployeeContract_CurrAccCode + " *";
            employeeItem.TextLocation = Locations.Top;

            employeeNameItem.Name = "employeeNameItem";
            employeeNameItem.Control = txtEmployeeName;
            employeeNameItem.Text = Resources.Common_EmployeeName;
            employeeNameItem.TextLocation = Locations.Top;
            employeeNameItem.OptionsTableLayoutItem.ColumnIndex = 1;

            numberItem.Name = "numberItem";
            numberItem.Control = txtContractNumber;
            numberItem.Text = Resources.Entity_TrEmployeeContract_ContractNumber;
            numberItem.TextLocation = Locations.Top;
            numberItem.OptionsTableLayoutItem.RowIndex = 1;

            typeItem.Name = "typeItem";
            typeItem.Control = lkpType;
            typeItem.Text = Resources.Entity_TrEmployeeContract_EmploymentTypeId + " *";
            typeItem.TextLocation = Locations.Top;
            typeItem.OptionsTableLayoutItem.RowIndex = 1;
            typeItem.OptionsTableLayoutItem.ColumnIndex = 1;

            startItem.Name = "startItem";
            startItem.Control = dtStart;
            startItem.Text = Resources.Entity_TrEmployeeContract_StartDate + " *";
            startItem.TextLocation = Locations.Top;
            startItem.OptionsTableLayoutItem.RowIndex = 2;

            endItem.Name = "endItem";
            endItem.Control = dtEnd;
            endItem.Text = Resources.Entity_TrEmployeeContract_EndDate;
            endItem.TextLocation = Locations.Top;
            endItem.OptionsTableLayoutItem.RowIndex = 2;
            endItem.OptionsTableLayoutItem.ColumnIndex = 1;

            validationItem.Name = "validationItem";
            validationItem.Control = lblValidation;
            validationItem.TextVisible = false;
            validationItem.OptionsTableLayoutItem.RowIndex = 3;
            validationItem.OptionsTableLayoutItem.ColumnSpan = 2;
            validationItem.Visibility = LayoutVisibility.Never;

            addItem.Name = "addItem";
            addItem.Control = btnAddAddendum;
            addItem.TextVisible = false;

            editItem.Name = "editItem";
            editItem.Control = btnEditAddendum;
            editItem.TextVisible = false;
            editItem.OptionsTableLayoutItem.ColumnIndex = 1;

            deleteItem.Name = "deleteItem";
            deleteItem.Control = btnDeleteAddendum;
            deleteItem.TextVisible = false;
            deleteItem.OptionsTableLayoutItem.ColumnIndex = 2;

            gridItem.Name = "gridItem";
            gridItem.Control = gridAddenda;
            gridItem.TextVisible = false;
            gridItem.OptionsTableLayoutItem.RowIndex = 1;
            gridItem.OptionsTableLayoutItem.ColumnSpan = 4;

            saveItem.Name = "saveItem";
            saveItem.Control = btnSave;
            saveItem.TextVisible = false;
            saveItem.OptionsTableLayoutItem.ColumnIndex = 1;

            cancelItem.Name = "cancelItem";
            cancelItem.Control = btnCancel;
            cancelItem.TextVisible = false;
            cancelItem.OptionsTableLayoutItem.ColumnIndex = 2;

            AcceptButton = btnSave;
            CancelButton = btnCancel;
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 510);
            MinimumSize = new Size(620, 460);
            Controls.Add(layout);
            Name = "FormEmployeeContractEdit";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Load += FormEmployeeContractEdit_Load;

            ((ISupportInitialize)btnEmployee.Properties).EndInit();
            ((ISupportInitialize)txtEmployeeName.Properties).EndInit();
            ((ISupportInitialize)txtContractNumber.Properties).EndInit();
            ((ISupportInitialize)lkpType.Properties).EndInit();
            ((ISupportInitialize)dtStart.Properties).EndInit();
            ((ISupportInitialize)dtStart.Properties.CalendarTimeProperties).EndInit();
            ((ISupportInitialize)dtEnd.Properties).EndInit();
            ((ISupportInitialize)dtEnd.Properties.CalendarTimeProperties).EndInit();
            ((ISupportInitialize)gridAddenda).EndInit();
            ((ISupportInitialize)viewAddenda).EndInit();
            ((ISupportInitialize)errorProvider).EndInit();
            ((ISupportInitialize)root).EndInit();
            ((ISupportInitialize)addendaGroup).EndInit();
            ((ISupportInitialize)footerGroup).EndInit();
            ((ISupportInitialize)employeeItem).EndInit();
            ((ISupportInitialize)employeeNameItem).EndInit();
            ((ISupportInitialize)numberItem).EndInit();
            ((ISupportInitialize)typeItem).EndInit();
            ((ISupportInitialize)startItem).EndInit();
            ((ISupportInitialize)endItem).EndInit();
            ((ISupportInitialize)validationItem).EndInit();
            ((ISupportInitialize)addItem).EndInit();
            ((ISupportInitialize)editItem).EndInit();
            ((ISupportInitialize)deleteItem).EndInit();
            ((ISupportInitialize)gridItem).EndInit();
            ((ISupportInitialize)saveItem).EndInit();
            ((ISupportInitialize)cancelItem).EndInit();
            ((ISupportInitialize)layout).EndInit();
            layout.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
