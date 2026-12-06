
#region Using
using DevExpress.Data;
using DevExpress.DataAccess.Excel;
using DevExpress.DataAccess.Native.Excel;
using DevExpress.DataAccess.Sql;
using DevExpress.Utils.Behaviors.Common;
using DevExpress.Utils.Menu;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraEditors.Filtering;
using DevExpress.XtraEditors.Mask;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Menu;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraLayout;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using DevExpress.XtraSplashScreen;
using Foxoft.AppCode;
using Foxoft.AppCode.Service;
using Foxoft.AppCode.Services;
using Foxoft.Models;
using Foxoft.Models.ViewModel;
using Foxoft.Models.Entity.Report;
using Foxoft.Properties;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;
using Newtonsoft.Json.Linq;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using PopupMenuShowingEventArgs = DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs;

#endregion

namespace Foxoft
{
    public partial class FormInvoice : RibbonForm
    {
        private EfMethods efMethods = new();
        private subContext dbContext;
        private subContext dbContext2;
        subContext subContext = new(); // for CustomUnboundColumnData

        string reportFileNameInvoiceWare = @"InvoiceRS_A4_depo.repx";

        readonly SettingStore settingStore;
        readonly DcTerminal dcTerminal;
        public TrInvoiceHeader trInvoiceHeader;
        private bool isReturn;
        Guid newInvoiceHeaderId;
        Guid? relatedInvoiceId;
        public DcProcess dcProcess;
        private byte[] productTypeArr;
        private static readonly string[] StockBalanceProcessCodes = { "RP", "WP", "RS", "WS", "IS", "CI", "CO", "IT" };
        ReportClass reportClass;
        private string salesPersonCode;
        private FormProductList? productsForm;

        private readonly DocumentLockService _lockService;
        private LoyaltyService _loyaltyService;
        private PaymentService _paymentService;
        private readonly Guid _appInstanceId;
        public Guid _formInstanceId;
        private DateTime _lastInfoPaymentPopupAt = DateTime.MinValue;
        private int _pid => Process.GetCurrentProcess().Id;

        public bool isNew = false;
        public bool isDailyExpense = false;

        private bool _isLoading = false;
        private bool _pendingPaymentCurrAccUpdate = false;
        private bool IsCampaignEnabled
            => Settings.Default.AppSetting != null
            && Settings.Default.AppSetting.UseCampaign;

        private bool IsWhatsAppEnabled
            => Settings.Default.AppSetting == null
            || Settings.Default.AppSetting.UseWhatsApp;

        private bool IsLoyaltyEnabled
            => Settings.Default.AppSetting == null
            || Settings.Default.AppSetting.UseLoyalty;

        private bool IsInvoiceExpensesEnabled
            => Settings.Default.AppSetting == null
            || Settings.Default.AppSetting.UseInvoiceExpenses;

        public FormInvoice(string processCode, bool? isReturn, byte[] productTypeArr, Guid? relatedInvoiceId)
        {
            settingStore = efMethods.SelectSettingStore(Authorization.StoreCode);
            dcTerminal = efMethods.SelectEntityById<DcTerminal>(Settings.Default.TerminalId);
            dcProcess = efMethods.SelectEntityById<DcProcess>(processCode);
            reportClass = new(settingStore.DesignFileFolder);

            dbContext = new subContext();
            _lockService = new DocumentLockService(dbContext);
            _paymentService = new PaymentService(dcProcess);

            FormERP? parent = Application.OpenForms["FormERP"] as FormERP;
            _appInstanceId = parent?._appInstanceId ?? Guid.NewGuid();

            InitializeComponent();

            _formInstanceId = Guid.NewGuid();

            InitializeColumnName();

            this.productTypeArr = productTypeArr;
            this.relatedInvoiceId = relatedInvoiceId;

            if (isReturn.HasValue)
            {
                this.isReturn = (bool)isReturn;

                checkEdit_IsReturn.Properties.Appearance.ForeColor = (bool)isReturn ? Color.Red : Color.Empty;
            }

            lUE_StoreCode.Properties.DataSource = efMethods.SelectStoresIncludeDisabled();

            bool canChangeStore = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "ChangeStore");
            lUE_StoreCode.ReadOnly = !canChangeStore;
            LUE_InstallmentPlan.Properties.DataSource = efMethods.SelectEntities<DcInstallmentPlan>();

            string activeFilterStr = "[StoreCode] = \'" + Authorization.StoreCode + "\'";

            reportClass.AddReports(BSI_Reports, "Invoice", nameof(TrInvoiceLine.InvoiceHeaderId), gV_InvoiceLine, activeFilterStr);
            reportClass.AddReports(BSI_Reports, "Products", nameof(DcProduct.ProductCode), gV_InvoiceLine, activeFilterStr);

            repoLUE_CurrencyCode.DataSource = efMethods.SelectEntities<DcCurrency>();
            repoLUE_UnitOfMeasure.DataSource = efMethods.SelectEntities<DcUnitOfMeasure>();

            try
            {
                foreach (string printer in PrinterSettings.InstalledPrinters)
                    repoCBE_PrinterName.Items.Add(printer);
            }
            catch (Exception) { }

            LoadInvoiceLineFeaturesColumns();
            LoadLayout();

            if (settingStore is not null)
                if (CustomExtensions.DirectoryExist(settingStore.ImageFolder))
                    AppDomain.CurrentDomain.SetData("DXResourceDirectory", settingStore.ImageFolder);


            DateEdit_InstallmentDate.EditValueChanged += trInvoiceHeadersBindingSource_CurrentItemChanged;
            LUE_InstallmentPlan.EditValueChanged += trInvoiceHeadersBindingSource_CurrentItemChanged;
            txtEdit_Installment_Commission.Leave += trInvoiceHeadersBindingSource_CurrentItemChanged;
        }

        public FormInvoice(string processCode, bool? isReturn, byte[] productTypeArr, Guid? relatedInvoiceId, bool isNew)
            : this(processCode, isReturn, productTypeArr, relatedInvoiceId)
        {
            this.isNew = isNew;
        }

        public FormInvoice(string processCode, bool? isReturn, byte[] productTypeArr, Guid? relatedInvoiceId, bool isNew, bool isDailyExpense)
            : this(processCode, isReturn, productTypeArr, relatedInvoiceId, isNew)
        {
            this.isDailyExpense = isDailyExpense;
        }

        public FormInvoice(string processCode, bool? isReturn, byte[] productTypeArr, Guid? relatedInvoiceId, Guid invoiceHeaderId)
            : this(processCode, isReturn, productTypeArr, relatedInvoiceId)
        {
            trInvoiceHeader = efMethods.SelectInvoiceHeader(invoiceHeaderId);
            if (trInvoiceHeader?.IsDailyExpense == true)
                this.isDailyExpense = true;
        }

        private void FormInvoice_Load(object sender, EventArgs e)
        {
            LoadShortcuts();
        }

        private void LoadShortcuts()
        {
            // Button adı → BarButtonItem referansı
            var buttonMap = new Dictionary<string, BarButtonItem>(StringComparer.OrdinalIgnoreCase)
            {
                ["bBI_Save"] = bBI_Save,
                ["bBI_SaveAndNew"] = bBI_SaveAndNew,
                ["bBI_SaveAndQuit"] = bBI_SaveAndQuit,
                ["bBI_Payment"] = bBI_Payment,
                ["bBI_New"] = bBI_New,
                ["bBI_reportPreview"] = bBI_reportPreview,
                ["bBI_DeleteInvoice"] = bBI_DeleteInvoice,
                ["bBI_PaymentDelete"] = bBI_PaymentDelete,
                ["bBI_CopyInvoice"] = bBI_CopyInvoice,
                ["bBI_Whatsapp"] = bBI_Whatsapp,
                ["BBI_EditInvoice"] = BBI_ModifyInvoice,
                ["BBI_exportXLSX"] = BBI_exportXLSX,
                ["BBI_ImportExcel"] = BBI_ImportExcel,
                ["addInvoiceWizard"] = addInvoiceWizard,
                ["BBI_ReportPrintFast"] = BBI_ReportPrintFast,
                ["BBI_picture"] = BBI_picture,
                ["BBI_InvoiceExpenses"] = BBI_InvoiceExpenses
                // Note: Kampaniya düymələri kimi bəzi buttonlar bəlkə tam başqa yerdədir, onları tapana qədər commentdə saxlayaq.
            };

            var shortcuts = Foxoft.AppCode.ShortcutHelper.LoadShortcuts("FormInvoice");

            foreach (var kvp in shortcuts)
            {
                if (buttonMap.TryGetValue(kvp.Key, out var item) && item != null)
                {
                    // DevExpress BarButtonItem üçün ItemShortcut istifadə olunur
                    if (kvp.Value != Keys.None)
                    {
                        item.ItemShortcut = new BarShortcut(kvp.Value);
                        // Text-ə əlavə etmirik çünki DevExpress özü tooltip-də göstərir (və ya ItemShortcut property özü kifayət edir)
                    }
                }
            }
        }

        private void LoadInvoiceLineFeaturesColumns()
        {
            List<DcInvoiceLineFeatureType> dcFeatures = efMethods.SelectEntities<DcInvoiceLineFeatureType>();
            if (dcFeatures == null) return;

            foreach (DcInvoiceLineFeatureType feature in dcFeatures)
            {
                string fieldName = "Feature_" + feature.InvoiceLineFeatureTypeId;

                if (gV_InvoiceLine.Columns[fieldName] != null) continue;

                GridColumn col = new GridColumn();
                col.FieldName = fieldName;
                col.Caption = feature.FeatureTypeName;
                col.Name = "col" + fieldName;
                col.UnboundDataType = typeof(string);
                col.Visible = true;
                col.Tag = feature.InvoiceLineFeatureTypeId;
                col.OptionsColumn.AllowEdit = true;

                DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repoBtn = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
                repoBtn.Name = "repoBtn" + fieldName;
                repoBtn.Tag = feature.InvoiceLineFeatureTypeId;
                repoBtn.ButtonPressed += RepoBtnFeature_ButtonPressed;

                gC_InvoiceLine.RepositoryItems.Add(repoBtn);
                col.ColumnEdit = repoBtn;

                gV_InvoiceLine.Columns.Add(col);
            }
        }

        private void RepoBtnFeature_ButtonPressed(object sender, ButtonPressedEventArgs e)
        {
            ButtonEdit editor = (ButtonEdit)sender;
            GridColumn column = gV_InvoiceLine.FocusedColumn;
            if (column == null || column.Tag == null) return;

            int featureTypeId = Convert.ToInt32(column.Tag);

            using FormCommonList<DcInvoiceLineFeature> frm = new("F", nameof(DcInvoiceLineFeature.InvoiceLineFeatureCode), editor.EditValue?.ToString(), nameof(DcInvoiceLineFeature.InvoiceLineFeatureTypeId), featureTypeId);
            if (DialogResult.OK == frm.ShowDialog(this))
            {
                editor.EditValue = frm.Value_Id;
                gV_InvoiceLine.PostEditor();
            }
        }

        private async void FormInvoice_Shown(object sender, EventArgs e)
        {
            if (isNew)
            {
                ClearControlsAddNew();
            }
            else
            {
                if (trInvoiceHeader is not null)
                {
                    if (!_lockService.IsLockOwnedByMe("Invoice", trInvoiceHeader.InvoiceHeaderId,
                        Authorization.CurrAccCode, _appInstanceId, _formInstanceId))
                    {
                        if (!TryAcquireInvoiceLockForEdit(trInvoiceHeader.InvoiceHeaderId))
                        {
                            _isClosingByLockEvent = true;
                            Close();
                            return;
                        }
                    }
                    else
                    {
                        StartLockHeartbeat();
                    }

                    await LoadInvoiceAsync(trInvoiceHeader.InvoiceHeaderId);
                }
            }

            dataLayoutControl1.IsValid(out List<string> errorList);
            gC_InvoiceLine.Focus();
        }

        private bool HasUnsavedChanges()
        {
            if (Settings.Default.AppSetting.AutoSave)
                return false;

            if (dbContext == null || trInvoiceHeader == null)
                return false;

            if (!HasInvoiceProductLines())
                return false;

            return dbContext.ChangeTracker.HasChanges();
        }

        private bool HasInvoiceProductLines()
        {
            if (trInvoiceHeader is null)
                return false;

            if (trInvoiceLinesBindingSource?.List is IEnumerable invoiceLines)
            {
                foreach (object item in invoiceLines)
                    if (item is TrInvoiceLine line
                        && line.InvoiceHeaderId == trInvoiceHeader.InvoiceHeaderId
                        && !string.IsNullOrWhiteSpace(line.ProductCode))
                        return true;
            }

            for (int i = 0; i < gV_InvoiceLine.DataRowCount; i++)
                if (!string.IsNullOrWhiteSpace(gV_InvoiceLine.GetRowCellValue(i, col_ProductCode)?.ToString()))
                    return true;

            return false;
        }

        /// <summary>
        /// Prompts the user to save unsaved changes when AutoSave is off.
        /// Returns true if the caller should proceed, false if the action was cancelled.
        /// </summary>
        private bool PromptSaveChanges()
        {
            if (!HasUnsavedChanges())
                return true;

            var result = XtraMessageBox.Show(
                Resources.Form_Invoice_UnsavedChangesQuestion,
                Resources.Common_Attention,
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (dataLayoutControl1.IsValid(out _))
                {
                    return SaveInvoice();
                }
                return false; // validation failed, cancel the action
            }

            if (result == DialogResult.No)
                return true; // discard changes, proceed

            return false; // Cancel
        }

        private bool EnsureInvoiceSaved()
        {
            if (trInvoiceHeader is not null && !_lockService.IsLockOwnedByMe("Invoice", trInvoiceHeader.InvoiceHeaderId,
                Authorization.CurrAccCode, _appInstanceId, _formInstanceId))
            {
                _isClosingByLockEvent = true;
                XtraMessageBox.Show(
                    Resources.Message_DocumentLockOwnershipLost,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                Close();
                return false;
            }

            if (Settings.Default.AppSetting.AutoSave)
            {
                if (!HasUnsavedChanges())
                    return true;

                return SaveInvoice();
            }

            if (!HasUnsavedChanges())
                return true;

            var result = XtraMessageBox.Show(
                Resources.Form_Invoice_UnsavedChangesQuestion,
                Resources.Common_Attention,
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return false;

            if (!dataLayoutControl1.IsValid(out _))
                return false;

            return SaveInvoice();
        }

        private void InitializeColumnName()
        {
            colBalance.Caption = ReflectionExt.GetDisplayName<DcProduct>(x => x.Balance);
            col_ProductDesc.Caption = ReflectionExt.GetDisplayName<DcProduct>(x => x.ProductDesc);
            colPurchasePrice.Caption = ReflectionExt.GetDisplayName<DcProduct>(x => x.PurchasePrice);
            colWholesalePrice.Caption = ReflectionExt.GetDisplayName<DcProduct>(x => x.WholesalePrice);
            colRetailPrice.Caption = ReflectionExt.GetDisplayName<DcProduct>(x => x.RetailPrice);
            LCI_CashRegCode.Text = ReflectionExt.GetDisplayName<TrPaymentLine>(x => x.CashRegisterCode);
        }

        private void ClearControlsAddNew()
        {
            if (trInvoiceHeader is not null)
            {
                _lockService.ReleaseLock(
                    "Invoice",
                    trInvoiceHeader.InvoiceHeaderId,
                    Authorization.CurrAccCode,
                    Environment.MachineName,
                    _appInstanceId,
                    _formInstanceId);
            }

            dbContext = new subContext();
            _loyaltyService = new LoyaltyService(dbContext);

            newInvoiceHeaderId = Guid.NewGuid();

            if (TryAcquireInvoiceLockForEdit(newInvoiceHeaderId))
            {
                if (trInvoiceHeader is not null)
                {
                    Guid oldInvoiceHeaderId = trInvoiceHeader.InvoiceHeaderId;

                    _lockService.ReleaseLock(
                            "Invoice",
                            oldInvoiceHeaderId,
                            Authorization.CurrAccCode,
                            Environment.MachineName,
                            _appInstanceId,
                            _formInstanceId);
                }
            }
            else
                return;

            dbContext.TrInvoiceHeaders.Include(x => x.DcProcess)
                                      .Include(x => x.DcCurrAcc)
                                      .Include(x => x.TrInstallment)
                                      .Where(x => x.InvoiceHeaderId == newInvoiceHeaderId)
                                      .Load();

            // Default müştəri set olunanda ağır balans/anbar sorğularının
            // işə düşməsinin qarşısını almaq üçün _isLoading aktiv edilir.
            _isLoading = true;
            try
            {
                trInvoiceHeadersBindingSource.DataSource = dbContext.TrInvoiceHeaders.Local.ToBindingList();
                trInvoiceHeader = trInvoiceHeadersBindingSource.AddNew() as TrInvoiceHeader;

                if (trInvoiceHeader is not null)
                {
                    lUE_WarehouseCode.Properties.DataSource = efMethods.SelectWarehousesByStoreIncludeDisabled(trInvoiceHeader.StoreCode);
                    lUE_WarehouseCode.EditValue = trInvoiceHeader.WarehouseCode;
                }
            }
            finally
            {
                _isLoading = false;
            }

            trInvoiceLinesBindingSource.DataSource = null;

            this.Text = $"{dcProcess.ProcessDesc} - ({btnEdit_DocNum.EditValue})";

            UpdatePaidLabels();
            UpdateInstallmentLabels();

            UpdateCurrAccDescription();

            trInvoiceHeader.IsReturn = isReturn;

            dbContext.TrInvoiceLines.Include(x => x.DcProduct)
                                    .Include(x => x.TrInvoiceHeader).ThenInclude(x => x.DcProcess)
                                    .Include(x => x.DcUnitOfMeasure).ThenInclude(x => x.ParentUnitOfMeasure)
                                    .Include(x => x.TrInvoiceLineFeatures)
                                    .Where(x => x.InvoiceHeaderId == trInvoiceHeader.InvoiceHeaderId)
                                    .Load();

            trInvoiceLinesBindingSource.DataSource = dbContext.TrInvoiceLines.Local.ToBindingList();

            if (new string[] { "EX", "EI" }.Contains(dcProcess.ProcessCode))
            {
                ApplyExpenseDefaultCashRegisterByStore(trInvoiceHeader.StoreCode);

                string? terminalCashReg = efMethods.SelectCashRegisterByTerminal(Settings.Default.TerminalId, GetInvoiceCashRegPaymentTypeFilter());
                if (!string.IsNullOrEmpty(terminalCashReg))
                {
                    btn_CashRegCode.EditValue = trInvoiceHeader.CashRegisterCode;
                }
            }

            if (IsInstallmentProcess())
                ClearInstallmentGarantorsAddNew();

            dataLayoutControl1.IsValid(out List<string> errorList);

            txt_LoyaltyEarn.EditValue = 0m;

            InitCampaignIfEnabled();

            if (!IsCampaignEnabled)
            {
                _cashOnlyCampaignApplied = false;
                _appliedPromoCode = null;
            }

            Tag = btnEdit_DocNum.EditValue;
            _ValidCurrAccCodeOldValue = trInvoiceHeader.CurrAccCode;

            PopulateRelatedInvoicesMenu();

            SetLayoutGroupReadOnly(LCG_Invoice, trInvoiceHeader.IsLocked);

            UpdateWhatsAppIcon(trInvoiceHeader.InvoiceHeaderId, trInvoiceHeader.DocumentNumber);
        }

        private void ClearInstallmentGarantorsAddNew()
        {
            dbContext2 = new subContext();
            int installmentId = EnsureInstallment().InstallmentId;

            dbContext2.TrInstallmentGuarantors.Include(x => x.DcCurrAcc)
                                              .Where(x => x.InstallmentId == installmentId)
                                              .Load();

            trInstallmentGuarantorsBindingSource.DataSource = dbContext2.TrInstallmentGuarantors.Local.ToBindingList();

            gV_InstallmentGarantor.BestFitColumns();
        }

        private void trInvoiceHeadersBindingSource_AddingNew(object sender, AddingNewEventArgs e)
        {
            TrInvoiceHeader invoiceHeader = new();
            invoiceHeader.InvoiceHeaderId = newInvoiceHeaderId;
            invoiceHeader.RelatedInvoiceId = relatedInvoiceId;
            string NewDocNum = efMethods.GetNextDocNum(true, dcProcess.ProcessCode, nameof(TrInvoiceHeader.DocumentNumber), nameof(subContext.TrInvoiceHeaders), 6);
            invoiceHeader.DocumentNumber = NewDocNum;
            invoiceHeader.DocumentDate = DateTime.Now;
            invoiceHeader.DocumentTime = TimeSpan.Parse(DateTime.Now.ToString("HH:mm:ss"));
            invoiceHeader.ProcessCode = dcProcess.ProcessCode;
            invoiceHeader.OfficeCode = Authorization.OfficeCode;
            invoiceHeader.StoreCode = Authorization.StoreCode;
            invoiceHeader.CreatedUserName = Authorization.CurrAccCode;
            invoiceHeader.IsMainTF = true;
            invoiceHeader.IsCompleted = true;
            invoiceHeader.TerminalId = Settings.Default.TerminalId;
            invoiceHeader.WarehouseCode = efMethods.SelectWarehouseByStore(Authorization.StoreCode);

            if (isDailyExpense && dcProcess.ProcessCode == "EX")
            {
                invoiceHeader.IsDailyExpense = true;
                invoiceHeader.Description = $"{Resources.ERP_ACE_DailyExpense} - {DateTime.Today:dd.MM.yyyy}";
                isDailyExpense = false;
            }

            if (new string[] { "RS", "WS" }.Contains(dcProcess.ProcessCode))
            {
                string defaultCustomer = efMethods.SelectDefaultCustomerByStore(Authorization.StoreCode);
                invoiceHeader.CurrAccCode = defaultCustomer;

                if (efMethods.SelectCurrAcc(defaultCustomer) is not null)
                    invoiceHeader.CurrAccDesc = efMethods.SelectCurrAcc(defaultCustomer).CurrAccDesc;
            }

            if (dcProcess.ProcessCode == "IS")
                invoiceHeader.TrInstallment = CreateInstallment(invoiceHeader.InvoiceHeaderId);

            e.NewObject = invoiceHeader;
        }

        private void trInvoiceHeadersBindingSource_CurrentItemChanged(object sender, EventArgs e)
        {
            if (!_isLoading)
                dataLayoutControl1.Validate();  // ensure editor loses focus and commits value

            trInvoiceHeader = trInvoiceHeadersBindingSource.Current as TrInvoiceHeader;

            if (trInvoiceHeader is null)
                return;

            if (IsInstallmentProcess())
            {
                TrInstallment installment = EnsureInstallment();

                if (sender as LookUpEdit == LUE_InstallmentPlan
                && !string.IsNullOrEmpty(LUE_InstallmentPlan.EditValue?.ToString()))
                    ApplySelectedInstallmentPlan(installment);

                if (sender as DateEdit == DateEdit_InstallmentDate
                && !string.IsNullOrEmpty(DateEdit_InstallmentDate.EditValue?.ToString()))
                    installment.InstallmentDate = (DateTime)DateEdit_InstallmentDate.EditValue;

                UpdateInstallmentLabels();
            }

            if (!_isLoading && dbContext != null && dataLayoutControl1.IsValid(out _))
                if (Settings.Default.AppSetting.AutoSave)
                    if (gV_InvoiceLine.DataRowCount > 0)
                        if (!new[] { "EX", "EI" }.Contains(dcProcess.ProcessCode)
                            || !string.IsNullOrEmpty(trInvoiceHeader.CashRegisterCode))
                            SaveInvoice();

            //gV_InvoiceLine.Focus();
        }

        private async void btnEdit_DocNum_ButtonPressed(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == ButtonPredefines.Left)
                await NavigateInvoiceAsync(isPrevious: true);
            else if (e.Button.Kind == ButtonPredefines.Right)
                await NavigateInvoiceAsync(isPrevious: false);
            else
                await SelectDocNumAsync();
        }

        //private void btnEdit_DocNum_DoubleClick(object sender, EventArgs e)
        //{
        //    SelectDocNum();
        //}

        private async Task SelectDocNumAsync()
        {
            if (!PromptSaveChanges())
                return;

            using FormInvoiceHeaderList form = new(dcProcess.ProcessCode, relatedInvoiceId);

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                if (TryAcquireInvoiceLockForEdit(form.trInvoiceHeader.InvoiceHeaderId))
                {
                    if (trInvoiceHeader is not null)
                        _lockService.ReleaseLock(
                        "Invoice",
                        trInvoiceHeader.InvoiceHeaderId,
                        Authorization.CurrAccCode,
                        Environment.MachineName,
                        _appInstanceId,
                        _formInstanceId);

                    trInvoiceHeader = form.trInvoiceHeader;
                    await LoadInvoiceAsync(trInvoiceHeader.InvoiceHeaderId);
                }
            }
        }

        private async void BBI_Previous_ItemClick(object sender, ItemClickEventArgs e)
        {
            await NavigateInvoiceAsync(isPrevious: true);
        }

        private async void BBI_Next_ItemClick(object sender, ItemClickEventArgs e)
        {
            await NavigateInvoiceAsync(isPrevious: false);
        }

        private async Task NavigateInvoiceAsync(bool isPrevious)
        {
            if (trInvoiceHeader is null)
                return;

            if (!PromptSaveChanges())
                return;

            using var ctx = new subContext();

            TrInvoiceHeader adjacent;

            if (isPrevious)
            {
                adjacent = ctx.TrInvoiceHeaders
                    .Where(x => relatedInvoiceId == null || x.RelatedInvoiceId == relatedInvoiceId)
                    .Where(x => x.ProcessCode == dcProcess.ProcessCode && x.IsMainTF == true)
                    .Where(x => x.DocumentDate < trInvoiceHeader.DocumentDate
                             || (x.DocumentDate == trInvoiceHeader.DocumentDate
                                 && x.DocumentTime < trInvoiceHeader.DocumentTime)
                             || (x.DocumentDate == trInvoiceHeader.DocumentDate
                                 && x.DocumentTime == trInvoiceHeader.DocumentTime
                                 && x.InvoiceHeaderId != trInvoiceHeader.InvoiceHeaderId
                                 && string.Compare(x.DocumentNumber, trInvoiceHeader.DocumentNumber) < 0))
                    .OrderByDescending(x => x.DocumentDate)
                    .ThenByDescending(x => x.DocumentTime)
                    .ThenByDescending(x => x.DocumentNumber)
                    .FirstOrDefault();
            }
            else
            {
                adjacent = ctx.TrInvoiceHeaders
                    .Where(x => relatedInvoiceId == null || x.RelatedInvoiceId == relatedInvoiceId)
                    .Where(x => x.ProcessCode == dcProcess.ProcessCode && x.IsMainTF == true)
                    .Where(x => x.DocumentDate > trInvoiceHeader.DocumentDate
                             || (x.DocumentDate == trInvoiceHeader.DocumentDate
                                 && x.DocumentTime > trInvoiceHeader.DocumentTime)
                             || (x.DocumentDate == trInvoiceHeader.DocumentDate
                                 && x.DocumentTime == trInvoiceHeader.DocumentTime
                                 && x.InvoiceHeaderId != trInvoiceHeader.InvoiceHeaderId
                                 && string.Compare(x.DocumentNumber, trInvoiceHeader.DocumentNumber) > 0))
                    .OrderBy(x => x.DocumentDate)
                    .ThenBy(x => x.DocumentTime)
                    .ThenBy(x => x.DocumentNumber)
                    .FirstOrDefault();
            }

            if (adjacent is null)
            {
                XtraMessageBox.Show(Resources.FormInvoice_NoMoreInvoice, Resources.Common_Info, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (TryAcquireInvoiceLockForEdit(adjacent.InvoiceHeaderId))
            {
                _lockService.ReleaseLock(
                    "Invoice",
                    trInvoiceHeader.InvoiceHeaderId,
                    Authorization.CurrAccCode,
                    Environment.MachineName,
                    _appInstanceId,
                    _formInstanceId);

                trInvoiceHeader = adjacent;
                await LoadInvoiceAsync(trInvoiceHeader.InvoiceHeaderId);
            }
        }

        private async Task LoadInvoiceAsync(Guid invoiceHeaderId)
        {
            SetLoadingState(true);

            try
            {
                dbContext = new subContext();
                _loyaltyService = new LoyaltyService(dbContext);

                txt_LoyaltyEarn.EditValue = 0m;

                await dbContext.TrInvoiceHeaders
                    .Include(x => x.DcCurrAcc)
                    .Include(x => x.DcProcess)
                    .Include(x => x.TrInstallment)
                    .Where(x => x.InvoiceHeaderId == invoiceHeaderId)
                    .LoadAsync();

                trInvoiceHeadersBindingSource.DataSource = dbContext.TrInvoiceHeaders.Local.ToBindingList();
                trInvoiceHeader = trInvoiceHeadersBindingSource.Current as TrInvoiceHeader;

                lUE_WarehouseCode.Properties.DataSource = efMethods.SelectWarehousesByStoreIncludeDisabled(trInvoiceHeader.StoreCode);
                lUE_WarehouseCode.EditValue = trInvoiceHeader.WarehouseCode;

                if (!string.IsNullOrWhiteSpace(trInvoiceHeader.CurrAccCode))
                    lUE_ToWarehouseCode.Properties.DataSource = efMethods.SelectWarehousesByStoreIncludeDisabled(trInvoiceHeader.CurrAccCode);
                lUE_ToWarehouseCode.EditValue = trInvoiceHeader.ToWarehouseCode;

                dcProcess = efMethods.SelectEntityById<DcProcess>(trInvoiceHeader.ProcessCode);

                Text = $"{dcProcess.ProcessDesc} - ({btnEdit_DocNum.EditValue})";

                // lines
                await dbContext.TrInvoiceLines
                    .Include(o => o.DcProduct).ThenInclude(f => f.TrProductFeatures)
                    .Include(x => x.TrInvoiceHeader).ThenInclude(x => x.DcProcess)
                    .Include(x => x.DcUnitOfMeasure).ThenInclude(x => x.ParentUnitOfMeasure).ThenInclude(x => x.ParentUnitOfMeasure)
                    .Include(x => x.TrInvoiceLineFeatures)
                    .Where(x => x.InvoiceHeaderId == invoiceHeaderId)
                    .OrderBy(x => x.CreatedDate)
                    .LoadAsync();

                trInvoiceLinesBindingSource.DataSource = dbContext.TrInvoiceLines.Local.ToBindingList();
                gV_InvoiceLine.Focus();

                if (new string[] { "IS" }.Contains(dcProcess.ProcessCode))
                    LoadInstallmentGarantors();

                dataLayoutControl1.IsValid(out List<string> errorList);

                Tag = btnEdit_DocNum.EditValue;

                ApplyInvoiceGracePeriodLock(updateLayout: false);

                SetLayoutGroupReadOnly(LCG_Invoice, trInvoiceHeader.IsLocked);

                trInvoiceHeader.CashRegisterCode = efMethods.CashRegFromExpense(trInvoiceHeader.InvoiceHeaderId);
                btn_CashRegCode.EditValue = trInvoiceHeader.CashRegisterCode;
                _ValidCurrAccCodeOldValue = trInvoiceHeader.CurrAccCode;
                UpdateCurrAccDescription();

                UpdatePaidLabels();
                UpdateInstallmentLabels();

                txt_LoyaltyEarn.EditValue = await efMethods.SelectEarnedLoyaltyByInvoiceAsync(invoiceHeaderId);

                if (IsCampaignEnabled)
                {
                    InitCampaignIfEnabled();
                    _cashOnlyCampaignApplied =
                        _campaignService.HasCashOnlyCampaignApplied(invoiceHeaderId);
                }
                else
                {
                    _cashOnlyCampaignApplied = false;
                    _appliedPromoCode = null;
                }

                PopulateRelatedInvoicesMenu();

                UpdateWhatsAppIcon(invoiceHeaderId, trInvoiceHeader?.DocumentNumber);
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        /// <summary>
        /// Loading zamanı navigation/action buttonları disable edir və DbContext-ə paralel
        /// əməliyyat getməsinin qarşısını alır (_isLoading flag vasitəsilə).
        /// </summary>
        private void SetLoadingState(bool isLoading)
        {
            _isLoading = isLoading;

            // Navigation
            BBI_Previous.Enabled = !isLoading;
            BBI_Next.Enabled = !isLoading;
            btnEdit_DocNum.Enabled = !isLoading;

            if (isLoading)
                SplashScreenManager.ShowForm(this, typeof(WaitForm), true, true, false);
            else
                SplashScreenManager.CloseForm(false);
        }

        private bool IsInvoiceGracePeriodExpired()
        {
            if (trInvoiceHeader is null)
                return false;

            return GracePeriodHelper.IsExpired(
                trInvoiceHeader.DocumentDate,
                Settings.Default.AppSetting?.InvoiceEditGraceDays);
        }

        private void ApplyInvoiceGracePeriodLock(bool updateLayout)
        {
            if (!IsInvoiceGracePeriodExpired())
                return;

            trInvoiceHeader.IsLocked = true;

            if (updateLayout)
                SetLayoutGroupReadOnly(LCG_Invoice, true);

            if (efMethods.EntityExists<TrInvoiceHeader>(trInvoiceHeader.InvoiceHeaderId))
                efMethods.UpdateInvoiceIsLocked(trInvoiceHeader.InvoiceHeaderId, true);

            if (dbContext is not null)
            {
                EntityEntry<TrInvoiceHeader> entry = dbContext.Entry(trInvoiceHeader);
                if (entry.State == EntityState.Modified)
                    entry.Property(x => x.IsLocked).IsModified = false;
            }
        }

        private bool EnsureInvoiceCanBeChanged()
        {
            if (!IsInvoiceGracePeriodExpired())
                return true;

            if (efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "UnlockGracePeriodInvoice"))
                return true;

            ApplyInvoiceGracePeriodLock(updateLayout: true);

            XtraMessageBox.Show(
                Resources.Form_Invoice_GracePeriodExpired,
                Resources.Common_Attention,
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return false;
        }

        private void UpdatePaidLabels()
        {
            var s = _paymentService.GetPaidSummary(
                trInvoiceHeader.InvoiceHeaderId,
                trInvoiceHeader.CurrAccCode,
                dcProcess.ProcessDir);

            lbl_InvoicePaidCashSum.Text = $"{s.Cash:n2} {s.CurrencyCode}";
            lbl_InvoicePaidCashlessSum.Text = $"{s.Cashless:n2} {s.CurrencyCode}";
            lbl_InvoicePaidLoyaltySum.Text = $"{s.Loyalty:n2} {s.CurrencyCode}";
            lbl_InvoicePaidTotalSum.Text = $"{s.Total:n2} {s.CurrencyCode}";
        }

        private bool IsInstallmentProcess()
            => string.Equals(trInvoiceHeader?.ProcessCode ?? dcProcess?.ProcessCode, "IS", StringComparison.OrdinalIgnoreCase);

        private TrInstallment CreateInstallment(Guid invoiceHeaderId)
        {
            DcInstallmentPlan? installmentPlan = GetDefaultInstallmentPlan();

            return new TrInstallment
            {
                InvoiceHeaderId = invoiceHeaderId,
                InstallmentPlanCode = installmentPlan?.InstallmentPlanCode ?? "I00",
                InstallmentDate = DateTime.Now,
                InterestRate = installmentPlan?.InterestRate ?? 0
            };
        }

        private TrInstallment EnsureInstallment()
        {
            if (trInvoiceHeader.TrInstallment is null)
                trInvoiceHeader.TrInstallment = CreateInstallment(trInvoiceHeader.InvoiceHeaderId);

            return trInvoiceHeader.TrInstallment;
        }

        private DcInstallmentPlan? GetDefaultInstallmentPlan()
        {
            IEnumerable<DcInstallmentPlan> installmentPlans =
                (LUE_InstallmentPlan.Properties.DataSource as IEnumerable)?.OfType<DcInstallmentPlan>()
                ?? Enumerable.Empty<DcInstallmentPlan>();

            return installmentPlans.FirstOrDefault(x => x.IsDefault)
                ?? installmentPlans.FirstOrDefault();
        }

        private void ApplySelectedInstallmentPlan(TrInstallment installment)
        {
            string? installmentPlanCode = LUE_InstallmentPlan.EditValue?.ToString();
            if (!string.IsNullOrWhiteSpace(installmentPlanCode))
                installment.InstallmentPlanCode = installmentPlanCode;

            object? interestRateValue = LUE_InstallmentPlan.GetColumnValue(nameof(DcInstallmentPlan.InterestRate));
            if (TryConvertToSingle(interestRateValue, out float interestRate))
            {
                installment.InterestRate = interestRate;
                txtEdit_Installment_InterestRate.EditValue = interestRate;
            }
        }

        private bool TryConvertToSingle(object? value, out float result)
        {
            try
            {
                result = Convert.ToSingle(value, CultureInfo.InvariantCulture);
                return true;
            }
            catch
            {
                result = 0;
                return false;
            }
        }

        private void UpdateInstallmentLabels()
        {
            if (!IsInstallmentProcess())
                return;

            decimal installmentSum = Math.Abs(CalcNetAmountSummmaryValue());
            decimal commission = Math.Abs(trInvoiceHeader?.TrInstallment?.Commission ?? 0);
            decimal total = installmentSum + commission;

            lbl_InstallmentSum.Text = FormatLocalCurrency(installmentSum);
            lbl_InstallmentCommissionSum.Text = FormatLocalCurrency(commission);
            lbl_InstallmentTotalSum.Text = FormatLocalCurrency(total);
        }

        private string FormatLocalCurrency(decimal amount)
        {
            string currencyCode = Settings.Default.AppSetting?.LocalCurrencyCode ?? string.Empty;
            string formattedAmount = AppNumberFormat.FormatAmount(amount);

            return string.IsNullOrWhiteSpace(currencyCode)
                ? formattedAmount
                : $"{formattedAmount} {currencyCode}";
        }

        private void ShowPrintCount()
        {
            int printCount = efMethods.SelectEntityById<TrInvoiceHeader>(trInvoiceHeader?.InvoiceHeaderId).PrintCount;

            txtEdit_PrintCount.Text = printCount.ToString();
        }

        private void btnEdit_CurrAccCode_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            SelectCurrAccAsync();
        }

        //private void btnEdit_CurrAccCode_DoubleClick(object sender, EventArgs e)
        //{
        //    SelectCurrAccAsync();
        //}

        private async Task SelectCurrAccAsync()
        {
            if (!btnEdit_CurrAccCode.Enabled)
                return;

            FormCurrAccList form = new(new byte[] { 1, 2, 3 }, false, trInvoiceHeader.CurrAccCode);

            if (trInvoiceHeader.ProcessCode == "IT")
                form = new FormCurrAccList(new byte[] { 4 }, false, trInvoiceHeader.CurrAccCode);

            if (form.ShowDialog(this) != DialogResult.OK)
                return;

            btnEdit_CurrAccCode.EditValue = form.dcCurrAcc.CurrAccCode;
            UpdateCurrAccDescription();
            btnEdit_CurrAccCode.Focus();
            btnEdit_CurrAccCode.DoValidate();
        }

        private void gV_InvoiceLine_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            GridView gv = sender as GridView;
            gv.SetRowCellValue(e.RowHandle, col_InvoiceHeaderId, trInvoiceHeader.InvoiceHeaderId);
            gv.SetRowCellValue(e.RowHandle, col_InvoiceLineId, Guid.NewGuid());
            gv.SetRowCellValue(e.RowHandle, colCreatedDate, DateTime.Now);
            gv.SetRowCellValue(e.RowHandle, colCreatedUserName, Authorization.CurrAccCode);

            string currencyCode = Settings.Default.AppSetting.LocalCurrencyCode;
            if (!string.IsNullOrEmpty(dcProcess.CustomCurrencyCode))
                currencyCode = dcProcess.CustomCurrencyCode;
            DcCurrency currency = efMethods.SelectEntityById<DcCurrency>(currencyCode);
            if (currency is not null)
            {
                gv.SetRowCellValue(e.RowHandle, colCurrencyCode, currency.CurrencyCode);
                gv.SetRowCellValue(e.RowHandle, colExchangeRate, currency.ExchangeRate);
            }

            if (!string.IsNullOrEmpty(salesPersonCode))
            {
                gv.SetRowCellValue(e.RowHandle, col_SalesPersonCode, salesPersonCode);
            }
            else if (settingStore.SalesmanContinuity)
            {
                int lastRowHandle = gv.GetRowHandle(gv.DataRowCount - 1);
                if (lastRowHandle >= 0)
                {
                    object lastValue = gv.GetRowCellValue(lastRowHandle, col_SalesPersonCode);
                    gv.SetRowCellValue(e.RowHandle, col_SalesPersonCode, lastValue);
                }
            }
        }

        private void gC_InvoiceLine_KeyDown(object sender, KeyEventArgs e)
        {
            GridControl gC = sender as GridControl;
            GridView gV = gC.MainView as GridView;

            StandartKeys(e);

            if (gV.SelectedRowsCount > 0)
            {
                if (e.KeyCode == Keys.Delete && gV.ActiveEditor == null)
                {
                    if (!EnsureInvoiceCanBeChanged())
                        return;

                    string claim = "DeleteLine" + dcProcess.ProcessCode;
                    bool currAccHasClaims = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, claim);
                    if (!currAccHasClaims)
                    {
                        MessageBox.Show(Resources.Common_NoPermission);
                        return;
                    }

                    if (MessageBox.Show(
                            Resources.Form_Invoice_RowDeleteQuestion,
                            Resources.Common_Confirm,
                            MessageBoxButtons.YesNo) != DialogResult.Yes)
                        return;

                    gV.DeleteSelectedRows();
                }

                if (e.KeyCode == Keys.C && e.Control)
                {
                    string cellValue = gV.GetFocusedValue()?.ToString();
                    if (!string.IsNullOrEmpty(cellValue))
                    {
                        Clipboard.SetText(cellValue);
                        e.Handled = true;
                    }
                }

                if (e.KeyCode == Keys.F5)
                {
                    object productCode = gV.GetFocusedRowCellValue(col_ProductCode);
                    if (productCode != null)
                    {
                        DcReport dcReport = efMethods.SelectReport(1004);

                        string filter = "[ProductCode] = '" + productCode + "' and [CurrAccCode] = '" + trInvoiceHeader.CurrAccCode + "'";
                        string activeFilterStr = "[StoreCode] = \'" + Authorization.StoreCode + "\'";
                        FormReportGrid formGrid = new(dcReport.ReportQuery, filter, dcReport, activeFilterStr);
                        formGrid.Show();
                    }
                }
            }
        }

        private void StandartKeys(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
                SelectCurrAccAsync();

            if (e.KeyCode == Keys.F2)
            {
                gV_InvoiceLine.FocusedColumn = col_ProductCode;
                gV_InvoiceLine.ShowEditor();
                if (gV_InvoiceLine.ActiveEditor is ButtonEdit)
                    SelectProduct(gV_InvoiceLine.ActiveEditor);

                gV_InvoiceLine.CloseEditor();

                e.Handled = true;   // Stop the character from being entered into the control.
            }
        }


        private void gV_InvoiceLine_CellValueChanging(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
        }

        private void gV_InvoiceLine_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (e.Value is null)
                return;

            if (e.Column == colUnitOfMeasureId)
            {
                var line = gV_InvoiceLine.GetRow(e.RowHandle) as TrInvoiceLine;
                if (line is not null)
                {
                    line.DcUnitOfMeasure = null;
                    decimal qty = line.Qty;
                    line.Qty = qty;
                    gV_InvoiceLine.RefreshRow(e.RowHandle);
                    UpdatePaidLabels();
                }
                return;
            }

            if (e.Column == colPurchasePrice || e.Column == colWholesalePrice || e.Column == colRetailPrice)
            {
                var line = gV_InvoiceLine.GetRow(e.RowHandle) as TrInvoiceLine;
                if (line is not null && !string.IsNullOrEmpty(line.ProductCode))
                {
                    var trackedProduct = line.DcProduct
                        ?? dbContext.DcProducts.Local.FirstOrDefault(x => x.ProductCode == line.ProductCode)
                        ?? dbContext.DcProducts.Find(line.ProductCode);

                    if (trackedProduct is not null)
                    {
                        line.DcProduct = trackedProduct;
                        decimal val = Convert.ToDecimal(e.Value ?? 0);
                        if (e.Column == colPurchasePrice && trackedProduct.PurchasePrice != val)
                            trackedProduct.PurchasePrice = val;
                        else if (e.Column == colWholesalePrice && trackedProduct.WholesalePrice != val)
                            trackedProduct.WholesalePrice = val;
                        else if (e.Column == colRetailPrice && trackedProduct.RetailPrice != val)
                            trackedProduct.RetailPrice = val;
                    }
                }
                return;
            }

            string value = e.Value.ToString()?.Trim();
            if (string.IsNullOrWhiteSpace(value))
                return;

            DcProduct product = null;

            if (e.Column == col_ProductCode)
                product = efMethods.SelectProduct(value, productTypeArr);
            else if (e.Column == colBarcode)
                product = efMethods.SelectProductByBarcode(value);
            else if (e.Column == colSerialNumberCode)
            {
                product = efMethods.SelectProductBySerialNumber(value);
                if (product is null)
                {
                    string existingProductCode = gV_InvoiceLine.GetRowCellValue(e.RowHandle, col_ProductCode)?.ToString();
                    if (!string.IsNullOrEmpty(existingProductCode))
                        product = efMethods.SelectProduct(existingProductCode, productTypeArr);
                }
            }

            if (product is null)
                return;

            if (e.Column != col_ProductCode)
                gV_InvoiceLine.SetRowCellValue(e.RowHandle, col_ProductCode, product.ProductCode);

            FillRow(e.RowHandle, product);

            gV_InvoiceLine.UpdateCurrentRow();
        }

        private void gV_InvoiceLine_ValidateRow(object sender, ValidateRowEventArgs e)
        {
            //decimal totalNetAmount = CalcNetAmountSummmaryValue();
            //if (CheckCreditLimitExceeded(trInvoiceHeader?.CurrAccCode, totalNetAmount, out _, out _))
            //{
            //    e.Valid = false;
            //    e.ErrorText = Resources.Form_Invoice_CreditLimitExceeded;
            //}
        }

        private void gV_InvoiceLine_InvalidRowException(object sender, InvalidRowExceptionEventArgs e)
        {
            e.ExceptionMode = ExceptionMode.DisplayError;
            e.WindowCaption = Resources.Common_Attention;
        }

        private void gV_InvoiceLine_ValidatingEditor(object sender, BaseContainerValidateEditorEventArgs e)
        {
            var view = (GridView)sender;
            var column = (e as EditFormValidateEditorEventArgs)?.Column ?? view.FocusedColumn;
            var tr = view.GetFocusedRow() as TrInvoiceLine;

            // If we can't validate safely, do nothing.
            if (column == null || tr == null)
                return;

            string input = (e.Value ?? string.Empty).ToString();

            // Normalize empty input -> default numeric or null (and exit)
            if (string.IsNullOrWhiteSpace(input))
            {
                e.Value = GetEmptyValueForColumn(column);
                return;
            }

            // --- Local helpers --------------------------------------------------------
            void SetError(string msg)
            {
                e.Valid = false;
                e.ErrorText = msg;
            }

            bool IsProductIdentityColumn()
                => column == colBarcode || column == col_ProductCode || column == colSerialNumberCode;

            bool IsStockSensitiveProcess()
                => new[] { "RP", "WP", "RS", "WS", "IS", "IT" }.Contains(trInvoiceHeader?.ProcessCode);

            bool ShouldCheckStock()
            {
                // Stock check only for stock-sensitive processes.
                if (!IsStockSensitiveProcess()) return false;

                bool dirIn = Convert.ToBoolean(CustomExtensions.DirectionIsIn(trInvoiceHeader.ProcessCode));
                // Check stock only when the effective direction is OUT (depleting stock).
                // For returns the direction is flipped: a sale-return brings goods IN → skip stock check.
                return (!trInvoiceHeader.IsReturn && !dirIn) || (trInvoiceHeader.IsReturn && dirIn);
            }

            string ResolveWarehouse()
            {
                var wh = lUE_WarehouseCode.EditValue?.ToString();

                // For IT returns, you were checking ToWarehouse
                if (trInvoiceHeader.IsReturn && trInvoiceHeader.ProcessCode == "IT")
                    wh = lUE_ToWarehouseCode.EditValue?.ToString();

                return wh;
            }

            bool PermitNegativeStock()
                => Convert.ToBoolean(lUE_WarehouseCode.GetColumnValue("PermitNegativeStock"));

            bool IsServiceProduct(string productCode)
                => efMethods.SelectEntityById<DcProduct>(productCode)?.ProductTypeCode == 3;

            void ValidateStock(string productCode, decimal qtyToCompare, decimal qtyDeltaForBalanceCalc, string serialNumberCode = null)
            {
                if (!ShouldCheckStock()) return;
                if (string.IsNullOrWhiteSpace(productCode)) return;
                if (IsServiceProduct(productCode)) return;

                string wh = ResolveWarehouse();
                decimal balance = CalcProductBalance(tr, productCode, wh, qtyDeltaForBalanceCalc, serialNumberCode);

                if (!PermitNegativeStock() && qtyToCompare > balance)
                    SetError(Resources.Form_Invoice_NoStockQuantity);
            }

            // -------------------------------------------------------------------------

            if (column.FieldName.StartsWith("Feature_"))
            {
                if (column.Tag == null) return;
                int featureTypeId = Convert.ToInt32(column.Tag);

                bool isValid = dbContext.DcInvoiceLineFeatures
                    .AsNoTracking()
                    .Any(x => x.InvoiceLineFeatureTypeId == featureTypeId && x.InvoiceLineFeatureCode == input);

                if (!isValid)
                {
                    SetError(Resources.Common_InvalidValue);
                    return;
                }
                return;
            }

            if (IsProductIdentityColumn())
            {
                var product = ResolveProduct(column, input, tr, out string errorMsg);
                if (product == null)
                {
                    SetError(errorMsg);
                    return;
                }

                // Prevent changing product if dependent operations exist
                if (HasMismatchingProductInReturnLines(tr, product.ProductCode))
                {
                    SetError(Resources.Form_Invoice_ReturnOperationExists_CannotChangeProductCode);
                    return;
                }

                if (HasMismatchingProductInWaybillLines(tr, product.ProductCode))
                {
                    SetError(Resources.Form_Invoice_HandOverOperationExists_CannotChangeProductCode);
                    return;
                }

                if (tr.RelatedLineId is not null)
                {
                    if (HasMismatchingProductInRelatedReturnLine(tr, product.ProductCode))
                    {
                        SetError(Resources.Form_Invoice_RelatedReturnLineExists_CannotChangeProductCode);
                        return;
                    }

                    if (HasMismatchingProductInRelatedHandOverLine(tr, product.ProductCode))
                    {
                        SetError(Resources.Form_Invoice_RelatedHandOverLineExists_CannotChangeProductCode);
                        return;
                    }
                }

                // Stock check: compare current qty vs balance (same as your original)
                string serialNumberForBalance = column == colSerialNumberCode ? input : null;
                ValidateStock(product.ProductCode, tr.Qty, qtyDeltaForBalanceCalc: 0, serialNumberCode: serialNumberForBalance);
                if (!e.Valid) return;

                // Credit limit check for product entry
                decimal priceProduct = GetProductPriceByProcess(product);
                decimal oldLineNet = Convert.ToDecimal(gV_InvoiceLine.GetFocusedRowCellValue(colNetAmountLoc) ?? 0);
                decimal qty = tr.Qty != 0 ? tr.Qty : 1m;
                decimal disc = tr.PosDiscount;
                decimal newLineNet = qty * (priceProduct - (priceProduct * disc / 100));
                decimal projectedInvoiceTotal = CalcNetAmountSummmaryValue() - oldLineNet + newLineNet;

                if (CheckCreditLimitExceeded(trInvoiceHeader?.CurrAccCode, projectedInvoiceTotal, out _, out _))
                {
                    SetError(Resources.Form_Invoice_CreditLimitExceeded);
                    return;
                }

                return;
            }

            if (column == colQty)
            {
                if (!decimal.TryParse(e.Value?.ToString(), out decimal newQty))
                {
                    SetError(Resources.Common_InvalidNumber);
                    return;
                }

                // Stock check for qty edit
                ValidateStock(tr.ProductCode, newQty, qtyDeltaForBalanceCalc: 0);
                if (!e.Valid) return;

                // Return qty cannot be less than existing return operations
                decimal returnSum = Math.Abs(
                    efMethods.SelectReturnLinesByInvoiceLine(tr.InvoiceLineId)
                             .Sum(x => x.QtyIn - x.QtyOut)
                );

                if (newQty < returnSum)
                {
                    SetError(string.Format(Resources.Form_Invoice_ReturnQtyLessThanExisting, returnSum));
                    return;
                }

                // Return qty cannot exceed original sale qty (when invoice is return)
                var invoiceLines = efMethods.SelectInvoiceLineByReturnLine(tr.RelatedLineId, tr.TrInvoiceHeader?.ProcessCode);
                decimal invoiceSum = Math.Abs(invoiceLines.Sum(x => x.QtyIn - x.QtyOut));

                if (trInvoiceHeader.IsReturn && invoiceLines.Any() && newQty > invoiceSum)
                {
                    SetError(string.Format(Resources.Form_Invoice_ReturnQtyGreaterThanSale, invoiceSum));
                    return;
                }

                // Handover qty cannot be less than delivered qty
                decimal waybillSum = Math.Abs(
                    efMethods.SelectWaybillByInvoiceLine(tr.InvoiceLineId)
                             .Sum(x => x.QtyIn - x.QtyOut)
                );

                if (newQty < waybillSum)
                {
                    SetError(string.Format(Resources.Form_Invoice_HandOverQtyLessThanDelivery, waybillSum));
                    return;
                }

                // Work order (?) cannot exceed related invoice qty
                decimal invoiceSum2 = Math.Abs(
                    efMethods.SelectInvoiceLinesByLineId(tr.RelatedLineId)
                             .Sum(x => x.QtyIn - x.QtyOut)
                );

                if (trInvoiceHeader.ProcessCode == "WO" && newQty > invoiceSum2)
                {
                    SetError(string.Format(Resources.Form_Invoice_HandOverQtyGreaterThanSale, invoiceSum2));
                    return;
                }

                // Credit limit check
                decimal oldLineNet = Convert.ToDecimal(gV_InvoiceLine.GetFocusedRowCellValue(colNetAmountLoc) ?? 0);
                decimal price = Convert.ToDecimal(gV_InvoiceLine.GetFocusedRowCellValue(colPriceLoc) ?? 0);
                decimal disc = Convert.ToDecimal(gV_InvoiceLine.GetFocusedRowCellValue(col_PosDiscount) ?? 0);
                decimal newLineNet = newQty * (price - (price * disc / 100));
                decimal projectedInvoiceTotal = CalcNetAmountSummmaryValue() - oldLineNet + newLineNet;

                if (CheckCreditLimitExceeded(trInvoiceHeader?.CurrAccCode, projectedInvoiceTotal, out _, out _))
                {
                    SetError(Resources.Form_Invoice_CreditLimitExceeded);
                    return;
                }

                // Stock balance warning notification
                if (Settings.Default.AppSetting.NotifyBalanceWarningLevel
                    && new[] { "RS", "WS", "IS" }.Contains(trInvoiceHeader.ProcessCode)
                    && !string.IsNullOrEmpty(tr.ProductCode))
                {
                    DcProduct warningProduct = efMethods.SelectEntityById<DcProduct>(tr.ProductCode);
                    if (warningProduct != null && warningProduct.BalanceWarningLevel > 0)
                    {
                        string wh = ResolveWarehouse();
                        decimal remainingBalance = CalcProductBalance(tr, tr.ProductCode, wh, 0) - newQty;
                        if (remainingBalance <= warningProduct.BalanceWarningLevel)
                        {
                            alertControl1.Show(this,
                                "Stok Xəbərdarlığı",
                                $"{warningProduct.ProductDesc}: Qalıq {remainingBalance:n2} (Limit: {warningProduct.BalanceWarningLevel:n2})",
                                "", (Image)null, null);
                        }
                    }
                }

                return;
            }

            if (column == col_Price || column == colPriceLoc)
            {
                if (!decimal.TryParse(e.Value?.ToString(), out decimal newPrice))
                {
                    SetError(Resources.Common_InvalidNumber);
                    return;
                }

                decimal oldLineNet = Convert.ToDecimal(gV_InvoiceLine.GetFocusedRowCellValue(colNetAmountLoc) ?? 0);
                decimal qty = Convert.ToDecimal(gV_InvoiceLine.GetFocusedRowCellValue(colQty) ?? 0);
                decimal disc = Convert.ToDecimal(gV_InvoiceLine.GetFocusedRowCellValue(col_PosDiscount) ?? 0);
                decimal newLineNet = qty * (newPrice - (newPrice * disc / 100));
                decimal projectedInvoiceTotal = CalcNetAmountSummmaryValue() - oldLineNet + newLineNet;

                if (CheckCreditLimitExceeded(trInvoiceHeader?.CurrAccCode, projectedInvoiceTotal, out _, out _))
                {
                    SetError(Resources.Form_Invoice_CreditLimitExceeded);
                    return;
                }

                return;
            }

            if (column == col_PosDiscount)
            {
                if (!decimal.TryParse(e.Value?.ToString(), out decimal newDisc))
                {
                    SetError(Resources.Common_InvalidNumber);
                    return;
                }

                decimal oldLineNet = Convert.ToDecimal(gV_InvoiceLine.GetFocusedRowCellValue(colNetAmountLoc) ?? 0);
                decimal qty = Convert.ToDecimal(gV_InvoiceLine.GetFocusedRowCellValue(colQty) ?? 0);
                decimal price = Convert.ToDecimal(gV_InvoiceLine.GetFocusedRowCellValue(colPriceLoc) ?? 0);
                decimal newLineNet = qty * (price - (price * newDisc / 100));
                decimal projectedInvoiceTotal = CalcNetAmountSummmaryValue() - oldLineNet + newLineNet;

                if (CheckCreditLimitExceeded(trInvoiceHeader?.CurrAccCode, projectedInvoiceTotal, out _, out _))
                {
                    SetError(Resources.Form_Invoice_CreditLimitExceeded);
                    return;
                }

                return;
            }

            if (column == col_SalesPersonCode)
            {
                var acc = efMethods.SelectSalesPerson(input);
                if (acc == null || acc.CurrAccTypeCode != CurrAccType.Personnel)
                {
                    SetError(Resources.Form_Invoice_SalesPersonNotFound);
                    return;
                }

                return;
            }

            if (column == colWorkerCode)
            {
                var acc = efMethods.SelectWorker(input);
                if (acc == null || acc.CurrAccTypeCode != CurrAccType.Personnel)
                {
                    SetError(Resources.Form_Invoice_WorkerNotFound);
                    return;
                }

                return;
            }
        }

        private object GetEmptyValueForColumn(GridColumn column)
        {
            var type = column.ColumnType ?? typeof(string);
            var code = Type.GetTypeCode(type);

            return code switch
            {
                TypeCode.Int16 or TypeCode.Int32 or TypeCode.Int64
                or TypeCode.Decimal or TypeCode.Double or TypeCode.Single
                or TypeCode.Byte => Activator.CreateInstance(type), // default numeric = 0
                _ => null
            };
        }

        private DcProduct ResolveProduct(GridColumn column, string input, TrInvoiceLine tr, out string errorMsg)
        {
            errorMsg = null;
            DcProduct product = null;

            if (column == col_ProductCode)
            {
                product = efMethods.SelectProduct(input, productTypeArr);
            }
            else if (column == colBarcode)
            {
                product = efMethods.SelectProductByBarcode(input);
            }
            else if (column == colSerialNumberCode)
            {
                product = efMethods.SelectProductBySerialNumber(input);

                if (product == null && tr != null && !string.IsNullOrEmpty(tr.ProductCode))
                {
                    product = efMethods.SelectProduct(tr.ProductCode, productTypeArr);
                }

                if (product == null)
                {
                    errorMsg = Resources.Form_Invoice_SerialNumberNotFound;
                    return null;
                }
            }

            if (product == null)
            {
                string entityName = new string[] { "EX", "EI" }.Contains(dcProcess.ProcessCode)
                    ? Resources.Form_Invoice_Expense
                    : Resources.Form_Invoice_Product;

                errorMsg = string.Format(Resources.Form_Invoice_EntityNotFoundOrDisabled, entityName);
                return null;
            }

            return product;
        }

        private bool HasMismatchingProductInReturnLines(TrInvoiceLine tr, string newProductCode)
        {
            string existing = efMethods.SelectReturnLinesByInvoiceLine(tr.InvoiceLineId)
                                       .FirstOrDefault()?.ProductCode;
            return !string.IsNullOrEmpty(existing) && existing != newProductCode;
        }

        private bool HasMismatchingProductInWaybillLines(TrInvoiceLine tr, string newProductCode)
        {
            string existing = efMethods.SelectWaybillByInvoiceLine(tr.InvoiceLineId)
                                       .FirstOrDefault()?.ProductCode;
            return !string.IsNullOrEmpty(existing) && existing != newProductCode;
        }

        private bool HasMismatchingProductInRelatedReturnLine(TrInvoiceLine tr, string newProductCode)
        {
            string existing = efMethods.SelectInvoiceLineByReturnLine(tr.RelatedLineId, tr.TrInvoiceHeader.ProcessCode)
                                       .FirstOrDefault()?.ProductCode;
            return !string.IsNullOrEmpty(existing) && existing != newProductCode;
        }

        private bool HasMismatchingProductInRelatedHandOverLine(TrInvoiceLine tr, string newProductCode)
        {
            string existing = efMethods.SelectInvoiceLinesByLineId(tr.RelatedLineId)
                                       .FirstOrDefault()?.ProductCode;
            return !string.IsNullOrEmpty(existing) && existing != newProductCode;
        }


        private void gV_InvoiceLine_InvalidValueException(object sender, InvalidValueExceptionEventArgs e)
        {
            e.ExceptionMode = ExceptionMode.DisplayError;
            e.WindowCaption = Resources.Common_Attention;
        }

        private bool IsCreditLimitSensitiveProcess()
        {
            if (trInvoiceHeader is null) return false;
            bool? dirIn = CustomExtensions.DirectionIsIn(trInvoiceHeader.ProcessCode, trInvoiceHeader.IsReturn);
            return dirIn == false;
        }

        private bool CheckCreditLimitExceeded(string? currAccCode, decimal projectedInvoiceTotal, out decimal projectedBalance, out decimal creditLimit)
        {
            projectedBalance = 0;
            creditLimit = 0;

            if (string.IsNullOrWhiteSpace(currAccCode) || !IsCreditLimitSensitiveProcess())
                return false;

            DcCurrAcc curr = efMethods.SelectCurrAcc(currAccCode);
            if (curr is null || curr.CreditLimit <= 0)
                return false;

            creditLimit = curr.CreditLimit;
            decimal balanceBefore = efMethods.SelectCurrAccBalance(
                currAccCode,
                trInvoiceHeader.DocumentDate.Add(trInvoiceHeader.DocumentTime),
                trInvoiceHeader.InvoiceHeaderId);

            projectedBalance = balanceBefore - projectedInvoiceTotal;
            return projectedBalance < -creditLimit;
        }

        private decimal GetProductPriceByProcess(DcProduct product)
        {
            if (product is null) return 0m;
            return Settings.Default.AppSetting.UsePriceList
                ? efMethods.SelectPriceByProcess(dcProcess.ProcessCode, product.ProductCode)
                : dcProcess.ProcessCode switch
                {
                    "RP" or "CI" or "CO" => product.PurchasePrice,
                    "RS" => product.RetailPrice,
                    "WS" => product.WholesalePrice,
                    _ => 0m
                };
        }

        private decimal CalcNetAmountSummmaryValue()
        {
            decimal sum = 0;

            for (int i = 0; i < gV_InvoiceLine.DataRowCount; i++)
            {
                object value = gV_InvoiceLine.GetRowCellValue(i, colNetAmountLoc);

                if (value != null && value != DBNull.Value)
                    sum += Convert.ToDecimal(value);
            }

            return sum;
            //return (decimal)colNetAmountLoc.SummaryItem.SummaryValue
        }

        private decimal CalcAmountSummmaryValue()
        {
            decimal sum = 0;

            for (int i = 0; i < gV_InvoiceLine.DataRowCount; i++)
            {
                object value = gV_InvoiceLine.GetRowCellValue(i, colAmountLoc);

                if (value != null && value != DBNull.Value)
                    sum += Convert.ToDecimal(value);
            }

            return sum;
            //return (decimal)colAmountLoc.SummaryItem.SummaryValue
        }

        private decimal CalcProductBalance(TrInvoiceLine trInvoiceLine, string productCode, string wareHouse, decimal presentQty = 0, string serialNumberOverride = null)
        {
            if (trInvoiceLine is not null && !String.IsNullOrEmpty(productCode))
            {
                Guid? excludeLineId = trInvoiceLine.InvoiceLineId != Guid.Empty ? trInvoiceLine.InvoiceLineId : null;

                decimal productBalance = efMethods.SelectProductBalance(productCode, wareHouse, excludeLineId);

                string serialNumber = serialNumberOverride ?? trInvoiceLine.SerialNumberCode;
                if (!String.IsNullOrEmpty(serialNumber))
                {
                    var (snIn, snOut) = efMethods.SelectSerialNumberInOut(productCode, wareHouse, serialNumber, excludeLineId);

                    decimal snAvailable = snIn - snOut;

                    return Math.Min(productBalance, Math.Max(0m, snAvailable));
                }
                else
                {
                    return productBalance;
                }
            }
            else return 0;
        }

        private void repoBtnEdit_ProductCode_ButtonPressed(object sender, ButtonPressedEventArgs e)
        {
            SelectProduct(sender);
        }

        private void repoBtnEdit_SalesPersonCode_ButtonPressed(object sender, ButtonPressedEventArgs e)
        {
            SelectSalesPerson(sender);
        }

        private void repoBtnEdit_WorkerCode_ButtonPressed(object sender, ButtonPressedEventArgs e)
        {
            SelectWorker(sender);
        }

        private void repoBtnEdit_SerialNumberCode_ButtonPressed(object sender, ButtonPressedEventArgs e)
        {
            ButtonEdit editor = (ButtonEdit)sender;
            string productCode = gV_InvoiceLine.GetFocusedRowCellValue(col_ProductCode)?.ToString();

            using FormCommonList<DcSerialNumber> form = new("SN", nameof(DcSerialNumber.SerialNumberCode), editor.EditValue?.ToString(), nameof(DcSerialNumber.ProductCode), productCode);

            try
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    editor.EditValue = form.Value_Id;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        // Double-click lookup shortcut is disabled for now. Keep this block for future use.
        //BaseEdit editorCustom;
        private void gV_InvoiceLine_ShownEditor(object sender, EventArgs e)
        {
            AppNumberFormat.ConfigureActiveEditor(gV_InvoiceLine);

            // Double-click lookup shortcut is disabled for now. Keep this block for future use.
            //GridView view = sender as GridView;
            //editorCustom = view.ActiveEditor;
            //editorCustom.DoubleClick += editor_DoubleClick;
        }

        void gV_InvoiceLine_HiddenEditor(object sender, EventArgs e)
        {
            // Double-click lookup shortcut is disabled for now. Keep this block for future use.
            //editorCustom.DoubleClick -= editor_DoubleClick;
            //editorCustom = null;
        }

        private void gV_InvoiceLine_DoubleClick(object sender, EventArgs e)
        {
        }

        // Double-click lookup shortcut is disabled for now. Keep this method for future use.
        //void editor_DoubleClick(object sender, EventArgs e)
        //{
        //    BaseEdit editor = (BaseEdit)sender;
        //    GridControl grid = editor.Parent as GridControl;
        //    GridView view = grid.FocusedView as GridView;
        //    Point pt = grid.PointToClient(Control.MousePosition);
        //    GridHitInfo info = view.CalcHitInfo(pt);
        //    if (info.InRow || info.InRowCell)
        //    {
        //        if (info.Column == col_ProductCode)
        //            SelectProduct(sender);
        //        else if (info.Column == col_SalesPersonCode)
        //            SelectSalesPerson(sender);
        //        else if (info.Column == colWorkerCode)
        //            SelectWorker(sender);
        //    }
        //}

        private void SelectSalesPerson(object sender)
        {
            ButtonEdit editor = (ButtonEdit)sender;

            string value = editor.EditValue?.ToString();

            using FormCurrAccList form = new(new byte[] { 3 }, false, value, new byte[] { 1 });

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                editor.EditValue = form.dcCurrAcc.CurrAccCode;
                gV_InvoiceLine.PostEditor();
            }
        }

        private void SelectWorker(object sender)
        {
            ButtonEdit editor = (ButtonEdit)sender;

            string value = editor.EditValue?.ToString();

            using FormCurrAccList form = new(new byte[] { 3 }, false, value, new byte[] { 3 });

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                editor.EditValue = form.dcCurrAcc.CurrAccCode;
            }
        }

        private void SelectProduct(object sender)
        {
            string productCode = "";
            if (gV_InvoiceLine.GetFocusedRowCellValue(col_ProductCode) != null)
                productCode = gV_InvoiceLine.GetFocusedRowCellValue(col_ProductCode).ToString();

            if (Settings.Default.AppSetting?.ProductsFormKeepActive == true)
            {
                ShowProductsFormKeepActive(productCode);
                return;
            }

            ButtonEdit editor = (ButtonEdit)sender;
            using FormProductList form = new(productTypeArr, false, productCode);

            try
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    editor.EditValue = form.dcProduct?.ProductCode;

                    if (!gV_InvoiceLine.PostEditor()) // 🔹 Post editor to trigger ValidatingEditor for the ProductCode cell
                        return; // validation failed in ValidatingEditor

                    gV_InvoiceLine.FocusedColumn = colQty;
                    gV_InvoiceLine.ShowEditor();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void ShowProductsFormKeepActive(string productCode)
        {
            if (productsForm is null || productsForm.IsDisposed)
            {
                productsForm = new FormProductList(productTypeArr, false, productCode);
                productsForm.ProductSelected += ProductsForm_ProductSelected;
                productsForm.FormClosed += ProductsForm_FormClosed;
                productsForm.Show(this);
                return;
            }

            productsForm.FocusProduct(productCode);
            if (productsForm.WindowState == FormWindowState.Minimized)
                productsForm.WindowState = FormWindowState.Normal;

            productsForm.Activate();
            productsForm.BringToFront();
        }

        private void ProductsForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (ReferenceEquals(sender, productsForm))
                productsForm = null;
        }

        private void ProductsForm_ProductSelected(object? sender, EventArgs e)
        {
            if (sender is FormProductList form)
                ApplySelectedProduct(form.dcProduct?.ProductCode);
        }

        private bool ApplySelectedProduct(string? productCode)
        {
            if (string.IsNullOrWhiteSpace(productCode))
                return false;

            gC_InvoiceLine.Focus();
            gV_InvoiceLine.FocusedColumn = col_ProductCode;
            gV_InvoiceLine.ShowEditor();

            if (gV_InvoiceLine.ActiveEditor is BaseEdit editor)
            {
                editor.EditValue = productCode;

                if (!gV_InvoiceLine.PostEditor())
                    return false;
            }
            else
            {
                gV_InvoiceLine.SetFocusedRowCellValue(col_ProductCode, productCode);
            }

            gV_InvoiceLine.FocusedColumn = colQty;
            gV_InvoiceLine.ShowEditor();

            return true;
        }

        private void gV_InvoiceLine_RowUpdated(object sender, RowObjectEventArgs e)
        {
            if (Settings.Default.AppSetting.AutoSave)
                SaveInvoice();

            UpdateInstallmentLabels();
        }

        private void gV_InvoiceLine_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {

        }

        private void gV_InvoiceLine_RowDeleted(object sender, RowDeletedEventArgs e)
        {
            if (Settings.Default.AppSetting.AutoSave)
                SaveInvoice();

            UpdateInstallmentLabels();
        }

        private void gV_InvoiceLine_RowDeleting(object sender, RowDeletingEventArgs e)
        {
            if (!EnsureInvoiceCanBeChanged())
            {
                e.Cancel = true;
                return;
            }

            GridView view = sender as GridView;
            Guid invoiceLineId = (Guid)view.GetRowCellValue(e.RowHandle, col_InvoiceLineId);

            if (efMethods.ReturnExistByInvoiceLine(invoiceLineId))
            {
                e.Cancel = true;
                XtraMessageBox.Show(
                    Resources.Form_Invoice_ProductHasReturn,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            if (efMethods.WaybillExistByInvoiceLine(invoiceLineId))
            {
                e.Cancel = true;
                XtraMessageBox.Show(
                    Resources.Form_Invoice_ProductHasDelivery,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        /// <summary>Satıcı bonusunu sinxronlaşdırır; xəta satışın saxlanmasını bloklamır, yalnız xəbərdarlıq göstərilir.</summary>
        private void SyncSalesBonusSafe(Guid invoiceHeaderId)
        {
            try
            {
                new SalesBonusService().SyncInvoice(invoiceHeaderId, Authorization.CurrAccCode);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, ex.InnerException?.Message ?? ex.Message, Resources.Entity_SalesBonusTxn, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>Faktura silinməzdən əvvəl ona aid satıcı bonuslarını mənfi sətirlərlə ləğv edir.</summary>
        private void ReverseSalesBonusSafe(Guid invoiceHeaderId)
        {
            try
            {
                new SalesBonusService().ReverseInvoiceBeforeDelete(invoiceHeaderId, Authorization.CurrAccCode);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, ex.InnerException?.Message ?? ex.Message, Resources.Entity_SalesBonusTxn, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private bool SaveInvoice()
        {
            if (trInvoiceHeader is null)
                return false;

            if (!EnsureInvoiceCanBeChanged())
                return false;

            if (!_lockService.IsLockOwnedByMe("Invoice", trInvoiceHeader.InvoiceHeaderId,
                Authorization.CurrAccCode, _appInstanceId, _formInstanceId))
            {
                _isClosingByLockEvent = true;
                XtraMessageBox.Show(
                    Resources.Message_DocumentLockOwnershipLost,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                Close();
                return false;
            }

            if (new[] { "IT" }.Contains(trInvoiceHeader.ProcessCode))
            {
                if (Settings.Default.AppSetting.TransferAutoApprove)
                    trInvoiceHeader.TransferApprovalStatus = TransferApprovalStatus.AutoApproved;
                else
                    trInvoiceHeader.TransferApprovalStatus = TransferApprovalStatus.Pending;
            }

            if (IsInstallmentProcess())
                EnsureInstallment();

            decimal totalInvoiceAmount = CalcNetAmountSummmaryValue();
            if (CheckCreditLimitExceeded(trInvoiceHeader.CurrAccCode, totalInvoiceAmount, out _, out _))
            {
                XtraMessageBox.Show(
                    Resources.Form_Invoice_CreditLimitExceeded,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            List<(string ProductCode, string WarehouseCode)> stockWarningTargets = GetInvoiceStockWarningTargets();

            if (trInvoiceHeader.ProcessCode == "IT" && Settings.Default.AppSetting.TransferAutoApprove)
                SaveAutoApprovedTransfer();
            else
                dbContext.SaveChanges(false, Authorization.CurrAccCode);

            dbContext.ChangeTracker.AcceptAllChanges();
            ScanProductStockWarningsAfterSave(stockWarningTargets);

            if (_pendingPaymentCurrAccUpdate)
            {
                efMethods.UpdatePaymentsCurrAccCode(trInvoiceHeader.InvoiceHeaderId, trInvoiceHeader.CurrAccCode);
                _pendingPaymentCurrAccUpdate = false;
            }

            if (new[] { "EX", "EI" }.Contains(trInvoiceHeader.ProcessCode))
            {
                _paymentService.RebuildPaymentsFromInvoice(trInvoiceHeader, trInvoiceHeader.CashRegisterCode);

                UpdatePaidLabels();
            }

            var result = _loyaltyService.SyncInvoiceEarn(trInvoiceHeader);
            txt_LoyaltyEarn.EditValue = result.EarnAmount;

            SyncSalesBonusSafe(trInvoiceHeader.InvoiceHeaderId);

            if (IsInstallmentProcess())
            {
                EnsureInstallment();
                SaveInstallmentGarantors();
                UpdateInstallmentLabels();
            }

            // Send WhatsApp product purchase notification for IS process
            if (new[] { "IS" }.Contains(trInvoiceHeader.ProcessCode) && !string.IsNullOrEmpty(trInvoiceHeader.CurrAccCode))
            {
                string currAccCode = trInvoiceHeader.CurrAccCode;
                List<string> phoneNums = efMethods.SelectCurrAccWhatsappRecipients(currAccCode);

                if (phoneNums.Count > 0)
                {
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            using subContext notifyDb = new();
                            Foxoft.AppCode.Service.NotificationService notificationService = new(notifyDb);

                            var customer = notifyDb.DcCurrAccs.FirstOrDefault(c => c.CurrAccCode == currAccCode);
                            var store = customer != null ? notifyDb.DcCurrAccs.FirstOrDefault(c => c.CurrAccCode == trInvoiceHeader.StoreCode || c.CurrAccCode == customer.StoreCode) : null;
                            if (store == null)
                                store = notifyDb.DcCurrAccs.FirstOrDefault(c => c.CurrAccCode == Authorization.StoreCode);

                            var receivers = phoneNums
                                .Where(p => !string.IsNullOrWhiteSpace(p))
                                .Select(p => new NotificationChannelReceiver(NotificationChannels.WhatsApp, p, BodyOnly: true))
                                .ToList();

                            if (receivers.Count > 0)
                            {
                                var placeholders = new Dictionary<string, string>
                                {
                                    ["CurrAccCode"] = currAccCode,
                                    ["CurrAccDesc"] = customer?.CurrAccDesc ?? string.Empty,
                                    ["PhoneNum"] = customer?.PhoneNum ?? string.Empty,
                                    ["StoreCode"] = trInvoiceHeader.StoreCode ?? string.Empty,
                                    ["StoreDesc"] = store?.CurrAccDesc ?? trInvoiceHeader.StoreCode ?? string.Empty,
                                    ["StorePhone"] = store?.PhoneNum ?? string.Empty,
                                    ["DocumentNumber"] = trInvoiceHeader.DocumentNumber ?? string.Empty
                                };

                                string notificationKey = $"{NotificationTypeCodes.ProductPurchase}:Invoice:{trInvoiceHeader.InvoiceHeaderId}";

                                await notificationService.CreateOrUpdateAsync(new NotificationCreateRequest(
                                    NotificationTypeCode: NotificationTypeCodes.ProductPurchase,
                                    NotificationKey: notificationKey,
                                    Severity: NotificationSeverities.Info,
                                    EntityType: NotificationEntityTypes.Invoice,
                                    EntityKey: trInvoiceHeader.InvoiceHeaderId.ToString(),
                                    StoreCode: trInvoiceHeader.StoreCode,
                                    Placeholders: placeholders,
                                    ChannelReceivers: receivers
                                ));

                                NotificationOutboxService outboxService = new(notifyDb);
                                await outboxService.ProcessPendingAsync();
                            }
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.Print($"ProductPurchase notification error: {ex.Message}");
                        }
                    });
                }
            }

            SaveSession();
            Tag = btnEdit_DocNum.EditValue;

            if (IsCampaignEnabled && !_isApplyingCampaign)
            {
                RecalcCampaignsIfNeeded();
                AutoApplyCampaignsIfConfigured();
            }

            return true;
        }

        private List<(string ProductCode, string WarehouseCode)> GetInvoiceStockWarningTargets()
        {
            dbContext.ChangeTracker.DetectChanges();

            if (trInvoiceHeader is null)
                return new List<(string ProductCode, string WarehouseCode)>();

            EntityEntry<TrInvoiceHeader> headerEntry = dbContext.Entry(trInvoiceHeader);
            string? originalProcessCode = GetOriginalString(headerEntry, nameof(TrInvoiceHeader.ProcessCode));

            if (!IsStockBalanceProcess(trInvoiceHeader.ProcessCode)
                && !IsStockBalanceProcess(originalProcessCode))
                return new List<(string ProductCode, string WarehouseCode)>();

            string? currentWarehouseCode = trInvoiceHeader.WarehouseCode;
            string? originalWarehouseCode = GetOriginalString(headerEntry, nameof(TrInvoiceHeader.WarehouseCode));
            if (headerEntry.State == EntityState.Added || headerEntry.State == EntityState.Detached)
                originalWarehouseCode = null;

            Dictionary<string, (string ProductCode, string WarehouseCode)> targets = new(StringComparer.OrdinalIgnoreCase);

            foreach (EntityEntry<TrInvoiceLine> entry in dbContext.ChangeTracker.Entries<TrInvoiceLine>())
            {
                if (!LineBelongsToCurrentInvoice(entry)
                    || !HasLineStockBalanceChange(entry))
                    continue;

                AddLineStockTargets(entry, currentWarehouseCode, originalWarehouseCode, targets);
            }

            if (HasHeaderWarehouseStockBalanceChange(headerEntry, currentWarehouseCode, originalWarehouseCode))
            {
                foreach (TrInvoiceLine line in EnumerateCurrentInvoiceLines())
                {
                    if (!HasStockQuantity(line.QtyIn, line.QtyOut))
                        continue;

                    AddStockTarget(line.ProductCode, currentWarehouseCode, targets);
                    AddStockTarget(line.ProductCode, originalWarehouseCode, targets);
                }
            }

            return targets.Values.ToList();
        }

        private bool LineBelongsToCurrentInvoice(EntityEntry<TrInvoiceLine> entry)
        {
            Guid? originalInvoiceHeaderId = GetOriginalGuid(entry, nameof(TrInvoiceLine.InvoiceHeaderId));

            return entry.Entity.InvoiceHeaderId == trInvoiceHeader.InvoiceHeaderId
                || originalInvoiceHeaderId == trInvoiceHeader.InvoiceHeaderId;
        }

        private static bool HasLineStockBalanceChange(EntityEntry<TrInvoiceLine> entry)
        {
            decimal currentQtyIn = entry.Entity.QtyIn;
            decimal currentQtyOut = entry.Entity.QtyOut;

            if (entry.State == EntityState.Added)
                return HasStockQuantity(currentQtyIn, currentQtyOut);

            decimal originalQtyIn = GetOriginalDecimal(entry, nameof(TrInvoiceLine.QtyIn));
            decimal originalQtyOut = GetOriginalDecimal(entry, nameof(TrInvoiceLine.QtyOut));

            if (entry.State == EntityState.Deleted)
                return HasStockQuantity(originalQtyIn, originalQtyOut);

            if (entry.State != EntityState.Modified)
                return false;

            bool hasStockQuantity = HasStockQuantity(currentQtyIn, currentQtyOut)
                || HasStockQuantity(originalQtyIn, originalQtyOut);

            return hasStockQuantity
                && (HasPropertyValueChanged(entry, nameof(TrInvoiceLine.InvoiceHeaderId))
                    || HasPropertyValueChanged(entry, nameof(TrInvoiceLine.ProductCode))
                    || HasPropertyValueChanged(entry, nameof(TrInvoiceLine.QtyIn))
                    || HasPropertyValueChanged(entry, nameof(TrInvoiceLine.QtyOut)));
        }

        private static bool HasHeaderWarehouseStockBalanceChange(
            EntityEntry<TrInvoiceHeader> headerEntry,
            string? currentWarehouseCode,
            string? originalWarehouseCode)
        {
            return headerEntry.State == EntityState.Modified
                && !string.Equals(currentWarehouseCode, originalWarehouseCode, StringComparison.OrdinalIgnoreCase);
        }

        private IEnumerable<TrInvoiceLine> EnumerateCurrentInvoiceLines()
        {
            if (trInvoiceLinesBindingSource?.List is IEnumerable invoiceLines)
            {
                foreach (object item in invoiceLines)
                {
                    if (item is TrInvoiceLine line && line.InvoiceHeaderId == trInvoiceHeader.InvoiceHeaderId)
                        yield return line;
                }
            }
            else if (trInvoiceHeader.TrInvoiceLines != null)
            {
                foreach (TrInvoiceLine line in trInvoiceHeader.TrInvoiceLines)
                    yield return line;
            }
        }

        private static void AddLineStockTargets(
            EntityEntry<TrInvoiceLine> entry,
            string? currentWarehouseCode,
            string? originalWarehouseCode,
            Dictionary<string, (string ProductCode, string WarehouseCode)> targets)
        {
            string? originalProductCode = GetOriginalString(entry, nameof(TrInvoiceLine.ProductCode));

            AddStockTarget(entry.Entity.ProductCode, currentWarehouseCode, targets);
            AddStockTarget(entry.Entity.ProductCode, originalWarehouseCode, targets);
            AddStockTarget(originalProductCode, currentWarehouseCode, targets);
            AddStockTarget(originalProductCode, originalWarehouseCode, targets);
        }

        private static void AddStockTarget(
            string? productCode,
            string? warehouseCode,
            Dictionary<string, (string ProductCode, string WarehouseCode)> targets)
        {
            if (string.IsNullOrWhiteSpace(productCode) || string.IsNullOrWhiteSpace(warehouseCode))
                return;

            string trimmedProductCode = productCode.Trim();
            string trimmedWarehouseCode = warehouseCode.Trim();
            targets[$"{trimmedProductCode}\u001F{trimmedWarehouseCode}"] = (trimmedProductCode, trimmedWarehouseCode);
        }

        private static bool IsStockBalanceProcess(string? processCode)
            => !string.IsNullOrWhiteSpace(processCode)
                && StockBalanceProcessCodes.Contains(processCode, StringComparer.OrdinalIgnoreCase);

        private static bool HasStockQuantity(decimal qtyIn, decimal qtyOut)
            => qtyIn != 0m || qtyOut != 0m;

        private static bool HasPropertyValueChanged<TEntity>(EntityEntry<TEntity> entry, string propertyName)
            where TEntity : class
        {
            PropertyEntry property = entry.Property(propertyName);
            return property.IsModified || !Equals(property.CurrentValue, property.OriginalValue);
        }

        private static string? GetOriginalString<TEntity>(EntityEntry<TEntity> entry, string propertyName)
            where TEntity : class
        {
            if (entry.State == EntityState.Added || entry.State == EntityState.Detached)
                return null;

            return entry.Property(propertyName).OriginalValue?.ToString();
        }

        private static Guid? GetOriginalGuid<TEntity>(EntityEntry<TEntity> entry, string propertyName)
            where TEntity : class
        {
            if (entry.State == EntityState.Added || entry.State == EntityState.Detached)
                return null;

            object? value = entry.Property(propertyName).OriginalValue;
            if (value is Guid guid)
                return guid;

            return Guid.TryParse(value?.ToString(), out Guid parsedGuid) ? parsedGuid : null;
        }

        private static decimal GetOriginalDecimal<TEntity>(EntityEntry<TEntity> entry, string propertyName)
            where TEntity : class
        {
            if (entry.State == EntityState.Added || entry.State == EntityState.Detached)
                return 0m;

            object? value = entry.Property(propertyName).OriginalValue;
            if (value is decimal decimalValue)
                return decimalValue;

            return value == null ? 0m : Convert.ToDecimal(value, CultureInfo.InvariantCulture);
        }

        private void ScanProductStockWarningsAfterSave(List<(string ProductCode, string WarehouseCode)> stockWarningTargets)
        {
            if (stockWarningTargets.Count == 0)
                return;

            string actorCurrAccCode = Authorization.CurrAccCode;

            try
            {
                Task.Run(async () =>
                {
                    using subContext notificationContext = new();
                    NotificationStockCheckerService stockChecker = new(notificationContext);
                    await stockChecker.ScanProductStockWarningsAsync(stockWarningTargets, actorCurrAccCode);
                }).GetAwaiter().GetResult();

                if (Application.OpenForms[nameof(FormERP)] is FormERP formERP)
                    _ = formERP.RefreshNotificationBadgeAsync();
            }
            catch (Exception ex)
            {
                Debug.Print($"Stock warning notification scan failed: {ex.Message}");
            }
        }

        private void SaveAutoApprovedTransfer()
        {
            dbContext.Database.CreateExecutionStrategy().Execute(() =>
            {
                using var transaction = dbContext.Database.BeginTransaction();
                dbContext.SaveChanges(false, Authorization.CurrAccCode);

                // Keep receiving rows out of the form's Local binding lists.
                var options = new DbContextOptionsBuilder<subContext>()
                    .UseSqlServer(dbContext.Database.GetDbConnection()).Options;
                using subContext receivingDb = new(options);
                receivingDb.Database.UseTransaction(transaction.GetDbTransaction());
                SyncTransferDestination(dbContext, trInvoiceHeader, receivingDb);
                receivingDb.SaveChanges(Authorization.CurrAccCode);
                transaction.Commit();
            });
        }

        private static void SyncTransferDestination(subContext sourceDb, TrInvoiceHeader sourceHeader, subContext receivingDb)
        {
            static Guid DestinationId(Guid sourceId)
            {
                string id = sourceId.ToString();
                return Guid.Parse(id.Replace(id[..8], "00000000"));
            }

            Guid headerId = DestinationId(sourceHeader.InvoiceHeaderId);
            var existingHeader = receivingDb.TrInvoiceHeaders.Include(x => x.TrInvoiceLines)
                .SingleOrDefault(x => x.InvoiceHeaderId == headerId);
            var header = (TrInvoiceHeader)sourceDb.Entry(sourceHeader).CurrentValues.ToObject();
            header.InvoiceHeaderId = headerId;
            header.WarehouseCode = sourceHeader.ToWarehouseCode ?? sourceHeader.WarehouseCode;
            header.ToWarehouseCode = sourceHeader.WarehouseCode ?? sourceHeader.ToWarehouseCode;
            header.StoreCode = sourceHeader.CurrAccCode ?? sourceHeader.StoreCode;
            header.CurrAccCode = header.StoreCode;
            header.IsMainTF = false;

            if (existingHeader is null)
                receivingDb.TrInvoiceHeaders.Add(header);
            else if (sourceDb.Entry(sourceHeader).State != EntityState.Unchanged)
                receivingDb.Entry(existingHeader).CurrentValues.SetValues(header);

            var existingLines = (existingHeader ?? header).TrInvoiceLines.ToDictionary(x => x.InvoiceLineId);
            foreach (var entry in sourceDb.ChangeTracker.Entries<TrInvoiceLine>()
                .Where(x => x.Entity.InvoiceHeaderId == sourceHeader.InvoiceHeaderId))
            {
                Guid lineId = DestinationId(entry.Entity.InvoiceLineId);
                existingLines.TryGetValue(lineId, out var existingLine);
                if (entry.State == EntityState.Deleted)
                {
                    if (existingLine != null)
                        receivingDb.TrInvoiceLines.Remove(existingLine);
                    continue;
                }
                if (existingLine != null && entry.State == EntityState.Unchanged)
                    continue;

                var line = (TrInvoiceLine)entry.CurrentValues.ToObject();
                line.InvoiceHeaderId = headerId;
                line.InvoiceLineId = lineId;
                line.QtyIn = entry.Entity.QtyOut;
                line.QtyOut = 0m;
                if (existingLine is null)
                    receivingDb.TrInvoiceLines.Add(line);
                else
                    receivingDb.Entry(existingLine).CurrentValues.SetValues(line);
            }
        }

        readonly DateTime DefaultSqlDate = new DateTime(1901, 1, 1);

        DateTime FixSqlDate(DateTime dt)
        {
            // MinValue və ya SQL datetime limitindən kiçikdirsə default ver
            return (dt < new DateTime(1753, 1, 1)) ? DefaultSqlDate : dt;
        }

        private void SaveInstallmentGarantors()
        {
            if (dbContext2 is null)
                return;

            TrInstallment installment = EnsureInstallment();
            if (installment.InstallmentId <= 0)
                return;

            var trInstallmentGuarantors = trInstallmentGuarantorsBindingSource.DataSource as BindingList<TrInstallmentGuarantor>;

            if (trInstallmentGuarantors != null)
            {
                foreach (var garantor in trInstallmentGuarantors)
                    if (garantor.InstallmentId == 0)
                        garantor.InstallmentId = installment.InstallmentId;
            }

            dbContext2.SaveChanges();
        }

        private void bBI_SaveAndNew_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (dataLayoutControl1.IsValid(out List<string> errorList))
            {
                if (SaveInvoice())
                {
                    isDailyExpense = false;
                    ClearControlsAddNew();
                }
            }
            else
            {
                string combinedString = errorList.Aggregate((x, y) => x + "" + y);
                XtraMessageBox.Show(combinedString);
            }
        }

        private void SaveSession()
        {
            object warehouseCode = lUE_WarehouseCode.EditValue;
            if (warehouseCode is not null)
            {
                Settings.Default.WarehouseCode = lUE_WarehouseCode.EditValue.ToString();
                Settings.Default.Save();
            }
        }

        private void bBI_New_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!PromptSaveChanges())
                return;

            isDailyExpense = false;
            ClearControlsAddNew();
        }

        private void bBI_reportPreview_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!EnsureInvoiceSaved())
                return;

            ShowReportPreview();
        }

        private void ShowReportPreview()
        {
            DcReport dcReport = efMethods.SelectReportByName("Report_Embedded_InvoiceReport");

            foreach (var item in dcReport.DcReportVariables)
                if (item.VariableProperty == nameof(TrInvoiceHeader.InvoiceHeaderId))
                    item.VariableValue = trInvoiceHeader.InvoiceHeaderId.ToString();

            FormReportPreview form = new(dcReport.ReportQuery, "", dcReport);
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }

        private void bBI_Save_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (dataLayoutControl1.IsValid(out List<string> errorList))
            {
                SaveInvoice();
            }
            else
            {
                string combinedString = errorList.Aggregate((x, y) => x + "" + y);
                XtraMessageBox.Show(combinedString);
            }
        }

        private void bBI_Payment_ItemClick(object sender, ItemClickEventArgs e)
            => bBI_Payment_ItemClick_WithCampaign(sender, e);

        private void bBI_DeleteInvoice_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (trInvoiceHeader is null || !efMethods.EntityExists<TrInvoiceHeader>(trInvoiceHeader.InvoiceHeaderId))
            {
                XtraMessageBox.Show(Resources.Form_Invoice_NoInvoiceToDelete);
                return;
            }

            if (!EnsureInvoiceCanBeChanged())
                return;

            if (!_lockService.IsLockOwnedByMe("Invoice", trInvoiceHeader.InvoiceHeaderId,
                Authorization.CurrAccCode, _appInstanceId, _formInstanceId))
            {
                _isClosingByLockEvent = true;
                XtraMessageBox.Show(
                    Resources.Message_DocumentLockOwnershipLost,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                Close();
                return;
            }

            string claim = "DeleteInvoice" + dcProcess.ProcessCode;
            bool currAccHasClaims = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, claim);
            if (!currAccHasClaims)
            {
                XtraMessageBox.Show(Resources.Common_NoPermission);
                return;
            }

            List<TrInvoiceLine> invoicelines = efMethods.SelectInvoiceLines(trInvoiceHeader.InvoiceHeaderId);

            foreach (var invoiceline in invoicelines)
            {
                if (efMethods.ReturnExistByInvoiceLine(invoiceline.InvoiceLineId))
                {
                    XtraMessageBox.Show(
                        Resources.Form_Invoice_ProductHasReturn,
                        Resources.Common_Attention,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                if (efMethods.WaybillExistByInvoiceLine(invoiceline.InvoiceLineId))
                {
                    XtraMessageBox.Show(
                        Resources.Form_Invoice_ProductHasDelivery,
                        Resources.Common_Attention,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }
            }

            if (XtraMessageBox.Show(
                    xtraMessageBox(
                        Resources.Common_Attention,
                        Resources.Form_Invoice_DeleteInvoiceQuestion,
                        "DeleteInvoice")) != DialogResult.OK)
            {
                return;
            }

            bool currAccHasDeletePayClaims = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "DeletePayment");
            bool currAccHasExpenceClaims = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "Expense");
            bool currAccHasDeleteEXClaims = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "DeleteInvoiceEX");

            if (efMethods.PaymentExistByInvoice(trInvoiceHeader.InvoiceHeaderId))
            {
                if (new string[] { "EX", "EI" }.Contains(dcProcess.ProcessCode))
                {
                    efMethods.DeletePaymentsByInvoiceId(trInvoiceHeader.InvoiceHeaderId, Authorization.CurrAccCode);
                }
                else
                {
                    if (XtraMessageBox.Show(
                            xtraMessageBox(
                                Resources.Common_Attention,
                                Resources.Form_Invoice_DeletePaymentsForInvoiceQuestion,
                                "DeletePayment")) != DialogResult.OK)
                    {
                        return;
                    }

                    if (!currAccHasDeletePayClaims)
                    {
                        XtraMessageBox.Show(Resources.Form_Invoice_NoPermissionDeletePayment);
                        return;
                    }

                    efMethods.DeletePaymentsByInvoiceId(trInvoiceHeader.InvoiceHeaderId, Authorization.CurrAccCode);
                }
            }

            if (efMethods.ExpensesExistByInvoiceId(trInvoiceHeader.InvoiceHeaderId))
            {
                if (XtraMessageBox.Show(
                        xtraMessageBox(
                            Resources.Common_Attention,
                            Resources.Form_Invoice_DeleteExpensesForInvoiceQuestion,
                            "DeleteExpenses")) != DialogResult.OK)
                {
                    return;
                }

                if (!currAccHasExpenceClaims)
                {
                    XtraMessageBox.Show(Resources.Form_Invoice_NoPermissionExpense);
                    return;
                }

                if (!currAccHasDeleteEXClaims)
                {
                    XtraMessageBox.Show(Resources.Form_Invoice_NoPermissionDeleteExpense);
                    return;
                }

                efMethods.DeleteExpensesByInvoiceId(trInvoiceHeader.InvoiceHeaderId);
            }

            if (efMethods.InstallmentsExistByInvoiceId(trInvoiceHeader.InvoiceHeaderId))
            {
                efMethods.DeleteInstallmentsByInvoiceId(trInvoiceHeader.InvoiceHeaderId);
            }



            efMethods.DeleteInvoice(trInvoiceHeader.InvoiceHeaderId, Authorization.CurrAccCode);

            isDailyExpense = false;
            ClearControlsAddNew();
        }

        private XtraMessageBoxArgs xtraMessageBox(string caption, string text, string imageName)
        {
            XtraMessageBoxArgs argsDeleteInvoice = new XtraMessageBoxArgs
            {
                Caption = caption,
                Text = text,
                Buttons = new[] { DialogResult.OK, DialogResult.Cancel },
            };
            argsDeleteInvoice.ImageOptions.SvgImage = svgImageCollection1[imageName];
            return argsDeleteInvoice;
        }

        private void bBI_PaymentDelete_ItemClick(object sender, ItemClickEventArgs e)
            => bBI_PaymentDelete_ItemClick_WithCampaign(sender, e);


        private void repoLUE_CurrencyCode_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit textEditor = (LookUpEdit)sender;
            float exRate = efMethods.SelectEntityById<DcCurrency>(textEditor.EditValue.ToString()).ExchangeRate;
            gV_InvoiceLine.SetFocusedRowCellValue(colExchangeRate, exRate);
        }

        private void bBI_SaveAndQuit_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (dataLayoutControl1.IsValid(out List<string> errorList))
            {
                SaveInvoice();
                Close();
            }
            else
            {
                string combinedStr = errorList.Aggregate((x, y) => x + "" + y);
                XtraMessageBox.Show(combinedStr);
            }
        }

        private void gV_InvoiceLine_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            GridView gV = sender as GridView;

            Color readOnlyBackColor = Color.LightGray;
            try
            {
                if (e.RowHandle >= 0 && (!gV.OptionsBehavior.Editable || !e.Column.OptionsColumn.AllowEdit || e.Column.ReadOnly))
                {
                    GridViewInfo viewInfo = gV.GetViewInfo() as GridViewInfo;
                    GridDataRowInfo rowInfo = viewInfo.RowsInfo.GetInfoByHandle(e.RowHandle) as GridDataRowInfo;

                    if (rowInfo == null || (rowInfo != null && rowInfo.ConditionInfo.GetCellAppearance(e.Column) == null))
                    {
                        bool hasrules = false;
                        foreach (GridFormatRule rule in gV.FormatRules)
                        {
                            if (rule.IsFit(e.CellValue, gV.GetDataSourceRowIndex(e.RowHandle)))
                            {
                                hasrules = true;
                                break;
                            }
                        }
                        if (!hasrules)
                            e.Appearance.BackColor = readOnlyBackColor;
                    }
                }
                // This is to fix the selection color when a color is set for the column  
                if (e.Column.AppearanceCell.Options.UseBackColor && gV.IsCellSelected(e.RowHandle, e.Column))
                    e.Appearance.BackColor = gV.PaintAppearance.SelectedRow.BackColor;
            }
            catch (Exception ex)
            {
                Debug.Print(ex.Message);
            }
        }

        private void dataLayoutControls_KeyDown(object sender, KeyEventArgs e)
        {
            StandartKeys(e);
        }

        private void bBI_CopyInvoice_ItemClick(object sender, ItemClickEventArgs e)
        {
            Image image = Image.FromStream(GetInvoiceReportImg());
            Clipboard.SetImage(image);
        }

        private MemoryStream GetInvoiceReportImg()
        {
            DcReport dcReport = efMethods.SelectReportByName("Report_Embedded_InvoiceReport");

            foreach (var item in dcReport.DcReportVariables)
                if (item.VariableProperty == nameof(TrInvoiceHeader.InvoiceHeaderId))
                    item.VariableValue = trInvoiceHeader.InvoiceHeaderId.ToString();

            SqlParameter[] sqlParameters;
            dcReport.ReportQuery = reportClass.ApplyFilter(dcReport, dcReport.ReportQuery, "", out sqlParameters);
            List<QueryParameter> qryParams = reportClass.ConvertSqlParametersToQueryParameters(sqlParameters);
            CustomSqlQuery mainQuery = new("Main", dcReport.ReportQuery);
            mainQuery.Parameters.AddRange(qryParams);
            List<CustomSqlQuery> sqlQueries = new(new[] { mainQuery });
            XtraReport xtraReport = reportClass.GetReport(dcReport.ReportName, dcReport.ReportName + ".repx", sqlQueries);

            MemoryStream ms = new();
            xtraReport.ExportToImage(ms, new ImageExportOptions() { Format = ImageFormat.Png, PageRange = "1", ExportMode = ImageExportMode.SingleFile, Resolution = 240 });

            return ms;
        }

        private async void bBI_Whatsapp_ItemClick(object sender, ItemClickEventArgs e)
        {
            List<string> phoneNums = efMethods.SelectCurrAccWhatsappRecipients(trInvoiceHeader.CurrAccCode);
            if (phoneNums.Count == 0)
            {
                MessageBox.Show(Resources.Form_Invoice_Whatsapp_NumberNotEntered);
                return;
            }

            MemoryStream memoryStream = GetInvoiceReportImg();

            if (Settings.Default.AppSetting.WhatsAppProvider == WhatsAppProvider.API)
            {
                foreach (string phoneNum in phoneNums)
                    await SendWhatsAppViaEvolutionApi(phoneNum, memoryStream, trInvoiceHeader.DocumentNumber);
            }
            else
            {
                if (memoryStream.CanSeek) memoryStream.Position = 0;
                Clipboard.SetImage(Image.FromStream(memoryStream));

                foreach (string phoneNum in phoneNums)
                {
                    SendWhatsApp(phoneNum, $"Faktura No: {trInvoiceHeader.DocumentNumber}");
                    SaveWhatsAppLog(trInvoiceHeader.InvoiceHeaderId, phoneNum, memoryStream, $"Faktura No: {trInvoiceHeader.DocumentNumber}", isSuccessful: true);
                }
            }

            UpdateWhatsAppIcon(trInvoiceHeader.InvoiceHeaderId, trInvoiceHeader.DocumentNumber);
        }

        private async Task SendWhatsAppViaEvolutionApi(string number, MemoryStream memoryStream, string documentNumber = null)
        {
            if (string.IsNullOrEmpty(number))
            {
                MessageBox.Show(Resources.Form_Invoice_Whatsapp_NumberNotEntered);
                return;
            }

            var apiSetting = efMethods.SelectEntityById<DcWhatsAppProviderSetting>(1);
            if (apiSetting == null || string.IsNullOrEmpty(apiSetting.ServerUrl) || string.IsNullOrEmpty(apiSetting.InstanceName) || string.IsNullOrEmpty(apiSetting.ApiKey))
            {
                XtraMessageBox.Show(Resources.Payment_ApiSettingsIncomplete);
                return;
            }

            string formattedNumber = number.Trim().Replace("+", "").Replace(" ", "");
            string caption = string.IsNullOrEmpty(documentNumber)
                ? Resources.FormInvoice_WhatsAppCaptionDefault
                : string.Format(Resources.FormInvoice_WhatsAppCaption, documentNumber);

            Guid messageLogId = Guid.NewGuid();

            if (!CreditService.HasEnoughWhatsAppBalance())
            {
                SaveWhatsAppLog(trInvoiceHeader.InvoiceHeaderId, formattedNumber, memoryStream, caption, isSuccessful: false, errorMessage: Resources.Common_InsufficientBalance, messageLogId: messageLogId);
                MessageToastService.ShowUnsentToast(NotificationChannels.WhatsApp, formattedNumber, Resources.Common_InsufficientBalance, messageLogId);
                return;
            }

            try
            {
                using var client = new Foxoft.AppCode.EvolutionApiClient(apiSetting.ServerUrl, apiSetting.InstanceName, apiSetting.ApiKey);

                await client.SendImageBase64Async(formattedNumber, memoryStream, caption: caption);

                SaveWhatsAppLog(trInvoiceHeader.InvoiceHeaderId, formattedNumber, memoryStream, caption, isSuccessful: true, messageLogId: messageLogId);

                MessageToastService.ShowSentToast(NotificationChannels.WhatsApp, formattedNumber, caption, messageLogId);
            }
            catch (Exception ex)
            {
                SaveWhatsAppLog(trInvoiceHeader.InvoiceHeaderId, formattedNumber, memoryStream, caption, isSuccessful: false, errorMessage: ex.Message, messageLogId: messageLogId);
                MessageToastService.ShowUnsentToast(NotificationChannels.WhatsApp, formattedNumber, ex.Message, messageLogId);
            }
        }

        private void SaveWhatsAppLog(Guid documentHeaderId, string receiverPhone, MemoryStream? imageStream = null,
            string? message = null, bool isSuccessful = false, string? errorMessage = null, Guid? messageLogId = null)
        {
            try
            {
                string? imageFileName = null;

                if (imageStream != null && imageStream.Length > 0)
                {
                    imageFileName = SaveWhatsAppImageToDisk(imageStream);
                }

                using var ctx = new subContext();

                ctx.TrMessageLogs.Add(new TrMessageLog
                {
                    MessageLogId = messageLogId ?? Guid.NewGuid(),
                    DocumentHeaderId = documentHeaderId,
                    ReceiverPhoneNumber = receiverPhone,
                    ChannelCode = NotificationChannels.WhatsApp,
                    MessageType = dcProcess?.ProcessDesc,
                    Message = message,
                    Sender = Authorization.UserName,
                    CurrAccCode = trInvoiceHeader?.CurrAccCode,
                    ImageFileName = imageFileName,
                    IsSuccessful = isSuccessful,
                    LastError = errorMessage,
                    LastTryDate = DateTime.Now
                });

                if (isSuccessful)
                    ctx.TrCredits.Add(CreditService.CreateWhatsAppUsage(dcProcess?.ProcessDesc, receiverPhone));

                ctx.SaveChanges();
            }
            catch (Exception ex)
            {
                Debug.Print($"WhatsApp log save error: {ex.Message}");
            }
        }

        private string? SaveWhatsAppImageToDisk(MemoryStream imageStream)
        {
            try
            {
                string whatsAppFolder = CustomExtensions.CombinePath(settingStore?.ImageFolder, "WhatsApp");
                if (string.IsNullOrWhiteSpace(whatsAppFolder))
                    return null;

                if (!Directory.Exists(whatsAppFolder))
                    Directory.CreateDirectory(whatsAppFolder);

                string fileName = $"{Guid.NewGuid()}.png";
                string filePath = Path.Combine(whatsAppFolder, fileName);

                if (imageStream.CanSeek) imageStream.Position = 0;
                File.WriteAllBytes(filePath, imageStream.ToArray());

                return fileName;
            }
            catch (Exception ex)
            {
                Debug.Print($"WhatsApp Image save error: {ex.Message}");
                return null;
            }
        }

        private void UpdateWhatsAppIcon(Guid invoiceHeaderId, string? documentNumber = null)
        {
            try
            {
                string? docNum = documentNumber ?? trInvoiceHeader?.DocumentNumber;
                bool isSent = efMethods.IsWhatsAppSentForInvoice(invoiceHeaderId, docNum);

                string svgKey = isSent ? "whatsapp_sent" : "whatsapp_unsend";
                bBI_Whatsapp.ImageOptions.SvgImage = svgImageCollection1[svgKey];
                if (bBI_Whatsapp.Links != null)
                {
                    foreach (BarItemLink link in bBI_Whatsapp.Links)
                        link.Invalidate();
                }
            }
            catch (Exception ex)
            {
                Debug.Print($"WhatsApp icon update error: {ex.Message}");
            }
        }

        private void SendWhatsApp(string number, string message)
        {
            if (string.IsNullOrEmpty(number))
            {
                MessageBox.Show(Resources.Form_Invoice_Whatsapp_NumberNotEntered);
                return;
            }

            number = number.Trim();

            string link = $"https://web.whatsapp.com/send?phone={number}&text={Uri.EscapeDataString(message)}";

            string profileName = Settings.Default.AppSetting.WhatsappChromeProfileName;

            ProcessStartInfo startInfo;

            if (!string.IsNullOrEmpty(profileName))
            {
                string profileCode = GetChromeProfileCodeByName(profileName);
                if (profileCode == null)
                {
                    MessageBox.Show(string.Format(Resources.Form_Invoice_Whatsapp_ProfileNotFound, profileName));
                    return;
                }
                else
                {
                    startInfo = new ProcessStartInfo
                    {
                        FileName = @"C:\Program Files\Google\Chrome\Application\chrome.exe",
                        Arguments = $"--profile-directory=\"{profileCode}\" \"{link}\"",
                        UseShellExecute = false
                    };
                }
            }
            else
            {
                startInfo = new ProcessStartInfo
                {
                    FileName = link,
                    UseShellExecute = true // UseShellExecute = true opens the URL in the default web browser
                };
            }

            try
            {
                Process.Start(startInfo);
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Resources.Form_Invoice_Whatsapp_FailedToOpenLink, ex.Message));
            }
        }

        private string GetChromeProfileCodeByName(string profileName)
        {
            string localStateFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Google\Chrome\User Data", "Local State");

            if (!File.Exists(localStateFile))
                return null;

            string json = File.ReadAllText(localStateFile);
            JObject localState = JObject.Parse(json);
            var profileInfoCache = localState["profile"]["info_cache"];

            foreach (var profile in profileInfoCache)
            {
                var profileCode = ((JProperty)profile).Name;
                var visibleName = profile.First["name"]?.ToString();
                if (visibleName == profileName)
                    return profileCode;
            }

            return null;
        }

        private string _ValidCurrAccCodeOldValue;
        private void UpdateCurrAccDescription()
        {
            string? currAccCode = btnEdit_CurrAccCode.EditValue?.ToString()?.Trim();
            if (string.IsNullOrEmpty(currAccCode))
            {
                lbl_CurrAccDesc.Text = string.Empty;
                return;
            }

            DcCurrAcc? curr = efMethods.SelectEntityById<DcCurrAcc>(currAccCode);
            lbl_CurrAccDesc.Text = curr is null
                ? string.Empty
                : $"{curr.CurrAccDesc} {curr.FirstName} {curr.LastName}".Trim();
        }

        private void btnEdit_CurrAccCode_EditValueChanging(object sender, ChangingEventArgs e)
        {
            //DcCurrAcc? curr = efMethods.SelectEntityById<DcCurrAcc>(e.OldValue?.ToString());
            //if (curr is null) return;
            //_CurrAccCodeOldValue = curr.CurrAccCode;
        }

        private void btnEdit_CurrAccCode_EditValueChanged(object sender, EventArgs e)
        {
            UpdateCurrAccDescription();

            if (_isLoading || trInvoiceHeader is null)
                return;

            string? newCurrAccCode = btnEdit_CurrAccCode.EditValue?.ToString()?.Trim();
            if (string.IsNullOrEmpty(newCurrAccCode))
            {
                trInvoiceHeader.CurrAccCode = null;
                trInvoiceHeader.CurrAccDesc = null;
                lUE_ToWarehouseCode.Properties.DataSource = null;
                trInvoiceHeader.ToWarehouseCode = null;
                lUE_ToWarehouseCode.EditValue = null;
                return;
            }

            DcCurrAcc? curr = efMethods.SelectEntityById<DcCurrAcc>(newCurrAccCode);
            if (curr is null) return;

            string? oldCurrAccCode = trInvoiceHeader.CurrAccCode;
            bool hasChanged = !string.Equals(oldCurrAccCode, curr.CurrAccCode, StringComparison.OrdinalIgnoreCase);

            trInvoiceHeader.CurrAccCode = curr.CurrAccCode;
            trInvoiceHeader.CurrAccDesc = curr.CurrAccDesc;

            List<DcWarehouse> dcWarehouses = efMethods.SelectWarehousesByStoreIncludeDisabled(curr.CurrAccCode);
            lUE_ToWarehouseCode.Properties.DataSource = dcWarehouses;

            string? currentToWarehouseCode = trInvoiceHeader.ToWarehouseCode;

            if (!string.IsNullOrWhiteSpace(currentToWarehouseCode)
                && dcWarehouses.Any(x => x.WarehouseCode == currentToWarehouseCode))
            {
                lUE_ToWarehouseCode.EditValue = currentToWarehouseCode;
            }
            else
            {
                DcWarehouse? defaultWarehouse = dcWarehouses?.FirstOrDefault(x => x.IsDefault == true);

                if (defaultWarehouse is not null)
                {
                    trInvoiceHeader.ToWarehouseCode = defaultWarehouse.WarehouseCode;
                    lUE_ToWarehouseCode.EditValue = defaultWarehouse.WarehouseCode;
                }
                else
                {
                    trInvoiceHeader.ToWarehouseCode = null;
                    lUE_ToWarehouseCode.EditValue = null;
                }
            }

            if (!hasChanged)
                return;

            // Kart varsa və yeni CurrAccCode kartın CurrAccCode-u ilə fərqlidirsə -> kartı ləğv et
            if (trInvoiceHeader.LoyaltyCardId is Guid cardId && oldCurrAccCode is not null)
            {
                DcLoyaltyCard? card = efMethods.SelectEntityById<DcLoyaltyCard>(cardId);

                if (card != null && !string.Equals(curr.CurrAccCode, card.CurrAccCode, StringComparison.OrdinalIgnoreCase))
                {
                    var result = _loyaltyService.DetachCard(trInvoiceHeader);

                    if (!result.Success)
                    {
                        XtraMessageBox.Show(result.Message);
                        return;
                    }

                    txt_LoyaltyEarn.EditValue = 0m;
                    XtraMessageBox.Show(result.Message);
                    return;
                }
            }

            // _isLoading aktiv olanda (məs. yeni faktura açılışında default müştəri set olunanda)
            // ağır balans/anbar sorğularını işə salma — form tez açılsın.
            if (_isLoading)
                return;

            _pendingPaymentCurrAccUpdate = true;
        }

        private void btnEdit_CurrAccCode_Validating(object sender, CancelEventArgs e)
        {
            if (_isLoading)
                return;

            if (sender is not ButtonEdit editor)
                return;

            dxErrorProvider1.SetError(editor, string.Empty);

            string value = editor.Text?.Trim();

            // Dəyər dəyişməyibsə validation çalışmasın
            if (string.Equals(value, _ValidCurrAccCodeOldValue, StringComparison.OrdinalIgnoreCase))
                return;

            if (string.IsNullOrEmpty(value))
                return;

            if (trInvoiceHeader.ProcessCode == "IT")
            {
                DcCurrAcc store = efMethods.SelectStoreIsDisabled(value);

                if (store is not null)
                {
                    SetValidationError(editor, e, "Mağaza deaktivdir");
                    return;
                }

                store = efMethods.SelectStore(value);

                if (store is null)
                {
                    SetValidationError(editor, e, Resources.Form_Invoice_NoSuchCurrAcc);
                    return;
                }
            }
            else
            {
                DcCurrAcc curr = efMethods.SelectCurrAccIsDisabled(value);

                if (curr is not null)
                {
                    SetValidationError(editor, e, "Cari hesab deaktivdir");
                    return;
                }

                curr = efMethods.SelectCurrAcc(value);

                if (curr is null)
                {
                    SetValidationError(editor, e, Resources.Form_Invoice_NoSuchCurrAcc);
                    return;
                }

                decimal netAmountLocSum = CalcNetAmountSummmaryValue();
                if (CheckCreditLimitExceeded(curr.CurrAccCode, netAmountLocSum, out _, out _))
                {
                    SetValidationError(editor, e, Resources.Form_Invoice_CreditLimitExceeded);
                    return;
                }

                bool hasBonusPayment = efMethods.BonusPaymentExist(trInvoiceHeader.InvoiceHeaderId);

                if (hasBonusPayment)
                {
                    SetValidationError(editor, e, Resources.Form_Invoice_BonusPaymentExists_CannotChangeCurrAccCode);
                    return;
                }

                if (trInvoiceHeader.RelatedInvoiceId is not null)
                {
                    var returnLine = efMethods
                        .SelectInvoiceLineByReturnHeader(trInvoiceHeader.RelatedInvoiceId, trInvoiceHeader.ProcessCode)
                        .FirstOrDefault();

                    if (returnLine is not null && curr.CurrAccCode != returnLine.CurrAccCode)
                    {
                        SetValidationError(editor, e, Resources.Form_Invoice_ReturnInvoiceExists_CurrAccCannotChange);
                        return;
                    }

                    var handoverLine = efMethods
                        .SelectInvoiceLinesByHeaderId(trInvoiceHeader.RelatedInvoiceId)
                        .FirstOrDefault();

                    if (handoverLine is not null && curr.CurrAccCode != handoverLine.CurrAccCode)
                    {
                        SetValidationError(editor, e, Resources.Form_Invoice_HandOverInvoiceExists_CurrAccCannotChange);
                        return;
                    }
                }
            }


            _ValidCurrAccCodeOldValue = value;
            dxErrorProvider1.SetError(editor, string.Empty);
        }

        private void SetValidationError(BaseEdit editor, CancelEventArgs e, string message)
        {
            dxErrorProvider1.SetError(editor, message, ErrorType.Critical);
            e.Cancel = true;
        }

        private void btnEdit_CurrAccCode_InvalidValue(object sender, InvalidValueExceptionEventArgs e)
        {
            e.ExceptionMode = ExceptionMode.DisplayError;
        }

        private void BBI_ModifyInvoice_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (btnEdit_DocNum.Properties.ReadOnly)
            {
                if (!EnsureInvoiceCanBeChanged())
                    return;

                SetLayoutGroupReadOnly(LCG_Invoice, false);
                if (trInvoiceHeader is not null)
                {
                    trInvoiceHeader.IsLocked = false;
                    if (efMethods.EntityExists<TrInvoiceHeader>(trInvoiceHeader.InvoiceHeaderId))
                        efMethods.UpdateInvoiceIsLocked(trInvoiceHeader.InvoiceHeaderId, false);
                }
            }
            else
            {
                SetLayoutGroupReadOnly(LCG_Invoice, true);
                if (trInvoiceHeader is not null)
                {
                    trInvoiceHeader.IsLocked = true;
                    if (efMethods.EntityExists<TrInvoiceHeader>(trInvoiceHeader.InvoiceHeaderId))
                        efMethods.UpdateInvoiceIsLocked(trInvoiceHeader.InvoiceHeaderId, true);
                }
            }
        }

        private void SetLayoutGroupReadOnly(LayoutControlGroup group, bool isReadOnly)
        {
            foreach (BaseLayoutItem item in group.Items)
            {
                if (item is not LayoutControlItem lci)
                    continue;

                if (lci.Control is GridControl gridControl)
                {
                    gridControl.Enabled = !isReadOnly;
                    continue;
                }

                if (lci.Control is not BaseEdit baseEdit)
                    continue;

                baseEdit.Properties.ReadOnly = isReadOnly;

                if (baseEdit is ButtonEdit buttonEdit)
                {
                    // Binding yoxdursa, sadəcə çıx (və ya default davranış seç)
                    if (baseEdit.DataBindings == null || baseEdit.DataBindings.Count == 0)
                        continue;

                    if (baseEdit.DataBindings[0].BindingMemberInfo.BindingField != nameof(TrInvoiceHeader.DocumentNumber))
                    {
                        buttonEdit.Properties.Buttons[0].Enabled = !isReadOnly;
                    }
                }
            }
        }

        private void gV_InvoiceLine_KeyDown(object sender, KeyEventArgs e)
        {
            GridView view = sender as GridView;
            if (e.KeyCode == Keys.Enter)
            {
                if (view.FocusedColumn != null && view.IsEditing)
                {
                    if (view.FocusedColumn == colSerialNumberCode)
                    {
                        view.CloseEditor();
                        if (view.FocusedRowHandle == GridControl.NewItemRowHandle)
                            view.FocusedColumn = colSerialNumberCode; // Optionally move to the first column
                        else
                        {
                            view.MoveNext();
                            view.FocusedColumn = colSerialNumberCode; // Optionally move to the first column
                        }
                    }
                    else if (view.FocusedColumn == colBarcode)
                    {
                        view.CloseEditor();
                        if (view.FocusedRowHandle == GridControl.NewItemRowHandle)
                            view.FocusedColumn = colBarcode; // Optionally move to the first column
                        else
                        {
                            view.MoveNext();
                            view.FocusedColumn = colBarcode; // Optionally move to the first column
                        }
                    }
                }
            }
        }

        private void LoadLayout()
        {
            // RP, WP, EX, EI, SB, CI, WI, CN, IT, RS, WS, IS, CO, WO, RPO, RSO

            RPG_Campaign.Visible = IsCampaignEnabled;
            if (colDiscountCampaign != null) colDiscountCampaign.Visible = IsCampaignEnabled;
            if (colDiscountCampaignLoc != null) colDiscountCampaignLoc.Visible = IsCampaignEnabled;

            if (new string[] { "EX", "EI", "CN", "CI", "CO", "IT" }.Contains(dcProcess.ProcessCode))
            {

                btnEdit_CurrAccCode.Enabled = false;
                colBalance.Visible = false;
                col_PosDiscount.Visible = false;
                colProductCost.Visible = false;
                colBenefit.Visible = false;

                BBI_InvoiceExpenses.Visibility = BarItemVisibility.Never;
                RPG_Payment.Visible = false;
                RPG_Installment.Visible = false;

                if (new string[] { "EX", "EI" }.Contains(dcProcess.ProcessCode))
                {
                    colQty.Visible = false;
                    colQty.OptionsColumn.ReadOnly = true;
                    ItemForCurrAccCode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    LCI_CurrAccDesc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    ItemForToWarehouseCode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    ItemForWarehouseCode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    LCI_CashRegCode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                    colUnitOfMeasureId.Visible = false;
                    colUnitOfMeasureId.OptionsColumn.AllowEdit = false;

                    if (dcProcess.ProcessCode == "EX")
                        ItemForDeliveryDate.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                }

                if (new string[] { "CI", "CO", "IT", "CN" }.Contains(dcProcess.ProcessCode))
                {
                    LCG_InfoPayment.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

                    if (dcProcess.ProcessCode == "CI")
                    {
                        ItemForCurrAccCode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        LCI_CurrAccDesc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        ItemForToWarehouseCode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    }
                    else if (dcProcess.ProcessCode == "IT")
                    {
                        btnEdit_CurrAccCode.Enabled = true;
                        col_Price.Visible = false;
                        colCurrencyCode.Visible = false;
                        col_NetAmount.Visible = false;
                    }
                    else if (dcProcess.ProcessCode == "CN")
                    {
                        BBI_CountingStock.Visibility = BarItemVisibility.Always;
                    }
                }
            }
            else if (new string[] { "IS" }.Contains(dcProcess.ProcessCode))
            {
                LCG_InfoInstallment.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                LCG_Installment.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                RPG_Installment.Visible = true;

                bool canChangeInstallmentCommission = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "InstallmentCommissionChange");
                txtEdit_Installment_Commission.ReadOnly = !canChangeInstallmentCommission;
            }

            string layoutHeaderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Foxoft", Settings.Default.CompanyCode, "Layout Xml Files", "InvoiceHeader" + dcProcess.ProcessCode + "Layout.xml");

            if (File.Exists(layoutHeaderPath))
                dataLayoutControl1.RestoreLayoutFromXml(layoutHeaderPath);

            if (new string[] { "EX", "EI", "CI" }.Contains(dcProcess.ProcessCode))
            {
                ItemForCurrAccCode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                LCI_CurrAccDesc.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                ItemForToWarehouseCode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            }

            if (new string[] { "EX", "EI" }.Contains(dcProcess.ProcessCode))
            {
                ItemForWarehouseCode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                if (dcProcess.ProcessCode == "EX")
                    ItemForDeliveryDate.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            }

            string layoutLineFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Foxoft", Settings.Default.CompanyCode, "Layout Xml Files", "InvoiceLine" + dcProcess.ProcessCode + "Layout.xml");

            if (File.Exists(layoutLineFilePath))
                gV_InvoiceLine.RestoreLayoutFromXml(layoutLineFilePath);

            bool currAccHasClaimsExpences = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "ExpenseOfInvoice");
            if (!currAccHasClaimsExpences || !IsInvoiceExpensesEnabled)
                BBI_InvoiceExpenses.Visibility = BarItemVisibility.Never;

            bool currAccHasMakePayClaim = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "MakePayment");
            bool currAccHasReceivePayClaim = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "ReceivePayment");
            if (currAccHasMakePayClaim || currAccHasReceivePayClaim)
                bBI_Payment.Visibility = BarItemVisibility.Always;

            bool currAccHasClaimsEditInvoice = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "EditLockedInvoice");
            bool currAccHasClaimsUnlockGrace = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "UnlockGracePeriodInvoice");
            if (!currAccHasClaimsEditInvoice && !currAccHasClaimsUnlockGrace)
                BBI_EditInvoice.Visibility = BarItemVisibility.Never;

            bool currAccHasBonusEarn = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "BonusEarn");
            if (!currAccHasBonusEarn || !IsLoyaltyEnabled)
                BBI_LoyaltyCardInput.Visibility = BarItemVisibility.Never;

            if (!IsLoyaltyEnabled)
            {
                LCI_LoyaltyEarn.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                LCI_LoyaltySumTxt.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                layoutControlItem1.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            }

            if (!IsWhatsAppEnabled || !efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "InvoiceWhatsapp"))
                bBI_Whatsapp.Visibility = BarItemVisibility.Never;

            if (!efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "InvoicePrintFast"))
            {
                BBI_ReportPrintFast.Visibility = BarItemVisibility.Never;
                BCI_ShowPrint.Visibility = BarItemVisibility.Never;
            }

            if (!efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "InvoicePictures"))
            {
                BBI_picture.Visibility = BarItemVisibility.Never;
                BCI_ShowPicture.Visibility = BarItemVisibility.Never;
            }

            if (!efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "InvoiceSalesman"))
                BBI_Salesman.Visibility = BarItemVisibility.Never;

            if (!efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "InvoiceSumSameProducts"))
                BBI_SumSameProducts.Visibility = BarItemVisibility.Never;

            if (colProductCost != null)
            {
                bool currAccHasClaimsColumn = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, $"Column_{nameof(TrInvoiceLine.ProductCost)}");
                if (!currAccHasClaimsColumn)
                {
                    colProductCost.OptionsColumn.ShowInCustomizationForm = false;
                    colProductCost.Visible = false;
                    colBenefit.OptionsColumn.ShowInCustomizationForm = false;
                    colBenefit.Visible = false;
                }
            }

            if (col_PosDiscount != null)
            {
                bool currAccHasClaims = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, nameof(TrInvoiceLine.PosDiscount));
                if (!currAccHasClaims)
                {
                    col_PosDiscount.OptionsColumn.ShowInCustomizationForm = false;
                    col_PosDiscount.Visible = false;
                }
            }

            if (col_Price != null)
            {
                bool currAccHasClaims = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "ChangePrice" + dcProcess.ProcessCode);
                if (!currAccHasClaims)
                    col_Price.OptionsColumn.ReadOnly = true;
            }

            if (colPurchasePrice != null)
            {
                bool currAccHasClaimsRP = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "RetailPurchaseInvoice");
                if (!currAccHasClaimsRP)
                {
                    colPurchasePrice.OptionsColumn.ShowInCustomizationForm = false;
                    colPurchasePrice.Visible = false;
                }
            }

            colBalance.OptionsColumn.ReadOnly = true;
            colProductCost.OptionsColumn.ReadOnly = true;
            col_NetAmount.OptionsColumn.ReadOnly = true;
            colNetAmountLoc.OptionsColumn.ReadOnly = true;
            col_Amount.OptionsColumn.ReadOnly = true;
            colAmountLoc.OptionsColumn.ReadOnly = true;

            if (colExchangeRate != null)
            {
                bool canChangeExchangeRate = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "ChangeExchangeRate");
                colExchangeRate.OptionsColumn.ReadOnly = !canChangeExchangeRate;
            }


            if (!colNetAmountLoc.Summary.Any(x => x.SummaryType == SummaryItemType.Sum))
                colNetAmountLoc.Summary.AddRange(new GridSummaryItem[] { new GridColumnSummaryItem(SummaryItemType.Sum, nameof(TrInvoiceLine.NetAmountLoc), "{0:n2}") });
            if (!colAmountLoc.Summary.Any(x => x.SummaryType == SummaryItemType.Sum))
                colAmountLoc.Summary.AddRange(new GridSummaryItem[] { new GridColumnSummaryItem(SummaryItemType.Sum, nameof(TrInvoiceLine.AmountLoc), "{0:n2}") });
        }

        private void SaveLayout()
        {
            string fileName = "InvoiceLine" + dcProcess.ProcessCode + "Layout.xml";
            string layoutFileDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Foxoft", Settings.Default.CompanyCode, "Layout Xml Files");

            if (!Directory.Exists(layoutFileDir))
                Directory.CreateDirectory(layoutFileDir);
            gV_InvoiceLine.SaveLayoutToXml(Path.Combine(layoutFileDir, fileName));
        }

        private void gV_InvoiceLine_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            if (e.MenuType == GridMenuType.Column)
            {
                GridViewColumnMenu menu = e.Menu as GridViewColumnMenu;
                //menu.Items.Clear();
                if (menu.Column != null)
                    menu.Items.Add(CreateItem(Resources.Common_SaveLayout, menu.Column, null));

                if (menu.Column == col_SalesPersonCode)
                {
                    string columnName = ReflectionExt.GetDisplayName<SettingStore>(x => x.SalesmanContinuity);
                    menu.Items.Add(CreateCheckItem(columnName, menu.Column, null));
                }
            }
            else if (e.MenuType == GridMenuType.Row)
            {
                DevExpress.Utils.Menu.DXMenuItem itemFeature = new DevExpress.Utils.Menu.DXMenuItem(Resources.Entity_InvoiceLineFeature, new EventHandler(DXMenuItem_Features_Click), null);
                e.Menu.Items.Add(itemFeature);
            }
        }

        private void DXMenuItem_Features_Click(object sender, EventArgs e)
        {
            if (gV_InvoiceLine.GetFocusedRowCellValue(col_InvoiceLineId) is Guid invoiceLineId && invoiceLineId != Guid.Empty)
            {
                // Ensure the row is saved to database if possible
                if (dbContext.ChangeTracker.HasChanges())
                    dbContext.SaveChanges(false, Authorization.CurrAccCode);

                FormInvoiceLineFeature frm = new(invoiceLineId);
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show(Resources.Message_NoRowSelected);
            }
        }

        DXMenuCheckItem CreateCheckItem(string caption, GridColumn column, Image image)
        {
            DXMenuCheckItem item = new DXMenuCheckItem(caption, settingStore.SalesmanContinuity, image, new EventHandler(MenuCheckItem_Click));
            item.Tag = new MenuColumnInfo(column);
            return item;
        }

        void MenuCheckItem_Click(object sender, EventArgs e)
        {
            DXMenuCheckItem item = sender as DXMenuCheckItem;
            MenuColumnInfo info = item.Tag as MenuColumnInfo;
            if (info == null) return;

            if (item.Checked)
                settingStore.SalesmanContinuity = true;
            else
                settingStore.SalesmanContinuity = false;

            efMethods.UpdateStoreSettingSalesmanContinuity(settingStore.StoreCode, settingStore.SalesmanContinuity);
        }

        DXMenuItem CreateItem(string caption, GridColumn column, Image image)
        {
            DXMenuItem item = new(caption, new EventHandler(DXMenuItem_Click), image);
            item.Tag = new MenuColumnInfo(column);
            return item;
        }

        void DXMenuItem_Click(object sender, EventArgs e)
        {
            DXMenuItem item = sender as DXMenuItem;
            MenuColumnInfo info = item.Tag as MenuColumnInfo;
            if (info == null) return;

            SaveLayout();
        }

        class MenuColumnInfo
        {
            public MenuColumnInfo(GridColumn column)
            {
                this.Column = column;
            }
            public GridColumn Column;
        }

        private void FormInvoice_FormClosing(object sender, FormClosingEventArgs e)
        {
        }

        private void BBI_exportXLSX_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (trInvoiceHeader is null)
                return;

            CommitInvoiceEditors();

            using var sFD = new XtraSaveFileDialog
            {
                Filter = Resources.Common_File_ExcelFilter,
                Title = Resources.Common_File_SaveExcel,
                FileName = InvoiceExcelService.GetSafeFileName($"{dcProcess.ProcessDesc} {trInvoiceHeader.DocumentNumber}"),
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                DefaultExt = "*.xlsx",
            };

            if (sFD.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                CreateInvoiceExcelService().Export(sFD.FileName, CreateInvoiceExcelExportContext());

                if (XtraMessageBox.Show(
                        this,
                        Resources.Form_ReportGrid_Message_OpenExportedFileQuestion,
                        Resources.Common_Attention,
                        MessageBoxButtons.OKCancel,
                        MessageBoxIcon.Question) == DialogResult.OK)
                {
                    using var p = new Process
                    {
                        StartInfo = new ProcessStartInfo(sFD.FileName) { UseShellExecute = true }
                    };
                    p.Start();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    $"{Resources.Common_ErrorOccurred}\n{ex.Message}",
                    Resources.Common_Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void addInvoiceWizard_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (trInvoiceHeader is null)
                return;

            if (!EnsureInvoiceCanBeChanged())
                return;

            CommitInvoiceEditors();

            using FormAddInvoiceWizard wizard = new(trInvoiceHeader, dcProcess, productTypeArr);
            if (wizard.ShowDialog(this) != DialogResult.OK)
                return;

            if (wizard.Result is null || wizard.Result.Lines.Count == 0)
                return;

            AddLinesFromOcrResult(wizard.Result, wizard.ApplyHeaderToInvoice);
        }

        private void AddLinesFromOcrResult(InvoiceOcrResult result, bool applyHeader)
        {
            var validLines = result.Lines
                .Where(x => x.Selected && !string.IsNullOrWhiteSpace(x.MatchedProductCode))
                .ToList();

            if (validLines.Count == 0)
            {
                XtraMessageBox.Show(
                    Resources.Form_InvoiceWizard_NoLinesSelected,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            bool oldLoading = _isLoading;
            _isLoading = true;
            gV_InvoiceLine.GridControl.BeginUpdate();
            gV_InvoiceLine.BeginUpdate();

            try
            {
                if (applyHeader)
                {
                    if (result.DocumentDate.HasValue)
                    {
                        trInvoiceHeader.DocumentDate = result.DocumentDate.Value;
                        DocumentDateDateEdit.EditValue = result.DocumentDate.Value;
                    }

                    if (!string.IsNullOrWhiteSpace(result.DocumentNumber))
                    {
                        trInvoiceHeader.CustomsDocumentNumber = result.DocumentNumber;
                        CustomsDocumentNumberTextEdit.EditValue = result.DocumentNumber;
                    }
                }

                DateTime baseDate = DateTime.Now;
                var existingLines = dbContext.TrInvoiceLines.Local
                    .Where(x => x.InvoiceHeaderId == trInvoiceHeader.InvoiceHeaderId)
                    .ToList();

                if (existingLines.Count > 0)
                {
                    DateTime maxExistingDate = existingLines.Max(x => x.CreatedDate);
                    if (maxExistingDate >= baseDate)
                        baseDate = maxExistingDate.AddMilliseconds(50);
                }

                for (int i = 0; i < validLines.Count; i++)
                {
                    var lineVM = validLines[i];
                    DateTime lineCreatedDate = baseDate.AddMilliseconds((i + 1) * 50);

                    TrInvoiceLine line = new()
                    {
                        InvoiceHeaderId = trInvoiceHeader.InvoiceHeaderId,
                        InvoiceLineId = Guid.NewGuid(),
                        TrInvoiceHeader = trInvoiceHeader,
                        ProductCode = lineVM.MatchedProductCode!,
                        Barcode = !string.IsNullOrWhiteSpace(lineVM.MatchedBarcode) ? lineVM.MatchedBarcode : lineVM.OcrBarcode,
                        UnitOfMeasureId = lineVM.UnitOfMeasureId,
                        Price = lineVM.Price,
                        CurrencyCode = Settings.Default.AppSetting?.LocalCurrencyCode ?? "AZN",
                        ExchangeRate = 1f,
                        PosDiscount = 0m,
                        DiscountCampaign = 0m,
                        VatRate = lineVM.VatRate,
                        LineDescription = !string.IsNullOrWhiteSpace(lineVM.LineDescription) ? lineVM.LineDescription : null,
                        CreatedDate = lineCreatedDate,
                        CreatedUserName = Authorization.CurrAccCode,
                        LastUpdatedDate = lineCreatedDate,
                        LastUpdatedUserName = Authorization.CurrAccCode,
                        TrInvoiceLineFeatures = new List<TrInvoiceLineFeature>(),
                    };

                    DcProduct? product = dbContext.DcProducts.Local.FirstOrDefault(x => x.ProductCode == line.ProductCode)
                                        ?? dbContext.DcProducts.Find(line.ProductCode);

                    if (product != null)
                    {
                        line.DcProduct = product;
                        if (!line.UnitOfMeasureId.HasValue)
                            line.UnitOfMeasureId = product.DefaultUnitOfMeasureId;
                        line.ProductCost = product.ProductCost;
                        if (line.Price == 0)
                            line.Price = GetProductPriceByProcess(product);
                    }

                    line.Qty = lineVM.Qty > 0 ? lineVM.Qty : 1m;

                    dbContext.TrInvoiceLines.Add(line);
                }

                trInvoiceHeadersBindingSource.ResetCurrentItem();
                trInvoiceLinesBindingSource.ResetBindings(false);
                gV_InvoiceLine.RefreshData();
                UpdateInstallmentLabels();
                UpdatePaidLabels();

                if (dataLayoutControl1.IsValid(out _))
                    SaveInvoice();

                XtraMessageBox.Show(
                    string.Format(Resources.Form_InvoiceWizard_LinesAdded, validLines.Count),
                    Resources.Common_Info,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    $"{Resources.Common_ErrorOccurred}\n{ex.Message}",
                    Resources.Common_Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                gV_InvoiceLine.EndUpdate();
                gV_InvoiceLine.GridControl.EndUpdate();
                _isLoading = oldLoading;
            }
        }

        private void BBI_ImportExcel_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (trInvoiceHeader is null)
                return;

            if (!EnsureInvoiceCanBeChanged())
                return;

            using OpenFileDialog dialog = new()
            {
                Filter = Resources.Form_ReportFilter_ExcelDialogFilter,
                Title = Resources.Form_PriceListDetail_OpenFileDialog_Title,
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            CommitInvoiceEditors();

            try
            {
                ImportInvoiceWorkbookAppendOnly(dialog.FileName);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    $"{Resources.Common_ErrorOccurred}\n{ex.GetBaseException().Message}",
                    Resources.Common_Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void CommitInvoiceEditors()
        {
            dataLayoutControl1.Validate();
            gV_InvoiceLine.CloseEditor();
            gV_InvoiceLine.UpdateCurrentRow();
            trInvoiceHeadersBindingSource.EndEdit();
            trInvoiceLinesBindingSource.EndEdit();
        }

        private InvoiceExcelService CreateInvoiceExcelService()
            => new(dbContext, efMethods);

        private InvoiceExcelService.InvoiceExcelExportContext CreateInvoiceExcelExportContext()
            => new()
            {
                InvoiceHeader = trInvoiceHeader,
                Process = dcProcess,
                InvoiceLines = GetInvoiceLinesForExcel(),
                InstallmentGuarantors = GetInstallmentGuarantorsForExcel(),
                EnsureInstallment = EnsureInstallment,
            };

        private InvoiceExcelService.InvoiceExcelImportContext CreateInvoiceExcelImportContext()
            => new()
            {
                InvoiceHeader = trInvoiceHeader,
                Process = dcProcess,
                ProductTypeArr = productTypeArr,
                EnsureInstallment = EnsureInstallment,
                GetInstallmentGuarantors = GetInstallmentGuarantorsForExcelImport,
                GetInstallmentGuarantorContext = GetInstallmentGuarantorContextForExcelImport,
            };

        private void ImportInvoiceWorkbookAppendOnly(string fileName)
        {
            InvoiceExcelService service = CreateInvoiceExcelService();
            InvoiceExcelService.InvoiceExcelImportContext context = CreateInvoiceExcelImportContext();
            InvoiceExcelService.InvoiceExcelImportPlan plan = service.ReadImportPlan(fileName, context);

            if (plan.HasErrors)
            {
                ShowExcelImportErrors(plan.Errors);
                return;
            }

            if (plan.HasDifferentProcess(dcProcess.ProcessCode)
                && !ConfirmImportDifferentProcess(plan.ImportedProcessCode))
            {
                return;
            }

            bool applyHeader = ConfirmApplyImportedHeader();
            if (applyHeader)
            {
                List<string> headerErrors = service.ValidateHeaderValues(plan, context);
                if (headerErrors.Any())
                {
                    ShowExcelImportErrors(headerErrors);
                    return;
                }
            }

            string previousCurrAccCode = trInvoiceHeader.CurrAccCode;
            bool oldLoading = _isLoading;
            _isLoading = true;
            gV_InvoiceLine.GridControl.BeginUpdate();
            gV_InvoiceLine.BeginUpdate();

            try
            {
                service.ApplyImportPlan(plan, context, applyHeader);

                if (!plan.HasErrors)
                {
                    if (applyHeader)
                        SyncImportedHeaderEditors(previousCurrAccCode);

                    trInvoiceHeadersBindingSource.ResetCurrentItem();
                    trInvoiceLinesBindingSource.ResetBindings(false);
                    gV_InvoiceLine.RefreshData();
                }
            }
            finally
            {
                gV_InvoiceLine.EndUpdate();
                gV_InvoiceLine.GridControl.EndUpdate();
                _isLoading = oldLoading;
            }

            if (plan.HasErrors)
            {
                ShowExcelImportErrors(plan.Errors);
                return;
            }

            if (!dataLayoutControl1.IsValid(dxErrorProvider1, out var errors))
            {
                ShowExcelImportErrors(errors);
                return;
            }

            if (SaveInvoice())
            {
                UpdateInstallmentLabels();
                UpdatePaidLabels();
                XtraMessageBox.Show(this, Resources.Common_SavedSuccessfully);
            }
        }

        private bool ConfirmApplyImportedHeader()
        {
            return XtraMessageBox.Show(
                this,
                Resources.Form_Invoice_ApplyImportedHeaderQuestion,
                Resources.Common_Attention,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private bool ConfirmImportDifferentProcess(string importedProcessCode)
        {
            string message = string.Format(
                Resources.Form_Invoice_ImportDifferentProcessQuestion,
                ResolveProcessDesc(importedProcessCode),
                dcProcess.ProcessDesc);

            return XtraMessageBox.Show(
                this,
                message,
                Resources.Common_Attention,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private string ResolveProcessDesc(string processCode)
        {
            if (string.IsNullOrWhiteSpace(processCode))
                return Resources.Common_NotFound;

            return efMethods.SelectEntityById<DcProcess>(processCode)?.ProcessDesc
                ?? Resources.Common_NotFound;
        }

        private IEnumerable<TrInvoiceLine> GetInvoiceLinesForExcel()
        {
            if (trInvoiceLinesBindingSource?.List is IEnumerable invoiceLines)
                return invoiceLines.OfType<TrInvoiceLine>();

            return Enumerable.Empty<TrInvoiceLine>();
        }

        private IEnumerable<TrInstallmentGuarantor> GetInstallmentGuarantorsForExcel()
        {
            return (trInstallmentGuarantorsBindingSource.DataSource as IEnumerable)?.OfType<TrInstallmentGuarantor>()
                ?? Enumerable.Empty<TrInstallmentGuarantor>();
        }

        private IList<TrInstallmentGuarantor> GetInstallmentGuarantorsForExcelImport()
        {
            if (dbContext2 is null)
                LoadInstallmentGarantors();

            if (trInstallmentGuarantorsBindingSource.DataSource is BindingList<TrInstallmentGuarantor> bindingList)
                return bindingList;

            bindingList = new BindingList<TrInstallmentGuarantor>();
            trInstallmentGuarantorsBindingSource.DataSource = bindingList;
            return bindingList;
        }

        private subContext GetInstallmentGuarantorContextForExcelImport()
        {
            if (dbContext2 is null)
                LoadInstallmentGarantors();

            return dbContext2;
        }

        private void SyncImportedHeaderEditors(string previousCurrAccCode)
        {
            btnEdit_CurrAccCode.EditValue = trInvoiceHeader.CurrAccCode;
            UpdateCurrAccDescription();

            if (!string.Equals(previousCurrAccCode, trInvoiceHeader.CurrAccCode, StringComparison.OrdinalIgnoreCase))
                _pendingPaymentCurrAccUpdate = true;

            lUE_StoreCode.EditValue = trInvoiceHeader.StoreCode;
            lUE_WarehouseCode.Properties.DataSource = efMethods.SelectWarehousesByStoreIncludeDisabled(trInvoiceHeader.StoreCode);
            lUE_WarehouseCode.EditValue = trInvoiceHeader.WarehouseCode;

            if (!string.IsNullOrWhiteSpace(trInvoiceHeader.CurrAccCode))
                lUE_ToWarehouseCode.Properties.DataSource = efMethods.SelectWarehousesByStoreIncludeDisabled(trInvoiceHeader.CurrAccCode);

            lUE_ToWarehouseCode.EditValue = trInvoiceHeader.ToWarehouseCode;
            btn_CashRegCode.EditValue = trInvoiceHeader.CashRegisterCode;
        }

        private void ShowExcelImportErrors(IEnumerable<string> errors)
        {
            XtraMessageBox.Show(
                string.Join(Environment.NewLine, errors),
                Resources.Common_Error,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void FillRow(int rowHandle, DcProduct product)
        {
            var line = gV_InvoiceLine.GetRow(rowHandle) as TrInvoiceLine;
            if (line is not null)
            {
                var trackedProduct = dbContext.DcProducts.Local.FirstOrDefault(x => x.ProductCode == product.ProductCode)
                                     ?? dbContext.DcProducts.Find(product.ProductCode);
                if (trackedProduct is not null)
                    line.DcProduct = trackedProduct;
            }

            gV_InvoiceLine.SetRowCellValue(rowHandle, colPurchasePrice, product.PurchasePrice);
            gV_InvoiceLine.SetRowCellValue(rowHandle, colWholesalePrice, product.WholesalePrice);
            gV_InvoiceLine.SetRowCellValue(rowHandle, colRetailPrice, product.RetailPrice);

            gV_InvoiceLine.SetRowCellValue(rowHandle, colProductCost, product.ProductCost);
            gV_InvoiceLine.SetRowCellValue(rowHandle, colUnitOfMeasureId, product.DefaultUnitOfMeasureId);

            decimal priceProduct = GetProductPriceByProcess(product);

            decimal priceInvoice = Convert.ToDecimal(gV_InvoiceLine.GetRowCellValue(rowHandle, col_Price) ?? 0);
            if (priceInvoice == 0)
                gV_InvoiceLine.SetRowCellValue(rowHandle, col_Price, priceProduct);

            if (new string[] { "EX", "EI", "CN" }.Contains(dcProcess.ProcessCode))
                gV_InvoiceLine.SetRowCellValue(rowHandle, colQtyIn, 1);
        }

        public DataTable ToDataTableFromExcelDataSource(ExcelDataSource excelDataSource)
        {
            IList list = ((IListSource)excelDataSource).GetList();
            DevExpress.DataAccess.Native.Excel.DataView dataView = (DevExpress.DataAccess.Native.Excel.DataView)list;
            List<PropertyDescriptor> props = dataView.Columns.ToList<PropertyDescriptor>();

            DataTable dt = new();
            for (int i = 0; i < props.Count; i++)
            {
                PropertyDescriptor prop = props[i];
                dt.Columns.Add(prop.Name, prop.PropertyType);
            }
            object[] values = new object[props.Count];
            foreach (ViewRow item in list)
            {
                for (int i = 0; i < values.Length; i++)
                {
                    values[i] = props[i].GetValue(item);
                }
                dt.Rows.Add(values);
            }
            return dt;
        }

        private void lUE_StoreCode_EditValueChanged(object sender, EventArgs e)
        {
            if (trInvoiceHeader is null)
                return;

            string storeCode = lUE_StoreCode.EditValue?.ToString();

            if (string.IsNullOrWhiteSpace(storeCode))
                return;

            trInvoiceHeader.StoreCode = storeCode;

            if (!_isLoading)
                ApplyExpenseDefaultCashRegisterByStore(storeCode);

            List<DcWarehouse> dcWarehouses = efMethods.SelectWarehousesByStoreIncludeDisabled(storeCode);
            lUE_WarehouseCode.Properties.DataSource = dcWarehouses;

            if (_isLoading)
                return;

            string currentWarehouseCode = trInvoiceHeader.WarehouseCode;

            if (!string.IsNullOrWhiteSpace(currentWarehouseCode)
                && dcWarehouses.Any(x => x.WarehouseCode == currentWarehouseCode))
            {
                lUE_WarehouseCode.EditValue = currentWarehouseCode;
                return;
            }

            DcWarehouse defaultWarehouse = dcWarehouses.FirstOrDefault(x => x.IsDefault);

            if (defaultWarehouse is not null)
            {
                trInvoiceHeader.WarehouseCode = defaultWarehouse.WarehouseCode;
                lUE_WarehouseCode.EditValue = defaultWarehouse.WarehouseCode;
            }
            else
            {
                trInvoiceHeader.WarehouseCode = null;
                lUE_WarehouseCode.EditValue = null;
            }
        }

        private void lUE_WarehouseCode_EditValueChanged(object sender, EventArgs e)
        {
            if (_isLoading)
                return;

            if (trInvoiceHeader is not null)
                trInvoiceHeader.WarehouseCode = lUE_WarehouseCode.EditValue?.ToString();
        }

        private void lUE_ToWarehouseCode_EditValueChanged(object sender, EventArgs e)
        {
            if (_isLoading)
                return;

            if (trInvoiceHeader is not null)
                trInvoiceHeader.ToWarehouseCode = lUE_ToWarehouseCode.EditValue?.ToString();
        }

        private async void BBI_ReportPrintFast_ItemClick(object sender, ItemClickEventArgs e)
        {
            await PrintFast(dcTerminal.PrinterName);
        }

        private async Task PrintFast(string printerName)
        {
            if (trInvoiceHeader is null)
            {
                XtraMessageBox.Show(Resources.Form_HandOver_NoInvoiceToPrint);
                return;
            }

            try
            {
                printerName = MessageToastService.ResolvePrinterName(printerName);
                await Task.Run(() => GetPrint(trInvoiceHeader.InvoiceHeaderId, printerName));

                if (this.IsHandleCreated)
                    this.BeginInvoke(new Action(ShowPrintCount));

                MessageToastService.ShowPrintSuccess(this, printerName, alertControl1);
            }
            catch (Exception ex)
            {
                MessageToastService.ShowPrintFailed(this, printerName, ex.Message, alertControl1);
            }
        }

        private void GetPrint(Guid invoiceHeaderId, string printerName)
        {
            XtraReport? report = GetInvoiceReport(reportFileNameInvoiceWare);
            if (report is null)
                throw new FileNotFoundException(Resources.Report_NotFound);

            using (report)
            {
                report.PrinterName = printerName;
                ReportPrintTool printTool = new(report);
                printTool.Print();
                efMethods.UpdateInvoicePrintCount(invoiceHeaderId);
            }
        }

        private XtraReport GetInvoiceReport(string fileName)
        {
            DsMethods dsMethods = new();
            SqlQuery sqlQuerySale = dsMethods.SelectInvoice(trInvoiceHeader.InvoiceHeaderId);
            return reportClass.GetReport("Main", fileName, new SqlQuery[] { sqlQuerySale });
        }

        private void repoCBE_PrinterName_EditValueChanged(object sender, EventArgs e)
        {
            ComboBoxEdit comboBox = (ComboBoxEdit)sender;
            dcTerminal.PrinterName = comboBox.EditValue.ToString();
        }

        private void barButtonItem3_ItemClick(object sender, ItemClickEventArgs e)
        {

        }

        private void gV_InvoiceLine_RowStyle(object sender, RowStyleEventArgs e)
        {
            GridView view = sender as GridView;

            if (e.RowHandle >= 0)
            {
                object benefit = view.GetRowCellValue(e.RowHandle, view.Columns["Benefit"]);

                if (benefit is not null)
                {
                    decimal value = (decimal)benefit;

                    if (value <= 0 && new string[] { "RS", "WS", "IS" }.Contains(dcProcess.ProcessCode) && trInvoiceHeader.IsReturn == false)
                        e.Appearance.ForeColor = Color.Red;
                }
            }
        }

        private void Btn_info_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (trInvoiceHeader == null || trInvoiceHeader.InvoiceHeaderId == Guid.Empty)
                return;

            string createdUser = efMethods.GetUserDisplayName(trInvoiceHeader.CreatedUserName);
            string updatedUserNameCode = efMethods.SelectInvoiceLastUpdatedUserName(trInvoiceHeader.InvoiceHeaderId);
            if (string.IsNullOrWhiteSpace(updatedUserNameCode))
                updatedUserNameCode = trInvoiceHeader.LastUpdatedUserName;
            string updatedUser = efMethods.GetUserDisplayName(updatedUserNameCode);
            DateTime? lastUpdatedDate = efMethods.SelectInvoiceLastModifiedDate(trInvoiceHeader.InvoiceHeaderId) ?? trInvoiceHeader.LastUpdatedDate;

            string createdUserName = ReflectionExt.GetDisplayName<TrInvoiceHeader>(x => x.CreatedUserName) + ": " + createdUser;
            string createdDate = ReflectionExt.GetDisplayName<TrInvoiceHeader>(x => x.CreatedDate) + ": " + trInvoiceHeader.CreatedDate.ToString();
            string updatedUserName = ReflectionExt.GetDisplayName<TrInvoiceHeader>(x => x.LastUpdatedUserName) + ": " + updatedUser;
            string updatedDate = ReflectionExt.GetDisplayName<TrInvoiceHeader>(x => x.LastUpdatedDate) + ": " + lastUpdatedDate?.ToString();

            XtraMessageBox.Show(createdUserName + "\n\n" + createdDate + "\n\n" + updatedUserName + "\n\n" + updatedDate, Properties.Resources.Common_Info, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BBI_picture_ItemClick(object sender, ItemClickEventArgs e)
        {
            bool currAccHasClaims = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "InvoicePictures");
            if (!currAccHasClaims)
            {
                MessageBox.Show(Properties.Resources.Report_NoPermission);
                return;
            }

            FormImage formPictures = new(btnEdit_DocNum.EditValue?.ToString());
            formPictures.ShowDialog();
        }

        private async void barButtonItem2_ItemClick_1(object sender, ItemClickEventArgs e)
        {

        }

        private void gV_InvoiceLine_CustomUnboundColumnData(object sender, CustomColumnDataEventArgs e)
        {
            if (e.Column.FieldName.StartsWith("Feature_"))
            {
                if (e.Column.Tag == null) return;
                int featureTypeId = Convert.ToInt32(e.Column.Tag);
                int rowHnd = gV_InvoiceLine.GetRowHandle(e.ListSourceRowIndex);
                TrInvoiceLine rowLine = gV_InvoiceLine.GetRow(rowHnd) as TrInvoiceLine;

                if (rowLine == null) return;

                if (e.IsGetData)
                {
                    var feature = rowLine.TrInvoiceLineFeatures?.FirstOrDefault(x => x.InvoiceLineFeatureTypeId == featureTypeId);
                    e.Value = feature?.InvoiceLineFeatureCode;
                }
                else if (e.IsSetData)
                {
                    string newVal = e.Value?.ToString()?.Trim();
                    var existingFeature = rowLine.TrInvoiceLineFeatures?.FirstOrDefault(x => x.InvoiceLineFeatureTypeId == featureTypeId);

                    if (existingFeature != null)
                    {
                        if (existingFeature.InvoiceLineFeatureCode != newVal)
                        {
                            if (dbContext.Entry(existingFeature).State != EntityState.Detached)
                                dbContext.TrInvoiceLineFeatures.Remove(existingFeature);

                            rowLine.TrInvoiceLineFeatures.Remove(existingFeature);
                        }
                        else
                        {
                            return;
                        }
                    }

                    if (!string.IsNullOrEmpty(newVal))
                    {
                        var newFeature = new TrInvoiceLineFeature()
                        {
                            InvoiceLineId = rowLine.InvoiceLineId,
                            InvoiceLineFeatureTypeId = featureTypeId,
                            InvoiceLineFeatureCode = newVal
                        };

                        if (rowLine.TrInvoiceLineFeatures == null)
                            rowLine.TrInvoiceLineFeatures = new List<TrInvoiceLineFeature>();

                        rowLine.TrInvoiceLineFeatures.Add(newFeature);
                        dbContext.TrInvoiceLineFeatures.Add(newFeature);
                    }
                }
                return;
            }

            if (!e.IsGetData)
                return;

            int rowInd = gV_InvoiceLine.GetRowHandle(e.ListSourceRowIndex);
            object productCode = gV_InvoiceLine.GetRowCellValue(rowInd, col_ProductCode);

            if (string.IsNullOrEmpty(productCode?.ToString()))
                return;

            DcProduct dcProduct = subContext.DcProducts // more fast query
                        .AsNoTracking()
                        .Include(x => x.DcHierarchy)
                        .Include(x => x.TrProductFeatures)
                        .FirstOrDefault(x => x.ProductCode == productCode);

            if (dcProduct is null)
                return;

            if (e.Column == col_ProductDesc)
            {
                e.Value = GetProductDescWide(dcProduct);
            }
            else if (e.Column == colBalance)
            {
                dcProduct.Balance = subContext.TrInvoiceLines.AsNoTracking()
                                                             .Include(x => x.TrInvoiceHeader)
                                                             .Where(x => new string[] { "RP", "WP", "RS", "WS", "IS", "CI", "CO", "IT" }.Contains(x.TrInvoiceHeader.ProcessCode))
                                                             .Where(x => x.ProductCode == productCode)
                                                             .Sum(x => x.QtyIn - x.QtyOut);
                e.Value = dcProduct.Balance;
            }
        }

        private static string GetProductDescWide(DcProduct product)
        {
            int[] featureTypeIds = new[] { 4, 5 };
            string arr = "";
            foreach (var item in product?.TrProductFeatures.Where(f => featureTypeIds.Contains(f.FeatureTypeId)))
                arr += " " + item.FeatureCode;
            string productDescWide = product.HierarchyCode + " " + product.ProductDesc + arr;
            return productDescWide;
        }

        private void BBI_InvoiceExpenses_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!EnsureInvoiceSaved())
                return;

            using FormInvoice formInvoice = new("EI", null, new byte[] { 2, 3 }, trInvoiceHeader.InvoiceHeaderId, true);
            formInvoice.Name = CustomExtensions.GetClaim("EI");
            formInvoice.WindowState = FormWindowState.Normal;
            FormSizeHelper.Track(formInvoice);
            formInvoice.ShowDialog(this);
        }

        private void BCI_CheckedChanged(object sender, ItemClickEventArgs e)
        {
            BBI_picture.Visibility = BCI_ShowPicture.Checked && efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "InvoicePictures")
                ? BarItemVisibility.Always
                : BarItemVisibility.Never;
            BBI_ReportPrintFast.Visibility = BCI_ShowPrint.Checked && efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "InvoicePrintFast")
                ? BarItemVisibility.Always
                : BarItemVisibility.Never;
            bBI_CopyInvoice.Visibility = BCI_ShowCopy.Checked ? BarItemVisibility.Always : BarItemVisibility.Never;
        }

        private void lUE_StoreCode_PopupFilter(object sender, PopupFilterEventArgs e)
        {
            lUE_StoreCode.Properties.DataSource = efMethods.SelectStores();
        }

        private void lUE_WarehouseCode_PopupFilter(object sender, PopupFilterEventArgs e)
        {
            string storeCode = lUE_StoreCode.EditValue?.ToString();
            lUE_WarehouseCode.Properties.DataSource = efMethods.SelectWarehousesByStore(storeCode);
        }

        private void lUE_ToWarehouseCode_PopupFilter(object sender, PopupFilterEventArgs e)
        {
            string storeCode = btnEdit_CurrAccCode.EditValue?.ToString();
            lUE_ToWarehouseCode.Properties.DataSource = efMethods.SelectWarehousesByStore(storeCode);
        }

        private void lUE_WarehouseCode_Validating(object sender, CancelEventArgs e)
        {
            LookUpEdit warehouse = sender as LookUpEdit;

            for (int i = 0; i < gV_InvoiceLine.RowCount; i++)
            {
                var trInvoiceLine = gV_InvoiceLine.GetRow(i) as TrInvoiceLine;
                if (trInvoiceLine != null)
                {
                    decimal productBalance = CalcProductBalance(trInvoiceLine, trInvoiceLine.ProductCode, warehouse.EditValue?.ToString(), 0);

                    if (productBalance < trInvoiceLine.Qty)
                    {
                        //e.Cancel = true;
                        //lookUpEdit.ErrorText = "Please select a valid value.";
                    }
                }
            }
        }

        private void lUE_WarehouseCode_InvalidValue(object sender, InvalidValueExceptionEventArgs e)
        {
            //e.ExceptionMode = ExceptionMode.DisplayError;
            //e.ErrorText = "Qaimədə məhsulların bəzisi anbarda yoxdu";
        }

        private void popupMenuPrinters_BeforePopup(object sender, CancelEventArgs e)
        {
            PopupMenu menu = (sender as PopupMenu);
            menu.ItemLinks.Clear();

            try
            {
                foreach (string printer in PrinterSettings.InstalledPrinters)
                {
                    BarButtonItem BBI = new();
                    BBI.Caption = printer;
                    BBI.Name = printer;
                    BBI.ImageOptions.SvgImage = svgImageCollection1["print"];
                    BBI.ItemClick += async (sender, e) =>
                    {
                        await PrintFast(printer);
                    };

                    menu.AddItem(BBI);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Resources.Form_Invoice_PrinterError_1256795721, ex.Message));
            }

            e.Cancel = false;
        }

        private void LCG_InfoPayment_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right) return;

            DateTime utcNow = DateTime.UtcNow;
            if (utcNow - _lastInfoPaymentPopupAt < TimeSpan.FromMilliseconds(150)) return;

            _lastInfoPaymentPopupAt = utcNow;
            popupMenuInfoPayment.ShowPopup(Cursor.Position);
        }

        private void bBI_OpenPayments_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (trInvoiceHeader is null || trInvoiceHeader.InvoiceHeaderId == Guid.Empty) return;

            using FormPaymentHeaderList formPaymentHeaderList = new(trInvoiceHeader.InvoiceHeaderId);

            if (formPaymentHeaderList.ShowDialog(this) != DialogResult.OK) return;
            if (formPaymentHeaderList.trPaymentHeader is null) return;

            OpenPaymentDetail(formPaymentHeaderList.trPaymentHeader.PaymentHeaderId);
        }

        private void OpenPaymentDetail(Guid paymentHeaderId)
        {
            FormPaymentDetail formPaymentDetail = new(paymentHeaderId);
            FormERP formERP = Application.OpenForms[nameof(FormERP)] as FormERP;

            if (formERP is null)
            {
                formPaymentDetail.Show(this);
                return;
            }

            formPaymentDetail.MdiParent = formERP;
            formPaymentDetail.WindowState = FormWindowState.Maximized;
            formPaymentDetail.Show();

            if (formERP.parentRibbonControl.MergedPages.Count > 0)
                formERP.parentRibbonControl.SelectedPage = formERP.parentRibbonControl.MergedPages[0];
        }

        private void dataLayoutControl1_Changed(object sender, EventArgs e)
        {
            //MessageBox.Show("Changed");
        }

        private void repoBtnEdit_UnitOfMeasure_ButtonPressed(object sender, ButtonPressedEventArgs e)
        {
            using FormUnitOfMeasureList formList = new(true);
            if (formList.ShowDialog(this) == DialogResult.OK && formList.SelectedUnitOfMeasureId.HasValue)
            {
                repoLUE_UnitOfMeasure.DataSource = efMethods.SelectEntities<DcUnitOfMeasure>();
                gV_InvoiceLine.SetFocusedRowCellValue(colUnitOfMeasureId, formList.SelectedUnitOfMeasureId.Value);
            }
        }

        private void repoLUE_UnitOfMeasure_PopupFilter(object sender, PopupFilterEventArgs e)
        {
            var lookupEdit = sender as LookUpEdit;
            if (lookupEdit != null)
            {
                string productCode = gV_InvoiceLine.GetFocusedRowCellValue(col_ProductCode)?.ToString();

                DcProduct product = efMethods.SelectProduct(productCode, productTypeArr);
                if (product is not null)
                {
                    List<DcUnitOfMeasure> unitOfMeasure = efMethods.SelectUnitOfMeasuresAllRelated(product.DefaultUnitOfMeasureId);
                    lookupEdit.Properties.DataSource = unitOfMeasure;
                }
            }
        }

        private void gV_InvoiceLine_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
        {
            if (new GridColumn[] { colQty, colBalance }.Contains(e.Column) && e.Value != null)
            {
                e.DisplayText = AppNumberFormat.FormatQuantity(e.Value);
            }
        }

        private void gV_InvoiceLine_ShowingEditor(object sender, CancelEventArgs e)
        {
            if (!EnsureInvoiceCanBeChanged())
            {
                e.Cancel = true;
                return;
            }

            if ((gV_InvoiceLine.FocusedColumn == colPurchasePrice || gV_InvoiceLine.FocusedColumn == colWholesalePrice || gV_InvoiceLine.FocusedColumn == colRetailPrice)
                && string.IsNullOrEmpty(gV_InvoiceLine.GetFocusedRowCellValue(col_ProductCode)?.ToString()))
            {
                e.Cancel = true;
            }
        }

        private void gV_InvoiceLine_CustomRowCellEdit(object sender, CustomRowCellEditEventArgs e)
        {
        }

        private void repoBtnEdit_InstallmentGarantorDelete_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (!EnsureInvoiceCanBeChanged())
                return;

            if (gV_InstallmentGarantor.FocusedRowHandle >= 0)
            {
                DialogResult result = XtraMessageBox.Show(
                    Resources.Form_Invoice_DeleteGuarantorQuestion,
                    Resources.Common_Attention,
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                    trInstallmentGuarantorsBindingSource.RemoveCurrent();

                if (dbContext != null && dataLayoutControl1.IsValid(out _))
                    if (Settings.Default.AppSetting.AutoSave)
                        if (gV_InvoiceLine.DataRowCount > 0)
                            SaveInvoice();
            }
        }

        private void BBI_InstallmentGuarantorAdd_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!EnsureInvoiceCanBeChanged())
                return;

            TrInstallment installment = EnsureInstallment();
            if (dbContext2 is null)
                LoadInstallmentGarantors();

            FormCurrAccList form = new(new byte[] { 1, 2, 3 }, false);

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                var trInstallmentGuarantors = trInstallmentGuarantorsBindingSource.DataSource as BindingList<TrInstallmentGuarantor>;
                bool guarantorAlreadyAdded = trInstallmentGuarantors?.Any(x => x.CurrAccCode == form.dcCurrAcc.CurrAccCode) == true;

                if (guarantorAlreadyAdded)
                {
                    XtraMessageBox.Show(
                        Resources.Form_Invoice_GuarantorAlreadyAdded,
                        Resources.Common_Attention,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                var newGuarantor = new TrInstallmentGuarantor
                {
                    CurrAccCode = form.dcCurrAcc.CurrAccCode,
                    DcCurrAcc = form.dcCurrAcc,
                    InstallmentId = installment.InstallmentId
                };

                var existingEntity = dbContext2.ChangeTracker.Entries<DcCurrAcc>()
                    .FirstOrDefault(en => en.Entity.CurrAccCode == form.dcCurrAcc.CurrAccCode);

                if (existingEntity != null)
                    newGuarantor.DcCurrAcc = existingEntity.Entity;
                else
                    dbContext2.Attach(form.dcCurrAcc);

                trInstallmentGuarantorsBindingSource.Add(newGuarantor);

                if (dbContext != null && dataLayoutControl1.IsValid(out _))
                    if (Settings.Default.AppSetting.AutoSave)
                        if (gV_InvoiceLine.DataRowCount > 0)
                            SaveInvoice();
            }
        }

        private void LoadInstallmentGarantors()
        {
            dbContext2 = new subContext();

            int installmentId = EnsureInstallment().InstallmentId;

            dbContext2.TrInstallmentGuarantors.Include(x => x.DcCurrAcc)
                                              .Where(x => x.InstallmentId == installmentId)
                                              .Load();

            trInstallmentGuarantorsBindingSource.DataSource = dbContext2.TrInstallmentGuarantors.Local.ToBindingList();

            gV_InstallmentGarantor.BestFitColumns();
        }

        private void gV_InstallmentGarantor_CustomUnboundColumnData(object sender, CustomColumnDataEventArgs e)
        {
            if (e.Column.FieldName == nameof(DcCurrAcc.CurrAccDesc) && e.IsGetData)
            {
                BindingList<TrInstallmentGuarantor> trInstallmentGuarantors = trInstallmentGuarantorsBindingSource.DataSource as BindingList<TrInstallmentGuarantor>;
                TrInstallmentGuarantor row = (TrInstallmentGuarantor)e.Row;
                e.Value = trInstallmentGuarantors?.FirstOrDefault(x => x.CurrAccCode == row.CurrAccCode)?.DcCurrAcc?.CurrAccDesc;
            }
        }

        private void LUE_InstallmentPlan_EditValueChanged(object sender, EventArgs e)
        {
            if (trInvoiceHeader is null) return;
            if (!IsInstallmentProcess()) return;

            ApplySelectedInstallmentPlan(EnsureInstallment());
        }

        private void BBI_InvoiceDiscount_ItemClick(object sender, ItemClickEventArgs e)
        {
            bool currAccHasClaims = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, nameof(TrInvoiceLine.PosDiscount));
            if (!currAccHasClaims)
            {
                XtraMessageBox.Show(
                    Resources.Common_NoPermission,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (gV_InvoiceLine.DataRowCount > 0)
            {
                decimal amountSummary = CalcAmountSummmaryValue();
                using (FormPosDiscount formPosDiscount = new(0, amountSummary))
                {
                    if (formPosDiscount.ShowDialog(this) == DialogResult.OK)
                    {
                        for (int i = 0; i < gV_InvoiceLine.DataRowCount; i++)
                            gV_InvoiceLine.SetRowCellValue(i, col_PosDiscount, formPosDiscount.DiscountPercent);
                        gV_InvoiceLine.RefreshData();//update footer summary
                        UpdateInstallmentLabels();
                    }
                }
            }
            else
            {
                XtraMessageBox.Show(
                    Resources.Form_Invoice_NoLines,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void BBI_Salesman_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!EnsureInvoiceCanBeChanged())
                return;

            using FormCurrAccList form = new(new byte[] { 3 }, false, new byte[] { 1 });

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                if (form.dcCurrAcc?.CurrAccCode is not null)
                {
                    salesPersonCode = form.dcCurrAcc.CurrAccCode;

                    for (int i = 0; i < gV_InvoiceLine.DataRowCount; i++)
                        gV_InvoiceLine.SetRowCellValue(i, col_SalesPersonCode, salesPersonCode);

                    gV_InvoiceLine.CloseEditor();
                    gV_InvoiceLine.UpdateCurrentRow();
                    trInvoiceLinesBindingSource.EndEdit();

                    if (gV_InvoiceLine.DataRowCount > 0)
                        SaveInvoice();
                }
            }
        }

        private void BBI_SumSameProducts_ItemClick(object sender, ItemClickEventArgs e)
        {
            // Əvvəlcə formdakı dəyişiklikləri bağlayaq
            this.Validate();
            trInvoiceLinesBindingSource.EndEdit();

            // Yalnız bu fakturaya aid sətrləri götürək (əgər header filterin budursa)
            var lines = dbContext.TrInvoiceLines.Local
                .Where(x => x.InvoiceHeaderId == trInvoiceHeader.InvoiceHeaderId)
                .ToList();

            // Burada "eyni" sayılan sahələri yazırsan (Qty/Quantity-dən başqa hamısı)
            var groups = lines.GroupBy(x => new
            {
                x.ProductCode,
                x.Price,
                x.SerialNumberCode,
                x.PosDiscount,
                x.DiscountCampaign,
                x.VatRate,
                x.CurrencyCode,
                x.ExchangeRate,
                x.SalesPersonCode,
                x.UnitOfMeasureId
            });

            foreach (var group in groups)
            {
                var list = group.ToList();
                if (list.Count <= 1)
                    continue; // tək sətirdirsə, birləşməyə ehtiyac yoxdur

                // Saxlayacağımız əsas sətir
                var first = list[0];

                // Qty / Quantity property adı nədirsə onu istifadə et
                first.Qty = list.Sum(l => l.Qty);

                // Qalan sətrləri dbContext-dən silirik
                foreach (TrInvoiceLine extra in list.Skip(1))
                {
                    dbContext.TrInvoiceLines.Remove(extra);
                }
            }

            // Dəyişiklikləri DB-yə yaz (əgər dərhal saxlamaq istəyirsənsə)
            dbContext.SaveChanges();

            // BindingSource-u yenilə ki, grid yenilənsin
            trInvoiceLinesBindingSource.ResetBindings(false);
        }

        private void BBI_CountingStock_ItemClick(object sender, ItemClickEventArgs e)
        {
            this.Validate();
            trInvoiceLinesBindingSource.EndEdit();
            gV_InvoiceLine.CloseEditor();
            gV_InvoiceLine.UpdateCurrentRow();

            var bindingList = trInvoiceLinesBindingSource.DataSource as BindingList<TrInvoiceLine>;
            List<TrInvoiceLine> invoiceLines = bindingList?.ToList();

            FormCounting wizardForm1 = new(invoiceLines, trInvoiceHeader.InvoiceHeaderId);
            wizardForm1.ShowDialog();
        }

        private void Btn_CashRegCode_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            ButtonEdit editor = (ButtonEdit)sender;
            string storeCode = lUE_StoreCode.EditValue?.ToString();

            using (FormCashRegisterList form = new(editor.EditValue?.ToString(), storeCode, GetInvoiceCashRegPaymentTypeFilter()))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    editor.EditValue = form.dcCurrAcc.CurrAccCode;
                }
            }
        }

        private void Btn_CashRegCode_EditValueChanged(object sender, EventArgs e)
        {
            DcCurrAcc curr = efMethods.SelectCashReg(btn_CashRegCode.EditValue?.ToString(), GetInvoiceCashRegPaymentTypeFilter());
            if (trInvoiceHeader is null || curr is null)
                return;

            trInvoiceHeader.CashRegisterCode = curr.CurrAccCode;

            if (new string[] { "EX", "EI" }.Contains(dcProcess.ProcessCode)
                    && dbContext != null
                    && !_isLoading
                    && dataLayoutControl1.IsValid(out _)
                    && gV_InvoiceLine.DataRowCount > 0)
            {
                _paymentService.RebuildPaymentsFromInvoice(
                    trInvoiceHeader,
                    trInvoiceHeader.CashRegisterCode);

                UpdatePaidLabels();
            }
        }

        private void Btn_CashRegCode_Validating(object sender, CancelEventArgs e)
        {
            if (sender is not ButtonEdit editor)
                return;

            dxErrorProvider1.SetError(editor, string.Empty);

            string value = editor.Text?.Trim();

            if (string.IsNullOrEmpty(value))
                return;

            DcCurrAcc curr = efMethods.SelectCashReg(value, GetInvoiceCashRegPaymentTypeFilter());

            if (curr is null)
            {
                SetValidationError(editor, e, Resources.Form_Invoice_NoCashReg);
                return;
            }

            trInvoiceHeader.CashRegisterCode = curr.CurrAccCode;

            dxErrorProvider1.SetError(editor, string.Empty);
        }

        private void ApplyExpenseDefaultCashRegisterByStore(string storeCode)
        {
            if (!new string[] { "EX", "EI" }.Contains(dcProcess?.ProcessCode) || trInvoiceHeader is null || string.IsNullOrWhiteSpace(storeCode))
                return;

            trInvoiceHeader.CashRegisterCode = efMethods.SelectDefaultCashRegister(storeCode, GetInvoiceCashRegPaymentTypeFilter());
            btn_CashRegCode.EditValue = trInvoiceHeader.CashRegisterCode;
        }

        private PaymentType? GetInvoiceCashRegPaymentTypeFilter()
        {
            return new string[] { "EX", "EI" }.Contains(dcProcess?.ProcessCode) ? null : PaymentType.Cash;
        }

        private void Btn_CashRegCode_InvalidValue(object sender, InvalidValueExceptionEventArgs e)
        {
            e.ExceptionMode = ExceptionMode.DisplayError;
        }

        private void BBI_LoyaltyCardInput_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "BonusEarn"))
            {
                XtraMessageBox.Show(Resources.Common_NoPermission, Resources.Common_Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = XtraInputBox.Show("Bonus Kart Daxil Edin:", "Bonus Kart", "");

            if (result == null)
                return;

            string bonusCardNum = result.ToString().Trim();

            if (string.IsNullOrWhiteSpace(bonusCardNum))
            {
                _loyaltyService.DetachCard(trInvoiceHeader);
                txt_LoyaltyEarn.EditValue = 0m;
                XtraMessageBox.Show(Properties.Resources.BonusCard_Cancelled, Properties.Resources.Common_Info, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var card = efMethods.SelectLoyalityCard(bonusCardNum);
            if (card is null)
            {
                XtraMessageBox.Show(Properties.Resources.BonusCard_NotFound, Properties.Resources.Common_Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _loyaltyService.AttachCard(trInvoiceHeader, card);
            btnEdit_CurrAccCode.EditValue = card.CurrAccCode;

            SaveInvoice();
        }

        private bool TryActivateOpenInvoiceWindow(Guid invoiceHeaderId)
        {
            if (MdiParent == null)
                return false;

            foreach (Form child in MdiParent.MdiChildren)
            {
                if (child != this &&
                    child is FormInvoice frm &&
                    frm.trInvoiceHeader != null &&
                    frm.trInvoiceHeader.InvoiceHeaderId == invoiceHeaderId)
                {
                    if (frm.WindowState == FormWindowState.Minimized)
                        frm.WindowState = FormWindowState.Normal;

                    frm.BringToFront();
                    frm.Activate();
                    return true;
                }
            }
             
            return false;
        }

        private System.Windows.Forms.Timer? _lockHeartbeatTimer;
        private bool _isClosingByLockEvent;
        private bool _closeRequestDialogOpen;

        private bool TryAcquireInvoiceLockForEdit(Guid invoiceHeaderId)
        {
            var res = _lockService.TryAcquireLock(
                documentType: "Invoice",
                documentId: invoiceHeaderId,
                userId: Authorization.CurrAccCode,
                machineName: Environment.MachineName,
                appInstanceId: _appInstanceId,
                formInstanceId: _formInstanceId,
                clientProcessId: _pid,
                timeout: TimeSpan.FromMinutes(10),
                reason: "Edit invoice");

            if (!res.Acquired)
            {
                if (res.LockedBy == Authorization.CurrAccCode &&
                    res.AppInstanceId == _appInstanceId)
                {
                    if (TryActivateOpenInvoiceWindow(invoiceHeaderId))
                        return false;

                    // If no open window found in this app instance, the previous form was closed without releasing lock
                    var selfTakeoverRes = _lockService.ForceTakeoverLock(
                        documentType: "Invoice",
                        documentId: invoiceHeaderId,
                        newUserId: Authorization.CurrAccCode,
                        machineName: Environment.MachineName,
                        appInstanceId: _appInstanceId,
                        formInstanceId: _formInstanceId,
                        clientProcessId: _pid,
                        reason: "Recover lock from closed window in same app instance");

                    if (selfTakeoverRes.Acquired)
                    {
                        StartLockHeartbeat();
                        return true;
                    }
                }

                // If same machine, same user, and the locking process no longer exists (crashed/killed)
                if (res.LockedBy == Authorization.CurrAccCode &&
                    string.Equals(res.MachineName, Environment.MachineName, StringComparison.OrdinalIgnoreCase) &&
                    res.ClientProcessId.HasValue && res.ClientProcessId.Value > 0)
                {
                    bool processAlive = false;
                    try
                    {
                        using var p = Process.GetProcessById(res.ClientProcessId.Value);
                        processAlive = !p.HasExited;
                    }
                    catch
                    {
                        processAlive = false;
                    }

                    if (!processAlive)
                    {
                        var deadProcTakeover = _lockService.ForceTakeoverLock(
                            documentType: "Invoice",
                            documentId: invoiceHeaderId,
                            newUserId: Authorization.CurrAccCode,
                            machineName: Environment.MachineName,
                            appInstanceId: _appInstanceId,
                            formInstanceId: _formInstanceId,
                            clientProcessId: _pid,
                            reason: "Recover lock from terminated process");

                        if (deadProcTakeover.Acquired)
                        {
                            StartLockHeartbeat();
                            return true;
                        }
                    }
                }

                bool canTakeover = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "DocumentLockTakeover");

                if (canTakeover)
                {
                    var answer = XtraMessageBox.Show(
                        string.Format(Properties.Resources.Form_Invoice_LockTakeoverQuestion, res.LockedByName),
                        Properties.Resources.Form_Invoice_LockTakeoverCaption,
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (answer == DialogResult.Yes)
                    {
                        var takeoverRes = _lockService.ForceTakeoverLock(
                            documentType: "Invoice",
                            documentId: invoiceHeaderId,
                            newUserId: Authorization.CurrAccCode,
                            machineName: Environment.MachineName,
                            appInstanceId: _appInstanceId,
                            formInstanceId: _formInstanceId,
                            clientProcessId: _pid,
                            reason: "Force takeover by authorized user");

                        if (takeoverRes.Acquired)
                        {
                            StartLockHeartbeat();
                            return true;
                        }
                    }

                    return false;
                }

                var closeAnswer = XtraMessageBox.Show(
                    $"Faktura hazırda {res.LockedByName} tərəfindən redaktə olunur.\n" +
                    $"Machine: {res.MachineName}\n" +
                    $"LockedAt: {res.LockedAtUtc:yyyy-MM-dd HH:mm:ss} (UTC)\n" +
                    $"Heartbeat: {res.LastHeartbeatAtUtc:yyyy-MM-dd HH:mm:ss} (UTC)\n\n" +
                    $"Sənəd sahibinə bağlama sorğusu göndərilsin?",
                    "Sənəd lock olunub",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (closeAnswer == DialogResult.Yes)
                {
                    _lockService.RequestOwnerToClose(
                        documentType: "Invoice",
                        documentId: invoiceHeaderId,
                        requestedByUserId: Authorization.CurrAccCode,
                        note: "Another user wants to edit this invoice.");
                }

                return false;
            }

            StartLockHeartbeat();
            return true;
        }

        private void StartLockHeartbeat()
        {
            _lockHeartbeatTimer?.Stop();
            _lockHeartbeatTimer?.Dispose();

            _lockHeartbeatTimer = new System.Windows.Forms.Timer { Interval = 30_000 };
            _lockHeartbeatTimer.Tick += (_, __) =>
            {
                try
                {
                    var chk = _lockService.RefreshLockHeartbeatAndCheckSignals(
                        "Invoice",
                        trInvoiceHeader.InvoiceHeaderId,
                        Authorization.CurrAccCode,
                        _appInstanceId,
                        _formInstanceId);

                    if (chk.Reason == LockCloseReason.None)
                        return;

                    BeginInvoke(new Action(() =>
                    {
                        if (chk.Reason == LockCloseReason.CLOSE_REQUESTED)
                        {
                            if (_closeRequestDialogOpen)
                                return;

                            _closeRequestDialogOpen = true;
                            try
                            {
                                var result = XtraMessageBox.Show(
                                    $"İstifadəçi: {chk.RequestedByUserName}\n" +
                                    $"Qeyd: {chk.Note}\n\n" +
                                    $"Bu sənədi bağlamağa razısınız?",
                                    "Bağlama sorğusu",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question);

                                if (result == DialogResult.Yes)
                                {
                                    _isClosingByLockEvent = true;
                                    Close();
                                }
                                else
                                {
                                    _lockService.ClearOwnerCloseRequest(
                                        "Invoice",
                                        trInvoiceHeader.InvoiceHeaderId,
                                        Authorization.CurrAccCode,
                                        _appInstanceId,
                                        _formInstanceId,
                                        "Owner rejected close request.");
                                }
                            }
                            finally
                            {
                                _closeRequestDialogOpen = false;
                            }

                            return;
                        }

                        // Stop the timer first to prevent duplicate dialogs
                        // while the modal message box is open.
                        _lockHeartbeatTimer?.Stop();

                        _isClosingByLockEvent = true;

                        string msg = chk.Reason switch
                        {
                            LockCloseReason.FORCE_CLOSE =>
                                $"Admin bu sənəd üçün bağlanma əmri verdi.\n{chk.Note}",
                            LockCloseReason.OWNERSHIP_CHANGED =>
                                $"Sənəd artıq başqa istifadəçiyə keçib: {chk.CurrentOwnerUserName}",
                            LockCloseReason.LOCK_REMOVED =>
                                "Sənədin lock-u silinib.",
                            _ => "Sənəd bağlanır."
                        };

                        XtraMessageBox.Show(
                            msg,
                            "Sənəd bağlanır",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        Close();
                    }));
                }
                catch
                {
                    // log
                }
            };

            _lockHeartbeatTimer.Start();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!_isClosingByLockEvent && HasUnsavedChanges())
            {
                var result = XtraMessageBox.Show(
                    Resources.Form_Invoice_UnsavedChangesQuestion,
                    Resources.Common_Attention,
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (dataLayoutControl1.IsValid(out _))
                    {
                        if (!SaveInvoice())
                        {
                            e.Cancel = true;
                            return;
                        }
                    }
                    else
                    {
                        e.Cancel = true;
                        return;
                    }
                }
                else if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                    return;
                }
                // DialogResult.No => discard, proceed closing
            }

            _lockHeartbeatTimer?.Stop();
            _lockHeartbeatTimer?.Dispose();
            _lockHeartbeatTimer = null;

            try
            {
                _lockService.ReleaseLock(
                    "Invoice",
                    trInvoiceHeader.InvoiceHeaderId,
                    Authorization.CurrAccCode,
                    Environment.MachineName,
                    _appInstanceId,
                    _formInstanceId);
            }
            catch
            {
                // log
            }

            base.OnFormClosing(e);
        }

        private decimal GetRemainingPaymentAmount()
        {
            decimal invoiceSum = Math.Abs(efMethods.SelectInvoiceSum(trInvoiceHeader.InvoiceHeaderId));
            decimal prePaid = efMethods.SelectPaymentLinesSumByInvoice(trInvoiceHeader.InvoiceHeaderId, trInvoiceHeader.CurrAccCode);

            return Math.Max(Math.Round(Math.Abs(invoiceSum) - Math.Abs(prePaid), 4), 0);
        }

        // ══════════════════════════════════════════════════════
        //  KAMPANİYA İNTEQRASİYASI
        // ══════════════════════════════════════════════════════

        private CampaignService _campaignService = null!;
        private bool _cashOnlyCampaignApplied = false;
        private string? _appliedPromoCode = null;
        private bool _isApplyingCampaign = false;

        private void InitCampaignIfEnabled()
        {
            if (!IsCampaignEnabled)
            {
                _cashOnlyCampaignApplied = false;
                _appliedPromoCode = null;
                return;
            }

            _campaignService = new CampaignService(dbContext);
        }

        private List<TrInvoiceLine> GetInvoiceLines()
        {
            var lines = new List<TrInvoiceLine>();
            for (int i = 0; i < gV_InvoiceLine.DataRowCount; i++)
                if (gV_InvoiceLine.GetRow(i) is TrInvoiceLine line)
                    lines.Add(line);
            return lines;
        }

        /// <summary>"Kampaniya Tətbiq Et" düyməsi</summary>
        private void bBI_CampaignApply_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!IsCampaignEnabled)
                return;

            ApplyRegularCampaigns();
        }

        private void ApplyRegularCampaigns()
        {
            if (trInvoiceHeader is null) return;
            if (gV_InvoiceLine.DataRowCount <= 0)
            {
                XtraMessageBox.Show(Properties.Resources.Campaign_NoProductInInvoice,
                    Properties.Resources.Common_Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            gV_InvoiceLine.CloseEditor();
            gV_InvoiceLine.UpdateCurrentRow();

            InitCampaignIfEnabled();

            _isApplyingCampaign = true;
            try
            {
                var result = _campaignService.ApplyCampaigns(
                    trInvoiceHeader, GetInvoiceLines(), _appliedPromoCode, CampaignFilter.RegularOnly);

                gV_InvoiceLine.RefreshData();
                if (result.Success) SaveInvoice();

                XtraMessageBox.Show(result.Message, "Kampaniya",
                    MessageBoxButtons.OK,
                    result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            finally
            {
                _isApplyingCampaign = false;
            }
        }

        /// <summary>"Kampaniya Log" düyməsi – tətbiq edilmiş kampaniyaları göstər</summary>
        private void bBI_CampaignLog_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (trInvoiceHeader is null) return;
            InitCampaignIfEnabled();

            var logs = _campaignService.GetCampaignLogs(trInvoiceHeader.InvoiceHeaderId);
            if (!logs.Any())
            {
                XtraMessageBox.Show(Properties.Resources.Campaign_NoCampaignApplied,
                    Properties.Resources.Campaign_LogTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var grouped = logs
                .GroupBy(l => new { l.CampaignCode, l.CampaignDesc })
                .Select(g => new
                {
                    g.Key.CampaignCode,
                    g.Key.CampaignDesc,
                    TotalDiscount = g.Sum(l => l.DiscountAmount),
                    TotalDiscountLoc = g.Sum(l => l.DiscountAmountLoc),
                    Lines = g.Count()
                });

            string text = string.Join("\n\n", grouped.Select(g =>
                $"{g.CampaignCode} – {g.CampaignDesc}\n" +
                $"  Sətir sayı : {g.Lines}\n" +
                $"  Endirim    : {g.TotalDiscount:n2}  ({g.TotalDiscountLoc:n2} AZN)"));

            XtraMessageBox.Show(text, Properties.Resources.Campaign_LogTitle,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>"Promo Kod" düyməsi</summary>
        private void BBI_PromoCodeCampaign_ItemClick(object sender, ItemClickEventArgs e)
        {
            var input = XtraInputBox.Show(Properties.Resources.Campaign_EnterPromoCode, Properties.Resources.Campaign_PromoCodeTitle,
                _appliedPromoCode ?? "");
            if (input == null) return;

            string code = input.ToString()?.Trim() ?? "";
            if (string.IsNullOrEmpty(code)) return;

            InitCampaignIfEnabled();
            var lines = GetInvoiceLines();

            _isApplyingCampaign = true;
            try
            {
                // Mövcud endirimləri sil
                _campaignService.RemoveAllCampaigns(trInvoiceHeader, lines);
                _cashOnlyCampaignApplied = false;
                _appliedPromoCode = code;

                var result = _campaignService.ApplyCampaigns(
                    trInvoiceHeader, lines, _appliedPromoCode, CampaignFilter.RegularOnly);

                gV_InvoiceLine.RefreshData();
                if (result.Success) SaveInvoice();

                XtraMessageBox.Show(result.Message, Properties.Resources.Campaign_PromoCodeTitle,
                    MessageBoxButtons.OK,
                    result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            finally
            {
                _isApplyingCampaign = false;
            }
        }

        /// <summary>"Kampaniyaları Sil" düyməsi</summary>
        private void bBI_CampaignDelete_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (trInvoiceHeader is null) return;

            if (XtraMessageBox.Show(
                Properties.Resources.Campaign_ConfirmDelete,
                Resources.Common_Attention,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            InitCampaignIfEnabled();
            var lines = GetInvoiceLines();

            _isApplyingCampaign = true;
            try
            {
                _campaignService.RemoveAllCampaigns(trInvoiceHeader, lines);
                _cashOnlyCampaignApplied = false;
                _appliedPromoCode = null;

                gV_InvoiceLine.RefreshData();
                SaveInvoice();

                XtraMessageBox.Show(Properties.Resources.Campaign_DiscountDeleted,
                    "Kampaniya", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                _isApplyingCampaign = false;
            }
        }

        // ── ÖDƏNİŞ DÜYMƏSİ (kampaniya ilə) ─────────────────
        private void bBI_Payment_ItemClick_WithCampaign(object sender, ItemClickEventArgs e)
        {
            if (trInvoiceHeader is null) return;

            if (!EnsureInvoiceCanBeChanged())
                return;

            gV_InvoiceLine.CloseEditor();
            gV_InvoiceLine.UpdateCurrentRow();
            dataLayoutControl1.Validate();

            if (!dataLayoutControl1.IsValid(out _)) return;
            if (gV_InvoiceLine.DataRowCount <= 0) return;

            if (!EnsureInvoiceSaved()) return;

            decimal pay = GetRemainingPaymentAmount();
            if (pay <= 0)
            {
                XtraMessageBox.Show(Properties.Resources.Payment_NoRemainingAmount, Properties.Resources.Payment_Title,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            IEnumerable<int>? allowedPaymentMethodIds = null;
            if (IsCampaignEnabled)
            {
                // IsCashOnly kampaniya yoxlaması
                TryApplyCashOnlyCampaign(ref pay, out allowedPaymentMethodIds);
            }

            // FormPayment açılır
            using FormPayment form = new(PaymentType.Cash, pay, trInvoiceHeader, allowedPaymentMethodIds);

            if (form.ShowDialog(this) != DialogResult.OK)
            {
                if (IsCampaignEnabled)
                    if (_cashOnlyCampaignApplied)
                    {
                        // İstifadəçi ödənişi ləğv etdi → IsCashOnly geri al
                        RollbackCashOnlyCampaign();
                    }

                return;
            }

            UpdatePaidLabels();
        }

        // ── IsCashOnly kampaniya sihirbazı ──────────────────────────────
        private bool TryApplyCashOnlyCampaign(
            ref decimal remainingPay,
            out IEnumerable<int>? allowedPaymentMethodIds)
        {
            allowedPaymentMethodIds = null;

            InitCampaignIfEnabled();
            var lines = GetInvoiceLines();
            var cashOnlyCampaigns = _campaignService.GetEligibleCampaigns(
                trInvoiceHeader, lines, null, CampaignFilter.CashOnlyOnly);

            if (!cashOnlyCampaigns.Any()) return false;

            var campaign = cashOnlyCampaigns.First(); // ən yüksək prioritet

            // 1) İstifadəçiyə soruş
            string discountStr = campaign.DiscountTypeCode == DiscountTypeCode.Percent
                ? $"{campaign.DiscountValue}%"
                : $"{campaign.DiscountValue:n2} AZN";

            var answer = XtraMessageBox.Show(
                $"«{campaign.CampaignDesc}» kampaniyası tətbiq edilə bilər.\n\n" +
                $"Endirim: {discountStr}\n" +
                "⚠  Bu kampaniya yalnız nağd ödənişdə keçərlidir.\n\n" +
                "Tətbiq edilsin?",
                "Kampaniya",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes) return false;

            // 2) Şifrə yoxla
            if (!string.IsNullOrEmpty(campaign.CampaignPassword))
            {
                var pwd = XtraInputBox.Show("Kampaniya şifrəsini daxil edin:", "Şifrə", "");
                if (pwd?.ToString() != campaign.CampaignPassword)
                {
                    XtraMessageBox.Show(Properties.Resources.Campaign_PasswordIncorrect,
                        Resources.Common_Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            // 3) Tətbiq et
            _isApplyingCampaign = true;
            try
            {
                var result = _campaignService.ApplyCampaigns(
                    trInvoiceHeader, lines, null, CampaignFilter.CashOnlyOnly);

                if (!result.Success)
                {
                    XtraMessageBox.Show(Properties.Resources.Campaign_NotApplied,
                        Resources.Common_Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                gV_InvoiceLine.RefreshData();
                SaveInvoice();
                _cashOnlyCampaignApplied = true;

                // Yenilənmiş ödəniləcək məbləğ
                remainingPay = GetRemainingPaymentAmount();

                // Yalnız nağd ödəniş metodlarını icazəli et
                allowedPaymentMethodIds = efMethods
                    .SelectPaymentMethodsByPaymentTypes(new[] { PaymentType.Cash })
                    .Select(m => m.PaymentMethodId);

                return true;
            }
            finally
            {
                _isApplyingCampaign = false;
            }
        }

        // ── IsCashOnly geri alma ─────────────────────────────────────────
        private void RollbackCashOnlyCampaign()
        {
            _isApplyingCampaign = true;
            try
            {
                InitCampaignIfEnabled();
                _campaignService.RollbackCashOnlyCampaigns(
                    trInvoiceHeader.InvoiceHeaderId, GetInvoiceLines());

                gV_InvoiceLine.RefreshData();
                SaveInvoice();
                _cashOnlyCampaignApplied = false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"RollbackCashOnlyCampaign: {ex.Message}");
            }
            finally
            {
                _isApplyingCampaign = false;
            }
        }

        // ── ÖDƏNİŞ SİLMƏ (kampaniya ilə) ────────────────────
        private void bBI_PaymentDelete_ItemClick_WithCampaign(object sender, ItemClickEventArgs e)
        {
            if (trInvoiceHeader is null) return;

            if (!EnsureInvoiceCanBeChanged())
                return;

            if (!_lockService.IsLockOwnedByMe("Invoice", trInvoiceHeader.InvoiceHeaderId,
                Authorization.CurrAccCode, _appInstanceId, _formInstanceId))
            {
                _isClosingByLockEvent = true;
                XtraMessageBox.Show(
                    Resources.Message_DocumentLockOwnershipLost,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                Close();
                return;
            }

            if (IsCampaignEnabled)
            {
                // IsCashOnly kampaniya tətbiq edilibsə – silinməyə icazə verma
                InitCampaignIfEnabled();

                if (_campaignService.HasCashOnlyCampaignApplied(trInvoiceHeader.InvoiceHeaderId))
                {
                    XtraMessageBox.Show(
                        Properties.Resources.Campaign_CashOnlyAppliedDeleteWarning,
                        Resources.Common_Attention,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

            }
            if (MessageBox.Show(
                Resources.Form_Invoice_DeletePaymentsQuestion,
                Resources.Common_Attention,
                MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                efMethods.DeletePaymentsByInvoiceId(trInvoiceHeader.InvoiceHeaderId, Authorization.CurrAccCode);
                UpdatePaidLabels();

                SyncSalesBonusSafe(trInvoiceHeader.InvoiceHeaderId); // ödənişə bağlı bonus geri alınır
            }
        }

        /// <summary>
        /// Kampaniya tətbiq edilmişsə sətir dəyişikliyindən sonra yenidən hesabla.
        /// </summary>
        private void RecalcCampaignsIfNeeded()
        {
            if (_isApplyingCampaign) return;
            if (!IsCampaignEnabled)
                return;

            if (trInvoiceHeader is null) return;
            InitCampaignIfEnabled();

            if (!_campaignService.HasCampaignApplied(trInvoiceHeader.InvoiceHeaderId))
                return;

            _isApplyingCampaign = true;
            try
            {
                var recalcResult = _campaignService.RecalculateCampaigns(
                    trInvoiceHeader,
                    GetInvoiceLines(),
                    _appliedPromoCode,
                    _cashOnlyCampaignApplied);

                gV_InvoiceLine.RefreshData();

                if (recalcResult.Success)
                    SaveInvoice();
            }
            finally
            {
                _isApplyingCampaign = false;
            }
        }

        /// <summary>
        /// IsAutoApply=true olan kampaniyaları məhsul əlavə edildikdə avtomatik tətbiq edir.
        /// Kampaniya artıq tətbiq edilibsə yenidən tətbiq etmir.
        /// </summary>
        private void AutoApplyCampaignsIfConfigured()
        {
            if (_isApplyingCampaign) return;
            if (trInvoiceHeader is null) return;
            InitCampaignIfEnabled();

            var lines = GetInvoiceLines();
            var eligible = _campaignService.GetEligibleCampaigns(
                trInvoiceHeader, lines, _appliedPromoCode, CampaignFilter.RegularOnly);

            if (!eligible.Any(c => c.IsAutoApply)) return;

            _isApplyingCampaign = true;
            try
            {
                var result = _campaignService.ApplyCampaigns(
                    trInvoiceHeader, lines, _appliedPromoCode, CampaignFilter.RegularOnly);

                if (result.Success)
                    gV_InvoiceLine.RefreshData();
            }
            finally
            {
                _isApplyingCampaign = false;
            }
        }

        #region Related Invoices

        private void PopulateRelatedInvoicesMenu()
        {
            BSI_RelatedInvoices.ClearLinks();

            if (trInvoiceHeader is null || trInvoiceHeader.InvoiceHeaderId == Guid.Empty)
                return;

            using var ctx = new subContext();
            var relatedInvoices = new List<TrInvoiceHeader>();

            // Parent invoice (the one this invoice references)
            if (trInvoiceHeader.RelatedInvoiceId.HasValue)
            {
                var parent = ctx.TrInvoiceHeaders
                    .Include(x => x.DcProcess)
                    .FirstOrDefault(x => x.InvoiceHeaderId == trInvoiceHeader.RelatedInvoiceId.Value);
                if (parent != null)
                    relatedInvoices.Add(parent);
            }

            // Child invoices (those that reference this invoice)
            var children = ctx.TrInvoiceHeaders
                .Include(x => x.DcProcess)
                .Where(x => x.RelatedInvoiceId == trInvoiceHeader.InvoiceHeaderId)
                .OrderBy(x => x.DocumentDate)
                .ThenBy(x => x.DocumentNumber)
                .ToList();

            relatedInvoices.AddRange(children);

            foreach (var related in relatedInvoices)
            {
                var item = new BarButtonItem();
                string processDesc = related.DcProcess?.ProcessDesc ?? related.ProcessCode;
                string returnMark = related.IsReturn ? "-" + Resources.Entity_InvoiceHeader_IsReturn : "";
                item.Caption = $"{processDesc}{returnMark} - {related.DocumentNumber} ({related.DocumentDate:dd.MM.yyyy})";
                string iconKey = related.IsReturn ? "relatedReturn"
                    : new[] { "WO", "WI" }.Contains(related.ProcessCode) ? "relatedDelivery"
                    : "relatedInvoice";
                item.ImageOptions.SvgImage = svgImageCollection1[iconKey];
                item.Tag = related.InvoiceHeaderId;
                item.ItemClick += BSI_RelatedInvoices_ItemClick;
                BSI_RelatedInvoices.AddItem(item);
            }
        }

        private void BSI_RelatedInvoices_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.Item.Tag is not Guid invoiceHeaderId)
                return;

            if (TryActivateOpenInvoiceWindow(invoiceHeaderId))
                return;

            TrInvoiceHeader relatedHeader = efMethods.SelectInvoiceHeader(invoiceHeaderId);
            if (relatedHeader is null)
                return;

            string claim = CustomExtensions.GetClaim(relatedHeader.ProcessCode);
            if (!efMethods.CurrAccHasClaims(Authorization.CurrAccCode, claim))
            {
                XtraMessageBox.Show(Resources.Common_AccessDenied);
                return;
            }

            FormERP formERP = Application.OpenForms[nameof(FormERP)] as FormERP;
            if (formERP is null)
                return;

            Guid formInstanceId = Guid.NewGuid();
            byte[] bytes = CustomExtensions.GetProductTypeArray(relatedHeader.ProcessCode);

            using var lockCtx = new subContext();
            var lockSvc = new DocumentLockService(lockCtx);
            var res = lockSvc.TryAcquireLock(
                documentType: "Invoice",
                documentId: invoiceHeaderId,
                userId: Authorization.CurrAccCode,
                machineName: Environment.MachineName,
                appInstanceId: _appInstanceId,
                formInstanceId: formInstanceId,
                clientProcessId: _pid,
                timeout: TimeSpan.FromMinutes(10),
                reason: "Open related invoice");

            bool lockAcquired = res.Acquired;

            if (!lockAcquired)
            {
                bool canTakeover = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "DocumentLockTakeover");

                if (canTakeover)
                {
                    var answer = XtraMessageBox.Show(
                        string.Format(Resources.Form_Invoice_LockTakeoverQuestion, res.LockedByName),
                        Resources.Form_Invoice_LockTakeoverCaption,
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (answer == DialogResult.Yes)
                    {
                        var takeoverRes = lockSvc.ForceTakeoverLock(
                            documentType: "Invoice",
                            documentId: invoiceHeaderId,
                            newUserId: Authorization.CurrAccCode,
                            machineName: Environment.MachineName,
                            appInstanceId: _appInstanceId,
                            formInstanceId: formInstanceId,
                            clientProcessId: _pid,
                            reason: "Force takeover by authorized user");

                        lockAcquired = takeoverRes.Acquired;
                    }
                }
                else
                {
                    XtraMessageBox.Show(
                        string.Format(Resources.Form_Invoice_LockedQuestion,
                            res.LockedByName, res.MachineName, res.LockedAtUtc, res.LastHeartbeatAtUtc),
                        Resources.Form_Invoice_LockedCaption,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }

            if (!lockAcquired)
                return;

            FormInvoice frm = new(relatedHeader.ProcessCode, null, bytes, null, invoiceHeaderId);
            frm._formInstanceId = formInstanceId;
            frm.MdiParent = formERP;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();

            if (formERP.parentRibbonControl.MergedPages.Count > 0)
                formERP.parentRibbonControl.SelectedPage = formERP.parentRibbonControl.MergedPages[0];
        }

        #endregion

    }
}
