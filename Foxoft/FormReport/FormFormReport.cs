using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Foxoft.AppCode;
using Foxoft.Models;
using Foxoft.Models.Entity.Report;
using Foxoft.Properties;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Foxoft
{
    public partial class FormFormReport : XtraForm
    {
        private readonly string? initialFormCode;
        private readonly int? initialFormReportId;
        private subContext dbContext = null!;

        public TrFormReport trFormReport = new();

        public FormFormReport()
            : this(null)
        {
        }

        public FormFormReport(int formReportId)
            : this()
        {
            initialFormReportId = formReportId;
        }

        public FormFormReport(string? formCode)
        {
            initialFormCode = formCode;

            InitializeComponent();

            FormClosed += (_, _) => dbContext?.Dispose();
        }

        private void FormFormReport_Load(object sender, EventArgs e)
        {
            LoadFormReport();
        }

        private void LoadFormReport()
        {
            dbContext = new subContext();

            LoadLookups();

            if (initialFormReportId is null)
            {
                trFormReport = new TrFormReport
                {
                    FormCode = initialFormCode ?? string.Empty,
                    UseReportAs = UseReportAs.OpenPreview
                };

                trFormReportsBindingSource.DataSource = trFormReport;

                if (!string.IsNullOrWhiteSpace(initialFormCode))
                {
                    FormCodeLookUpEdit.Properties.ReadOnly = true;
                    ReportIdLookUpEdit.Select();
                }
                else
                {
                    FormCodeLookUpEdit.Select();
                }
            }
            else
            {
                var existing = dbContext.TrFormReports.Find(initialFormReportId.Value);
                if (existing is null)
                {
                    XtraMessageBox.Show(this, Resources.Message_NoRowSelected, Resources.Common_Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DialogResult = DialogResult.Cancel;
                    return;
                }

                trFormReport = existing;
                trFormReportsBindingSource.DataSource = trFormReport;

                FormCodeLookUpEdit.Properties.ReadOnly = true;
                ReportIdLookUpEdit.Properties.ReadOnly = true;
                ShortcutButtonEdit.Select();
            }
        }

        private void LoadLookups()
        {
            FormCodeLookUpEdit.Properties.DataSource = dbContext.DcForms
                .AsNoTracking()
                .OrderBy(x => x.FormCode)
                .Select(x => new
                {
                    x.FormCode,
                    x.FormDesc
                })
                .ToList();

            ReportIdLookUpEdit.Properties.DataSource = dbContext.DcReports
                .AsNoTracking()
                .OrderBy(x => x.ReportName)
                .Select(x => new
                {
                    x.ReportId,
                    x.ReportName
                })
                .ToList();

            UseReportAsLookUpEdit.Properties.DataSource = Enum.GetValues<UseReportAs>()
                .Select(x => new { Value = x, Name = ReportClass.UsageName(x) })
                .ToArray();
        }

        private void ShortcutButtonEdit_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            ShortcutButtonEdit.EditValue = null;
            trFormReport.Shortcut = null;
            dxErrorProvider1.SetError(ShortcutButtonEdit, string.Empty);
        }

        private void ShortcutButtonEdit_KeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;

            // Ignore standalone modifier keys
            if (e.KeyCode == Keys.ControlKey || e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.Menu)
                return;

            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back)
            {
                ShortcutButtonEdit.EditValue = null;
                trFormReport.Shortcut = null;
                dxErrorProvider1.SetError(ShortcutButtonEdit, string.Empty);
                return;
            }

            string shortcutStr = ShortcutHelper.KeysToString(e.KeyData);
            if (!string.IsNullOrEmpty(shortcutStr))
            {
                ShortcutButtonEdit.EditValue = shortcutStr;
                trFormReport.Shortcut = shortcutStr;
                dxErrorProvider1.SetError(ShortcutButtonEdit, string.Empty);
            }
        }

        private bool ValidateData()
        {
            dxErrorProvider1.ClearErrors();
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(trFormReport.FormCode))
            {
                dxErrorProvider1.SetError(FormCodeLookUpEdit, string.Format(Resources.Validation_Required, Resources.Entity_FormReport_FormCode));
                isValid = false;
            }

            if (trFormReport.ReportId <= 0)
            {
                dxErrorProvider1.SetError(ReportIdLookUpEdit, string.Format(Resources.Validation_Required, Resources.Entity_FormReport_ReportId));
                isValid = false;
            }

            if (!isValid)
                return false;

            var otherReports = dbContext.TrFormReports.Where(x =>
                x.FormCode == trFormReport.FormCode && x.FormReportId != trFormReport.FormReportId);

            if (otherReports.Any(x => x.ReportId == trFormReport.ReportId && x.UseReportAs == trFormReport.UseReportAs))
            {
                XtraMessageBox.Show(this, Resources.Form_Common_Exists, Resources.Common_Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!string.IsNullOrWhiteSpace(trFormReport.Shortcut) && otherReports.Any(x => x.Shortcut == trFormReport.Shortcut))
            {
                dxErrorProvider1.SetError(ShortcutButtonEdit, Resources.FormShortcut_DuplicateWarning);
                XtraMessageBox.Show(this, Resources.FormShortcut_DuplicateWarning, Resources.Common_Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btn_Ok_Click(object sender, EventArgs e)
        {
            trFormReportsBindingSource.EndEdit();
            trFormReport = trFormReportsBindingSource.Current as TrFormReport ?? trFormReport;

            if (!ValidateData())
                return;

            try
            {
                if (initialFormReportId is null)
                {
                    dbContext.TrFormReports.Add(trFormReport);
                }

                dbContext.SaveChanges();
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, ex.Message, Resources.Common_Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
