using DevExpress.DataAccess.Sql;
using DevExpress.Mvvm.Native;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout.Utils;
using DevExpress.XtraReports.UI;
using DevExpress.XtraSplashScreen;
using Foxoft.AppCode;
using Foxoft.AppCode.Service;
using Foxoft.AppCode.Services;
using Foxoft.Models;
using Foxoft.Models.Entity.Report;
using Foxoft.Properties;
using Google.Apis.Drive.v3.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System.Diagnostics;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using static Foxoft.FormAppSetting;

namespace Foxoft
{
    public partial class UcRetailSale : XtraUserControl
    {
        public Guid invoiceHeaderId;
        public TrInvoiceHeader trInvoiceHeader = new();
        DcCurrAcc dcCurrAcc = new();
        public int rowIndx = (-1);
        EfMethods efMethods = new();
        ReportClass reportClass;
        subContext dbContext = new();
        readonly SettingStore settingStore;
        private LoyaltyService loyaltyService;

        private readonly DocumentLockService _lockService;
        private readonly Guid _appInstanceId;
        public Guid _formInstanceId;
        private int _pid => Process.GetCurrentProcess().Id;
        private System.Windows.Forms.Timer? _lockHeartbeatTimer;
        private bool _isClosingByLockEvent;
        private bool _closeRequestDialogOpen;

        // Geri qaytarma status dəyişmə hadisəsi
        public event EventHandler<bool>? InvoiceReturnStateChanged;

        // Dinamik shortcut sistemi
        private Dictionary<Keys, Action> shortcutActions = new();

        private bool IsCampaignEnabled
            => Settings.Default.AppSetting != null
            && Settings.Default.AppSetting.UseCampaign;

        private bool CanPayWithBonus
            => Settings.Default.AppSetting?.UseLoyalty == true
            && efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "BonusPayment");

        private bool CanEarnBonus
            => Settings.Default.AppSetting?.UseLoyalty == true
            && efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "BonusEarn");

        private CampaignService _campaignService = null!;
        private string? _promoCode = null;
        private bool _cashOnlyCampaignApplied = false;
        private bool _isApplyingCampaign = false;
        private bool _isPrintInProgress = false;
        private readonly BarcodeInputInterceptor _barcodeInterceptor = new();

        public UcRetailSale()
        {
            FormERP? parent = Application.OpenForms["FormERP"] as FormERP;
            _appInstanceId = parent != null ? parent._appInstanceId : Guid.NewGuid();
            _formInstanceId = Guid.NewGuid();

            dbContext = new subContext();
            _lockService = new DocumentLockService(dbContext);

            InitializeComponent();

            Disposed += UcRetailSale_Disposed;

            BindCheckedCombo();

            MouseWheelHelper.DisableMouseWheelForType<LookUpEdit>(this);
            MouseWheelHelper.DisableMouseWheelForType<DateEdit>(this);

            ActiveControl = txtEdit_Barcode;

            settingStore = efMethods.SelectSettingStore(Authorization.StoreCode);
            reportClass = new ReportClass(settingStore.DesignFileFolder);

            loyaltyService = new LoyaltyService(dbContext);

            _barcodeInterceptor.BarcodeScanned += barcode =>
            {
                txtEdit_Barcode.EditValue = barcode;
                OnEnterKeyPressed();
                txtEdit_Barcode.EditValue = string.Empty;
            };

            ClearControlsAddNew();

            InitializeResourseName();

            LoadLayout();

            LoadShortcuts();
        }

        private void LoadShortcuts()
        {
            shortcutActions.Clear();

            // Button adi - click handler ve SimpleButton referansi
            var buttonMap = new Dictionary<string, (Action action, SimpleButton button)>(StringComparer.OrdinalIgnoreCase)
            {
                ["btn_ProductSearch"]       = (() => btn_ProductSearch_Click(btn_ProductSearch, EventArgs.Empty), btn_ProductSearch),
                ["btn_Cash"]                = (() => btn_Payment_Click(btn_Cash, EventArgs.Empty), btn_Cash),
                ["btn_Cashless"]            = (() => btn_Payment_Click(btn_Cashless, EventArgs.Empty), btn_Cashless),
                ["btn_CustomerBonus"]       = (() => btn_Payment_Click(btn_CustomerBonus, EventArgs.Empty), btn_CustomerBonus),
                ["btn_LineDiscount"]        = (() => btn_LineDiscount_Click(btn_LineDiscount, EventArgs.Empty), btn_LineDiscount),
                ["btn_CancelInvoice"]       = (() => btn_CancelInvoice_Click(btn_CancelInvoice, EventArgs.Empty), btn_CancelInvoice),
                ["btn_DeleteLine"]          = (() => btn_DeleteLine_Click(btn_DeleteLine, EventArgs.Empty), btn_DeleteLine),
                ["btn_SalesPerson"]         = (() => btn_SalesPerson_Click(btn_SalesPerson, EventArgs.Empty), btn_SalesPerson),
                ["btn_InvoiceDiscount"]     = (() => btn_InvoiceDiscount_Click(btn_InvoiceDiscount, EventArgs.Empty), btn_InvoiceDiscount),
                ["btn_Desc"]                = (() => btn_Desc_Click(btn_Desc, EventArgs.Empty), btn_Desc),
                ["btn_LineDesc"]            = (() => btn_LineDesc_Click(btn_LineDesc, EventArgs.Empty), btn_LineDesc),
                ["btn_NewInvoice"]          = (() => Btn_NewInvoice_Click(btn_NewInvoice, EventArgs.Empty), btn_NewInvoice),
                ["btn_AddBasket"]           = (() => Btn_AddBasket_Click(btn_AddBasket, EventArgs.Empty), btn_AddBasket),
                ["btn_UncomplatedInvoices"] = (() => btn_UncomplatedInvoices_Click(btn_UncomplatedInvoices, EventArgs.Empty), btn_UncomplatedInvoices),
                ["btn_LoyaltyCard"]         = (() => Btn_LoyaltyCard_Click(btn_LoyaltyCard, EventArgs.Empty), btn_LoyaltyCard),
                ["btn_Print"]               = (() => btn_Print_Click(btn_Print, EventArgs.Empty), btn_Print),
                ["btn_PrintPreview"]        = (() => btn_PrintPrevieww_Click(btn_PrintPreview, EventArgs.Empty), btn_PrintPreview),
                ["btn_ReportZ"]             = (() => btn_ReportZ_Click(btn_ReportZ, EventArgs.Empty), btn_ReportZ),
                ["btn_CampaignApply"]       = (() => btn_CampaignApply_Click(btn_CampaignApply, EventArgs.Empty), btn_CampaignApply),
                ["btn_CampaignDelete"]      = (() => btn_CampaignDelete_Click(btn_CampaignDelete, EventArgs.Empty), btn_CampaignDelete),
                ["btn_CampaignLog"]         = (() => btn_CampaignLog_Click(btn_CampaignLog, EventArgs.Empty), btn_CampaignLog),
                ["btn_PromoCode"]           = (() => btn_PromoCode_Click(btn_PromoCode, EventArgs.Empty), btn_PromoCode),
            };

            var shortcuts = ShortcutHelper.LoadShortcuts("UcRetailSale");

            foreach (var kvp in shortcuts)
            {
                if (buttonMap.TryGetValue(kvp.Key, out var mapping) && mapping.button.Enabled)
                {
                    shortcutActions[kvp.Value] = mapping.action;

                    // Button text-inin sonuna shortcut yazilir
                    mapping.button.Text = ShortcutHelper.AppendShortcutToText(mapping.button.Text, kvp.Value);
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (shortcutActions.TryGetValue(keyData, out Action action))
            {
                action.Invoke();
                return true;
            }

            // Barcode scanner interception: when focus is not on the barcode
            // text field, detect rapid keystrokes and suppress them so they
            // don't pollute Price / Qty or other controls.
            if (ActiveControl != txtEdit_Barcode)
            {
                Keys key = keyData & Keys.KeyCode;
                KeyEventArgs fakeArgs = new(keyData);

                if (_barcodeInterceptor.ProcessKey(fakeArgs))
                    return true; // suppress the key

                if (_barcodeInterceptor.IsAccumulating)
                    return true; // suppress while burst is building
            }
            else
            {
                _barcodeInterceptor.Reset();
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void LoadLayout()
        {
            bool currAccHasClaims = efMethods.CurrAccHasClaims(
                Authorization.CurrAccCode,
                "PosNewInvoice");

            if (currAccHasClaims)
                LCI_NewInvoice.Visibility = LayoutVisibility.Always;

            ApplyCampaignVisibility();
            ApplyPosButtonSettings();

            if (!CanPayWithBonus)
            {
                lCI_CustomerBonus.Visibility = LayoutVisibility.Never;
                btn_CustomerBonus.Enabled = false;
            }

            if (!CanEarnBonus)
            {
                lCI_LoyaltyCard.Visibility = LayoutVisibility.Never;
                btn_LoyaltyCard.Enabled = false;
                ItemForBonusCardNum.Visibility = LayoutVisibility.Never;
                LCI_LoyaltyEarn.Visibility = LayoutVisibility.Never;
            }
        }

        private void ApplyCampaignVisibility()
        {
            var visible = IsCampaignEnabled
                ? LayoutVisibility.Always
                : LayoutVisibility.Never;

            LCI_CampaignApply.Visibility = visible;
            LCI_CampaignDelete.Visibility = visible;
            LCI_CampaignLog.Visibility = visible;
            LCI_PromoCode.Visibility = visible;
        }

        private void InitializeResourseName()
        {
            lbl_InvoicePaidTotalSumTxt.Text = Resources.Form_RetailSale_Label_PaidTotal;
            lbl_InvoicePaidCashlessSumTxt.Text = Resources.Form_RetailSale_Label_PaidCashless;
            lbl_InvoicePaidCashSumTxt.Text = Resources.Form_RetailSale_Label_PaidCash;
            btn_ProductSearch.Text = Resources.Form_RetailSale_SelectProduct;
            btn_LineDiscount.Text = Resources.Form_RetailSale_Button_LineDiscount;
            btn_CancelInvoice.Text = Resources.Form_RetailSale_Button_CancelInvoice;
            btn_DeleteLine.Text = Resources.Form_RetailSale_Button_DeleteLine;
            btn_SalesPerson.Text = Resources.Form_RetailSale_Button_SalesPerson;
            btn_Cash.Text = Resources.Form_RetailSale_Button_PaymentCash;
            btn_Cashless.Text = Resources.Form_RetailSale_Button_PaymentCashless;
            btn_CustomerBonus.Text = Resources.Form_RetailSale_Button_PaymentBonus;
            btn_Print.Text = Resources.Form_RetailSale_Button_Print;
            btn_PrintPreview.Text = Resources.Form_RetailSale_Button_PrintPreview;
            btn_ReportZ.Text = Resources.Form_RetailSale_Button_ReportZ;
            btn_AddBasket.Text = Resources.Form_RetailSale_Button_AddBasket;
            btn_UncomplatedInvoices.Text = Resources.Form_RetailSale_Button_IncompletedInvoices;
            btn_InvoiceDiscount.Text = Resources.Form_RetailSale_Button_InvoiceDiscount;
            btn_Desc.Text = Resources.Form_RetailSale_Button_InvoiceDescription;
            btn_LineDesc.Text = Resources.Form_RetailSale_Button_LineDescription;
            btn_NewInvoice.Text = Resources.Form_RetailSale_Button_New;
        }

        private void ApplyPosButtonSettings()
        {
            try
            {
                using var ctx = new subContext();
                var posButtons = ctx.DcPosButtons.OrderBy(x => x.SortOrder).ToList();
                if (posButtons.Count == 0) return;

                // Button adı → (SimpleButton, LayoutControlItem) mapping
                var buttonLayoutMap = new Dictionary<string, (SimpleButton button, DevExpress.XtraLayout.LayoutControlItem layoutItem)>(StringComparer.OrdinalIgnoreCase)
                {
                    ["btn_ProductSearch"]       = (btn_ProductSearch,       lCI_ProductSearch),
                    ["btn_SalesPerson"]         = (btn_SalesPerson,         lCI_SalesPerson),
                    ["btn_DeleteLine"]          = (btn_DeleteLine,          lCI_DeleteLine),
                    ["btn_CancelInvoice"]       = (btn_CancelInvoice,       lCI_CancelInvoice),
                    ["btn_UncomplatedInvoices"] = (btn_UncomplatedInvoices, layoutControlItem8),
                    ["btn_Print"]               = (btn_Print,               lCI_Print),
                    ["btn_PrintPreview"]        = (btn_PrintPreview,        lCI_PrintDesign),
                    ["btn_ReportZ"]             = (btn_ReportZ,             lCI_ReportZ),
                    ["btn_AddBasket"]           = (btn_AddBasket,           LCI_AddBasket),
                    ["btn_LineDiscount"]        = (btn_LineDiscount,        lCI_Discount),
                    ["btn_InvoiceDiscount"]     = (btn_InvoiceDiscount,     layoutControlItem9),
                    ["btn_LoyaltyCard"]         = (btn_LoyaltyCard,         lCI_LoyaltyCard),
                    ["btn_Desc"]                = (btn_Desc,                LCI_Desc),
                    ["btn_LineDesc"]            = (btn_LineDesc,            LCI_LineDesc),
                    ["btn_CampaignApply"]       = (btn_CampaignApply,       LCI_CampaignApply),
                    ["btn_CampaignDelete"]      = (btn_CampaignDelete,      LCI_CampaignDelete),
                    ["btn_CampaignLog"]         = (btn_CampaignLog,         LCI_CampaignLog),
                    ["btn_PromoCode"]           = (btn_PromoCode,           LCI_PromoCode),
                };

                // Bütün buttonları SortOrder-a görə pozisiyala, gizli olanlar boş xana olaraq qalsın
                int colCount = 4;

                foreach (var posBtn in posButtons)
                {
                    if (!buttonLayoutMap.TryGetValue(posBtn.ButtonName, out var pair))
                        continue;

                    var (button, layoutItem) = pair;

                    // Pozisiyanı SortOrder-a görə təyin et
                    layoutItem.OptionsTableLayoutItem.RowIndex = posBtn.SortOrder / colCount;
                    layoutItem.OptionsTableLayoutItem.ColumnIndex = posBtn.SortOrder % colCount;

                    // Visibility — if campaign is disabled, force hide it completely. Otherwise respect user setting.
                    bool isCampaignButton = posBtn.ButtonName.StartsWith("btn_Campaign", StringComparison.OrdinalIgnoreCase)
                                         || posBtn.ButtonName.Equals("btn_PromoCode", StringComparison.OrdinalIgnoreCase);

                    if (isCampaignButton && !IsCampaignEnabled)
                    {
                        layoutItem.Visibility = LayoutVisibility.Never;
                    }
                    else
                    {
                        layoutItem.Visibility = posBtn.IsVisible
                            ? LayoutVisibility.Always
                            : LayoutVisibility.OnlyInCustomization;
                    }

                    // BackColor
                    if (posBtn.BackColorArgb.HasValue)
                        button.BackColor = Color.FromArgb(posBtn.BackColorArgb.Value);

                    // ForeColor
                    if (posBtn.ForeColorArgb.HasValue)
                        button.ForeColor = Color.FromArgb(posBtn.ForeColorArgb.Value);
                }
            }
            catch
            {
                // Databaza əlçatan deyilsə, default layout-la davam et
            }
        }

        private void BindCheckedCombo()
        {
            List<FindBy> list = new()
            {
                new() { Id = 1, Name = "ProductCode" },
                new() { Id = 2, Name = "Barcode" },
                new() { Id = 3, Name = "SerialNumber" }
            };

            POSFindProductByCheckedComboBoxEdit.Properties.DataSource = list;
            POSFindProductByCheckedComboBoxEdit.Properties.ValueMember = nameof(FindBy.Id);
            POSFindProductByCheckedComboBoxEdit.Properties.DisplayMember = nameof(FindBy.Name);
        }

        private void UcRetailSale_Load(object sender, EventArgs e)
        {
            this.ParentForm.FormClosing += new FormClosingEventHandler(ParentForm_FormClosing); // set Parent Form Closing event

            if (string.IsNullOrEmpty(trInvoiceHeader.CurrAccCode))
            {
                string defaultCustomer = efMethods.SelectDefaultCustomerByStore(Authorization.StoreCode);
                trInvoiceHeader.CurrAccCode = defaultCustomer;
            }

            LoadCurrAcc();
            POSFindProductByCheckedComboBoxEdit.EditValue = Settings.Default.AppSetting.POSFindProductBy?.Trim() ?? "";
        }

        private void trInvoiceHeadersBindingSource_AddingNew(object sender, System.ComponentModel.AddingNewEventArgs e)
        {
            TrInvoiceHeader invoiceHeader = new();
            invoiceHeader.InvoiceHeaderId = invoiceHeaderId;
            string NewDocNum = efMethods.GetNextDocNum(
                true,
                "RS",
                nameof(TrInvoiceHeader.DocumentNumber),
                nameof(subContext.TrInvoiceHeaders),
                6);
            invoiceHeader.DocumentNumber = NewDocNum;
            invoiceHeader.DocumentDate = DateTime.Now;
            invoiceHeader.DocumentTime = TimeSpan.Parse(DateTime.Now.ToString("HH:mm:ss"));
            invoiceHeader.ProcessCode = "RS";
            invoiceHeader.OfficeCode = Authorization.OfficeCode;
            invoiceHeader.StoreCode = Authorization.StoreCode;
            invoiceHeader.CreatedUserName = Authorization.CurrAccCode;
            invoiceHeader.IsMainTF = true;
            invoiceHeader.WarehouseCode = efMethods.SelectWarehouseByStore(Authorization.StoreCode);
            string defaultCustomer = efMethods.SelectDefaultCustomerByStore(Authorization.StoreCode);
            invoiceHeader.CurrAccCode = defaultCustomer;
            invoiceHeader.TerminalId = Settings.Default.TerminalId;

            e.NewObject = invoiceHeader;
        }

        private void gV_InvoiceLine_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            GridView gv = sender as GridView;
            gv.SetRowCellValue(e.RowHandle, colInvoiceHeaderId, trInvoiceHeader.InvoiceHeaderId);
            gv.SetRowCellValue(e.RowHandle, colInvoiceLineId, Guid.NewGuid());
            gv.SetRowCellValue(e.RowHandle, colCreatedDate, DateTime.Now);
            gv.SetRowCellValue(e.RowHandle, colCreatedUserName, Authorization.CurrAccCode);

            string currencyCode = Settings.Default.AppSetting.LocalCurrencyCode;

            DcProcess dcProcess = efMethods.SelectEntityById<DcProcess>("RS");
            if (!string.IsNullOrEmpty(dcProcess.CustomCurrencyCode))
                currencyCode = dcProcess.CustomCurrencyCode;
            DcCurrency currency = efMethods.SelectEntityById<DcCurrency>(currencyCode);
            if (currency is not null)
            {
                gv.SetRowCellValue(e.RowHandle, colCurrencyCode, currency.CurrencyCode);
                gv.SetRowCellValue(e.RowHandle, colExchangeRate, currency.ExchangeRate);
            }

            if (settingStore.SalesmanContinuity)
            {
                int lastRowHandle = gv.GetRowHandle(gv.DataRowCount - 1);
                if (lastRowHandle >= 0)
                {
                    object lastValue = gv.GetRowCellValue(lastRowHandle, col_SalesPersonCode);
                    gv.SetRowCellValue(e.RowHandle, col_SalesPersonCode, lastValue);
                }
            }
        }

        private void ClearControlsAddNew()
        {
            if (trInvoiceHeader is not null && trInvoiceHeader.InvoiceHeaderId != Guid.Empty)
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
            loyaltyService = new LoyaltyService(dbContext);

            Guid newInvoiceHeaderId = Guid.NewGuid();

            if (!TryAcquireInvoiceLockForEdit(newInvoiceHeaderId))
                return;

            invoiceHeaderId = newInvoiceHeaderId;

            dbContext.TrInvoiceHeaders
                .Include(x => x.DcCurrAcc)
                .Where(x => x.InvoiceHeaderId == invoiceHeaderId)
                .Load();

            trInvoiceHeadersBindingSource.DataSource = dbContext.TrInvoiceHeaders.Local.ToBindingList();
            trInvoiceHeader = trInvoiceHeadersBindingSource.AddNew() as TrInvoiceHeader;

            dbContext.TrInvoiceLines
                .Include(x => x.DcProduct)
                .Include(x => x.TrInvoiceHeader).ThenInclude(x => x.DcProcess)
                .Where(x => x.InvoiceHeaderId == invoiceHeaderId)
                .Load();

            trInvoiceLinesBindingSource.DataSource = dbContext.TrInvoiceLines.Local.ToBindingList();

            LoadCurrAcc();
            LoadCampaignHeader();
            CalcPaidAmount();
            UpdateLoyaltyEarned(null);

            if (IsCampaignEnabled)
            {
                InitCampaignService();
                _cashOnlyCampaignApplied = false;
                _promoCode = null;
            }
            else
            {
                _cashOnlyCampaignApplied = false;
                _promoCode = null;
            }

            rowIndx = -1;
            UpdateReturnUIState(false);
        }

        //private void ApplyCampaignsFromForm(bool showMessage = false, IEnumerable<int>? paymentMethodIds = null)
        //{
        //    if (_isApplyingCampaign)
        //        return;

        //    if (trInvoiceHeader is null || trInvoiceHeader.InvoiceHeaderId == Guid.Empty)
        //        return;

        //    if (!efMethods.EntityExists<TrInvoiceHeader>(trInvoiceHeader.InvoiceHeaderId))
        //        return;

        //    try
        //    {
        //        _isApplyingCampaign = true;

        //        gV_InvoiceLine.CloseEditor();
        //        gV_InvoiceLine.UpdateCurrentRow();
        //        trInvoiceLinesBindingSource.EndEdit();

        //        ReloadInvoiceCampaignValues();

        //    }
        //    finally
        //    {
        //        _isApplyingCampaign = false;
        //    }
        //}

        private void LoadCampaignHeader()
        {
            if (!IsCampaignEnabled)
            {
                _promoCode = null;
                return;
            }

            InitCampaignService();
            _promoCode = _campaignService.GetPromoCode(trInvoiceHeader.InvoiceHeaderId);
        }

        private void InitCampaignService()
        {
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

        private void btn_CampaignApply_Click(object sender, EventArgs e)
            => ApplyRegularCampaigns();

        private void ApplyRegularCampaigns(bool silentIfNone = false)
        {
            if (trInvoiceHeader is null || trInvoiceHeader.InvoiceHeaderId == Guid.Empty)
                return;

            if (trInvoiceHeader.IsReturn)
            {
                if (!silentIfNone)
                    XtraMessageBox.Show(
                        Resources.Form_RetailSale_CampaignNotAllowedForReturn,
                        Resources.Common_Attention,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                return;
            }

            if (gV_InvoiceLine.DataRowCount <= 0)
            {
                if (!silentIfNone)
                    XtraMessageBox.Show(
                        Resources.Campaign_NoProductInInvoice,
                        Resources.Common_Attention,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                return;
            }

            gV_InvoiceLine.CloseEditor();
            gV_InvoiceLine.UpdateCurrentRow();
            trInvoiceLinesBindingSource.EndEdit();

            InitCampaignService();
            var result = _campaignService.ApplyCampaigns(
                trInvoiceHeader,
                GetInvoiceLines(),
                _promoCode,
                CampaignFilter.RegularOnly);

            gV_InvoiceLine.RefreshData();
            if (result.Success)
                SaveInvoice();

            if (!silentIfNone || result.Success)
                XtraMessageBox.Show(
                    result.Message,
                    Resources.Campaign_ListTitle,
                    MessageBoxButtons.OK,
                    result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private void btn_CampaignDelete_Click(object sender, EventArgs e)
        {
            if (trInvoiceHeader is null || trInvoiceHeader.IsReturn)
                return;

            if (XtraMessageBox.Show(
                Resources.Campaign_ConfirmDelete,
                Resources.Common_Attention,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            InitCampaignService();
            var lines = GetInvoiceLines();
            _campaignService.RemoveAllCampaigns(trInvoiceHeader, lines);
            _cashOnlyCampaignApplied = false;
            _promoCode = null;

            gV_InvoiceLine.RefreshData();
            SaveInvoice();

            XtraMessageBox.Show(
                Resources.Campaign_DiscountDeleted,
                Resources.Campaign_ListTitle,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btn_CampaignLog_Click(object sender, EventArgs e)
        {
            if (trInvoiceHeader is null)
                return;

            InitCampaignService();

            var logs = _campaignService.GetCampaignLogs(trInvoiceHeader.InvoiceHeaderId);
            if (!logs.Any())
            {
                XtraMessageBox.Show(
                    Resources.Campaign_NoCampaignApplied,
                    Resources.Campaign_LogTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            string currencyCode = Settings.Default.AppSetting.LocalCurrencyCode;
            string text = string.Join(
                Environment.NewLine + Environment.NewLine,
                logs
                    .GroupBy(l => new { l.CampaignCode, l.CampaignDesc })
                    .Select(g =>
                        $"{g.Key.CampaignCode} - {g.Key.CampaignDesc}{Environment.NewLine}" +
                        $"  {Resources.Campaign_LogLineCount}: {g.Count()}{Environment.NewLine}" +
                        $"  {Resources.Common_Discount}: {g.Sum(l => l.DiscountAmount):n2} ({g.Sum(l => l.DiscountAmountLoc):n2} {currencyCode})"));

            XtraMessageBox.Show(
                text,
                Resources.Campaign_LogTitle,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btn_PromoCode_Click(object sender, EventArgs e)
        {
            if (trInvoiceHeader is null)
                return;

            if (trInvoiceHeader.IsReturn)
            {
                XtraMessageBox.Show(
                    Resources.Form_RetailSale_CampaignNotAllowedForReturn,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            string input = Interaction.InputBox(
                Resources.Campaign_EnterPromoCode,
                Resources.Campaign_PromoCodeTitle,
                _promoCode ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(input))
                return;

            InitCampaignService();
            var lines = GetInvoiceLines();

            _campaignService.RemoveAllCampaigns(trInvoiceHeader, lines);
            _cashOnlyCampaignApplied = false;
            _promoCode = input;

            var result = _campaignService.ApplyCampaigns(
                trInvoiceHeader,
                lines,
                _promoCode,
                CampaignFilter.RegularOnly);

            gV_InvoiceLine.RefreshData();
            if (result.Success)
                SaveInvoice();

            XtraMessageBox.Show(
                result.Message,
                Resources.Campaign_PromoCodeTitle,
                MessageBoxButtons.OK,
                result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private void btn_Payment_Click(object sender, EventArgs e)
        {
            if (trInvoiceHeader is null)
                return;

            if (sender == btn_CustomerBonus && !CanPayWithBonus)
            {
                XtraMessageBox.Show(
                    Resources.Common_NoPermission,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            gV_InvoiceLine.CloseEditor();
            gV_InvoiceLine.UpdateCurrentRow();
            trInvoiceLinesBindingSource.EndEdit();

            if (gV_InvoiceLine.DataRowCount <= 0)
                return;

            if (!SaveInvoice())
                return;

            PaymentType paymentType = PaymentType.Cash;
            if (sender == btn_Cashless)
                paymentType = PaymentType.Cashless;
            else if (sender == btn_CustomerBonus)
                paymentType = PaymentType.Bonus;

            IEnumerable<int>? allowedPaymentMethodIds = null;

            bool cashOnlyApplied = false;
            if (IsCampaignEnabled && trInvoiceHeader?.IsReturn != true)
                cashOnlyApplied = TryApplyCashOnlyCampaign(ref paymentType, out allowedPaymentMethodIds);

            decimal invoiceSum = Math.Abs(efMethods.SelectInvoiceSum(trInvoiceHeader.InvoiceHeaderId));
            decimal totalPaid = Math.Abs(efMethods.SelectPaymentLinesSumByInvoice(trInvoiceHeader.InvoiceHeaderId, trInvoiceHeader.CurrAccCode));
            decimal remainingPay = invoiceSum - totalPaid;

            if (remainingPay <= 0 && invoiceSum > 0)
            {
                XtraMessageBox.Show(
                    Resources.Campaign_NoAmountToPay,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            decimal pay = remainingPay > 0 ? remainingPay : invoiceSum;

            using FormPayment formPayment = allowedPaymentMethodIds != null
                ? new FormPayment(paymentType, pay, trInvoiceHeader, allowedPaymentMethodIds)
                : new FormPayment(paymentType, pay, trInvoiceHeader);

            if (formPayment.ShowDialog(this) == DialogResult.OK)
            {
                if (!_lockService.IsLockOwnedByMe("Invoice", trInvoiceHeader.InvoiceHeaderId,
                    Authorization.CurrAccCode, _appInstanceId, _formInstanceId))
                {
                    XtraMessageBox.Show(
                        Resources.Message_DocumentLockOwnershipLost,
                        Resources.Common_Attention,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    _isClosingByLockEvent = true;
                    ClearControlsAddNew();
                    return;
                }

                if (IsCampaignEnabled)
                    ReloadInvoiceCampaignValues();

                Guid completedInvoiceId = trInvoiceHeader.InvoiceHeaderId;
                string printerName = GetPrinterName(trInvoiceHeader?.DcTerminal?.PrinterName ?? efMethods.SelectEntityById<DcTerminal>(Settings.Default.TerminalId)?.PrinterName);

                trInvoiceHeader.IsCompleted = true;
                trInvoiceHeader.IsSuspended = false;
                dbContext.Entry(trInvoiceHeader).Property(x => x.IsSuspended).IsModified = true;
                dbContext.SaveChanges();

                SyncSalesBonusSafe(completedInvoiceId);

                CalcPaidAmount();

                if (Settings.Default.AppSetting?.AutoPrint == true)
                {
                    _ = PrintFast(printerName, completedInvoiceId);
                }

                ClearControlsAddNew();
            }
            else if (IsCampaignEnabled && cashOnlyApplied)
            {
                RollbackCashOnlyCampaign();
            }

            ActiveControl = txtEdit_Barcode;
        }

        private bool TryApplyCashOnlyCampaign(
            ref PaymentType paymentType,
            out IEnumerable<int>? allowedPaymentMethodIds)
        {
            allowedPaymentMethodIds = null;

            InitCampaignService();
            var lines = GetInvoiceLines();
            var cashOnlyCampaigns = _campaignService.GetEligibleCampaigns(
                trInvoiceHeader,
                lines,
                null,
                CampaignFilter.CashOnlyOnly);

            if (!cashOnlyCampaigns.Any())
                return false;

            var campaign = cashOnlyCampaigns.First();
            string currencyCode = Settings.Default.AppSetting.LocalCurrencyCode;
            string discountText = campaign.DiscountTypeCode == DiscountTypeCode.Percent
                ? $"{campaign.DiscountValue}%"
                : $"{campaign.DiscountValue:n2} {currencyCode}";

            var answer = XtraMessageBox.Show(
                string.Format(Resources.Campaign_CashOnlyPrompt, campaign.CampaignDesc, discountText),
                Resources.Campaign_ListTitle,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return false;

            if (!string.IsNullOrEmpty(campaign.CampaignPassword))
            {
                string password = Interaction.InputBox(
                    Resources.Campaign_EnterPassword,
                    Resources.Common_Password,
                    string.Empty);

                if (password != campaign.CampaignPassword)
                {
                    XtraMessageBox.Show(
                        Resources.Campaign_PasswordIncorrect,
                        Resources.Common_Attention,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }
            }

            var result = _campaignService.ApplyCampaigns(
                trInvoiceHeader,
                lines,
                null,
                CampaignFilter.CashOnlyOnly);

            if (!result.Success)
            {
                XtraMessageBox.Show(
                    Resources.Campaign_NotApplied,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            gV_InvoiceLine.RefreshData();
            SaveInvoice();
            _cashOnlyCampaignApplied = true;

            paymentType = PaymentType.Cash;
            allowedPaymentMethodIds = efMethods
                .SelectPaymentMethodsByPaymentTypes(new[] { PaymentType.Cash })
                .Select(m => m.PaymentMethodId);

            return true;
        }

        private void RollbackCashOnlyCampaign()
        {
            try
            {
                InitCampaignService();
                _campaignService.RollbackCashOnlyCampaigns(
                    trInvoiceHeader.InvoiceHeaderId,
                    GetInvoiceLines());

                gV_InvoiceLine.RefreshData();
                SaveInvoice();
                _cashOnlyCampaignApplied = false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"RollbackCashOnlyCampaign: {ex.Message}");
            }
        }

        private void RecalcCampaignsIfNeeded()
        {
            if (_isApplyingCampaign)
                return;

            if (trInvoiceHeader is null || trInvoiceHeader.InvoiceHeaderId == Guid.Empty)
                return;

            InitCampaignService();
            if (!_campaignService.HasCampaignApplied(trInvoiceHeader.InvoiceHeaderId))
                return;

            _isApplyingCampaign = true;
            try
            {
                var recalcResult = _campaignService.RecalculateCampaigns(
                    trInvoiceHeader,
                    GetInvoiceLines(),
                    _promoCode,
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

        private void AutoApplyCampaignsIfConfigured()
        {
            if (_isApplyingCampaign)
                return;

            if (trInvoiceHeader is null || trInvoiceHeader.InvoiceHeaderId == Guid.Empty)
                return;

            InitCampaignService();
            var lines = GetInvoiceLines();
            var eligible = _campaignService.GetEligibleCampaigns(
                trInvoiceHeader,
                lines,
                _promoCode,
                CampaignFilter.RegularOnly);

            if (!eligible.Any(c => c.IsAutoApply))
                return;

            _isApplyingCampaign = true;
            try
            {
                var result = _campaignService.ApplyCampaigns(
                    trInvoiceHeader,
                    lines,
                    _promoCode,
                    CampaignFilter.RegularOnly);

                if (result.Success)
                {
                    gV_InvoiceLine.RefreshData();
                    SaveInvoice();
                }
            }
            finally
            {
                _isApplyingCampaign = false;
            }
        }

        private void ReloadInvoiceCampaignValues()
        {
            if (dbContext is null || trInvoiceHeader is null)
                return;

            var trackedLines = dbContext.TrInvoiceLines
                .Where(x => x.InvoiceHeaderId == trInvoiceHeader.InvoiceHeaderId)
                .ToList();

            foreach (var line in trackedLines)
            {
                try
                {
                    dbContext.Entry(line).Reload();
                }
                catch
                {
                }
            }

            trInvoiceLinesBindingSource?.ResetBindings(false);
            gV_InvoiceLine.RefreshData();
        }

        //private void ReloadInvoiceCampaignValues()
        //{
        //    if (dbContext is null || trInvoiceHeader is null)
        //        return;

        //    List<TrInvoiceLine> trackedLines = dbContext.TrInvoiceLines
        //        .Where(x => x.InvoiceHeaderId == trInvoiceHeader.InvoiceHeaderId)
        //        .ToList();

        //    foreach (TrInvoiceLine line in trackedLines)
        //    {
        //        try
        //        {
        //            dbContext.Entry(line).Reload();
        //        }
        //        catch
        //        {
        //        }
        //    }

        //    trInvoiceLinesBindingSource?.ResetBindings(false);
        //    gV_InvoiceLine.RefreshData();
        //}

        private List<int> GetAllowedPaymentMethodIds(PaymentType paymentType)
        {
            return efMethods.SelectEntities<DcPaymentMethod>()
                .Where(x => x.PaymentTypeCode == paymentType)
                .Select(x => x.PaymentMethodId)
                .Distinct()
                .ToList();
        }
        //private List<int> GetAvailablePaymentMethodCampaignIds()
        //{
        //    using var db = new subContext();

        //    List<TrInvoiceLine> invoiceLines = db.TrInvoiceLines
        //        .Include(x => x.DcProduct)
        //        .Where(x => x.InvoiceHeaderId == trInvoiceHeader.InvoiceHeaderId)
        //        .ToList();

        //    if (!invoiceLines.Any())
        //        return new List<int>();

        //    decimal invoiceNetAmount = invoiceLines.Sum(x => Math.Max(0, x.NetAmountBeforeCampaign));

        //    List<DcCampaign> campaigns = db.DcCampaigns
        //        .Include(x => x.TrCampaignProducts)
        //        .Include(x => x.TrCampaignCategories)
        //        .Include(x => x.TrCampaignCustomers)
        //        .Include(x => x.TrCampaignStores)
        //        .Include(x => x.TrCampaignWarehouses)
        //        .Where(x => x.IsActive)
        //        .Where(x => x.StartDate <= trInvoiceHeader.DocumentDate && x.EndDate >= trInvoiceHeader.DocumentDate)
        //        .AsNoTracking()
        //        .ToList();

        //    List<int> paymentMethodIds = new();

        //    foreach (DcCampaign campaign in campaigns)
        //    {
        //        if (!string.IsNullOrWhiteSpace(campaign.PromoCode) &&
        //            !string.Equals(campaign.PromoCode.Trim(), promoCode?.Trim(), StringComparison.OrdinalIgnoreCase))
        //            continue;

        //        if (campaign.TrCampaignCustomers.Any() &&
        //            !campaign.TrCampaignCustomers.Any(x => x.CurrAccCode == trInvoiceHeader.CurrAccCode))
        //            continue;

        //        if (campaign.TrCampaignStores.Any() &&
        //            !campaign.TrCampaignStores.Any(x => x.StoreCode == trInvoiceHeader.StoreCode))
        //            continue;

        //        if (campaign.TrCampaignWarehouses.Any() &&
        //            !campaign.TrCampaignWarehouses.Any(x => x.WarehouseCode == trInvoiceHeader.WarehouseCode))
        //            continue;

        //        if (campaign.MinInvoiceAmount > 0 && invoiceNetAmount < campaign.MinInvoiceAmount)
        //            continue;

        //        List<TrInvoiceLine> matchedLines = invoiceLines
        //            .Where(x =>
        //                (!campaign.TrCampaignProducts.Any() && !campaign.TrCampaignCategories.Any()) ||
        //                campaign.TrCampaignProducts.Any(p => p.ProductCode == x.ProductCode) ||
        //                (!string.IsNullOrWhiteSpace(x.DcProduct?.HierarchyCode) &&
        //                 campaign.TrCampaignCategories.Any(c => c.HierarchyCode == x.DcProduct.HierarchyCode)))
        //            .ToList();

        //        if (!matchedLines.Any())
        //            continue;

        //    }

        //    return paymentMethodIds.Distinct().ToList();
        //}

        //private bool AskApplyPaymentMethodCampaign(out List<int> allowedPaymentMethodIds)
        //{
        //    allowedPaymentMethodIds = GetAvailablePaymentMethodCampaignIds();

        //    if (!allowedPaymentMethodIds.Any())
        //        return false;

        //    DialogResult dr = MessageBox.Show(
        //        "Ödəniş metoduna görə endirim kampaniyası tətbiq etmək istəyirsiniz?",
        //        Resources.Common_Confirm,
        //        MessageBoxButtons.YesNo,
        //        MessageBoxIcon.Question);

        //    if (dr != DialogResult.Yes)
        //        return false;

        //    ReloadInvoiceCampaignValues();
        //    CalcPaidAmount();

        //    return true;
        //}


        //private void OpenPayment(PaymentType paymentType)
        //{
        //    if (trInvoiceHeader is null)
        //        return;

        //    gV_InvoiceLine.CloseEditor();
        //    gV_InvoiceLine.UpdateCurrentRow();
        //    trInvoiceLinesBindingSource.EndEdit();

        //    if (gV_InvoiceLine.DataRowCount <= 0)
        //        return;

        //    SaveInvoice();

        //    List<int> allowedPaymentMethodIds = GetAllowedPaymentMethodIds(paymentType);

        //    if (allowedPaymentMethodIds.Count > 0)
        //        ApplyCampaignsFromForm(false, allowedPaymentMethodIds);
        //    else
        //        ApplyCampaignsFromForm(false);

        //    decimal pay = Math.Abs(efMethods.SelectInvoiceSum(trInvoiceHeader.InvoiceHeaderId));

        //    PaymentType resolvedPaymentType = ResolvePaymentTypeByAllowedMethods(allowedPaymentMethodIds, paymentType);

        //    using FormPayment formPayment = allowedPaymentMethodIds.Count > 0
        //        ? new FormPayment(resolvedPaymentType, pay, trInvoiceHeader, allowedPaymentMethodIds)
        //        : new FormPayment(resolvedPaymentType, pay, trInvoiceHeader);

        //    if (formPayment.ShowDialog(this) == DialogResult.OK)
        //    {
        //        ReloadInvoiceCampaignValues();
        //        CalcPaidAmount();
        //    }
        //}
        private async Task LoadInvoiceAsync(Guid InvoiceHeaderId)
        {
            SplashScreenManager.ShowForm(this.ParentForm, typeof(WaitForm), true, true, false);

            try
            {
                dbContext = new subContext();

                loyaltyService = new LoyaltyService(dbContext);

                await dbContext.TrInvoiceHeaders.Include(x => x.DcCurrAcc)
                                                .Include(x => x.DcProcess)
                                                .Include(x => x.DcTerminal)
                                                .Where(x => x.InvoiceHeaderId == InvoiceHeaderId)
                                                .LoadAsync();

                trInvoiceHeadersBindingSource.DataSource = dbContext.TrInvoiceHeaders.Local.ToBindingList();

                trInvoiceHeader = trInvoiceHeadersBindingSource.Current as TrInvoiceHeader;

                await dbContext.TrInvoiceLines.Include(o => o.DcProduct).ThenInclude(f => f.TrProductFeatures)
                                              .Include(x => x.TrInvoiceHeader).ThenInclude(x => x.DcProcess)
                                              .Where(x => x.InvoiceHeaderId == InvoiceHeaderId)
                                              .OrderBy(x => x.CreatedDate)
                                              .LoadAsync();

                trInvoiceLinesBindingSource.DataSource = dbContext.TrInvoiceLines.Local.ToBindingList();

                LoadCurrAcc();
                UpdateLoyaltyEarned(InvoiceHeaderId);

                InitCampaignService();
                _cashOnlyCampaignApplied = _campaignService.HasCashOnlyCampaignApplied(InvoiceHeaderId);

                rowIndx = gV_InvoiceLine.FocusedRowHandle;
                if (rowIndx < 0 && gV_InvoiceLine.DataRowCount > 0)
                    rowIndx = 0;

                UpdateReturnUIState(trInvoiceHeader?.IsReturn == true);
            }
            finally
            {
                SplashScreenManager.CloseForm(false);
            }
        }

        public async Task<bool> OpenInvoiceByDocNumAsync(string docNum)
        {
            if (string.IsNullOrWhiteSpace(docNum))
                return false;

            TrInvoiceHeader header = efMethods.SelectInvoiceHeaderByDocNum(docNum);
            if (header == null)
                return false;

            return await OpenInvoiceAsync(header.InvoiceHeaderId);
        }

        public async Task<bool> OpenInvoiceAsync(Guid targetInvoiceHeaderId)
        {
            if (targetInvoiceHeaderId == Guid.Empty)
                return false;

            TrInvoiceHeader targetHeader = efMethods.SelectInvoiceHeader(targetInvoiceHeaderId);
            if (targetHeader?.IsReturn == true && !efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "RetailSaleReturn"))
            {
                XtraMessageBox.Show(
                    Resources.Common_NoPermission,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            if (!TryAcquireInvoiceLockForEdit(targetInvoiceHeaderId))
                return false;

            if (trInvoiceHeader is not null && trInvoiceHeader.InvoiceHeaderId != Guid.Empty && trInvoiceHeader.InvoiceHeaderId != targetInvoiceHeaderId)
            {
                _lockService.ReleaseLock(
                    "Invoice",
                    trInvoiceHeader.InvoiceHeaderId,
                    Authorization.CurrAccCode,
                    Environment.MachineName,
                    _appInstanceId,
                    _formInstanceId);
            }

            invoiceHeaderId = targetInvoiceHeaderId;

            await LoadInvoiceAsync(targetInvoiceHeaderId);

            CalcPaidAmount();
            UpdateReturnUIState(trInvoiceHeader?.IsReturn == true);
            Tag = trInvoiceHeader?.DocumentNumber;

            return true;
        }

        private void UpdateReturnUIState(bool isReturn)
        {
            btn_CampaignApply.Enabled = !isReturn;
            btn_CampaignDelete.Enabled = !isReturn;
            btn_CampaignLog.Enabled = !isReturn;
            btn_PromoCode.Enabled = !isReturn;
            btn_InvoiceDiscount.Enabled = !isReturn;

            InvoiceReturnStateChanged?.Invoke(this, isReturn);

            gV_InvoiceLine.RefreshData();
        }

        private void gV_InvoiceLine_RowStyle(object sender, RowStyleEventArgs e)
        {
            if (e.RowHandle < 0) return;

            if (trInvoiceHeader?.IsReturn == true)
            {
                e.Appearance.BackColor = Color.MistyRose;
            }
        }

        private void LoadCurrAcc()
        {
            DcCurrAcc? currAcc = null;

            if (!string.IsNullOrWhiteSpace(trInvoiceHeader?.CurrAccCode))
            {
                using var newContext = new subContext();

                currAcc = newContext.DcCurrAccs
                                    .AsNoTracking()
                                    .FirstOrDefault(x => x.CurrAccCode == trInvoiceHeader.CurrAccCode);
            }

            dcCurrAcc = currAcc ?? new DcCurrAcc();
            dcCurrAccBindingSource.DataSource = dcCurrAcc;
            dcCurrAccBindingSource.ResetBindings(false);
        }

        private void dcCurrAccBindingSource_AddingNew(object sender, System.ComponentModel.AddingNewEventArgs e)
        {
        }

        void ParentForm_FormClosing(object sender, FormClosingEventArgs e) // Parent Form Closing event
        {
            if (trInvoiceHeader is not null)
                efMethods.SuspendIncompleteInvoice(trInvoiceHeader.InvoiceHeaderId);

            _lockHeartbeatTimer?.Stop();
            _lockHeartbeatTimer?.Dispose();
            _lockHeartbeatTimer = null;

            try
            {
                if (trInvoiceHeader is not null && trInvoiceHeader.InvoiceHeaderId != Guid.Empty)
                {
                    _lockService.ReleaseLock(
                        "Invoice",
                        trInvoiceHeader.InvoiceHeaderId,
                        Authorization.CurrAccCode,
                        Environment.MachineName,
                        _appInstanceId,
                        _formInstanceId);
                }
            }
            catch
            {
                // log
            }
        }

        private bool TryMergeSameProduct(DcProduct dcProduct, decimal qty, string? salesman)
        {
            if (dcProduct == null) return false;

            if (!Settings.Default.AppSetting.POSMergeSameProducts) return false;

            if (gV_InvoiceLine.DataRowCount <= 0) return false;

            // Şərtlər: ProductCode + Price + Salesman + PosDiscount + VatRate (istəsən azaldarıq)
            // NOTE: serial/lot kimi sahələr varsa, buraya əlavə et.
            for (int i = 0; i < gV_InvoiceLine.DataRowCount; i++)
            {
                string productCode = gV_InvoiceLine.GetRowCellValue(i, nameof(TrInvoiceLine.ProductCode))?.ToString();
                if (!string.Equals(productCode, dcProduct.ProductCode, StringComparison.OrdinalIgnoreCase))
                    continue;

                decimal price = Convert.ToDecimal(gV_InvoiceLine.GetRowCellValue(i, nameof(TrInvoiceLine.Price)) ?? 0m);
                decimal rowDiscount = Convert.ToDecimal(gV_InvoiceLine.GetRowCellValue(i, nameof(TrInvoiceLine.PosDiscount)) ?? 0m);
                string rowSalesman = gV_InvoiceLine.GetRowCellValue(i, nameof(TrInvoiceLine.SalesPersonCode))?.ToString();

                // yeni sətr üçün gözlənilən dəyərlər (səndə AddNewRow bunları yazır)
                string newSalesman = salesman ?? "";

                // Əgər qiymət/satıcı fərqlidirsə -> merge etmə
                if (price != dcProduct.RetailPrice) continue;
                if (!string.Equals(rowSalesman ?? "", newSalesman, StringComparison.OrdinalIgnoreCase)) continue;

                // discount fərqlidirsə merge etməsin (istəsən bunu də deaktiv edərik)
                if (rowDiscount != 0m) continue;

                // ✅ uyğun sətr tapıldı -> qty artır
                decimal oldQty = Convert.ToDecimal(gV_InvoiceLine.GetRowCellValue(i, nameof(TrInvoiceLine.QtyOut)) ?? 0m);
                decimal newQty = trInvoiceHeader?.IsReturn == true ? oldQty - qty : oldQty + qty;

                gV_InvoiceLine.SetRowCellValue(i, nameof(TrInvoiceLine.QtyOut), newQty);

                // Əgər Amount/NetAmount manual hesablanırsa, RefreshData kifayət edir.
                gV_InvoiceLine.RefreshData();
                gV_InvoiceLine.FocusedRowHandle = i;
                gV_InvoiceLine.MoveLast();

                return true;
            }

            return false;
        }

        private void gV_InvoiceLine_CalcPreviewText(object sender, CalcPreviewTextEventArgs e)
        {
            GridView view = sender as GridView;
            if (view == null) return;

            string barcode = view.GetRowCellDisplayText(
                e.RowHandle,
                view.Columns[nameof(TrInvoiceLine.Barcode)]);

            decimal posDiscount = Convert.ToDecimal(
                view.GetRowCellDisplayText(e.RowHandle, view.Columns[nameof(TrInvoiceLine.PosDiscount)]));

            decimal amount = Convert.ToDecimal(
                view.GetRowCellDisplayText(e.RowHandle, view.Columns[nameof(TrInvoiceLine.Amount)]));

            decimal netAmount = Convert.ToDecimal(
                view.GetRowCellDisplayText(e.RowHandle, view.Columns[nameof(TrInvoiceLine.NetAmount)]));

            string salesPersonCode = view.GetRowCellDisplayText(
                e.RowHandle,
                view.Columns[nameof(TrInvoiceLine.SalesPersonCode)]);

            string salesPersonDesc = efMethods
                .SelectEntityById<DcCurrAcc>(salesPersonCode)
                ?.CurrAccDesc;

            string lineDescription = (view.GetRow(e.RowHandle) as TrInvoiceLine)?.LineDescription ?? string.Empty;

            string strVatRate = view.GetRowCellDisplayText(
                e.RowHandle,
                view.Columns[nameof(TrInvoiceLine.VatRate)]);

            float vatRate = float.Parse(strVatRate);

            e.PreviewText = CustomExtensions.GetPreviewText(
                posDiscount,
                amount,
                netAmount,
                vatRate,
                barcode,
                salesPersonDesc,
                lineDescription);
        }

        private void btn_ProductSearch_Click(object sender, EventArgs e)
        {
            using (FormProductList formProductList = new(new byte[] { 1 }, false))
            {
                if (formProductList.ShowDialog(this) == DialogResult.OK)
                {
                    if (formProductList.dcProduct is null)
                    {
                        XtraMessageBox.Show(
                            Resources.Form_RetailSale_ProductAddFailed,
                            Resources.Common_Attention,
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    if (formProductList.dcProduct?.ProductTypeCode == 3) // product is not service product
                        return;

                    string wareHouseCode = efMethods.SelectWarehouseByStore(Authorization.StoreCode);

                    bool permitNegativeStock = efMethods
                        .SelectEntityById<DcWarehouse>(wareHouseCode)
                        .PermitNegativeStock;

                    decimal? balance = CalcProductBalance(formProductList.dcProduct, wareHouseCode);

                    decimal qty = 1;
                    string? salesmanCode = null;

                    if (permitNegativeStock)
                        balance = null;

                    if (Settings.Default.AppSetting.POSShowQuantityDialog)
                        using (FormInput formQty = new(qty, balance))
                        {
                            if (formQty.ShowDialog(this) == DialogResult.OK)
                                qty = formQty.input;
                            else
                                return;
                        }
                    else if (!permitNegativeStock)
                        if (balance <= 0m)
                        {
                            XtraMessageBox.Show(
                                Resources.Form_RetailSale_NoStock,
                                Resources.Common_Attention,
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            return;
                        }

                    if (Settings.Default.AppSetting.POSShowSalesmanCodeDialog)
                    {
                        salesmanCode = InputSalesMan();
                    }

                    if (!TryMergeSameProduct(formProductList.dcProduct, qty, salesmanCode))
                    {
                        AddNewRow(formProductList.dcProduct, qty, salesmanCode);
                    }

                    SaveInvoice();
                }
            }
        }



        private void AddNewRow(DcProduct dcProduct, decimal qty, string? salesman)
        {
            gV_InvoiceLine.AddNewRow();

            var line = gV_InvoiceLine.GetFocusedRow() as TrInvoiceLine;
            if (line is not null)
                line.UnitOfMeasureId = dcProduct.DefaultUnitOfMeasureId;

            gV_InvoiceLine.SetFocusedRowCellValue(colProductCode, dcProduct.ProductCode);
            gV_InvoiceLine.SetFocusedRowCellValue(col_Price, dcProduct.RetailPrice);
            gV_InvoiceLine.SetFocusedRowCellValue(colQtyOut, trInvoiceHeader?.IsReturn == true ? -qty : qty);
            gV_InvoiceLine.SetFocusedRowCellValue(colProductCost, dcProduct.ProductCost);
            gV_InvoiceLine.SetFocusedRowCellValue(col_SalesPersonCode, salesman);

            gV_InvoiceLine.UpdateCurrentRow(); // finalize changes
        }

        private decimal CalcProductBalance(DcProduct dcProduct, string wareHouse)
        {
            if (dcProduct is not null && !string.IsNullOrEmpty(dcProduct.ProductCode))
            {
                return efMethods.SelectProductBalance(dcProduct.ProductCode, wareHouse);
            }
            else return 0;
        }

        private void btn_CancelInvoice_Click(object sender, EventArgs e)
        {
            if (rowIndx >= 0)
            {
                DialogResult dialogResult = XtraMessageBox.Show(
                    Resources.Form_RetailSale_DeleteQuestion,
                    Resources.Common_Attention,
                    MessageBoxButtons.YesNo);

                if (dialogResult == DialogResult.Yes)
                {


                    int result = efMethods.DeleteInvoice(trInvoiceHeader.InvoiceHeaderId);

                    if (result >= 0)
                    {
                        ClearControlsAddNew();
                    }
                }
            }
            else
            {
                XtraMessageBox.Show(
                    Resources.Form_RetailSale_InvoiceEmpty,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void btn_DeleteLine_Click(object sender, EventArgs e)
        {
            if (gV_InvoiceLine.RowCount > 1)
            {
                DialogResult dialogResult = XtraMessageBox.Show(
                    Resources.Form_RetailSale_DeleteQuestion,
                    Resources.Common_Attention,
                    MessageBoxButtons.YesNo);

                if (dialogResult == DialogResult.Yes)
                {
                    gV_InvoiceLine.DeleteRow(gV_InvoiceLine.FocusedRowHandle);

                    SaveInvoice();
                }
            }
            else if (gV_InvoiceLine.RowCount == 1)
            {
                XtraMessageBox.Show(
                    Resources.Form_RetailSale_DeleteLastLineNotAllowed,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                XtraMessageBox.Show(
                    Resources.Form_RetailSale_SelectProduct,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void btn_InvoiceDiscount_Click(object sender, EventArgs e)
        {
            if (trInvoiceHeader?.IsReturn == true)
            {
                XtraMessageBox.Show(
                    Resources.Form_RetailSale_InvoiceDiscountNotAllowedForReturn,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            bool currAccHasClaims = efMethods.CurrAccHasClaims(
                Authorization.CurrAccCode,
                nameof(TrInvoiceLine.PosDiscount));

            if (!currAccHasClaims)
            {
                XtraMessageBox.Show(
                    Resources.Form_RetailSale_NoPermission,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            decimal amount = Math.Abs(efMethods.SelectInvoiceSum(trInvoiceHeader.InvoiceHeaderId));

            if (gV_InvoiceLine.DataRowCount <= 0)
            {
                XtraMessageBox.Show(
                    Resources.Form_RetailSale_NoProduct,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using (FormPosDiscount formPosDiscount = new(0, amount))
            {
                if (formPosDiscount.ShowDialog(this) == DialogResult.OK)
                {
                    for (int i = 0; i < gV_InvoiceLine.DataRowCount; i++)
                    {
                        gV_InvoiceLine.SetRowCellValue(i, nameof(TrInvoiceLine.PosDiscount), formPosDiscount.DiscountPercent);

                        gV_InvoiceLine.RefreshData();
                        SaveInvoice();
                    }
                }
            }

        }
        private void btn_LineDiscount_Click(object sender, EventArgs e)
        {
            bool currAccHasClaims = efMethods.CurrAccHasClaims(
                Authorization.CurrAccCode,
                nameof(TrInvoiceLine.PosDiscount));

            if (!currAccHasClaims)
            {
                XtraMessageBox.Show(
                    Resources.Form_RetailSale_NoPermission,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (rowIndx >= 0) // if product selected
            {
                decimal posDiscount = Convert.ToDecimal(
                    gV_InvoiceLine.GetRowCellValue(rowIndx, nameof(TrInvoiceLine.PosDiscount)));

                decimal amount = Math.Abs(Convert.ToDecimal(
                    gV_InvoiceLine.GetRowCellValue(rowIndx, nameof(TrInvoiceLine.Amount))));

                using (FormPosDiscount formPosDiscount = new(posDiscount, amount))
                {
                    if (formPosDiscount.ShowDialog(this) == DialogResult.OK)
                    {
                        gV_InvoiceLine.SetRowCellValue(
                            rowIndx,
                            nameof(TrInvoiceLine.PosDiscount),
                            formPosDiscount.DiscountPercent);

                        gV_InvoiceLine.RefreshData(); // footer yenilensin deye
                        SaveInvoice();
                    }
                }
            }
            else
            {
                XtraMessageBox.Show(
                    Resources.Form_RetailSale_SelectProduct,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void btn_Desc_Click(object sender, EventArgs e)
        {
            if (trInvoiceHeader is null)
                return;

            string? input = XtraInputBox.Show(
                Resources.Form_RetailSale_Input_InvoiceDescription,
                Resources.Entity_InvoiceHeader_Description,
                trInvoiceHeader.Description ?? string.Empty);

            if (input is null)
                return;

            string? description = NormalizeDescription(input);
            if (!ValidateDescriptionLength(description, 200, Resources.Entity_InvoiceHeader_Description))
                return;

            trInvoiceHeader.Description = description;
            trInvoiceHeadersBindingSource.EndEdit();

            SaveInvoice();
            txtEdit_Barcode.Focus();
        }

        private void btn_LineDesc_Click(object sender, EventArgs e)
        {
            if (gV_InvoiceLine.GetFocusedRow() is not TrInvoiceLine invoiceLine)
            {
                XtraMessageBox.Show(
                    Resources.Form_RetailSale_SelectProduct,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            string? input = XtraInputBox.Show(
                Resources.Form_RetailSale_Input_LineDescription,
                Resources.Entity_InvoiceLine_LineDescription,
                invoiceLine.LineDescription ?? string.Empty);

            if (input is null)
                return;

            string? description = NormalizeDescription(input);
            if (!ValidateDescriptionLength(description, 100, Resources.Entity_InvoiceLine_LineDescription))
                return;

            invoiceLine.LineDescription = description;
            trInvoiceLinesBindingSource.EndEdit();

            gV_InvoiceLine.RefreshData();
            SaveInvoice();
            txtEdit_Barcode.Focus();
        }

        private static string? NormalizeDescription(string value)
        {
            string description = value.Trim();
            return string.IsNullOrEmpty(description) ? null : description;
        }

        private static bool ValidateDescriptionLength(string? description, int maxLength, string fieldName)
        {
            if ((description?.Length ?? 0) <= maxLength)
                return true;

            XtraMessageBox.Show(
                string.Format(Resources.Validation_StringLength_Max, fieldName, maxLength),
                Resources.Common_Attention,
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return false;
        }

        private void gC_Sale_MouseUp(object sender, MouseEventArgs e)
        {
            txtEdit_Barcode.Focus();
        }

        //private void btn_Payment_Click(object sender, EventArgs e)
        //{
        //    if (trInvoiceHeader is null)
        //        return;

        //    gV_InvoiceLine.CloseEditor();
        //    gV_InvoiceLine.UpdateCurrentRow();
        //    dataLayoutControl1.Validate();

        //    if (gV_InvoiceLine.DataRowCount <= 0)
        //        return;

        //    SaveInvoice();
        //    LoadCampaignHeader();

        //    List<int> allowedPaymentMethodIds;
        //    bool applyPaymentMethodCampaign = AskApplyPaymentMethodCampaign(out allowedPaymentMethodIds);

        //    decimal pay = Math.Abs(efMethods.SelectInvoiceSum(trInvoiceHeader.InvoiceHeaderId));

        //    PaymentType paymentType = PaymentType.Cash;

        //    if (sender == btn_Cashless)
        //        paymentType = PaymentType.Cashless;
        //    else if (sender == btn_CustomerBonus)
        //        paymentType = PaymentType.Bonus;

        //    FormPayment formPayment = new FormPayment(paymentType, pay, trInvoiceHeader);

        //    if (applyPaymentMethodCampaign)
        //    {
        //        paymentType = ResolvePaymentTypeByAllowedMethods(allowedPaymentMethodIds, paymentType);
        //        formPayment = new FormPayment(paymentType, pay, trInvoiceHeader, allowedPaymentMethodIds);
        //    }

        //    if (formPayment.ShowDialog(this) == DialogResult.OK)
        //    {
        //        ReloadInvoiceCampaignValues();
        //        CalcPaidAmount();
        //    }
        //}


        private void btn_CustomerAdd_Click(object sender, EventArgs e)
        {
            if (trInvoiceHeader?.IsReturn == true)
            {
                XtraMessageBox.Show(
                    Resources.Form_RetailSale_CannotChangeCustomerForReturn,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using (FormCurrAcc formCustomer = new(CurrAccType.Customer, true))
            {
                if (formCustomer.ShowDialog(this) == DialogResult.OK)
                {
                    trInvoiceHeader.CurrAccCode = formCustomer.dcCurrAcc.CurrAccCode;

                    SaveInvoice();

                    LoadCurrAcc();
                }
            }
        }

        private void Btn_CustomerEdit_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(CurrAccCodeTextEdit.Text))
            {
                using (FormCurrAcc formCustomer = new(CurrAccCodeTextEdit.Text, true))
                {
                    if (formCustomer.ShowDialog(this) == DialogResult.OK)
                    {
                        LoadCurrAcc();
                    }
                }
            }
            else
            {
                XtraMessageBox.Show(
                    Resources.Form_RetailSale_SelectCustomer,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }
        }

        private void btn_CustomerSearch_Click(object sender, EventArgs e)
        {
            if (trInvoiceHeader?.IsReturn == true)
            {
                XtraMessageBox.Show(
                    Resources.Form_RetailSale_CannotChangeCustomerForReturn,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using (FormCurrAccList form = new(new byte[] { 1, 2, 3 }, false, trInvoiceHeader.CurrAccCode))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    if (trInvoiceHeader.LoyaltyCardId is Guid cardId &&
                        efMethods.SelectEntityById<DcLoyaltyCard>(cardId) is DcLoyaltyCard dcLoyaltyCard &&
                        !string.Equals(dcLoyaltyCard.CurrAccCode, form.dcCurrAcc.CurrAccCode, StringComparison.OrdinalIgnoreCase))
                    {
                        loyaltyService.DetachCard(trInvoiceHeader);
                        if (CanEarnBonus)
                            XtraMessageBox.Show(Properties.Resources.BonusCard_Cancelled, Properties.Resources.Common_Info, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    trInvoiceHeader.CurrAccCode = form.dcCurrAcc.CurrAccCode;

                    SaveInvoice();
                    LoadCurrAcc();
                }
            }
        }

        private void gC_Sale_DoubleClick(object sender, EventArgs e)
        {
            if (gV_InvoiceLine.FocusedColumn == col_Qty)
            {
                using (FormInput formQty = new())
                {
                    if (formQty.ShowDialog(this) == DialogResult.OK)
                    {
                        if (trInvoiceHeader?.IsReturn == true)
                        {
                            var line = gV_InvoiceLine.GetRow(rowIndx) as TrInvoiceLine;
                            if (line?.RelatedLineId != null)
                            {
                                var origLines = efMethods.SelectInvoiceLineByReturnLine(line.RelatedLineId, trInvoiceHeader.ProcessCode);
                                decimal origQty = Math.Abs(origLines.Sum(x => x.QtyIn - x.QtyOut));
                                if (origLines.Any() && formQty.input > origQty)
                                {
                                    XtraMessageBox.Show(
                                        string.Format(Resources.Form_Invoice_ReturnQtyGreaterThanSale, origQty),
                                        Resources.Common_Attention,
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);
                                    return;
                                }
                            }

                            gV_InvoiceLine.SetRowCellValue(
                                rowIndx,
                                nameof(TrInvoiceLine.QtyOut),
                                -formQty.input);
                        }
                        else
                        {
                            gV_InvoiceLine.SetRowCellValue(
                                rowIndx,
                                nameof(TrInvoiceLine.QtyOut),
                                formQty.input);
                        }

                        gV_InvoiceLine.RefreshData(); // footer yenilensin deye
                        SaveInvoice();
                    }
                }
            }

            if (gV_InvoiceLine.FocusedColumn == col_Price)
            {
                if (!efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "ChangePriceRS"))
                    return;

                using (FormInput formQty = new())
                {
                    if (formQty.ShowDialog(this) == DialogResult.OK)
                    {
                        gV_InvoiceLine.SetRowCellValue(
                            rowIndx,
                            nameof(TrInvoiceLine.Price),
                            formQty.input);

                        gV_InvoiceLine.RefreshData(); // footer yenilensin deye
                        SaveInvoice();
                    }
                }
            }
        }

        private async void btn_Print_Click(object sender, EventArgs e)
        {
            if (trInvoiceHeader is null || trInvoiceHeader.InvoiceHeaderId == Guid.Empty)
            {
                XtraMessageBox.Show(
                    Resources.Form_RetailSale_NoInvoiceToPrint,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            string printerName = GetPrinterName(trInvoiceHeader?.DcTerminal?.PrinterName ?? efMethods.SelectEntityById<DcTerminal>(Settings.Default.TerminalId)?.PrinterName);
            await PrintFast(printerName, trInvoiceHeader.InvoiceHeaderId);
        }

        private async Task PrintFast(string printerName, Guid invoiceHeaderId)
        {
            if (_isPrintInProgress)
                return;

            if (invoiceHeaderId == Guid.Empty)
            {
                XtraMessageBox.Show(
                    Resources.Form_RetailSale_NoInvoiceToPrint,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            _isPrintInProgress = true;
            btn_Print.Enabled = false;

            try
            {
                printerName = MessageToastService.ResolvePrinterName(printerName);

                await Task.Run(() => GetPrint(invoiceHeaderId, printerName));

                if (this.IsHandleCreated)
                    this.BeginInvoke(new Action(() => ShowPrintCount(invoiceHeaderId)));

                MessageToastService.ShowPrintSuccess(this.ParentForm, printerName, alertControl1);
            }
            catch (Exception ex)
            {
                MessageToastService.ShowPrintFailed(this.ParentForm, printerName, ex.Message, alertControl1);
            }
            finally
            {
                _isPrintInProgress = false;

                if (!IsDisposed)
                    btn_Print.Enabled = true;
            }
        }

        private void ShowPrintCount(Guid invoiceHeaderId)
        {
            if (trInvoiceHeader?.InvoiceHeaderId != invoiceHeaderId)
                return;

            int printCount = efMethods
                .SelectEntityById<TrInvoiceHeader>(invoiceHeaderId)
                .PrintCount;

            txt_PrintCount.Text = printCount.ToString();
        }

        private void GetPrint(Guid invoiceHeaderId, string printerName)
        {
            XtraReport? report = GetInvoiceReport(invoiceHeaderId, "Report_Embedded_InvoiceReport.repx");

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

        private XtraReport? GetInvoiceReport(Guid invoiceHeaderId, string fileName)
        {
            DsMethods dsMethods = new();
            SqlQuery sqlQuerySale = dsMethods.SelectInvoice(invoiceHeaderId);
            return reportClass.GetReport("invoice", fileName, new SqlQuery[] { sqlQuerySale });
        }

        private static string GetPrinterName(string? printerName)
        {
            if (!string.IsNullOrWhiteSpace(printerName)
                && PrinterSettings.InstalledPrinters
                    .Cast<string>()
                    .Any(installedPrinter => string.Equals(installedPrinter, printerName, StringComparison.OrdinalIgnoreCase)))
            {
                return printerName;
            }

            return new PrinterSettings().PrinterName;
        }

        private void btn_PrintPrevieww_Click(object sender, EventArgs e)
        {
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

        private void ShowZetPreview()
        {
            DcReport dcReport = efMethods.SelectReportByName("ZET");

            if (dcReport is null)
                return;

            if (!efMethods.CurrAccHasClaims(Authorization.CurrAccCode, dcReport.ReportId.ToString()))
            {
                XtraMessageBox.Show(
                    Resources.Common_NoPermission,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            foreach (var item in dcReport.DcReportVariables.Where(x => x.ReportId == dcReport.ReportId))
            {
                if (item.VariableProperty == "StartDate")
                {
                    item.VariableValue = DateTime.Now.ToString("yyyy-MM-dd");
                }
                else if (item.VariableProperty == "EndDate")
                {
                    item.VariableValue = DateTime.Now.ToString("yyyy-MM-dd");
                }
            }

            reportClass.ShowReport(dcReport, "");
        }

        private void btn_ReportZ_Click(object sender, EventArgs e)
        {
            ShowZetPreview();
        }

        private void btn_SalesPerson_Click(object sender, EventArgs e)
        {
            if (rowIndx >= 0)
            {
                string salesPerson = gV_InvoiceLine
                    .GetRowCellValue(rowIndx, nameof(TrInvoiceLine.SalesPersonCode))
                    ?.ToString();

                using (FormCurrAccList form = new(new byte[] { 3 }, false, salesPerson, new byte[] { 1 }))
                {
                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        gV_InvoiceLine.SetRowCellValue(
                            rowIndx,
                            nameof(TrInvoiceLine.SalesPersonCode),
                            form.dcCurrAcc.CurrAccCode);

                        gV_InvoiceLine.RefreshData(); // footer yenilensin deye
                        gV_InvoiceLine.MoveLast();

                        SaveInvoice();
                    }
                }
            }
            else
            {
                XtraMessageBox.Show(
                    Resources.Form_RetailSale_SelectProduct,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void gV_InvoiceLine_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            rowIndx = gV_InvoiceLine.FocusedRowHandle;
        }

        private void TxtEdit_Barcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true; // Prevent further processing if needed
                OnEnterKeyPressed();
            }
        }

        protected virtual void OnEnterKeyPressed()
        {
            if (string.IsNullOrWhiteSpace(txtEdit_Barcode.EditValue?.ToString()))
                return;

            string input = txtEdit_Barcode.EditValue.ToString().Trim();

            bool useProductCode = POSFindProductByContainsId(1);
            bool useBarCode = POSFindProductByContainsId(2);

            DcProduct dcProductByProductCode = null;
            DcProduct dcProductByBarcode = null;
            DcProduct dcProductByScale = null;

            decimal qty = 0;

            if (useBarCode)
            {
                dcProductByBarcode = efMethods.SelectProductByBarcode(input);
            }

            if (useProductCode)
            {
                dcProductByProductCode = efMethods.SelectProduct(input, new byte[] { 1 });

                if (dcProductByProductCode is null)
                    dcProductByProductCode = efMethods.SelectProduct("P-" + input, new byte[] { 1 });
            }

            if (Settings.Default.AppSetting.UseScales && input.Length == 13 && input.All(char.IsDigit))
            {
                int productId = int.Parse(input.Substring(1, 6));
                dcProductByScale = efMethods.SelectProductById(productId);
            }

            DcProduct selectedProduct = null;
            if (dcProductByBarcode != null)
            {
                selectedProduct = dcProductByBarcode;
                qty = dcProductByBarcode.TrProductBarcodes.FirstOrDefault().Qty;
            }
            else if (dcProductByScale != null)
            {
                selectedProduct = dcProductByScale;
                qty = int.Parse(input.Substring(7, 6)) / 10000m; // 2 000003 02.0000
            }
            else if (dcProductByProductCode != null)
            {
                selectedProduct = dcProductByProductCode;
                qty = 1;
            }

            if (dcProductByBarcode != null && dcProductByScale != null)
            {
                using FormProductList formProductList = new(
                    new byte[] { 1 },
                    false,
                    new[] { dcProductByBarcode.ProductCode, dcProductByScale.ProductCode });

                if (formProductList.ShowDialog(this) == DialogResult.OK)
                {
                    selectedProduct = formProductList.dcProduct;

                    if (selectedProduct?.ProductCode == dcProductByBarcode.ProductCode)
                        qty = dcProductByBarcode.TrProductBarcodes.FirstOrDefault().Qty;
                    else if (selectedProduct?.ProductCode == dcProductByScale.ProductCode)
                        qty = int.Parse(input.Substring(7, 6)) / 10000m; // 2 000003 02.0000
                }
            }

            if (selectedProduct != null)
            {
                if (selectedProduct?.ProductTypeCode == 3) // product is not service product
                    return;

                string? salesmanCode = null;

                if (Settings.Default.AppSetting.POSShowSalesmanCodeDialog)
                    salesmanCode = InputSalesMan();

                string wareHouseCode = efMethods.SelectWarehouseByStore(Authorization.StoreCode);

                bool permitNegativeStock = efMethods
                    .SelectEntityById<DcWarehouse>(wareHouseCode)
                    .PermitNegativeStock;

                decimal? balance = CalcProductBalance(selectedProduct, wareHouseCode);

                if (permitNegativeStock)
                    balance = null;

                if (Settings.Default.AppSetting.POSShowQuantityDialog && dcProductByScale == null)
                    using (FormInput formQty = new(qty, balance))
                    {
                        if (formQty.ShowDialog(this) == DialogResult.OK)
                            qty = formQty.input;
                        else
                            return;
                    }
                else if (trInvoiceHeader?.IsReturn != true && !permitNegativeStock)
                    if (balance <= 0m)
                    {
                        XtraMessageBox.Show(
                            Resources.Form_RetailSale_NoStock,
                            Resources.Common_Attention,
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                if (!TryMergeSameProduct(selectedProduct, qty, salesmanCode))
                {
                    AddNewRow(selectedProduct, qty, salesmanCode);
                }

                SaveInvoice();
                txtEdit_Barcode.EditValue = string.Empty;
            }
            else
            {
                XtraMessageBox.Show(
                    Resources.Form_RetailSale_BarcodeNotFound,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            ActiveControl = txtEdit_Barcode;
        }

        private string? InputSalesMan()
        {
            string identityCardNum = Interaction.InputBox(
                Properties.Resources.Salesperson_EnterCode,
                Properties.Resources.Salesperson_Title,
                ""
            );

            if (string.IsNullOrEmpty(identityCardNum))
                return null;

            DcCurrAcc dcCurrAcc = efMethods.SelectSalesManByIdentityCard(identityCardNum);
            if (dcCurrAcc is not null)
                return dcCurrAcc.CurrAccCode;
            else
            {
                XtraMessageBox.Show(
                    Resources.Form_RetailSale_SalesPersonNotExists,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return null;
            }
        }

        private bool POSFindProductByContainsId(int id)
        {
            var text = POSFindProductByCheckedComboBoxEdit.EditValue?.ToString() ?? "";
            var set = text.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                          .Select(x => x.Trim())
                          .ToHashSet(StringComparer.OrdinalIgnoreCase);

            return set.Contains(id.ToString());
        }

        private void GV_InvoiceLine_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            if (e.Column == colProductCode)
            {
                var row = gV_InvoiceLine.GetRow(e.RowHandle) as TrInvoiceLine;

                if (row != null)
                {
                    row.DcProduct = dbContext.DcProducts.FirstOrDefault(
                        x => x.ProductCode == row.ProductCode);
                }
            }
        }

        /// <summary>Satıcı bonusunu sinxronlaşdırır; xəta satışı bloklamır, yalnız xəbərdarlıq göstərilir.</summary>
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

        /// <summary>Çek ləğv edilməzdən əvvəl ona aid satıcı bonuslarını mənfi sətirlərlə ləğv edir.</summary>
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

            if (!_lockService.IsLockOwnedByMe("Invoice", trInvoiceHeader.InvoiceHeaderId,
                Authorization.CurrAccCode, _appInstanceId, _formInstanceId))
            {
                XtraMessageBox.Show(
                    Resources.Message_DocumentLockOwnershipLost,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                _isClosingByLockEvent = true;
                ClearControlsAddNew();
                return false;
            }

            dbContext.SaveChanges(Authorization.CurrAccCode); // 1) SyncInvoiceEarn əvvəl invoice/lines otursun

            trInvoiceHeader = trInvoiceHeadersBindingSource.Current as TrInvoiceHeader;
            Tag = trInvoiceHeader?.DocumentNumber;


            // 3. loyalty dəyişikliklərini saxla
            dbContext.SaveChanges(Authorization.CurrAccCode);

            if (trInvoiceHeader != null)
                loyaltyService.SyncInvoiceEarn(trInvoiceHeader);

            UpdateLoyaltyEarned(trInvoiceHeader?.InvoiceHeaderId);

            if (IsCampaignEnabled && trInvoiceHeader?.IsReturn != true)
            {
                RecalcCampaignsIfNeeded();
                AutoApplyCampaignsIfConfigured();
            }

            return true;
        }


        private void Btn_NewInvoice_Click(object sender, EventArgs e)
        {
            Guid completedInvoiceId = trInvoiceHeader?.InvoiceHeaderId ?? Guid.Empty;
            efMethods.UpdateInvoiceIsCompleted(trInvoiceHeader.InvoiceHeaderId);

            if (completedInvoiceId != Guid.Empty)
                SyncSalesBonusSafe(completedInvoiceId);

            if (gV_InvoiceLine.DataRowCount > 0 && Settings.Default.AppSetting?.AutoPrint == true && completedInvoiceId != Guid.Empty)
            {
                string printerName = GetPrinterName(trInvoiceHeader?.DcTerminal?.PrinterName ?? efMethods.SelectEntityById<DcTerminal>(Settings.Default.TerminalId)?.PrinterName);
                _ = PrintFast(printerName, completedInvoiceId);
            }

            ClearControlsAddNew();
        }

        private void Btn_AddBasket_Click(object sender, EventArgs e)
        {
            ClearControlsAddNew();
        }

        private async void btn_UncomplatedInvoices_Click(object sender, EventArgs e)
        {
            using FormInvoiceHeaderList form = new("RS", false);

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                if (form.trInvoiceHeader?.IsReturn == true && !efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "RetailSaleReturn"))
                {
                    XtraMessageBox.Show(
                        Resources.Common_NoPermission,
                        Resources.Common_Attention,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (TryAcquireInvoiceLockForEdit(form.trInvoiceHeader.InvoiceHeaderId))
                {
                    if (trInvoiceHeader is not null && trInvoiceHeader.InvoiceHeaderId != Guid.Empty && trInvoiceHeader.InvoiceHeaderId != form.trInvoiceHeader.InvoiceHeaderId)
                    {
                        _lockService.ReleaseLock(
                            "Invoice",
                            trInvoiceHeader.InvoiceHeaderId,
                            Authorization.CurrAccCode,
                            Environment.MachineName,
                            _appInstanceId,
                            _formInstanceId);
                    }

                    trInvoiceHeader = form.trInvoiceHeader;
                    invoiceHeaderId = trInvoiceHeader.InvoiceHeaderId;

                    await LoadInvoiceAsync(trInvoiceHeader.InvoiceHeaderId);

                    CalcPaidAmount();
                }
            }
        }

        private void UpdateLoyaltyEarned(Guid? invoiceId)
        {
            if (LCI_LoyaltyEarn.Visibility == LayoutVisibility.Always)
                txt_LoyaltyEarned.EditValue = invoiceId.HasValue ? loyaltyService.GetInvoiceEarnAmount(invoiceId.Value) : 0m;
        }

        private void CalcPaidAmount()
        {
            if (trInvoiceHeader == null)
                return;

            decimal cashSum = efMethods.SelectPaymentLinesCashSumByInvoice(
                trInvoiceHeader.InvoiceHeaderId,
                trInvoiceHeader.CurrAccCode);

            decimal cashlessSum = efMethods.SelectPaymentLinesCashlessSumByInvoice(
                trInvoiceHeader.InvoiceHeaderId,
                trInvoiceHeader.CurrAccCode);

            decimal totalSum = efMethods.SelectPaymentLinesSumByInvoice(
                trInvoiceHeader.InvoiceHeaderId,
                trInvoiceHeader.CurrAccCode);

            if (trInvoiceHeader.IsReturn)
            {
                cashSum = Math.Abs(cashSum);
                cashlessSum = Math.Abs(cashlessSum);
                totalSum = Math.Abs(totalSum);
            }

            lbl_InvoicePaidCashSum.Text =
                Math.Round(cashSum, 2).ToString() + " " + Settings.Default.AppSetting.LocalCurrencyCode;

            lbl_InvoicePaidCashlessSum.Text =
                Math.Round(cashlessSum, 2).ToString() + " " + Settings.Default.AppSetting.LocalCurrencyCode;

            lbl_InvoicePaidTotalSum.Text =
                Math.Round(totalSum, 2).ToString() + " " + Settings.Default.AppSetting.LocalCurrencyCode;
        }


        private void POSFindProductByCheckedComboBoxEdit_EditValueChanged(object sender, EventArgs e)
        {
            //Settings.Default.AppSetting.POSFindProductBy = POSFindProductByCheckedComboBoxEdit.EditValue?.ToString()?.Trim() ?? "";

            //efMethods.UpdateAppSettingPOSFindProductBy(Settings.Default.AppSetting.POSFindProductBy);
        }

        private void GV_InvoiceLine_CustomDrawRowIndicator(object sender, RowIndicatorCustomDrawEventArgs e)
        {
            if (!e.Info.IsRowIndicator) return;

            // data rows only (group rows are < 0)
            if (e.RowHandle >= 0)
                e.Info.DisplayText = (e.RowHandle + 1).ToString();

            // optional: header indicator text
            // else e.Info.DisplayText = "#";
        }


        private void Btn_LoyaltyCard_Click(object sender, EventArgs e)
        {
            if (trInvoiceHeader?.IsReturn == true)
            {
                XtraMessageBox.Show(
                    Resources.Form_RetailSale_CannotChangeCustomerForReturn,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!CanEarnBonus)
            {
                XtraMessageBox.Show(
                    Resources.Common_NoPermission,
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string bonusCardNum = Interaction.InputBox(
                Properties.Resources.BonusCard_EnterNum,
                Properties.Resources.BonusCard_Title,
                ""
            );

            if (string.IsNullOrEmpty(bonusCardNum))
                return;

            DcLoyaltyCard loyaltyCard = efMethods.SelectLoyalityCard(bonusCardNum);

            if (loyaltyCard is null)
            {
                XtraMessageBox.Show(Properties.Resources.BonusCard_NotFound, Properties.Resources.Common_Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            loyaltyService.AttachCard(trInvoiceHeader, loyaltyCard);

            SaveInvoice();
            LoadCurrAcc();
        }

        #region DocumentLock

        private bool TryAcquireInvoiceLockForEdit(Guid targetInvoiceHeaderId)
        {
            var res = _lockService.TryAcquireLock(
                documentType: "Invoice",
                documentId: targetInvoiceHeaderId,
                userId: Authorization.CurrAccCode,
                machineName: Environment.MachineName,
                appInstanceId: _appInstanceId,
                formInstanceId: _formInstanceId,
                clientProcessId: _pid,
                timeout: TimeSpan.FromMinutes(10),
                reason: "Edit invoice (POS)");

            if (!res.Acquired)
            {
                if (res.LockedBy == Authorization.CurrAccCode &&
                    res.AppInstanceId == _appInstanceId)
                {
                    if (TryActivateOpenInvoiceWindow(targetInvoiceHeaderId))
                        return false;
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
                            documentId: targetInvoiceHeaderId,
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
                    string.Format(Properties.Resources.Form_Invoice_LockedQuestion,
                        res.LockedByName, res.MachineName, res.LockedAtUtc, res.LastHeartbeatAtUtc),
                    Properties.Resources.Form_Invoice_LockedCaption,
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (closeAnswer == DialogResult.Yes)
                {
                    _lockService.RequestOwnerToClose(
                        documentType: "Invoice",
                        documentId: targetInvoiceHeaderId,
                        requestedByUserId: Authorization.CurrAccCode,
                        note: "Another user wants to edit this invoice.");
                }

                return false;
            }

            StartLockHeartbeat();
            return true;
        }

        private bool TryActivateOpenInvoiceWindow(Guid targetInvoiceHeaderId)
        {
            FormERP? formERP = Application.OpenForms["FormERP"] as FormERP;
            if (formERP == null)
                return false;

            foreach (Form child in formERP.MdiChildren)
            {
                if (child is FormInvoice frm &&
                    frm.trInvoiceHeader?.InvoiceHeaderId == targetInvoiceHeaderId)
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

        private void StartLockHeartbeat()
        {
            _lockHeartbeatTimer?.Stop();
            _lockHeartbeatTimer?.Dispose();

            _lockHeartbeatTimer = new System.Windows.Forms.Timer { Interval = 30_000 };
            _lockHeartbeatTimer.Tick += (_, __) =>
            {
                try
                {
                    if (trInvoiceHeader == null || trInvoiceHeader.InvoiceHeaderId == Guid.Empty)
                        return;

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
                                    ClearControlsAddNew();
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

                        ClearControlsAddNew();
                    }));
                }
                catch
                {
                    // log
                }
            };

            _lockHeartbeatTimer.Start();
        }

        private void UcRetailSale_Disposed(object? sender, EventArgs e)
        {
            _lockHeartbeatTimer?.Stop();
            _lockHeartbeatTimer?.Dispose();
            _lockHeartbeatTimer = null;

            try
            {
                if (trInvoiceHeader is not null && trInvoiceHeader.InvoiceHeaderId != Guid.Empty)
                {
                    _lockService.ReleaseLock(
                        "Invoice",
                        trInvoiceHeader.InvoiceHeaderId,
                        Authorization.CurrAccCode,
                        Environment.MachineName,
                        _appInstanceId,
                        _formInstanceId);
                }
            }
            catch
            {
                // log
            }
        }

        #endregion
    }
}
