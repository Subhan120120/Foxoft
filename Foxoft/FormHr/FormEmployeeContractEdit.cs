using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout.Utils;
using Foxoft.Models;
using Foxoft.Properties;
using Microsoft.EntityFrameworkCore;

namespace Foxoft
{
    public partial class FormEmployeeContractEdit : XtraForm
    {
        private readonly subContext db = new();
        private readonly Guid? id;
        private readonly DcCurrAcc? employee;
        private TrEmployeeContract entity = null!;
        private bool validationRequested;

        public FormEmployeeContractEdit(Guid? contractId, DcCurrAcc? employee = null)
        {
            InitializeComponent();
            id = contractId;
            this.employee = employee;
            btnEmployee.Enabled = employee == null;
            Text = id.HasValue ? Resources.Form_EmployeeContractEdit_Caption_Edit : Resources.Form_EmployeeContractEdit_Caption_New;
            addendaGroup.Enabled = id.HasValue;
            viewAddenda.OptionsView.ShowViewCaption = !id.HasValue;
        }

        private void FormEmployeeContractEdit_Load(object sender, EventArgs e)
        {
            if (id.HasValue)
            {
                var contracts = db.TrEmployeeContracts.Where(x => x.Id == id.Value);
                if (employee != null)
                    contracts = contracts.Where(x => x.CurrAccCode == employee.CurrAccCode);

                var contract = contracts.Include(x => x.DcCurrAcc).SingleOrDefault();
                if (contract == null)
                {
                    XtraMessageBox.Show(this, Resources.Common_NotFound, Resources.Form_EmployeeContractEdit_Caption_Edit);
                    DialogResult = DialogResult.Cancel;
                    return;
                }
                entity = contract;
                SetEmployee(entity.DcCurrAcc);
            }
            else
            {
                entity = new TrEmployeeContract { Id = Guid.NewGuid(), StartDate = DateTime.Today };
                if (employee != null)
                    SetEmployee(employee);
            }

            // An existing contract can still reference a type that has since been deactivated.
            Guid? currentType = id.HasValue ? entity.EmploymentTypeId : null;
            lkpType.Properties.DataSource = db.DcEmploymentTypes.AsNoTracking()
                .Where(x => x.IsActive || x.Id == currentType)
                .OrderBy(x => x.TypeCode)
                .Select(x => new { x.Id, x.TypeCode, x.TypeName })
                .ToList();
            lkpType.EditValue = currentType;
            txtContractNumber.Text = entity.ContractNumber;
            dtStart.EditValue = entity.StartDate;
            dtEnd.EditValue = entity.EndDate;

            if (id.HasValue)
                LoadAddenda();
        }

        private void BtnEmployee_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            using var picker = new FormCurrAccList(new byte[] { 3 }, false, btnEmployee.EditValue as string);
            if (picker.ShowDialog(this) == DialogResult.OK)
                SetEmployee(picker.dcCurrAcc);
        }

        private void SetEmployee(DcCurrAcc employee)
        {
            string name = $"{employee.FirstName} {employee.LastName}".Trim();
            txtEmployeeName.Text = name.Length == 0 ? employee.CurrAccDesc : name;
            btnEmployee.EditValue = employee.CurrAccCode;
        }

        private void LoadAddenda()
        {
            gridAddenda.DataSource = db.TrEmployeeContractAddenda.AsNoTracking()
                .Where(x => x.ContractId == entity.Id)
                .OrderByDescending(x => x.StartDate)
                .ToList();
            UpdateAddendumActions();
        }

        private void UpdateAddendumActions()
        {
            bool selected = viewAddenda.GetFocusedRow() is TrEmployeeContractAddendum;
            btnEditAddendum.Enabled = selected;
            btnDeleteAddendum.Enabled = selected;
        }

        private void ViewAddenda_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            UpdateAddendumActions();
        }

        private void BtnAddAddendum_Click(object sender, EventArgs e)
        {
            using var dialog = new FormEmployeeContractAddendumEdit(entity.Id, null);
            if (dialog.ShowDialog(this) == DialogResult.OK)
                LoadAddenda();
        }

        private void BtnEditAddendum_Click(object sender, EventArgs e)
        {
            if (viewAddenda.GetFocusedRow() is not TrEmployeeContractAddendum addendum)
                return;

            using var dialog = new FormEmployeeContractAddendumEdit(entity.Id, addendum.Id);
            if (dialog.ShowDialog(this) == DialogResult.OK)
                LoadAddenda();
        }

        private void ViewAddenda_RowClick(object sender, RowClickEventArgs e)
        {
            if (e.Button == MouseButtons.Left && e.Clicks == 2 && viewAddenda.IsDataRow(e.RowHandle))
                BtnEditAddendum_Click(sender, e);
        }

        private void BtnDeleteAddendum_Click(object sender, EventArgs e)
        {
            if (viewAddenda.GetFocusedRow() is not TrEmployeeContractAddendum addendum)
                return;

            if (XtraMessageBox.Show(this, Resources.Form_EmployeeContractAddendumList_DeleteConfirm,
                Resources.Common_Confirm, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using var addendumDb = new subContext();
            var row = addendumDb.TrEmployeeContractAddenda.Find(addendum.Id);
            if (row != null)
            {
                addendumDb.TrEmployeeContractAddenda.Remove(row);
                addendumDb.SaveChanges();
            }
            LoadAddenda();
        }

        private void ContractField_EditValueChanged(object sender, EventArgs e)
        {
            if (validationRequested)
                ValidateContract();
        }

        private BaseEdit? ValidateContract()
        {
            errorProvider.ClearErrors();
            var errors = new List<(BaseEdit Editor, string Message)>();

            if (string.IsNullOrWhiteSpace(btnEmployee.EditValue as string))
                errors.Add((btnEmployee, string.Format(Resources.Validation_Required, Resources.Entity_TrEmployeeContract_CurrAccCode)));

            if (txtContractNumber.Text.Trim().Length > TrEmployeeContract.ContractNumberMaxLength)
                errors.Add((txtContractNumber, string.Format(Resources.Validation_StringLength_Max,
                    Resources.Entity_TrEmployeeContract_ContractNumber, TrEmployeeContract.ContractNumberMaxLength)));

            if (lkpType.EditValue is not Guid typeId || typeId == Guid.Empty || lkpType.GetSelectedDataRow() == null)
                errors.Add((lkpType, string.Format(Resources.Validation_Required, Resources.Entity_TrEmployeeContract_EmploymentTypeId)));

            if (dtStart.EditValue is not DateTime start)
                errors.Add((dtStart, string.Format(Resources.Validation_Required, Resources.Entity_TrEmployeeContract_StartDate)));
            else if (dtEnd.EditValue is DateTime end && end.Date < start.Date)
                errors.Add((dtEnd, Resources.Validation_EndDateBeforeStartDate));

            foreach (var (editor, message) in errors)
                errorProvider.SetError(editor, message);

            lblValidation.Text = string.Join(Environment.NewLine, errors.Select(error => error.Message));
            validationItem.Visibility = errors.Count == 0 ? LayoutVisibility.Never : LayoutVisibility.Always;
            return errors.Count == 0 ? null : errors[0].Editor;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            validationRequested = true;
            if (ValidateContract() is BaseEdit firstInvalid)
            {
                firstInvalid.Focus();
                return;
            }

            entity.ContractNumber = txtContractNumber.Text.Trim();
            entity.CurrAccCode = (string)btnEmployee.EditValue;
            entity.EmploymentTypeId = (Guid)lkpType.EditValue;
            entity.StartDate = dtStart.DateTime.Date;
            entity.EndDate = (dtEnd.EditValue as DateTime?)?.Date;

            if (!id.HasValue)
                db.TrEmployeeContracts.Add(entity);
            db.SaveChanges();

            if (!id.HasValue)
            {
                using var dialog = new FormEmployeeContractAddendumEdit(entity.Id, null);
                dialog.ShowDialog(this);
            }
            DialogResult = DialogResult.OK;
        }
    }
}
