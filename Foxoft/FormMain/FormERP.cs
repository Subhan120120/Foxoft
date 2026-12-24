using DevExpress.LookAndFeel;
using DevExpress.Mvvm.Native;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using Foxoft.AppCode;
using Foxoft.AppCode.Service;
using Foxoft.Models;
using Foxoft.Models.Entity.Report;
using Foxoft.Models.ViewModel;
using Foxoft.Properties;
using System.Collections;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace Foxoft
{
    public partial class FormERP : RibbonForm
    {
        //AdornerUIManager adornerUIManager1;
        //IList<AdornerElement> adorners1;

        EfMethods efMethods = new();
        ReportClass reportClass = new();
        AdoMethods adoMethods = new();

        public readonly Guid _appInstanceId = Guid.NewGuid();
        private AccordionControlElement aCE_Active;
        private System.Windows.Forms.Timer? notificationPopupTimer;
        private System.Windows.Forms.Timer? messageToastTimer;
        private string? notificationProductsFolder;
        private int unreadNotificationCount;
        private MdiClient brandingWorkspace = null!;
        private Bitmap? brandingBackground;
        private int brandingBackgroundOpacity;

        public FormERP()
        {
            InitializeComponent();

            InitComponentName();

            repositoryItemLookUpEdit1.DataSource = efMethods.SelectEntities<DcUILanguage>();
            BEI_Language.EditValue = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;

            string activeFilterStr = "[StoreCode] = \'" + Authorization.StoreCode + "\'";
            reportClass.AddReports(BSI_Report, "ERP", null, null, activeFilterStr);

            InitializeACEClaims();

            foreach (BarItem bbi in parentRibbonControl.Items)
                if (bbi is BarButtonItem barButtonItem)
                    if (new string[] { "Session" }.Contains(bbi.Name))
                    {
                        bool currAccHasClaims = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, bbi.Name);
                        if (!currAccHasClaims)
                            bbi.Visibility = BarItemVisibility.Never;
                    }

            DcTerminal dcTerminal = efMethods.SelectEntityById<DcTerminal>(Settings.Default.TerminalId);
            UIMode(dcTerminal.TouchUIMode);

            UserLookAndFeel.Default.StyleChanged += new EventHandler(UserLookAndFeel_StyleChanged);
            LookAndFeelSettingsHelper.Load(Authorization.CurrAccCode);

            BSI_CompanyDesc.Caption = "| " + (efMethods.SelectCompany(Settings.Default.CompanyCode)?.CompanyDesc ?? Settings.Default.CompanyCode);
            bSI_UserName.Caption = "| " + (!string.IsNullOrWhiteSpace(Authorization.UserDesc) ? Authorization.UserDesc : (efMethods.SelectMainUser(Authorization.CurrAccCode)?.UserDesc ?? Authorization.CurrAccCode));
            BSI_StoreDesc.Caption = "| " + (efMethods.SelectStore(Authorization.StoreCode)?.CurrAccDesc ?? Authorization.StoreCode);
            bSI_TerminalName.Caption = "| " + (efMethods.SelectEntityById<DcTerminal>(Settings.Default.TerminalId)?.TerminalDesc ?? Settings.Default.TerminalId.ToString());

            InitializeReports();
            InitializeFavorites();
            StartNotificationPopupTimer();
            StartNotificationWorkerIfEnabled();
            StartBackupWorkerIfEnabled();
            StartMessageToastTimer();

            brandingWorkspace = Controls.OfType<MdiClient>().Single();
            brandingWorkspace.BackgroundImageLayout = ImageLayout.None;
            brandingWorkspace.ClientSizeChanged += RenderBranding;
            BrandingImages.Changed += ReloadBranding;
            ReloadBranding(this, EventArgs.Empty);
        }

        private void ReloadBranding(object? sender, EventArgs e)
        {
            brandingBackground?.Dispose();
            brandingBackground = null;

            string? imageFolder = efMethods.SelectSettingStore(Authorization.StoreCode)?.ImageFolder;
            string backgroundPath = string.Empty;
            if (!string.IsNullOrWhiteSpace(imageFolder))
            {
                if (BrandingImages.IsStoreCodeValid(Authorization.StoreCode))
                {
                    backgroundPath = BrandingImages.StoreBackground(imageFolder, Authorization.StoreCode);
                    brandingBackground = BrandingImages.TryRead(backgroundPath);
                }

                if (brandingBackground is null)
                {
                    backgroundPath = BrandingImages.GeneralBackground(imageFolder);
                    brandingBackground = BrandingImages.TryRead(backgroundPath);
                }
            }

            if (brandingBackground is null)
            {
                backgroundPath = Path.Combine(AppContext.BaseDirectory, $"backgroundImage-{Settings.Default.CompanyCode}.png");
                brandingBackground = BrandingImages.TryRead(backgroundPath);
            }

            brandingBackgroundOpacity = BrandingImages.ReadOpacity(backgroundPath);
            RenderBranding(this, EventArgs.Empty);
        }

        private void RenderBranding(object? sender, EventArgs e)
        {
            if (Disposing || IsDisposed)
                return;

            Bitmap? composed = null;
            Size size = brandingWorkspace.ClientSize;
            if (size.Width > 0 && size.Height > 0 && brandingBackground is not null)
            {
                composed = new Bitmap(size.Width, size.Height);
                using var graphics = Graphics.FromImage(composed);
                BrandingImages.Draw(graphics, brandingBackground, new Rectangle(Point.Empty, size), brandingBackgroundOpacity);
            }

            var previous = brandingWorkspace.BackgroundImage;
            brandingWorkspace.BackgroundImage = composed;
            previous?.Dispose();
        }

        private void DisposeBranding(object? sender, EventArgs e)
        {
            BrandingImages.Changed -= ReloadBranding;
            if (brandingWorkspace is not null)
            {
                brandingWorkspace.ClientSizeChanged -= RenderBranding;
                brandingWorkspace.BackgroundImage?.Dispose();
            }
            brandingBackground?.Dispose();
        }

        private void InitializeACEClaims()
        {
            foreach (AccordionControlElement ACE_Groups in aC_Root.Elements)
                foreach (AccordionControlElement? ACE_Element in ACE_Groups.Elements)
                    HideClaimlesElements(ACE_Element);

            bool currAccHasMakePaymentClaims = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "MakePayment");
            bool currAccHasReceivePaymentClaims = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "ReceivePayment");
            aCE_PaymentDetail.Visible = currAccHasMakePaymentClaims || currAccHasReceivePaymentClaims;
        }

        private void HideClaimlesElements(AccordionControlElement? childElement)
        {
            bool currAccHasClaims = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, childElement.Name);
            if (!currAccHasClaims)
                childElement.Visible = false;
        }

        private void aC_Root_MouseDown(object sender, MouseEventArgs e)
        {
            var hit = aC_Root.CalcHitInfo(e.Location).ItemInfo;
            if (hit?.Element == null) return;                 // clicked empty space
            if (hit.Element.Style != ElementStyle.Item) return; // ignore group headers, etc.

            aCE_Active = hit.Element; // remember the element for later

            if (e.Button == MouseButtons.Left)
            {
                BBI_ItemClick(hit.Element);
            }
            else if (e.Button == MouseButtons.Right)
            {
                popupMenuAccordian.ShowPopup(Cursor.Position);
            }
        }

        private void UIMode(bool toucUIMode)
        {
            int TerminalId = Settings.Default.TerminalId;
            DcTerminal dcTerminal = efMethods.SelectEntityById<DcTerminal>(TerminalId);
            if (dcTerminal is not null)
            {
                if (toucUIMode == true)
                {
                    efMethods.UpdateTerminalTouchUIMode(TerminalId, true);

                    WindowsFormsSettings.TouchUIMode = TouchUIMode.True;
                    WindowsFormsSettings.TouchScaleFactor = dcTerminal.TouchScaleFactor;
                    aC_Root.Padding = new Padding(10);
                    aC_Root.ItemHeight = 24 + (dcTerminal.TouchScaleFactor * 8);
                }
                else
                {
                    efMethods.UpdateTerminalTouchUIMode(TerminalId, false);
                    WindowsFormsSettings.TouchUIMode = TouchUIMode.False;
                    aC_Root.Padding = new Padding(0);
                    aC_Root.ItemHeight = 0;
                }
            }
        }

        private void BBI_ItemClick(AccordionControlElement el)
        {
            if (el?.Name is not string name) return;

            switch (name)
            {
                case "Products": ShowExistForm<FormProductList>(new byte[] { 1 }, false); break;
                case "ProductsDisabled": ShowExistForm<FormProductList>(new byte[] { 1 }, true); break;
                case "CurrAccs": ShowExistForm<FormCurrAccList>(new byte[] { 1, 2, 3 }, false); break;
                case "CurrAccsDisabled": ShowExistForm<FormCurrAccList>(new byte[] { 1, 2, 3 }, true); break;

                case "RetailPurchaseInvoice": ShowNewForm<FormInvoice>("RP", false, new byte[] { 1, 3 }, null, true); break;
                case "RetailSaleInvoice": ShowNewForm<FormInvoice>("RS", false, new byte[] { 1, 3 }, null, true); break;
                case "WholesaleInvoice": ShowNewForm<FormInvoice>("WS", false, new byte[] { 1, 3 }, null, true); break;
                case "InstallmentSaleInvoice": ShowNewForm<FormInvoice>("IS", false, new byte[] { 1, 3 }, null, true); break;
                case "Expense": ShowNewForm<FormInvoice>("EX", false, new byte[] { 2, 3 }, null, true); break;
                case "DailyExpense": OpenDailyExpenseInvoice(); break;
                case "ExpenseOfInvoice": ShowNewForm<FormInvoice>("EI", false, new byte[] { 2, 3 }, null, true); break;

                case "Count": ShowNewForm<FormInvoice>("CN", false, new byte[] { 1 }, null, true); break;
                case "CountIn": ShowNewForm<FormInvoice>("CI", false, new byte[] { 1 }, null, true); break;
                case "CountOut": ShowNewForm<FormInvoice>("CO", false, new byte[] { 1 }, null, true); break;
                case "InventoryTransfer": ShowNewForm<FormInvoice>("IT", false, new byte[] { 1 }, null, true); break;

                case "RetailPurchaseReturnCustom": ShowNewForm<FormInvoice>("RP", true, new byte[] { 1, 3 }, null, true); break;
                case "RetailSaleReturnCustom": ShowNewForm<FormInvoice>("RS", true, new byte[] { 1, 3 }, null, true); break;
                case "WholesaleReturnCustom": ShowNewForm<FormInvoice>("WS", true, new byte[] { 1, 3 }, null, true); break;
                case "InstallmentSaleReturnCustom": ShowNewForm<FormInvoice>("IS", true, new byte[] { 1, 3 }, null, true); break;
                case "InventoryTransferReturnCustom": ShowNewForm<FormInvoice>("IT", true, new byte[] { 1, 3 }, null, true); break;

                case "RetailPurchaseReturn": ShowExistForm<FormReturn>("RP"); break;
                case "RetailSaleReturn": ShowExistForm<FormReturn>("RS"); break;
                case "WholesaleReturn": ShowExistForm<FormReturn>("WS"); break;
                case "InstallmentSaleReturn": ShowExistForm<FormReturn>("IS"); break;

                case "Waybill": ShowNewForm<FormHandOver>("WO"); break;
                case "WaybillIn": ShowNewForm<FormInvoice>("WI", false, new byte[] { 1 }, null, true); break;
                case "WaybillOut": ShowNewForm<FormInvoice>("WO", false, new byte[] { 1 }, null, true); break;

                case "PaymentDetail": ShowNewForm<FormPaymentDetail>(); break;
                case FormPaymentDetail.BonusClaim: ShowNewForm<FormPaymentDetail>(PaymentType.Bonus); break;
                case "CashTransfer": ShowNewForm<FormMoneyTransfer>(); break;
                case "CashRegs": ShowExistForm<FormCashRegisterList>(); break;
                case "InstallmentSales": ShowExistForm<FormInstallmentSale>(); break;
                case "PriceList": ShowNewForm<FormPriceList>(); break;
                case "CampaignList": ShowExistForm<FormCampaignList>(); break;
                case "ProductDiscountList": ShowExistForm<FormCommonList<DcDiscount>>("", nameof(DcDiscount.DiscountId)); break;
                case "UnitOfMeasureList": ShowExistForm<FormUnitOfMeasureList>(); break;
                case "RetailSaleOrder": ShowNewForm<FormInvoice>("RSO", false, new byte[] { 1, 3 }, null, true); break;
                case "Session": ShowExistForm<FormDocumentLock>(); break;
                case "ProductFeatureType": ShowExistForm<FormHierarchyFeatureType>(); break;
                case "CurrAccFeatureType": ShowExistForm<FormCommonList<DcCurrAccFeatureType>>("", nameof(DcCurrAccFeatureType.CurrAccFeatureTypeId)); break;
                case "InvoiceLineFeatureType": ShowExistForm<FormCommonList<DcInvoiceLineFeatureType>>("", nameof(DcInvoiceLineFeatureType.InvoiceLineFeatureTypeId)); break;
                case "Users": ShowExistForm<FormUserList>(); break;
                case "CurrAccClaim": ShowExistForm<FormCurrAccPermission>(); break;
                case "Parameters": ShowExistForm<FormAppSetting>(); break;
                case "StoreList": ShowExistForm<FormStoreList>(); break;
                case "WarehouseList": ShowExistForm<FormWarehouseList>(); break;
                case "BarcodeOperations": ShowNewForm<FormBarcodeOperations>(); break;
                case "Departments": ShowExistForm<FormDepartmentList>(); break;
                case "Positions": ShowExistForm<FormPositionList>(); break;
                case "EmploymentTypes": ShowExistForm<FormEmploymentTypeList>(); break;
                case "EmployeePositions": ShowExistForm<FormEmployeePositionList>(); break;
                case "EmployeeContracts": ShowExistForm<FormEmployeeContractList>(); break;
                case "PayrollPeriods": ShowExistForm<FormPayrollPeriodList>(); break;
                case "Attendances": ShowExistForm<FormAttendanceList>(); break;
                case "DailyAttendance": ShowExistForm<FormDailyAttendanceManager>(); break;
                case "AttendanceCalculationWizard": ShowNewForm<FormAttendanceCalculationWizard>(); break;
                case "WorkSchedules": ShowExistForm<FormWorkScheduleList>(); break;
                case "LeaveRequests": ShowExistForm<FormLeaveRequestList>(); break;
                case "AttendanceSettings": ShowNewForm<FormAttendanceSettings>(); break;
                case "PayrollList": ShowExistForm<FormPayrollList>(); break;
                case "SalesBonusPlans": ShowExistForm<FormSalesBonusPlanList>(); break;
                case "SalesBonusAssignments": ShowExistForm<FormSalesBonusAssignmentList>(); break;
                case "SalesBonusTxns": ShowExistForm<FormSalesBonusTxnList>(); break;
                case "LoyaltyCards": ShowNewForm<FormLoyaltyCards>(); break;
                case "LoyaltyPrograms": ShowNewForm<FormLoyaltyPrograms>(); break;
                case "TerminalList": ShowNewForm<FormTerminalList>(); break;
                case "CrmActivityList": ShowExistForm<FormCrmActivityList>(); break;
                case "CreditList": ShowExistForm<FormCreditList>(); break;
                case "CurrencyList": ShowExistForm<FormCommonList<DcCurrency>>("", nameof(DcCurrency.CurrencyCode)); break;
                case "PaymentMethodList": ShowExistForm<FormPaymentMethodList>(); break;
                case "PaymentPlanList": ShowExistForm<FormPaymentPlanList>(); break;
                case "MessageLog": ShowExistForm<FormMessageLog>(); break;
                case "WhatsAppMessageLog": ShowExistForm<FormMessageLog>(); break;
                case "NotificationCenter": ShowExistForm<FormNotificationCenter>(); break;
                case "NotificationRules": ShowExistForm<FormNotificationRule>(); break;
                case "MessagingSettings": ShowExistForm<FormAppSetting>(); break;
                case "TransferApproval": ShowExistForm<FormTransferApproval>(); break;
                case "BackupSettings": ShowExistForm<FormAppSetting>(); break;
                case "ReportNew": 
                    FormReportEditor formQueryEditor = new(0);
                    if (formQueryEditor.ShowDialog(this) == DialogResult.OK)
                    {
                        InitializeReports();
                    }
                    break;

                default: break;
            }

            if (el.Name.StartsWith("report_"))
            {
                string idPart = el.Name.Substring("report_".Length);

                if (int.TryParse(idPart, out int reportId))
                {
                    DcReport dcReport = efMethods.SelectEntityById<DcReport>(reportId);

                    bool currAccHasClaims = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, dcReport.ReportId.ToString());

                    if (!currAccHasClaims)
                    {
                        MessageBox.Show(Resources.Common_AccessDenied);
                        return;
                    }

                    if (dcReport is not null)
                        ShowNewForm<FormReportFilter>(dcReport);
                }
            }

        }

        private void InitComponentName()
        {
            this.aCE_Invoices.Name = "Invoices";
            this.aCE_Products.Name = "Products";
            this.aCE_CurrAccs.Name = "CurrAccs";
            this.ACE_CashRegs.Name = "CashRegs";

            this.aCE_RetailPurchaseInvoice.Name = "RetailPurchaseInvoice";
            this.aCE_RetailSaleInvoice.Name = "RetailSaleInvoice";
            this.aCE_WholesaleInvoice.Name = "WholesaleInvoice";
            this.aCE_InstallmentSaleInvoice.Name = "InstallmentSaleInvoice";
            this.aCE_InventoryTransfer.Name = "InventoryTransfer";

            this.ACE_RetailPurchaseOrder.Name = "RetailPurchaseOrder";
            this.ACE_RetailSaleOrder.Name = "RetailSaleOrder";

            this.ACE_RetailPurchaseReturn.Name = "RetailPurchaseReturn";
            this.ACE_RetailSaleReturn.Name = "RetailSaleReturn";
            this.aCE_WholesaleReturn.Name = "WholesaleReturn";
            this.ACE_InstallmentSaleReturn.Name = "InstallmentSaleReturn";

            this.ACE_RetailPurchaseReturnCustom.Name = "RetailPurchaseReturnCustom";
            this.ACE_RetailSaleReturnCustom.Name = "RetailSaleReturnCustom";
            this.ACE_WholesaleReturnCustom.Name = "WholesaleReturnCustom";
            this.ACE_InstallmentSaleReturnCustom.Name = "InstallmentSaleReturnCustom";
            this.ACE_InventoryTransferReturnCustom.Name = "InventoryTransferReturnCustom";

            this.ACE_Waybill.Name = "Waybill";
            this.ACE_WaybillIn.Name = "WaybillIn";
            this.ACE_WaybillOut.Name = "WaybillOut";

            this.aCE_Count.Name = "Count";
            this.aCE_CountIn.Name = "CountIn";
            this.aCE_CountOut.Name = "CountOut";

            this.aCE_ProductsDisabled.Name = "ProductsDisabled";
            this.aCE_CurrAccsDisabled.Name = "CurrAccsDisabled";

            this.ACE_CashTransfer.Name = "CashTransfer";
            this.aCE_Expense.Name = "Expense";
            this.aCE_DailyExpense.Name = "DailyExpense";
            this.aCE_ExpenseOfInvoice.Name = "ExpenseOfInvoice";
            this.aCE_PaymentDetail.Name = "PaymentDetail";
            this.aCE_BonusPaymentDetail.Name = FormPaymentDetail.BonusClaim;
            this.ACE_Group_InventoryCount.Name = "Acounting";
            this.aCE_Reports.Name = "Reports";
            this.aCE_Setting.Name = "Setting";
            this.ACE_AppSettings.Name = "Parameters";
            this.ACE_PriceList.Name = "PriceList";
            this.ACE_ProductDiscounts.Name = "ProductDiscountList";
            this.ACE_UnitOfMeasures.Name = "UnitOfMeasureList";
            this.ACE_CampaignList.Name = "CampaignList";
            this.ACE_ProductFeatureType.Name = "ProductFeatureType";
            this.ACE_CurrAccFeatureType.Name = "CurrAccFeatureType";
            this.ACE_InvoiceLineFeatureType.Name = "InvoiceLineFeatureType";
            this.ACE_Users.Name = "Users";
            this.aCE_CurrAccRole.Name = "CurrAccClaim";
            this.bBI_Session.Name = "Session";
            this.ACE_InstallmentSales.Name = "InstallmentSales";
            this.ACE_StoreList.Name = "StoreList";
            this.ACE_WarehouseList.Name = "WarehouseList";
            this.ACE_BarcodeOperations.Name = "BarcodeOperations";
            this.ACE_Departments.Name = "Departments";
            this.ACE_Positions.Name = "Positions";
            this.ACE_EmploymentTypes.Name = "EmploymentTypes";
            this.ACE_EmployeePositions.Name = "EmployeePositions";
            this.ACE_EmployeeContracts.Name = "EmployeeContracts";
            this.ACE_PayrollPeriods.Name = "PayrollPeriods";
            this.ACE_Attendances.Name = "Attendances";
            this.ACE_DailyAttendance.Name = "DailyAttendance";
            this.ACE_AttendanceCalculationWizard.Name = "AttendanceCalculationWizard";
            this.ACE_WorkSchedules.Name = "WorkSchedules";
            this.ACE_LeaveRequests.Name = "LeaveRequests";
            this.ACE_AttendanceSettings.Name = "AttendanceSettings";
            this.ACE_PayrollList.Name = "PayrollList";
            this.ACE_SalesBonusPlans.Name = "SalesBonusPlans";
            this.ACE_SalesBonusAssignments.Name = "SalesBonusAssignments";
            this.ACE_SalesBonusTxns.Name = "SalesBonusTxns";
            this.ACE_LoyaltyCards.Name = "LoyaltyCards";
            this.ACE_LoyaltyPrograms.Name = "LoyaltyPrograms";
            this.ACE_TerminalList.Name = "TerminalList";
            this.ACE_CrmActivityList.Name = "CrmActivityList";
            this.ACE_CreditList.Name = "CreditList";
            this.ACE_CurrencyList.Name = "CurrencyList";
            this.ACE_PaymentMethodList.Name = "PaymentMethodList";
            this.ACE_PaymentPlanList.Name = "PaymentPlanList";
            this.ACE_MessageLog.Name = "MessageLog";
            this.ACE_NotificationCenter.Name = "NotificationCenter";
            this.ACE_NotificationRules.Name = "NotificationRules";
            this.ACE_TransferApproval.Name = "TransferApproval";
        }

        private void StartNotificationPopupTimer()
        {
            notificationPopupTimer = new System.Windows.Forms.Timer { Interval = 60_000 };
            notificationPopupTimer.Tick += async (sender, args) =>
            {
                notificationPopupTimer.Stop();
                try
                {
                    await new NotificationPopupService().ShowPendingPopupsAsync(this, Authorization.CurrAccCode);
                    await RefreshNotificationBadgeAsync();
                }
                finally
                {
                    if (!IsDisposed)
                        notificationPopupTimer.Start();
                }
            };

            notificationPopupTimer.Start();
        }

        private void StartNotificationWorkerIfEnabled()
        {
            Task.Run(() =>
            {
                try
                {
                    using var db = new subContext();
                    var setting = db.AppSettings.AsNoTracking().FirstOrDefault(x => x.Id == 1);
                    bool autoSend = setting?.AutoSendUnsentMessages ?? Settings.Default.AppSetting?.AutoSendUnsentMessages ?? true;
                    NotificationWorkerManager.EnsureRunning(autoSend);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Failed to ensure NotificationWorker: {ex.Message}");
                }
            });
        }

        private void StartBackupWorkerIfEnabled()
        {
            Task.Run(() =>
            {
                try
                {
                    using var db = new subContext();
                    var setting = db.AppSettings.AsNoTracking().FirstOrDefault(x => x.Id == 1);
                    bool autoBackup = setting?.AutoBackupEnabled ?? true;
                    BackupWorkerManager.EnsureRunning(autoBackup);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Failed to ensure BackupWorker: {ex.Message}");
                }
            });
        }

        private void StartMessageToastTimer()
        {
            messageToastTimer = new System.Windows.Forms.Timer { Interval = 3000 };
            messageToastTimer.Tick += async (sender, args) =>
            {
                messageToastTimer.Stop();
                try
                {
                    await MessageToastService.CheckRecentMessageLogsAsync(this, Authorization.CurrAccCode);
                }
                finally
                {
                    if (!IsDisposed)
                        messageToastTimer.Start();
                }
            };

            messageToastTimer.Start();
        }

        private async Task ShowInitialNotificationsAsync()
        {
            await new NotificationPopupService().ShowPendingPopupsAsync(this, Authorization.CurrAccCode);
            await RefreshNotificationBadgeAsync();
        }

        private async void FormERP_Shown(object sender, EventArgs e)
        {
            await Task.Yield();
            ConfigureNotificationBadgeTarget();
            await ShowInitialNotificationsAsync();
        }

        private void parentRibbonControl_SelectedPageChanged(object? sender, EventArgs e)
        {
            if (notificationPopupPanel?.IsPopupOpen == true)
                notificationPopupPanel.HidePopup();

            UpdateNotificationBadgeVisibility();
        }

        private void ConfigureNotificationBadgeTarget()
        {
            foreach (BarItemLink link in ribbonPageGroupNotifications.ItemLinks)
            {
                if (link.Item == bBI_Notifications)
                {
                    notificationBadge.TargetElement = link;
                    UpdateNotificationBadgeVisibility();
                    return;
                }
            }

            notificationBadge.TargetElement = bBI_Notifications;
            UpdateNotificationBadgeVisibility();
        }

        internal async Task RefreshNotificationBadgeAsync()
        {
            try
            {
                using subContext db = new();
                int unreadCount = await new NotificationService(db).GetUnreadCountAsync(Authorization.CurrAccCode);
                SetNotificationBadge(unreadCount);
            }
            catch
            {
                SetNotificationBadge(0);
            }
        }

        private void SetNotificationBadge(int unreadCount)
        {
            unreadNotificationCount = unreadCount;
            notificationBadge.Properties.Text = unreadCount > 99
                ? "99+"
                : unreadCount.ToString(CultureInfo.InvariantCulture);
            UpdateNotificationBadgeVisibility();
        }

        private void UpdateNotificationBadgeVisibility()
        {
            if (unreadNotificationCount <= 0)
            {
                notificationBadge.Visible = false;
                return;
            }

            notificationBadge.Visible = parentRibbonControl.SelectedPage == ribbonPage_Home;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (notificationPopupPanel?.IsPopupOpen == true)
            {
                Point popupPoint = PositionNotificationPopup();
                notificationPopupPanel.HidePopup(false);
                notificationPopupPanel.ShowBeakForm(popupPoint, false, this);
            }
        }

        private async Task ToggleNotificationPopupAsync()
        {
            if (notificationPopupPanel.IsPopupOpen)
            {
                notificationPopupPanel.HidePopup();
                return;
            }

            PositionNotificationPopup();
            await LoadNotificationPopupAsync();
            notificationPopupPanel.ShowBeakForm(PositionNotificationPopup(), true, this);
        }

        private async Task LoadNotificationPopupAsync()
        {
            using subContext db = new();
            NotificationService service = new(db);

            List<NotificationInboxItem> items = (await service.GetInboxAsync(
                Authorization.CurrAccCode,
                new NotificationInboxFilter()))
                .Where(x => x.NotificationStatus == NotificationStatuses.Active)
                .Where(x => x.RecipientStatus == NotificationRecipientStatuses.Unread
                         || x.RecipientStatus == NotificationRecipientStatuses.Read)
                .OrderBy(x => x.RecipientStatus == NotificationRecipientStatuses.Read)
                .ThenByDescending(x => x.LastRaisedDate)
                .ToList();

            PopulateNotificationPopup(items);
            await RefreshNotificationBadgeAsync();
        }

        private void PopulateNotificationPopup(IReadOnlyCollection<NotificationInboxItem> items)
        {
            foreach (Control control in notificationPopupScroll.Controls.Cast<Control>().ToList())
            {
                notificationPopupScroll.Controls.Remove(control);
                control.Dispose();
            }

            notificationPopupEmptyLabel.Visible = items.Count == 0;
            notificationPopupScroll.Visible = items.Count > 0;

            if (items.Count == 0)
                return;

            int top = 12;
            int width = Math.Max(360, notificationPopupScroll.ClientSize.Width - 28);

            foreach (NotificationInboxItem item in items)
            {
                UcNotificationPopupItem itemControl = new();
                itemControl.Bind(item, LoadNotificationImage(item));
                itemControl.NotificationClick += NotificationPopupItem_NotificationClick;
                itemControl.Location = new Point(12, top);
                itemControl.Width = width;
                itemControl.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                notificationPopupScroll.Controls.Add(itemControl);
                top += itemControl.Height + 10;
            }
        }

        private Point PositionNotificationPopup()
        {
            int margin = 12;
            int width = 430;
            int y = parentRibbonControl.Bottom + margin;
            int availableHeight = ClientSize.Height - y - ribbonStatusBar.Height - margin;
            int height = Math.Min(430, Math.Max(240, availableHeight));
            int x = Math.Max(aC_Root.Right + margin, ClientSize.Width - width - margin);

            notificationPopupPanel.Size = new Size(width, height);
            notificationPopupContent.Size = new Size(width, height);
            notificationPopupEmptyLabel.Bounds = new Rectangle(18, 70, width - 36, height - 90);

            int beakX = Math.Min(ClientSize.Width - 30, Math.Max(x + width - 54, x + 30));
            return PointToScreen(new Point(beakX, y));
        }

        private Image? LoadNotificationImage(NotificationInboxItem item)
        {
            if (!string.Equals(item.EntityType, NotificationEntityTypes.Product, StringComparison.OrdinalIgnoreCase))
                return null;

            if (string.IsNullOrWhiteSpace(item.EntityKey))
                return null;

            string productsFolder = GetNotificationProductsFolder();
            if (string.IsNullOrWhiteSpace(productsFolder))
                return null;

            string imageFilePath = CustomExtensions.CombinePath(productsFolder, item.EntityKey, item.EntityKey + ".jpg");
            if (!File.Exists(imageFilePath))
                return null;

            try
            {
                using FileStream stream = new(imageFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using Image image = Image.FromStream(stream);
                return new Bitmap(image);
            }
            catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException)
            {
                return null;
            }
        }

        private string GetNotificationProductsFolder()
        {
            if (notificationProductsFolder != null)
                return notificationProductsFolder;

            SettingStore? settingStore = efMethods.SelectSettingStore(Authorization.StoreCode);
            notificationProductsFolder = CustomExtensions.CombinePath(settingStore?.ImageFolder, "Products");
            return notificationProductsFolder;
        }

        private async void NotificationPopupItem_NotificationClick(object? sender, EventArgs e)
        {
            if (sender is not UcNotificationPopupItem itemControl || itemControl.NotificationItem == null)
                return;

            try
            {
                await OpenNotificationItemAsync(itemControl.NotificationItem);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    string.Format(Resources.ERP_OpenFormError, itemControl.NotificationItem.Title, ex.Message),
                    Resources.Common_Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        internal async Task OpenNotificationItemAsync(NotificationInboxItem item)
        {
            if (!string.Equals(item.EntityType, NotificationEntityTypes.Product, StringComparison.OrdinalIgnoreCase))
                return;

            if (string.IsNullOrWhiteSpace(item.EntityKey))
                return;

            notificationPopupPanel.HidePopup();
            OpenNotificationProductForm(item.EntityKey);

            if (!string.Equals(item.RecipientStatus, NotificationRecipientStatuses.Read, StringComparison.OrdinalIgnoreCase))
            {
                using subContext db = new();
                await new NotificationService(db).MarkReadAsync(item.NotificationRecipientId, Authorization.CurrAccCode);
                item.RecipientStatus = NotificationRecipientStatuses.Read;
                await RefreshNotificationBadgeAsync();
            }
        }

        private void OpenNotificationProductForm(string productCode)
        {
            object[] args = new object[] { (byte)1, productCode };
            string formKey = BuildFormKey<FormProduct>(args);
            FormProduct? openForm = Application.OpenForms
                .OfType<FormProduct>()
                .FirstOrDefault(x => x.Name == formKey && x.MdiParent == null);

            if (openForm != null)
            {
                openForm.BringToFront();
                openForm.Activate();
                return;
            }

            FormProduct form = new(1, productCode)
            {
                Name = formKey,
                StartPosition = FormStartPosition.CenterScreen
            };

            form.FormClosed += (s, args) => form.Dispose();
            form.Show();
            FormSizeHelper.Track(form);
        }

        private void InitializeReports()
        {
            aCE_Reports.Elements.Clear();

            List<DcReport> dcReports = efMethods.SelectReportsByType(new byte[] { 1, 2 });

            foreach (DcReport dcReport in dcReports)
            {
                AccordionControlElement aCE = new();

                aCE.ImageOptions.SvgImage = svgImageCollection1["report"];
                aCE.Name = "report_" + dcReport.ReportId.ToString();
                aCE.Style = ElementStyle.Item;
                aCE.Text = dcReport.ReportName;
                aCE.Tag = dcReport;

                aCE_Reports.Elements.Add(aCE);
            }

            AccordionControlElement aCENewReport = new();
            aCENewReport.ImageOptions.SvgImage = svgImageCollection1["add"];
            aCENewReport.Name = "ReportNew";
            aCENewReport.Style = ElementStyle.Item;
            aCENewReport.Text = Resources.Common_New;
            aCE_Reports.Elements.Add(aCENewReport);
        }

        private void InitializeFavorites()
        {
            StringCollection? aceList = Settings.Default.FavoritesMenus;

            if (aceList is null)
                return;

            ACG_Favorites.Elements.Clear();

            foreach (string aCE in aceList.Cast<string>().Distinct())
            {
                AccordionControlElement? element = aC_Root.Elements
                                    .Where(x => x != ACG_Favorites)
                                    .SelectMany(x => x.Elements)
                                    .FirstOrDefault(x => x.Name == aCE);

                if (element != null && HasElementPermission(element.Name))
                {
                    AccordionControlElement shortcut = new()
                    {
                        Name = element.Name,
                        Text = element.Text,
                        Style = ElementStyle.Item,
                        Tag = element  // orijinal elementin linki
                    };
                    shortcut.ImageOptions.SvgImage = element.ImageOptions.SvgImage;

                    ACG_Favorites.Elements.Add(shortcut);
                }
            }

            ACG_Favorites.Visible = ACG_Favorites.Elements.Count > 0;
        }

        private bool HasElementPermission(string elementName)
        {
            if (elementName == "PaymentDetail")
            {
                bool currAccHasPaymentDetailClaims = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "PaymentDetail");
                bool currAccHasMakePaymentClaims = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "MakePayment");
                bool currAccHasReceivePaymentClaims = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "ReceivePayment");

                return currAccHasPaymentDetailClaims || currAccHasMakePaymentClaims || currAccHasReceivePaymentClaims;
            }

            return efMethods.CurrAccHasClaims(Authorization.CurrAccCode, elementName);
        }

        private void UserLookAndFeel_StyleChanged(object sender, EventArgs e)
        {
            LookAndFeelSettingsHelper.Save(Authorization.CurrAccCode);
        }

        private void RibbonControl1_Merge(object sender, RibbonMergeEventArgs e)
        {
            //AdornerElement[] badges = ((FormInvoice)e.MergedChild.Parent).Badges;
            //adornerUIManager1.BeginUpdate();
            //foreach (AdornerElement badge in badges)
            //{
            //   AdornerElement clone = badge.Clone() as AdornerElement;
            //   if (badge.TargetElement is BarItem)
            //      clone.TargetElement = badge.TargetElement;
            //   if (badge.TargetElement is RibbonPage)
            //      clone.TargetElement = parentRibbonControl.MergedPages.GetPageByName((badge.TargetElement as RibbonPage).Name);
            //   adornerUIManager1.Elements.Add(clone);
            //   adorners1.Add(clone);
            //}
            //adornerUIManager1.EndUpdate();
        }

        private void RibbonControl1_UnMerge(object sender, RibbonMergeEventArgs e)
        {
            //adornerUIManager1.BeginUpdate();
            //foreach (AdornerElement badge in adorners1)
            //{
            //   adornerUIManager1.Elements.Remove(badge);
            //   badge.Dispose();
            //}
            //adorners1.Clear();
            //adornerUIManager1.EndUpdate();
        }

        private void bBI_POS_ItemClick(object sender, ItemClickEventArgs e)
        {
            FormPOS formPOS = new();
            formPOS.Show();
        }

        private void bBI_CloseWindows_ItemClick(object sender, ItemClickEventArgs e)
        {
            CloseOpenChildForms();
        }

        private void CloseOpenChildForms()
        {
            ArrayList list = new(MdiChildren);
            foreach (Form f in list)
                f.Close();
        }

        private void FormERP_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show(Resources.Common_QuitProgram, Resources.Common_Attention, MessageBoxButtons.OKCancel) == DialogResult.Cancel)
            {
                e.Cancel = true;
                return;
            }

            notificationPopupTimer?.Stop();
            notificationPopupTimer?.Dispose();
        }

        private void BBI_ModeMouse_ItemClick(object sender, ItemClickEventArgs e)
        {
            UIMode(false);
        }

        private void BBI_ModeTouch_ItemClick(object sender, ItemClickEventArgs e)
        {
            UIMode(true);
        }

        private void FormERP_MdiChildActivate(object sender, EventArgs e)
        {
            //if (parentRibbonControl.MergedPages.Count > 0)
            //    parentRibbonControl.SelectedPage = parentRibbonControl.MergedPages[0]; // islemir
        }

        private void BBI_FavoriteAdd_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (aCE_Active == null) return;

            if (Settings.Default.FavoritesMenus is null)
                Settings.Default.FavoritesMenus = new StringCollection();

            if (!Settings.Default.FavoritesMenus.Contains(aCE_Active.Name))
            {
                Settings.Default.FavoritesMenus.Add(aCE_Active.Name);
                Settings.Default.Save();
            }

            if (!ACG_Favorites.Elements.Any(x => x.Name == aCE_Active.Name))
            {
                AccordionControlElement newElement = new()
                {
                    Name = aCE_Active.Name,
                    Text = aCE_Active.Text,
                    Style = ElementStyle.Item,
                    Tag = aCE_Active,
                };

                newElement.ImageOptions.SvgImage = aCE_Active.ImageOptions.SvgImage;

                ACG_Favorites.Visible = true;
                ACG_Favorites.Elements.Add(newElement);
            }
        }

        private void BBI_FavoriteRemove_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (aCE_Active == null) return;

            List<AccordionControlElement> removeElements = ACG_Favorites.Elements
                .Where(x => x.Name == aCE_Active.Name)
                .ToList();

            foreach (AccordionControlElement removeElement in removeElements)
                ACG_Favorites.Elements.Remove(removeElement);

            if (Settings.Default.FavoritesMenus is not null)
            {
                while (Settings.Default.FavoritesMenus.Contains(aCE_Active.Name))
                    Settings.Default.FavoritesMenus.Remove(aCE_Active.Name);

                Settings.Default.Save();
            }

            if (ACG_Favorites.Elements.Count == 0)
                ACG_Favorites.Visible = false;
        }

        private void popupMenuAccordian_Popup(object sender, EventArgs e)
        {
            bool isFavorite = aCE_Active != null && (Settings.Default.FavoritesMenus?.Contains(aCE_Active.Name) ?? false);
            BBI_FavoriteRemove.Enabled = isFavorite;
            BBI_FavoriteAdd.Enabled = !isFavorite;
        }

        private void BEI_Language_EditValueChanged(object sender, EventArgs e)
        {
            DcUILanguage UILanguage = efMethods.SelectEntityById<DcUILanguage>(BEI_Language.EditValue?.ToString());

            if (UILanguage is not null)
            {
                CultureInfo culture = CultureInfo.CreateSpecificCulture(UILanguage.LanguageCode);
                Thread.CurrentThread.CurrentUICulture = culture;
                Thread.CurrentThread.CurrentCulture = culture;
                CultureInfo.DefaultThreadCurrentCulture = culture;
                CultureInfo.DefaultThreadCurrentUICulture = culture;
            }
        }

        private void ACE_BarcodeOperations_Click(object sender, EventArgs e)
        {

        }

        private void bBI_Session_ItemClick(object sender, ItemClickEventArgs e)
        {
            ShowExistForm<FormDocumentLockList>();
        }

        private async void bBI_Notifications_ItemClick(object sender, ItemClickEventArgs e)
        {
            await ToggleNotificationPopupAsync();
        }

        private void notificationPopupCloseButton_Click(object sender, EventArgs e)
        {
            notificationPopupPanel.HidePopup();
        }

        private void BBI_ChangeUser_ItemClick(object sender, ItemClickEventArgs e)
        {
            ShowExistForm<FormInvoiceCampaignLogList>();
        }

        private void OpenDailyExpenseInvoice()
        {
            DateTime today = DateTime.Today;
            string storeCode = Authorization.StoreCode;

            FormInvoice? openDailyForm = MdiChildren.OfType<FormInvoice>()
                .FirstOrDefault(f => f.trInvoiceHeader != null
                                  && f.trInvoiceHeader.ProcessCode == "EX"
                                  && f.trInvoiceHeader.StoreCode == storeCode
                                  && (f.trInvoiceHeader.IsDailyExpense || f.isDailyExpense)
                                  && f.trInvoiceHeader.DocumentDate.Date == today);

            if (openDailyForm != null)
            {
                if (openDailyForm.WindowState == FormWindowState.Minimized)
                    openDailyForm.WindowState = FormWindowState.Maximized;

                openDailyForm.BringToFront();
                openDailyForm.Activate();
                if (parentRibbonControl.MergedPages.Count > 0)
                    parentRibbonControl.SelectedPage = parentRibbonControl.MergedPages[0];
                return;
            }

            Guid? existingInvoiceId = null;
            using (subContext db = new())
            {
                existingInvoiceId = db.TrInvoiceHeaders
                    .AsNoTracking()
                    .Where(x => x.ProcessCode == "EX"
                             && x.StoreCode == storeCode
                             && x.DocumentDate == today
                             && x.IsDailyExpense)
                    .OrderByDescending(x => x.CreatedDate)
                    .Select(x => (Guid?)x.InvoiceHeaderId)
                    .FirstOrDefault();
            }

            if (existingInvoiceId.HasValue)
            {
                ShowExistForm<FormInvoice>("EX", false, new byte[] { 2, 3 }, null, existingInvoiceId.Value);
            }
            else
            {
                ShowNewForm<FormInvoice>("EX", false, new byte[] { 2, 3 }, null, true, true);
            }
        }

        private void ShowNewForm<T>(params object[] args) where T : Form
        {
            ShowNewForm<T>(args, null);
        }

        private void ShowNewForm<T>(object[] args, string formKey) where T : Form
        {
            T form = null;

            //try
            //{
            var constructors = typeof(T).GetConstructors();
            var constructor = constructors.FirstOrDefault(c =>
            {
                var parameters = c.GetParameters();
                if (parameters.Length != args.Length)
                    return false;

                for (int i = 0; i < parameters.Length; i++)
                {
                    if (args[i] == null)
                    {
                        if (parameters[i].ParameterType.IsValueType && Nullable.GetUnderlyingType(parameters[i].ParameterType) == null)
                            return false;
                    }
                    else if (!parameters[i].ParameterType.IsInstanceOfType(args[i]))
                    {
                        return false;
                    }
                }
                return true;
            });

            if (constructor == null)
                throw new ArgumentException(string.Format(Resources.ERP_NoMatchingCtor, typeof(T).Name));

            form = (T)constructor.Invoke(args);
            if (formKey != null)
                form.Name = formKey;
            form.MdiParent = this;
            form.FormClosed += (s, args) => form.Dispose();
            form.Show();
            form.WindowState = FormWindowState.Maximized;
            FormSizeHelper.Track(form);
            if (parentRibbonControl.MergedPages.Count > 0)
                parentRibbonControl.SelectedPage = parentRibbonControl.MergedPages[0];
            //}
            //catch (Exception ex)
            //{
            //    string formName = form != null ? form.Text : typeof(T).Name;
            //    MessageBox.Show(
            //        string.Format(Resources.ERP_OpenFormError, formName, ex.Message),
            //        string.Format(Resources.Common_ErrorTitle, 7321246),
            //        MessageBoxButtons.OK,
            //        MessageBoxIcon.Error);

            //}
        }

        public void ShowExistForm<T>(params object[] args) where T : Form
        {
            string formKey = BuildFormKey<T>(args);
            T form = Application.OpenForms[formKey] as T;

            if (form != null)
            {
                form.BringToFront();
                form.Activate();
            }
            else
            {
                ShowNewForm<T>(args, formKey);
            }
        }

        private static string BuildFormKey<T>(object[] args)
        {
            if (args == null || args.Length == 0)
                return typeof(T).Name;

            StringBuilder sb = new();
            sb.Append(typeof(T).Name);
            foreach (object arg in args)
            {
                sb.Append('_');
                if (arg is byte[] byteArr)
                    sb.Append(string.Join(",", byteArr));
                else
                    sb.Append(arg?.ToString() ?? "null");
            }
            return sb.ToString();
        }
    }
}
