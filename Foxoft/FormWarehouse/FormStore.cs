using DevExpress.XtraDataLayout;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.DXErrorProvider;
using Foxoft.AppCode;
using Foxoft.Models;
using Foxoft.Properties;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.IO;

namespace Foxoft
{
    public partial class FormStore : XtraForm
    {
        subContext dbContext;
        EfMethods efMethods = new();
        public DcCurrAcc dcCurrAcc = new();

        public FormStore()
        {
            InitializeComponent();

            CurrAccTypeCodeLookUpEdit.Properties.DataSource = efMethods.SelectEntities<DcCurrAccType>();
            OfficeCodeLookUpEdit.Properties.DataSource = efMethods.SelectOffices();
            DefaultUnitOfMeasureIdLookUpEdit.Properties.DataSource = efMethods.SelectUnitOfMeasures();

            AcceptButton = btn_Ok;
            CancelButton = btn_Cancel;
        }

        public FormStore(string currAccCode)
            : this()
        {
            dcCurrAcc.CurrAccCode = currAccCode;
        }

        public FormStore(CurrAccType currAccTypeCode)
            : this()
        {
            dcCurrAcc.CurrAccTypeCode = currAccTypeCode;
        }

        private void FormFormStore_Load(object sender, EventArgs e)
        {
            string storeCode = dcCurrAcc.CurrAccCode;
            LoadCurrAcc();
            dataLayoutControl1.IsValid(out List<string> errorList);

            var account = dcCurrAccsBindingSource.Current as DcCurrAcc;
            imageSettingsItem.Visibility = account?.CurrAccTypeCode == CurrAccType.Store
                ? DevExpress.XtraLayout.Utils.LayoutVisibility.Always
                : DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            btn_ImageSettings.Enabled = BrandingImages.IsStoreCodeValid(storeCode);
        }

        private void btn_ImageSettings_Click(object sender, EventArgs e)
        {
            var account = (DcCurrAcc)dcCurrAccsBindingSource.Current;
            FormBranding.ShowEditor(this, account.SettingStore?.ImageFolder, dcCurrAcc.CurrAccCode, account.CurrAccDesc);
        }

        private void LoadCurrAcc()
        {
            dbContext = new subContext();

            if (string.IsNullOrEmpty(dcCurrAcc.CurrAccCode))
                ClearControlsAddNew();
            else
            {
                dbContext.DcCurrAccs.Where(x => x.CurrAccCode == dcCurrAcc.CurrAccCode)
                                    .Include(x => x.SettingStore)
                                    .Load();
                dcCurrAccsBindingSource.DataSource = dbContext.DcCurrAccs.Local.ToBindingList();
            }
        }

        private void ClearControlsAddNew()
        {
            CurrAccType temp = dcCurrAcc.CurrAccTypeCode;
            dcCurrAcc = dcCurrAccsBindingSource.AddNew() as DcCurrAcc;
            dcCurrAcc.CurrAccTypeCode = temp;

            dcCurrAcc.StoreCode = Authorization.StoreCode;
            dcCurrAcc.OfficeCode = Authorization.OfficeCode;
            string NewDocNum = efMethods.GetNextDocNum(true, "C", nameof(DcCurrAcc.CurrAccCode), "DcCurrAccs", 4);
            dcCurrAcc.CurrAccCode = NewDocNum;

            if (dcCurrAcc.CurrAccTypeCode == CurrAccType.Store)
                dcCurrAcc.SettingStore = new SettingStore { StoreCode = dcCurrAcc.CurrAccCode };

            dcCurrAccsBindingSource.DataSource = dcCurrAcc;
        }

        private void dcCurrAccsBindingSource_AddingNew(object sender, AddingNewEventArgs e)
        {
        }

        private void dataLayoutControl1_FieldRetrieving(object sender, FieldRetrievingEventArgs e)
        {
            if (e.FieldName == "ModifiedDate")
            {
                e.Visible = false;
                e.Handled = true;
            }
        }

        private void btn_Ok_Click(object sender, EventArgs e)
        {
            if (dataLayoutControl1.IsValid(out List<string> errorList))
            {
                dcCurrAcc = dcCurrAccsBindingSource.Current as DcCurrAcc;

                if (dcCurrAcc.CurrAccTypeCode == CurrAccType.Store && dcCurrAcc.SettingStore == null)
                    dcCurrAcc.SettingStore = new SettingStore { StoreCode = dcCurrAcc.CurrAccCode };

                if (!efMethods.CurrAccExist(dcCurrAcc.CurrAccCode))
                    efMethods.InsertEntity(dcCurrAcc);
                else
                    dbContext.SaveChanges();
                if (dcCurrAcc.CurrAccCode == Authorization.StoreCode)
                    BrandingImages.NotifyChanged();
                DialogResult = DialogResult.OK;
            }
            else
            {
                string combinedString = errorList.Aggregate((x, y) => x + " " + y);
                XtraMessageBox.Show(combinedString);
            }
        }

        private void DesignFileFolderTextEdit_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            SelectFolder(DesignFileFolderTextEdit, Resources.Form_Store_SelectDesignFileFolder);
        }

        private void ImageFolderTextEdit_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            SelectFolder(ImageFolderTextEdit, Resources.Form_Store_SelectImageFolder);
        }

        private void SelectFolder(ButtonEdit editor, string description)
        {
            using XtraFolderBrowserDialog dialog = new()
            {
                Description = description,
                ShowNewFolderButton = true
            };

            string selectedPath = editor.EditValue?.ToString() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(selectedPath) && Directory.Exists(selectedPath))
                dialog.SelectedPath = selectedPath;

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                editor.EditValue = dialog.SelectedPath;
                editor.DataBindings[nameof(BaseEdit.EditValue)]?.WriteValue();
            }
        }

        private void PhoneNumTextEdit_Validating(object sender, CancelEventArgs e)
        {
            var te = (TextEdit)sender;
            var before = te.Text;
            var after = PhoneNumberFormat.FormatIntlPhone(before);

            if (string.IsNullOrWhiteSpace(after))
            {
                te.EditValue = null;
                dxErrorProvider1.ClearErrors();
                return;
            }

            te.Text = after;

            if (efMethods.CurrAccExistByPhoneNumExceptCurrAcc(te.Text, dcCurrAcc.CurrAccCode))
                dxErrorProvider1.SetError(PhoneNumTextEdit, Resources.Validation_Phone_ExistsInAnotherStore, ErrorType.Warning);
            else
                dxErrorProvider1.ClearErrors();
        }
    }
}
