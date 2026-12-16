using DevExpress.Utils.Animation;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout.Utils;
using Foxoft.AppCode;
using Foxoft.AppCode.Service;
using Foxoft.Models;
using Foxoft.Properties;
using System.ComponentModel;

namespace Foxoft
{
    public partial class FormPayment : XtraForm
    {
        private Guid PaymentHeaderId;

        private readonly TrPaymentHeader trPaymentHeader = new();
        private TrInvoiceHeader trInvoiceHeader { get; set; }

        private readonly TrPaymentLine trPaymentLineCash = new();
        private readonly TrPaymentLine trPaymentLineCashless = new();
        private readonly TrPaymentLine trPaymentLineBonus = new();
        private readonly TrPaymentLine trPaymentLineCommission = new();

        private DcPaymentMethod dcPaymentMethod = new();
        private readonly EfMethods efMethods = new();

        private decimal availableBonus = 0m;
        private decimal expectedPayLoc = 0m;
        private decimal _displayDueLoc;

        private const decimal PayTolerance = 0.01m;
        private bool isNegativ = false;

        private readonly subContext _db = new();
        private readonly LoyaltyService _loyalty;
        private readonly BarcodeInputInterceptor _barcodeInterceptor = new();

        private readonly List<int>? _allowedPaymentMethodIds;
        private List<PaymentType>? _allowedPaymentTypes;
        private readonly bool _canUseBonus;
        private bool _paymentLoaded;

        public FormPayment()
        {
            InitializeComponent();

            _loyalty = new LoyaltyService(_db);
            _canUseBonus = Settings.Default.AppSetting?.UseLoyalty == true
                && efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "BonusPayment");

            Name = "PaymentDetail";
            AcceptButton = btn_Ok;
            CancelButton = btn_Cancel;

            InitLookups();
        }

        public FormPayment(PaymentType paymentType, decimal pay, TrInvoiceHeader invoiceHeader, IEnumerable<int>? allowedPaymentMethodIds = null)
            : this()
        {
            _allowedPaymentMethodIds = allowedPaymentMethodIds?.Distinct().ToList();

            trInvoiceHeader = invoiceHeader;
            expectedPayLoc = Math.Abs(pay);

            if (_canUseBonus && HasInvoice() && trInvoiceHeader.LoyaltyCardId.HasValue)
                availableBonus = efMethods.SelectLoyaltyBalanceExceptInvoice(trInvoiceHeader.LoyaltyCardId, trInvoiceHeader.InvoiceHeaderId);

            PaymentDefaults(invoiceHeader);

            isNegativ = (bool)CustomExtensions.DirectionIsIn(invoiceHeader.ProcessCode, invoiceHeader.IsReturn);

            ApplyInitialPayments(paymentType, pay);
        }

        public FormPayment(PaymentType paymentType, decimal pay, TrInvoiceHeader invoiceHeader, bool isInstallmentPayment, IEnumerable<int>? allowedPaymentMethodIds = null)
            : this(paymentType, pay, invoiceHeader, allowedPaymentMethodIds)
        {
            if (isInstallmentPayment)
                trPaymentHeader.PaymentKindId = PaymentKind.Installment;
        }

        private void InitLookups()
        {
            LUE_PaymentPlan.Properties.ValueMember = nameof(DcPaymentPlan.PaymentPlanCode);
            LUE_PaymentPlan.Properties.DisplayMember = nameof(DcPaymentPlan.PaymentPlanDesc);
            LUE_PaymentPlan.Properties.Columns.AddRange(new LookUpColumnInfo[]
            {
                new LookUpColumnInfo(nameof(DcPaymentPlan.PaymentPlanCode), ReflectionExt.GetDisplayName<DcPaymentPlan>(x => x.PaymentPlanCode)),
                new LookUpColumnInfo(nameof(DcPaymentPlan.PaymentPlanDesc), ReflectionExt.GetDisplayName<DcPaymentPlan>(x => x.PaymentPlanDesc)),
                new LookUpColumnInfo(nameof(DcPaymentPlan.DurationInMonths), ReflectionExt.GetDisplayName<DcPaymentPlan>(x => x.DurationInMonths)),
                new LookUpColumnInfo(nameof(DcPaymentPlan.CommissionRate), ReflectionExt.GetDisplayName<DcPaymentPlan>(x => x.CommissionRate)),
            });
        }

        private void ApplyAllowedPaymentTypeState()
        {
            bool onlyCash = _allowedPaymentTypes?.Count == 1 && _allowedPaymentTypes.Contains(PaymentType.Cash);
            bool onlyCashless = _allowedPaymentTypes?.Count == 1 && _allowedPaymentTypes.Contains(PaymentType.Cashless);
            bool onlyBonus = _allowedPaymentTypes.Contains(PaymentType.Bonus);

            if (onlyBonus && !_canUseBonus)
            {
                onlyBonus = false;
                onlyCash = true;
            }

            lCG_CustomerBonus.Visibility = _canUseBonus ? LayoutVisibility.Always : LayoutVisibility.Never;
            lCG_CustomerBonus.Enabled = _canUseBonus && !onlyCash && !onlyCashless;

            if (onlyCash)
            {
                txtEdit_Cashless.EditValue = 0m;
                trPaymentLineCashless.Payment = 0m;

                txt_CashlessCommission.EditValue = 0m;
                trPaymentLineCommission.Payment = 0m;

                lUE_PaymentMethod.EditValue = null;
                lUE_PaymentMethod.Properties.DataSource = null;

                LUE_PaymentPlan.EditValue = null;
                btnEdit_BankAccout.EditValue = null;

                lCG_Cashless.Enabled = false;
                lCG_Cash.Enabled = true;
            }
            else if (onlyCashless)
            {
                txtEdit_Cash.EditValue = 0m;
                trPaymentLineCash.Payment = 0m;
                btnEdit_CashRegister.EditValue = null;
                trPaymentLineCash.CashRegisterCode = null;

                lCG_Cash.Enabled = false;
                lCG_Cashless.Enabled = true;
            }
            else if (onlyBonus)
            {
                lCG_Cash.Enabled = false;
                lCG_Cashless.Enabled = false;
            }
            else
            {
                lCG_Cash.Enabled = true;
                lCG_Cashless.Enabled = true;
            }
        }

        private bool HasInvoice()
            => trInvoiceHeader != null && trInvoiceHeader.InvoiceHeaderId != Guid.Empty;

        private void ApplyInitialPayments(PaymentType paymentType, decimal pay)
        {
            var absPay = Math.Abs(pay);

            switch (paymentType)
            {
                case PaymentType.Cash:
                case PaymentType.Bonus when !_canUseBonus:
                    trPaymentLineCash.Payment = absPay;
                    break;

                case PaymentType.Cashless:
                    trPaymentLineCashless.Payment = absPay;
                    break;

                case PaymentType.Bonus:
                    var bonusToUse = Math.Min(absPay, availableBonus);
                    var remaining = absPay - bonusToUse;
                    trPaymentLineBonus.Payment = bonusToUse;
                    trPaymentLineCash.Payment = remaining;
                    break;
            }
        }

        private void PaymentDefaults(TrInvoiceHeader header)
        {
            PaymentHeaderId = Guid.NewGuid();

            string storeCode = Authorization.StoreCode;
            string officeCode = Authorization.OfficeCode;

            trPaymentHeader.PaymentHeaderId = PaymentHeaderId;
            trPaymentHeader.CurrAccCode = header?.CurrAccCode;
            trPaymentHeader.CreatedUserName = Authorization.CurrAccCode;
            trPaymentHeader.OfficeCode = officeCode;
            trPaymentHeader.StoreCode = storeCode;
            trPaymentHeader.ProcessCode = "PA";
            trPaymentHeader.DocumentDate = header?.DocumentDate ?? DateTime.Today;
            trPaymentHeader.DocumentTime = header?.DocumentTime ?? DateTime.Now.TimeOfDay;
            trPaymentHeader.TerminalId = Settings.Default.TerminalId;

            if (HasInvoice())
            {
                trPaymentHeader.InvoiceHeaderId = header.InvoiceHeaderId;
                trPaymentHeader.PaymentKindId = PaymentKind.Invoice;
            }
            else
            {
                trPaymentHeader.PaymentKindId = PaymentKind.Payment;
            }

            trPaymentHeader.OperationDate = DateTime.Now;
            trPaymentHeader.IsMainTF = true;

            InitLineDefaults(trPaymentLineCash, PaymentType.Cash, 1);
            InitLineDefaults(trPaymentLineCashless, PaymentType.Cashless, 3);
            InitLineDefaults(trPaymentLineBonus, PaymentType.Bonus, 1);

            trPaymentLineCommission.PaymentHeaderId = PaymentHeaderId;
            trPaymentLineCommission.PaymentLineId = Guid.NewGuid();
            trPaymentLineCommission.PaymentTypeCode = PaymentType.Commission;
            trPaymentLineCommission.PaymentMethodId = 3;
            trPaymentLineCommission.CreatedUserName = Authorization.CurrAccCode;

            string? terminalCashReg = efMethods.SelectCashRegisterByTerminal(Settings.Default.TerminalId, PaymentType.Cash)
                                      ?? efMethods.SelectCashRegisterByTerminal(Settings.Default.TerminalId);

            string? cashReg = terminalCashReg ?? efMethods.SelectDefaultCashRegister(storeCode, PaymentType.Cash);

            if (!string.IsNullOrWhiteSpace(cashReg))
                trPaymentLineCash.CashRegisterCode = cashReg;

            var bankAccount = efMethods.SelectDefaultCashRegister(storeCode, PaymentType.Cashless);
            if (!string.IsNullOrWhiteSpace(bankAccount))
                trPaymentLineCashless.CashRegisterCode = bankAccount;
        }

        private void InitLineDefaults(TrPaymentLine line, PaymentType type, int paymentMethodId)
        {
            line.PaymentHeaderId = PaymentHeaderId;
            line.PaymentTypeCode = type;
            line.PaymentMethodId = paymentMethodId;
            line.CurrencyCode = Settings.Default.AppSetting.LocalCurrencyCode;
            line.ExchangeRate = 1;
            line.CreatedUserName = Authorization.CurrAccCode;
        }

        private void FormPayment_Load(object sender, EventArgs e)
        {
            FillControls();
            _displayDueLoc = ResolveDueLoc();
            _paymentLoaded = true;
            UpdateOverpayment();
        }

        private void FillControls()
        {
            dateEdit_Date.EditValue = DateTime.Now.ToString("yyyy-MM-dd");

            txtEdit_Cash.EditValue = trPaymentLineCash.PaymentLoc;
            lUE_cashCurrency.EditValue = trPaymentLineCash.CurrencyCode;
            btnEdit_CashRegister.EditValue = trPaymentLineCash.CashRegisterCode;

            txtEdit_Cashless.EditValue = trPaymentLineCashless.PaymentLoc;
            lUE_CashlessCurrency.EditValue = trPaymentLineCashless.CurrencyCode;

            if (_canUseBonus)
            {
                txtEdit_LoyaltyBalance.EditValue = availableBonus;
                txtEdit_Bonus.EditValue = trPaymentLineBonus.PaymentLoc;
            }

            var currencies = efMethods.SelectEntities<DcCurrency>();
            lUE_cashCurrency.Properties.DataSource = currencies;
            lUE_CashlessCurrency.Properties.DataSource = currencies;

            if (_allowedPaymentMethodIds?.Any() != true)
                _allowedPaymentTypes = new List<PaymentType>();
            else
            {
                _allowedPaymentTypes = efMethods.SelectEntities<DcPaymentMethod>()
                    .Where(x => _allowedPaymentMethodIds.Contains(x.PaymentMethodId))
                    .Select(x => x.PaymentTypeCode)
                    .Distinct()
                    .ToList();
            }

            ApplyAllowedPaymentTypeState();

            if (!(_allowedPaymentTypes?.Count == 1 && _allowedPaymentTypes.Contains(PaymentType.Cash)))
            {
                List<DcPaymentMethod> paymentMethods = efMethods.SelectPaymentMethodsByPaymentTypes(new[] { PaymentType.Cashless });

                if (_allowedPaymentMethodIds?.Any() == true)
                    paymentMethods = paymentMethods
                        .Where(x => _allowedPaymentMethodIds.Contains(x.PaymentMethodId))
                        .ToList();

                lUE_PaymentMethod.Properties.DataSource = paymentMethods;
                lUE_PaymentMethod.EditValue = paymentMethods.FirstOrDefault(x => x.IsDefault)?.PaymentMethodId;
            }
        }

        private void dateEdit_Date_EditValueChanged(object sender, EventArgs e)
        {
            if (dateEdit_Date.EditValue is DateTime dt)
                trPaymentHeader.OperationDate = dt;
        }

        private static decimal TryGetDecimal(object value)
            => value == null ? 0m : decimal.TryParse(value.ToString(), out var d) ? d : 0m;

        private void txtEdit_Cash_EditValueChanged(object sender, EventArgs e)
        {
            trPaymentLineCash.Payment = TryGetDecimal(txtEdit_Cash.EditValue);
            txtEdit_Cash.DoValidate();
            UpdateOverpayment();
        }

        private void txtEdit_Cash_Validating(object sender, CancelEventArgs e)
        {
            if (trPaymentLineCash.Payment < 0)
                e.Cancel = true;
        }

        private void textEditCash_InvalidValue(object sender, InvalidValueExceptionEventArgs e)
        {
            e.ExceptionMode = ExceptionMode.DisplayError;
            e.WindowCaption = Resources.Common_Attention;
            e.ErrorText = Resources.Validation_Range_Min;
        }

        private void lUE_cashCurrency_EditValueChanged(object sender, EventArgs e)
        {
            var code = lUE_cashCurrency.EditValue?.ToString();
            if (string.IsNullOrWhiteSpace(code)) return;

            trPaymentLineCash.CurrencyCode = code;

            var rateObj = lUE_cashCurrency.GetColumnValue(nameof(DcCurrency.ExchangeRate));
            if (rateObj != null && float.TryParse(rateObj.ToString(), out var rate))
                trPaymentLineCash.ExchangeRate = rate;

            UpdateOverpayment();
        }

        private void lUE_PaymentMethod_EditValueChanged(object sender, EventArgs e)
        {
            if (lUE_PaymentMethod.EditValue == null) return;

            dcPaymentMethod = efMethods.SelectEntityById<DcPaymentMethod>(Convert.ToInt32(lUE_PaymentMethod.EditValue));
            trPaymentLineCashless.PaymentMethodId = dcPaymentMethod.PaymentMethodId;

            var isRedirected = dcPaymentMethod.IsRedirected;

            if (isRedirected)
            {
                btnEdit_BankAccout.EditValue = null;
                trPaymentLineCashless.CashRegisterCode = null;
            }
            else
            {
                var defaultCashReg = !string.IsNullOrWhiteSpace(dcPaymentMethod.DefaultCashRegCode)
                    ? efMethods.SelectCashReg(dcPaymentMethod.DefaultCashRegCode, PaymentType.Cashless)
                    : null;

                var cashReg = defaultCashReg != null && (string.IsNullOrWhiteSpace(defaultCashReg.StoreCode) || string.Equals(defaultCashReg.StoreCode, trPaymentHeader.StoreCode, StringComparison.OrdinalIgnoreCase))
                    ? dcPaymentMethod.DefaultCashRegCode
                    : efMethods.SelectDefaultCashRegister(trPaymentHeader.StoreCode, PaymentType.Cashless);

                btnEdit_BankAccout.EditValue = cashReg;
                trPaymentLineCashless.CashRegisterCode = cashReg;
            }

            var paymentPlans = efMethods.SelectPaymentPlans(dcPaymentMethod.PaymentMethodId);
            var hasPlans = paymentPlans.Count > 0;

            LUE_PaymentPlan.Properties.DataSource = paymentPlans;
            LUE_PaymentPlan.EditValue = hasPlans ? efMethods.SelectPaymentPlanDefault(dcPaymentMethod.PaymentMethodId)?.PaymentPlanCode : null;

            RecalcCashlessCommission();

            var planVisibility = hasPlans ? LayoutVisibility.Always : LayoutVisibility.Never;
            lC_Root.SetVisibilityWithAnimation(paymentTransitionManager, _paymentLoaded,
                (lCI_BankCurrAcc, isRedirected ? LayoutVisibility.Never : LayoutVisibility.Always),
                (LCI_PaymentPlan, planVisibility),
                (LCI_CashlessCommission, planVisibility));
        }

        private void paymentTransitionManager_CustomTransition(ITransition transition, CustomTransitionEventArgs e)
        {
            e.Regions = [Rectangle.FromLTRB(0, lUE_PaymentMethod.Bottom, ucNumberPad.Left, btn_Ok.Top)];
        }

        private void textEditCashless_EditValueChanged(object sender, EventArgs e)
        {
            trPaymentLineCashless.Payment = TryGetDecimal(txtEdit_Cashless.EditValue);
            txtEdit_Cashless.DoValidate();
            RecalcCashlessCommission();
            UpdateOverpayment();
        }
        private void textEditCashless_Validating(object sender, CancelEventArgs e)
        {
            if (trPaymentLineCashless.Payment < 0)
                e.Cancel = true;
        }

        private void textEditCashless_InvalidValue(object sender, InvalidValueExceptionEventArgs e) { }

        private void lUE_CashlessCurrency_EditValueChanged(object sender, EventArgs e)
        {
            var code = lUE_CashlessCurrency.EditValue?.ToString();
            if (string.IsNullOrWhiteSpace(code)) return;

            trPaymentLineCashless.CurrencyCode = code;

            var rateObj = lUE_CashlessCurrency.GetColumnValue(nameof(DcCurrency.ExchangeRate));
            if (rateObj != null && float.TryParse(rateObj.ToString(), out var rate))
                trPaymentLineCashless.ExchangeRate = rate;

            RecalcCashlessCommission();
            UpdateOverpayment();
        }

        private void btnEdit_BankAccout_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            object row = lUE_PaymentMethod.Properties.GetDataSourceRowByKeyValue(lUE_PaymentMethod.EditValue);
            if (row is not null)
            {
                SelectCashRegister(sender, PaymentType.Cashless);
            }
        }

        private void btnEdit_BankAccout_EditValueChanged(object sender, EventArgs e)
        {
            trPaymentLineCashless.CashRegisterCode = btnEdit_BankAccout.EditValue?.ToString();
        }

        private void textEditBonus_EditValueChanged(object sender, EventArgs e)
        {
            if (!_canUseBonus) return;

            trPaymentLineBonus.Payment = TryGetDecimal(txtEdit_Bonus.EditValue);
            txtEdit_Bonus.DoValidate();
            UpdateOverpayment();
        }

        private void textEditBonus_Validating(object sender, CancelEventArgs e)
        {
            if (!_canUseBonus) { e.Cancel = true; return; }
            if (trInvoiceHeader.LoyaltyCardId is null) { e.Cancel = true; return; }
            if (trPaymentLineBonus.Payment < 0) { e.Cancel = true; return; }

            if (isNegativ) return; // refund -> limit check etmirik
            if (!HasInvoice()) return;

            if (trPaymentLineBonus.Payment > availableBonus)
                e.Cancel = true;
        }

        private void textEditBonus_InvalidValue(object sender, InvalidValueExceptionEventArgs e)
        {
            e.ErrorText = "Bonus Balansı Kifayət Deyil.";
            e.ExceptionMode = ExceptionMode.DisplayError;
        }

        private void btnEdit_CashRegister_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            SelectCashRegister(sender, PaymentType.Cash);
        }

        private void SelectCashRegister(object sender, PaymentType paymentTypeCode)
        {
            ButtonEdit buttonEdit = (ButtonEdit)sender;

            using (FormCashRegisterList form = new(buttonEdit.EditValue?.ToString(), trPaymentHeader.StoreCode, paymentTypeCode))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    buttonEdit.EditValue = form.dcCurrAcc.CurrAccCode;
            }
        }

        private void btnEdit_CashRegister_EditValueChanged(object sender, EventArgs e)
        {
            trPaymentLineCash.CashRegisterCode = btnEdit_CashRegister.EditValue?.ToString();
        }

        private void btnEdit_CashRegister_Validating(object sender, CancelEventArgs e)
        {
            if (sender is not ButtonEdit editor)
                return;

            var code = editor.EditValue?.ToString();
            if (string.IsNullOrWhiteSpace(code)) return;

            PaymentType paymentTypeCode = editor == btnEdit_BankAccout ? PaymentType.Cashless : PaymentType.Cash;
            var cashReg = efMethods.SelectCashReg(code, paymentTypeCode);
            if (cashReg is null) e.Cancel = true;
            else if (paymentTypeCode == PaymentType.Cashless)
                trPaymentLineCashless.CashRegisterCode = code;
            else
                trPaymentLineCash.CashRegisterCode = code;
        }

        private void btnEdit_CashRegister_InvalidValue(object sender, InvalidValueExceptionEventArgs e)
        {
            e.ErrorText = Resources.Form_Payment_CashRegisterNotFound;
            e.ExceptionMode = ExceptionMode.DisplayError;
        }

        private void LUE_PaymentPlan_EditValueChanged(object sender, EventArgs e)
        {
            trPaymentLineCommission.LineDescription =
                LUE_PaymentPlan.GetColumnValue(nameof(DcPaymentPlan.PaymentPlanDesc))?.ToString();

            RecalcCashlessCommission();
        }

        private void txt_CashlessCommission_EditValueChanged(object sender, EventArgs e)
        {
            trPaymentLineCommission.Payment = (-1) * (decimal)txt_CashlessCommission.EditValue;
        }

        private void RecalcCashlessCommission()
        {
            if (LUE_PaymentPlan.EditValue == null)
            {
                txt_CashlessCommission.EditValue = 0m;
                trPaymentLineCommission.Payment = 0m;
                return;
            }

            var row = LUE_PaymentPlan.Properties.GetDataSourceRowByKeyValue(LUE_PaymentPlan.EditValue);
            if (row is DcPaymentPlan plan)
            {
                var commission = trPaymentLineCashless.PaymentLoc * (decimal)plan.CommissionRate / 100m;
                txt_CashlessCommission.EditValue = commission;
                trPaymentLineCommission.Payment = -commission;
            }
            else
            {
                txt_CashlessCommission.EditValue = 0m;
                trPaymentLineCommission.Payment = 0m;
            }
        }

        private void btn_Ok_Click(object sender, EventArgs e) => SavePaymentAsync();

        private decimal TotalPaidLoc()
            => trPaymentLineCash.PaymentLoc + trPaymentLineCashless.PaymentLoc + trPaymentLineBonus.PaymentLoc;

        public decimal ConfirmedPaymentLoc { get; private set; }

        private void SavePaymentAsync()
        {
            dxErrorProvider1.ClearErrors();

            if (!HasAnyPayment()) return;
            if (!ValidateCashlessRequired()) return;
            if (!ValidateUnderpayment()) return;
            if (!ApplyOverpaymentMode()) return;
            if (!HasAnyPayment()) return;

            CreateHeaderAndInsertLines();

            // Satıcı bonusu: "Müştəri ödəniş etdikdə" rejimli planlar üçün ödənilmiş hissəyə görə bonus açılır
            try
            {
                new SalesBonusService().SyncPayment(trPaymentHeader.PaymentHeaderId, Authorization.CurrAccCode);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, ex.InnerException?.Message ?? ex.Message, Resources.Entity_SalesBonusTxn, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // bonus varsa -> Redeem/Refund txn sync
            if (trPaymentLineBonus.PaymentLoc > 0 && HasInvoice() && trInvoiceHeader?.LoyaltyCardId != null)
            {
                _loyalty.SyncBonusSpend(
                   trInvoiceHeader,
                   trPaymentLineBonus,
                   isRefund: isNegativ // refund -> true
                   );

            }

            ConfirmedPaymentLoc = TotalPaidLoc();
            DialogResult = DialogResult.OK;
        }

        private bool HasAnyPayment()
        {
            return trPaymentLineCash.PaymentLoc > 0 ||
                   trPaymentLineCashless.PaymentLoc > 0 ||
                   trPaymentLineBonus.PaymentLoc > 0;
        }

        private bool ValidateCashlessRequired()
        {
            if (trPaymentLineCashless.PaymentLoc <= 0) return true;

            if (lUE_PaymentMethod.EditValue == null)
            {
                dxErrorProvider1.SetError(lUE_PaymentMethod, Resources.Validation_Required);
                return false;
            }

            var plans = (List<DcPaymentPlan>)LUE_PaymentPlan.Properties.DataSource;
            if (plans?.Count > 0 && LUE_PaymentPlan.EditValue == null)
            {
                dxErrorProvider1.SetError(LUE_PaymentPlan, Resources.Validation_Required);
                return false;
            }

            return true;
        }

        private bool ValidateUnderpayment()
        {
            if (expectedPayLoc <= 0) return true;

            var total = TotalPaidLoc();

            if ((total + PayTolerance) < expectedPayLoc)
            {
                if (HasInvoice() && !string.IsNullOrWhiteSpace(trPaymentHeader.CurrAccCode))
                {
                    DcCurrAcc curr = efMethods.SelectCurrAcc(trPaymentHeader.CurrAccCode);
                    if (curr != null && curr.CreditLimit > 0)
                    {
                        decimal balanceBefore = efMethods.SelectCurrAccBalance(
                            curr.CurrAccCode,
                            trPaymentHeader.OperationDate.Add(trPaymentHeader.OperationTime),
                            trPaymentHeader.InvoiceHeaderId);
                        decimal dueLoc = ResolveDueLoc();
                        decimal projectedBalance = balanceBefore - dueLoc + total;
                        if (projectedBalance < -curr.CreditLimit)
                        {
                            XtraMessageBox.Show(
                                this,
                                Resources.Form_Invoice_CreditLimitExceeded,
                                Resources.Common_Attention,
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            return false;
                        }
                    }
                }

                bool currAccHasClaims = efMethods.CurrAccHasClaims(
                    Authorization.CurrAccCode,
                    "AllowUnderPayment");

                if (currAccHasClaims) return true;

                var missing = expectedPayLoc - total;

                XtraMessageBox.Show(
                    this,
                    $"Ödənişlərin cəmi gözləniləndən azdır.\r\n" +
                    $"Gözlənilən: {expectedPayLoc:n2}\r\n" +
                    $"Daxil edilən: {total:n2}\r\n" +
                    $"Çatışmır: {missing:n2}",
                    Resources.Common_Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            return true;
        }

        private void CreateHeaderAndInsertLines()
        {
            trPaymentHeader.DocumentNumber = efMethods.GetNextDocNum(true, "PA", nameof(TrPaymentHeader.DocumentNumber), "TrPaymentHeaders", 6);
            trPaymentHeader.Description = TxtEdit_Description.EditValue?.ToString();

            efMethods.InsertEntity(trPaymentHeader);

            if (trPaymentLineCash.PaymentLoc > 0)
            {
                trPaymentLineCash.PaymentLineId = Guid.NewGuid();
                trPaymentLineCash.Payment = isNegativ ? -trPaymentLineCash.Payment : trPaymentLineCash.Payment;
                efMethods.InsertEntity(trPaymentLineCash);
            }

            if (trPaymentLineCashless.PaymentLoc > 0)
            {
                InsertCashlessFlow();
            }

            if (trPaymentLineBonus.PaymentLoc > 0)
            {
                trPaymentLineBonus.PaymentLineId = Guid.NewGuid();
                trPaymentLineBonus.Payment = isNegativ ? -trPaymentLineBonus.Payment : trPaymentLineBonus.Payment;

                efMethods.InsertEntity(trPaymentLineBonus);
            }
        }

        private void InsertCashlessFlow()
        {
            trPaymentLineCashless.PaymentLineId = Guid.NewGuid();
            trPaymentLineCashless.Payment = isNegativ ? -trPaymentLineCashless.Payment : trPaymentLineCashless.Payment;

            if (dcPaymentMethod.IsRedirected)
                trPaymentLineCashless.CashRegisterCode = null;

            efMethods.InsertEntity(trPaymentLineCashless);

            var hasCommission = TryGetDecimal(txt_CashlessCommission.EditValue) > 0m;

            if (!dcPaymentMethod.IsRedirected)
            {
                if (hasCommission) efMethods.InsertEntity(trPaymentLineCommission);
                return;
            }

            // redirected
            var redirectedHeader = new TrPaymentHeader
            {
                PaymentHeaderId = Guid.NewGuid(),
                DocumentNumber = efMethods.GetNextDocNum(true, "PA", nameof(TrPaymentHeader.DocumentNumber), "TrPaymentHeaders", 6),
                CurrAccCode = dcPaymentMethod.RedirectedCurrAccCode?.ToString(),
                PaymentKindId = PaymentKind.Payment,
                CreatedUserName = Authorization.CurrAccCode,
                OfficeCode = trPaymentHeader.OfficeCode,
                StoreCode = trPaymentHeader.StoreCode,
                ProcessCode = "PA",
                DocumentDate = trInvoiceHeader.DocumentDate,
                DocumentTime = trInvoiceHeader.DocumentTime,
                InvoiceHeaderId = trInvoiceHeader.InvoiceHeaderId,
                OperationDate = DateTime.Now,
                IsMainTF = true,
                TerminalId = Settings.Default.TerminalId,
            };
            efMethods.InsertEntity(redirectedHeader);

            var redirectedLine = new TrPaymentLine
            {
                PaymentLineId = Guid.NewGuid(),
                PaymentMethodId = dcPaymentMethod.PaymentMethodId,
                PaymentHeaderId = redirectedHeader.PaymentHeaderId,
                PaymentTypeCode = PaymentType.Cashless,
                CurrencyCode = trPaymentLineCashless.CurrencyCode,
                ExchangeRate = trPaymentLineCashless.ExchangeRate,
                CreatedDate = DateTime.Now,
                Payment = -trPaymentLineCashless.Payment,
                CreatedUserName = Authorization.CurrAccCode,
            };
            efMethods.InsertEntity(redirectedLine);

            if (hasCommission)
            {
                trPaymentLineCommission.PaymentHeaderId = redirectedHeader.PaymentHeaderId;
                trPaymentLineCommission.Payment = -trPaymentLineCommission.Payment;
                trPaymentLineCommission.CurrencyCode = trPaymentLineCashless.CurrencyCode;
                trPaymentLineCommission.ExchangeRate = trPaymentLineCashless.ExchangeRate;
                efMethods.InsertEntity(trPaymentLineCommission);
            }
        }

        private decimal ResolveDueLoc()
        {
            if (expectedPayLoc > 0) return expectedPayLoc;

            if (!HasInvoice()) return 0m;

            var invoiceSum = efMethods.SelectInvoiceSum(trInvoiceHeader.InvoiceHeaderId);
            return invoiceSum > 0 ? invoiceSum : 0m;
        }

        private decimal GetOverpaymentLoc(decimal dueLoc)
        {
            if (dueLoc <= 0) return 0m;

            var overLoc = TotalPaidLoc() - dueLoc;
            return overLoc > PayTolerance ? overLoc : 0m;
        }

        private void UpdateOverpayment()
        {
            if (!_paymentLoaded) return;

            var overpayment = GetOverpaymentLoc(_displayDueLoc);
            lbl_Overpayment.Appearance.Options.UseForeColor = overpayment > 0m;
            lbl_Overpayment.Text = $"{overpayment:N2} {Settings.Default.AppSetting.LocalCurrencyCode}";
        }

        private bool ApplyOverpaymentMode()
        {
            var dueLoc = ResolveDueLoc();
            var overLoc = GetOverpaymentLoc(dueLoc);
            if (overLoc == 0m) return true;

            var mode = (OverpaymentMode)Settings.Default.AppSetting.OverpaymentMode;

            if (mode == OverpaymentMode.AskEachTime)
            {
                var dr = XtraMessageBox.Show(
                    this,
                    $"Ödənilən məbləğ borcdan {overLoc:n2} çoxdur.\r\n\r\n" +
                    $"YES  = Üst pulu qaytar\r\n" +
                    $"NO   = Avans kimi saxla\r\n" +
                    $"CANCEL = Ləğv",
                    Resources.Common_Attention,
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question
                );

                if (dr == DialogResult.Yes) mode = OverpaymentMode.AcceptExactAndReturnChange;
                else if (dr == DialogResult.No) mode = OverpaymentMode.AcceptAllAsAdvance;
                else return false;
            }

            if (mode == OverpaymentMode.AcceptExactAndReturnChange)
            {
                CapPaymentsToDue(dueLoc);

                XtraMessageBox.Show(
                    this,
                    $"Qaytarılan məbləğ: {overLoc:n2}.",
                    Resources.Common_Attention
                );
            }

            return true;
        }

        private void CapPaymentsToDue(decimal dueLoc)
        {
            decimal cashLoc = trPaymentLineCash.PaymentLoc;
            decimal cashlessLoc = trPaymentLineCashless.PaymentLoc;
            decimal bonusLoc = trPaymentLineBonus.PaymentLoc;

            decimal total = cashLoc + cashlessLoc + bonusLoc;
            decimal over = total - dueLoc;
            if (over <= 0) return;

            decimal newCashLoc = cashLoc;
            decimal newCashlessLoc = cashlessLoc;
            decimal newBonusLoc = bonusLoc;

            // əvvəl cash-dən azaldırıq (üst pulu qaytarma klassik)
            if (newCashLoc > 0)
            {
                decimal reduce = Math.Min(over, newCashLoc);
                newCashLoc -= reduce;
                over -= reduce;
            }

            // sonra cashless
            if (over > 0 && newCashlessLoc > 0)
            {
                decimal reduce = Math.Min(over, newCashlessLoc);
                newCashlessLoc -= reduce;
                over -= reduce;
            }

            // sonda bonus (cash/cashless yoxdursa məcbur cap olunur)
            if (over > 0 && newBonusLoc > 0)
            {
                decimal reduce = Math.Min(over, newBonusLoc);
                newBonusLoc -= reduce;
                over -= reduce;
            }

            SetPaymentLoc(trPaymentLineCash, newCashLoc);
            SetPaymentLoc(trPaymentLineCashless, newCashlessLoc);
            SetPaymentLoc(trPaymentLineBonus, newBonusLoc);

            txtEdit_Cash.EditValue = trPaymentLineCash.PaymentLoc;
            txtEdit_Cashless.EditValue = trPaymentLineCashless.PaymentLoc;
            txtEdit_Bonus.EditValue = trPaymentLineBonus.PaymentLoc;

            RecalcCashlessCommission();
        }

        private static void SetPaymentLoc(TrPaymentLine line, decimal desiredLoc)
        {
            decimal rate = (decimal)(line.ExchangeRate == 0 ? 1 : line.ExchangeRate);
            line.Payment = Math.Round(desiredLoc / rate, 4);
        }


        /// <summary>
        /// Returns <c>true</c> for controls where barcode-scanner input must be
        /// suppressed (payment amount fields).
        /// </summary>
        private bool IsBarcodeProtectedControl(Control control)
            => control == txtEdit_Cash
            || control == txtEdit_Cashless
            || control == txtEdit_Bonus
            || control == txtEdit_LoyaltyBalance
            || control == txt_CashlessCommission;

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // Barcode scanner interception: suppress rapid keystrokes on
            // payment amount text fields so scanner input doesn't pollute them.
            if (ActiveControl != null && IsBarcodeProtectedControl(ActiveControl))
            {
                KeyEventArgs fakeArgs = new(keyData);

                if (_barcodeInterceptor.ProcessKey(fakeArgs))
                    return true;

                if (_barcodeInterceptor.IsAccumulating)
                    return true;
            }
            else
            {
                _barcodeInterceptor.Reset();
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
