using DevExpress.Data;
using DevExpress.DataAccess.Sql;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Mask;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using DevExpress.XtraVerticalGrid;
using Foxoft.AppCode;
using Foxoft.AppCode.Service;
using Foxoft.Models;
using Foxoft.Models.Entity.Report;
using Foxoft.Properties;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;

namespace Foxoft
{
    public partial class FormPaymentDetail : RibbonForm
    {
        private TrPaymentHeader trPaymentHeader;
        private EfMethods efMethods = new();
        private ReportClass reportClass;

        private subContext dbContext;
        private Guid paymentHeaderId;
        private decimal BalanceBefore;
        readonly SettingStore settingStore;
        readonly DcTerminal? dcTerminal;

        public FormPaymentDetail()
        {
            InitializeComponent();

            settingStore = efMethods.SelectSettingStore(Authorization.StoreCode);
            dcTerminal = efMethods.SelectEntityById<DcTerminal>(Settings.Default.TerminalId);
            reportClass = new(settingStore.DesignFileFolder);

            string activeFilterStr = "[StoreCode] = '" + Authorization.StoreCode + "'";

            reportClass.AddReports(BSI_Reports, "PaymentDetails", nameof(trPaymentHeader.PaymentHeaderId), gV_PaymentLine, activeFilterStr);

            LUE_StoreCode.Properties.DataSource = efMethods.SelectStoresIncludeDisabled();
            repoLUE_PaymentTypeCode.DataSource = efMethods.SelectEntities<DcPaymentType>();
            repoLUE_PaymentTypeCode.ReadOnly = true;

            colCurrencyCode.ColumnEdit = gC_PaymentLine.AddCurrencyLookUpEdit();

            ClearControlsAddNew();

            InitializeClaims();
        }

        private void InitializeClaims()
        {
            bool currAccHasMakePaymentClaims = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "MakePayment");
            bool currAccHasReceivePaymentClaims = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "ReceivePayment");

            if (!currAccHasMakePaymentClaims)
                colMakePayment.Visible = false;

            if (!currAccHasReceivePaymentClaims)
                colReceivePayment.Visible = false;

            bool currAccHasChangeStoreClaim = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "ChangeStore");
            LUE_StoreCode.ReadOnly = !currAccHasChangeStoreClaim;

            if (!efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "PaymentPrintFast"))
                BBI_ReportPrintFast.Visibility = BarItemVisibility.Never;

            if (!efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "PaymentWhatsapp"))
                bBI_SendWhatsapp.Visibility = BarItemVisibility.Never;
        }

        public FormPaymentDetail(Guid paymentHeaderId)
            : this()
        {
            trPaymentHeader = efMethods.SelectPaymentHeader(paymentHeaderId);

            if (trPaymentHeader is not null)
                LoadPayment(trPaymentHeader.PaymentHeaderId);
        }

        private void ClearControlsAddNew()
        {
            dbContext = new subContext();

            paymentHeaderId = Guid.NewGuid();

            dbContext.TrPaymentHeaders.Where(x => x.InvoiceHeaderId == paymentHeaderId)
                                      .Load();
            trPaymentHeadersBindingSource.DataSource = dbContext.TrPaymentHeaders.Local.ToBindingList();

            trPaymentHeader = trPaymentHeadersBindingSource.AddNew() as TrPaymentHeader;

            dbContext.TrPaymentLines.Where(x => x.PaymentHeaderId == trPaymentHeader.InvoiceHeaderId)
                                    .LoadAsync()
                                    .ContinueWith(loadTask => trPaymentLinesBindingSource.DataSource = dbContext.TrPaymentLines.Local.ToBindingList(), TaskScheduler.FromCurrentSynchronizationContext());

            dataLayoutControl1.IsValid(out List<string> errorList);

            gV_PaymentLine.Focus();

            UpdateWhatsAppIcon(paymentHeaderId, trPaymentHeader?.DocumentNumber);
        }

        private void trPaymentHeadersBindingSource_AddingNew(object sender, AddingNewEventArgs e)
        {
            TrPaymentHeader paymentHeader = new();
            paymentHeader.PaymentHeaderId = paymentHeaderId;
            string NewDocNum = efMethods.GetNextDocNum(true, "PA", nameof(TrPaymentHeader.DocumentNumber), "TrPaymentHeaders", 6);
            paymentHeader.DocumentNumber = NewDocNum;
            paymentHeader.DocumentDate = DateTime.Now.Date;
            paymentHeader.OperationDate = DateTime.Now.Date;
            paymentHeader.ProcessCode = "PA";
            paymentHeader.DocumentTime = TimeSpan.Parse(DateTime.Now.ToString("HH:mm:ss"));
            paymentHeader.OperationTime = TimeSpan.Parse(DateTime.Now.ToString("HH:mm:ss"));
            paymentHeader.OfficeCode = Authorization.OfficeCode;
            paymentHeader.StoreCode = Authorization.StoreCode;
            paymentHeader.CreatedUserName = Authorization.CurrAccCode;
            paymentHeader.IsMainTF = true;
            paymentHeader.TerminalId = Settings.Default.TerminalId;

            e.NewObject = paymentHeader;
        }

        public static List<T> GetFilteredData<T>(ColumnView view)
        {
            List<T> resp = new List<T>();
            for (int i = 0; i < view.DataRowCount; i++)
                resp.Add((T)view.GetRow(i));

            return resp;
        }

        private void trPaymentHeadersBindingSource_CurrentItemChanged(object sender, EventArgs e)
        {
            trPaymentHeader = trPaymentHeadersBindingSource.Current as TrPaymentHeader;

            if (trPaymentHeader != null && dbContext != null && dataLayoutControl1.IsValid(out List<string> errorList))
            {
                int count = efMethods.SelectPaymentLines(trPaymentHeader.PaymentHeaderId).Count;
                if (count > 0)
                    SavePayment();
            }
        }

        private bool SavePayment()
        {
            if (trPaymentHeader is null || dbContext is null)
                return false;

            if (dbContext.ChangeTracker.HasChanges() && !EnsurePaymentCanBeChanged())
                return false;

            if (trPaymentHeader.TrPaymentLines.Any(x => x.PaymentTypeCode == PaymentType.Bonus) && !efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "BonusPayment"))
            {
                XtraMessageBox.Show(Resources.Common_NoPermission, Resources.Common_Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{Resources.Form_PaymentDetail_InvalidData} \n \n {ex}");
                return false;
            }

            // Satıcı bonusu: müştəri ödənişi "Müştəri ödəniş etdikdə" rejimli planları yeniləyir
            try
            {
                new SalesBonusService().SyncPayment(trPaymentHeader.PaymentHeaderId, Authorization.CurrAccCode);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, ex.InnerException?.Message ?? ex.Message, Resources.Entity_SalesBonusTxn, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return true;
        }

        private void btnEdit_DocNum_ButtonPressed(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == ButtonPredefines.Left)
                NavigateToAdjacentPayment(isPrevious: true);
            else if (e.Button.Kind == ButtonPredefines.Right)
                NavigateToAdjacentPayment(isPrevious: false);
            else
                SelectDocNum();
        }

        private void CurrAccCodeButtonEdit_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            SelectCurrAcc();
        }

        private void SelectDocNum()
        {
            using (FormPaymentHeaderList form = new("PA"))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    trPaymentHeader = form.trPaymentHeader;
                    if (trPaymentHeader is not null)
                    {
                        LoadPayment(trPaymentHeader.PaymentHeaderId);
                    }
                }
            }
        }

        private void LoadPayment(Guid paymentHeaderId)
        {
            dbContext = new subContext();

            dbContext.TrPaymentHeaders.Include(x => x.DcCurrAcc)
                                      .Include(x => x.DcProcess)
                                      .Where(x => x.PaymentHeaderId == paymentHeaderId)
                                      .Load();

            LocalView<TrPaymentHeader> lV_paymentHeader = dbContext.TrPaymentHeaders.Local;

            trPaymentHeadersBindingSource.DataSource = lV_paymentHeader.ToBindingList();
            trPaymentHeader = trPaymentHeadersBindingSource.Current as TrPaymentHeader;

            UpdateBalanceBefore();

            if (trPaymentHeader?.DcCurrAcc != null)
            {
                lbl_CurrAccDesc.Text = $"{trPaymentHeader.DcCurrAcc.CurrAccDesc} {trPaymentHeader.DcCurrAcc.FirstName} {trPaymentHeader.DcCurrAcc.LastName}".Trim();
            }
            else if (!string.IsNullOrEmpty(trPaymentHeader?.CurrAccCode))
            {
                DcCurrAcc? curr = efMethods.SelectCurrAcc(trPaymentHeader.CurrAccCode);
                if (curr != null)
                    lbl_CurrAccDesc.Text = $"{curr.CurrAccDesc} {curr.FirstName} {curr.LastName}".Trim();
            }
            else
            {
                lbl_CurrAccDesc.Text = string.Empty;
            }

            dbContext.TrPaymentLines.Where(x => x.PaymentHeaderId == paymentHeaderId)
                                    .OrderBy(x => x.CreatedDate)
                                    .LoadAsync()
                                    .ContinueWith(loadTask =>
                                    {
                                        LocalView<TrPaymentLine> lV_paymentLine = dbContext.TrPaymentLines.Local;
                                        trPaymentLinesBindingSource.DataSource = lV_paymentLine.ToBindingList();
                                        gV_PaymentLine.LayoutChanged();
                                    }, TaskScheduler.FromCurrentSynchronizationContext());

            dataLayoutControl1.IsValid(out List<string> errorList);

            ApplyPaymentGracePeriodLock(updateLayout: false);

            LCG_Payment.Enabled = !trPaymentHeader.IsLocked;

            PopulateRelatedDocumentsMenu();

            UpdateWhatsAppIcon(paymentHeaderId, trPaymentHeader?.DocumentNumber);
        }

        private bool IsPaymentGracePeriodExpired()
        {
            if (trPaymentHeader is null)
                return false;

            return GracePeriodHelper.IsExpired(
                    trPaymentHeader.DocumentDate,
                    Settings.Default.AppSetting?.PaymentEditGraceDays)
                || IsRelatedInvoiceGracePeriodExpired();
        }

        private bool IsRelatedInvoiceGracePeriodExpired()
        {
            if (trPaymentHeader?.InvoiceHeaderId is not Guid invoiceHeaderId)
                return false;

            using subContext context = new();
            DateTime? invoiceDocumentDate = context.TrInvoiceHeaders
                .AsNoTracking()
                .Where(x => x.InvoiceHeaderId == invoiceHeaderId)
                .Select(x => (DateTime?)x.DocumentDate)
                .FirstOrDefault();

            return invoiceDocumentDate.HasValue
                && GracePeriodHelper.IsExpired(
                    invoiceDocumentDate.Value,
                    Settings.Default.AppSetting?.InvoiceEditGraceDays);
        }

        private void ApplyPaymentGracePeriodLock(bool updateLayout)
        {
            if (!IsPaymentGracePeriodExpired())
                return;

            trPaymentHeader.IsLocked = true;

            if (updateLayout)
                LCG_Payment.Enabled = false;

            if (efMethods.EntityExists<TrPaymentHeader>(trPaymentHeader.PaymentHeaderId))
                efMethods.UpdatePaymentIsLocked(trPaymentHeader.PaymentHeaderId, true);

            if (dbContext is not null)
            {
                EntityEntry<TrPaymentHeader> entry = dbContext.Entry(trPaymentHeader);
                if (entry.State == EntityState.Modified)
                    entry.Property(x => x.IsLocked).IsModified = false;
            }
        }

        private bool EnsurePaymentCanBeChanged()
        {
            if (!IsPaymentGracePeriodExpired())
                return true;

            if (efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "UnlockGracePeriodPayment"))
                return true;

            ApplyPaymentGracePeriodLock(updateLayout: true);

            XtraMessageBox.Show(
                Resources.Form_PaymentDetail_GracePeriodExpired,
                Resources.Common_Attention,
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return false;
        }

        private void bBI_DeletePayment_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (efMethods.EntityExists<TrPaymentHeader>(trPaymentHeader.PaymentHeaderId))
            {
                if (!EnsurePaymentCanBeChanged())
                    return;

                if (MessageBox.Show(Resources.Common_DeleteConfirm, Resources.Common_Attention, MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    string? deletedCurrAccCode = trPaymentHeader.CurrAccCode;
                    Guid? deletedInvoiceId = trPaymentHeader.InvoiceHeaderId;

                    efMethods.DeleteEntityById<TrPaymentHeader>(trPaymentHeader.PaymentHeaderId);

                    //efMethods.DeletePaymentLinesByPaymentHeader

                    // Satıcı bonusu: silinən ödənişə görə verilmiş bonus geri alınır
                    try
                    {
                        SalesBonusService bonusService = new();
                        if (deletedInvoiceId.HasValue)
                            bonusService.SyncInvoice(deletedInvoiceId.Value, Authorization.CurrAccCode);
                        if (!string.IsNullOrWhiteSpace(deletedCurrAccCode))
                            bonusService.SyncCustomer(deletedCurrAccCode, Authorization.CurrAccCode);
                    }
                    catch (Exception ex)
                    {
                        XtraMessageBox.Show(this, ex.InnerException?.Message ?? ex.Message, Resources.Entity_SalesBonusTxn, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    ClearControlsAddNew();
                }
            }
            else
                XtraMessageBox.Show(Resources.Form_PaymentDetail_NoPaymentToDelete);
        }

        private void SelectCurrAcc()
        {
            using (FormCurrAccList form = new(new byte[] { 1, 2, 3 }, false, trPaymentHeader.CurrAccCode))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    btnEdit_CurrAccCode.EditValue = form.dcCurrAcc.CurrAccCode;
                    trPaymentHeader.CurrAccCode = form.dcCurrAcc.CurrAccCode;
                }
            }
        }

        private void gV_PaymentLine_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            gV_PaymentLine.SetRowCellValue(e.RowHandle, colPaymentHeaderId, trPaymentHeader.PaymentHeaderId);
            gV_PaymentLine.SetRowCellValue(e.RowHandle, colPaymentLineId, Guid.NewGuid());
            gV_PaymentLine.SetRowCellValue(e.RowHandle, colPaymentTypeCode, PaymentType.Cash);
            gV_PaymentLine.SetRowCellValue(e.RowHandle, colPaymentMethodId, 1);

            string cashReg = efMethods.SelectCashRegisterByTerminal(Settings.Default.TerminalId);

            if (!String.IsNullOrEmpty(cashReg))
            {
                gV_PaymentLine.SetRowCellValue(e.RowHandle, colCashRegisterCode, cashReg);
                ApplyCashRegisterPaymentType(gV_PaymentLine, e.RowHandle, cashReg);
            }

            string currencyCode = Settings.Default.AppSetting.LocalCurrencyCode;
            DcProcess dcProcess = efMethods.SelectEntityById<DcProcess>("PA");
            if (!string.IsNullOrEmpty(dcProcess.CustomCurrencyCode))
                currencyCode = dcProcess.CustomCurrencyCode;
            DcCurrency currency = efMethods.SelectEntityById<DcCurrency>(currencyCode);
            if (currency is not null)
            {
                gV_PaymentLine.SetRowCellValue(e.RowHandle, colCurrencyCode, currency.CurrencyCode);
                gV_PaymentLine.SetRowCellValue(e.RowHandle, colExchangeRate, currency.ExchangeRate);
            }

            gV_PaymentLine.SetRowCellValue(e.RowHandle, colCreatedDate, DateTime.Now);
            gV_PaymentLine.SetRowCellValue(e.RowHandle, colCreatedUserName, Authorization.CurrAccCode);
        }

        private void gC_PaymentLine_KeyDown(object sender, KeyEventArgs e)
        {
            GridControl gC = sender as GridControl;
            GridView gV = gC.MainView as GridView;

            StandartKeys(e);

            if (e.KeyCode == Keys.Delete)
            {
                if (!EnsurePaymentCanBeChanged())
                    return;

                if (MessageBox.Show(Resources.Common_DeleteConfirm, Resources.Common_Attention, MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;

                gV.DeleteSelectedRows();
            }
        }

        private void StandartKeys(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                SelectCurrAcc();
            }

            if (e.KeyCode == Keys.F2)
            {
                gV_PaymentLine.FocusedColumn = colReceivePayment;
                e.Handled = true;
            }
        }

        private void gV_PaymentLine_CellValueChanging(object sender, CellValueChangedEventArgs e)
        {
            //CalcRowLocNetAmount(e);
        }

        private decimal CalcSummmaryValue()
        {
            decimal sum = 0;

            for (int i = 0; i < gV_PaymentLine.RowCount; i++)
            {
                object value = gV_PaymentLine.GetRowCellValue(i, colPaymentLoc);

                if (value != null && value != DBNull.Value)
                    sum += Convert.ToDecimal(value);
            }

            return sum;
        }

        private void gV_PaymentLine_RowUpdated(object sender, RowObjectEventArgs e)
        {
            if (dataLayoutControl1.IsValid(out List<string> errorList))
            {
                SavePayment();
            }
            else
            {
                string combinedString = errorList.Aggregate((x, y) => x + "" + y);
                XtraMessageBox.Show(combinedString);
            }
        }

        private void gV_PaymentLine_RowDeleted(object sender, RowDeletedEventArgs e)
        {
            if (dataLayoutControl1.IsValid(out List<string> errorList))
            {
                SavePayment();
            }
            else
            {
                string combinedString = errorList.Aggregate((x, y) => x + "" + y);
                XtraMessageBox.Show(combinedString);
            }
        }

        private void bBI_SaveAndClose_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (trPaymentHeader != null && dbContext != null && dataLayoutControl1.IsValid(out List<string> errorList))
            {
                int count = efMethods.SelectPaymentLines(trPaymentHeader.PaymentHeaderId).Count;
                if (count > 0)
                    if (!SavePayment())
                        return;
            }
            this.Close();
        }

        private async void bBI_SendWhatsapp_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (String.IsNullOrEmpty(trPaymentHeader.CurrAccCode))
            {
                MessageBox.Show(Resources.Form_Payment_CurrAccNotSelected);
                return;
            }

            List<string> phoneNums = efMethods.SelectCurrAccWhatsappRecipients(trPaymentHeader.CurrAccCode);
            if (phoneNums.Count == 0)
            {
                MessageBox.Show(Resources.Form_PaymentDetail_PhoneNotFound);
                return;
            }

            MemoryStream? memoryStream = GetPaymentReportImg();
            if (memoryStream == null) return;

            if (Settings.Default.AppSetting.WhatsAppProvider == WhatsAppProvider.API)
            {
                foreach (string phoneNum in phoneNums)
                    await SendWhatsAppViaEvolutionApi(phoneNum, memoryStream);
            }
            else
            {
                if (memoryStream.CanSeek) memoryStream.Position = 0;
                Clipboard.SetImage(Image.FromStream(memoryStream));

                foreach (string phoneNum in phoneNums)
                {
                    sendWhatsApp(phoneNum, $"Ödəniş No: {trPaymentHeader.DocumentNumber}");
                    SaveWhatsAppLog(trPaymentHeader.PaymentHeaderId, phoneNum, memoryStream, $"Ödəniş No: {trPaymentHeader.DocumentNumber}", isSuccessful: true);
                }
            }

            UpdateWhatsAppIcon(trPaymentHeader.PaymentHeaderId, trPaymentHeader.DocumentNumber);
        }

        private string PaymentText(string newLine)
        {
            string paidTxt = "";
            for (int i = 0; i < gV_PaymentLine.DataRowCount; i++)
            {
                TrPaymentLine trPaymentLine = gV_PaymentLine.GetRow(i) as TrPaymentLine;

                decimal pay = trPaymentLine.Payment;

                string txtPay = pay > 0 ? Resources.Form_PaymentDetail_PaymentReceived : Resources.Form_PaymentDetail_PaymentGiven;

                decimal payment = Math.Abs(Math.Round(pay, 2));

                string lineDesc = String.IsNullOrEmpty(trPaymentLine.LineDescription) ? "" : " (" + trPaymentLine.LineDescription + ")";

                paidTxt += txtPay + payment.ToString() + " " + trPaymentLine.CurrencyCode + lineDesc + newLine;
            }

            decimal summaryValue = CalcSummmaryValue();
            decimal balanceAfter = Math.Round(BalanceBefore + summaryValue, 2);
            string balanceTxt = Resources.Form_PaymentDetail_BalanceText + balanceAfter.ToString() + " " + Settings.Default.AppSetting.LocalCurrencyCode;

            return paidTxt + balanceTxt;
        }

        private void sendWhatsApp(string number, string message)
        {
            number = number?.Trim();

            if (String.IsNullOrEmpty(number))
            {
                MessageBox.Show(Resources.Form_PaymentDetail_PhoneNotFound);
                return;
            }

            string link = $"https://web.whatsapp.com/send?phone={number}&text={message}";

            Process myProcess = new();
            myProcess.StartInfo.UseShellExecute = true;
            myProcess.StartInfo.FileName = link;
            myProcess.Start();
        }

        private void bBI_reportPreview_ItemClick(object sender, ItemClickEventArgs e)
        {
            ShowReportPreview();
        }

        private async void BBI_ReportPrintFast_ItemClick(object sender, ItemClickEventArgs e)
        {
            await PrintFast(GetPrinterName(dcTerminal?.PrinterName));
        }

        private async Task PrintFast(string printerName)
        {
            if (trPaymentHeader is null)
            {
                XtraMessageBox.Show(Resources.Form_PaymentDetail_NoPaymentToPrint);
                return;
            }

            try
            {
                printerName = MessageToastService.ResolvePrinterName(printerName);
                await Task.Run(() => GetPrint(trPaymentHeader.PaymentHeaderId, printerName));
                MessageToastService.ShowPrintSuccess(this, printerName, alertControl1);
            }
            catch (Exception ex)
            {
                MessageToastService.ShowPrintFailed(this, printerName, ex.Message, alertControl1);
            }
        }

        private void GetPrint(Guid paymentHeaderId, string printerName)
        {
            XtraReport? xtraReport = GetPaymentReport(paymentHeaderId);
            if (xtraReport is null)
                throw new FileNotFoundException(Resources.Report_NotFound);

            using (xtraReport)
            {
                xtraReport.PrinterName = printerName;

                ReportPrintTool printTool = new(xtraReport);
                printTool.Print();
            }
        }

        private void ShowReportPreview()
        {
            DcReport dcReport = efMethods.SelectReportByName("Report_Embedded_PaymentReport");

            if (dcReport == null)
            {
                XtraMessageBox.Show(Resources.Report_NotFound);
                return;
            }

            foreach (var item in dcReport.DcReportVariables)
                if (item.VariableProperty == nameof(TrPaymentHeader.PaymentHeaderId))
                    item.VariableValue = trPaymentHeader.PaymentHeaderId.ToString();

            FormReportPreview form = new(dcReport.ReportQuery, "", dcReport);
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }

        private MemoryStream? GetPaymentReportImg()
        {
            XtraReport? xtraReport = GetPaymentReport(trPaymentHeader.PaymentHeaderId);

            if (xtraReport == null)
                return null;

            MemoryStream ms = new();
            xtraReport.ExportToImage(ms, new ImageExportOptions() { Format = ImageFormat.Png, PageRange = "1", ExportMode = ImageExportMode.SingleFile, Resolution = 240 });
            xtraReport.Dispose();

            return ms;
        }

        private XtraReport? GetPaymentReport(Guid paymentHeaderId)
        {
            DcReport dcReport = efMethods.SelectReportByName("Report_Embedded_PaymentReport");

            if (dcReport == null)
            {
                XtraMessageBox.Show(Resources.Report_NotFound);
                return null;
            }

            foreach (var item in dcReport.DcReportVariables)
                if (item.VariableProperty == nameof(TrPaymentHeader.PaymentHeaderId))
                    item.VariableValue = paymentHeaderId.ToString();

            SqlParameter[] sqlParameters;
            string query = reportClass.ApplyFilter(dcReport, dcReport.ReportQuery, "", out sqlParameters);
            List<QueryParameter> qryParams = reportClass.ConvertSqlParametersToQueryParameters(sqlParameters);
            CustomSqlQuery mainQuery = new("Main", query);
            mainQuery.Parameters.AddRange(qryParams);
            List<CustomSqlQuery> sqlQueries = new(new[] { mainQuery });

            return reportClass.GetReport(dcReport.ReportName, dcReport.ReportName + ".repx", sqlQueries);
        }

        private string GetPrinterName(string? printerName)
        {
            return string.IsNullOrWhiteSpace(printerName)
                ? new PrinterSettings().PrinterName
                : printerName;
        }

        private async Task SendWhatsAppViaEvolutionApi(string number, MemoryStream memoryStream)
        {
            if (string.IsNullOrEmpty(number))
            {
                MessageBox.Show(Resources.Form_PaymentDetail_PhoneNotFound);
                return;
            }

            var apiSetting = efMethods.SelectEntityById<DcWhatsAppProviderSetting>(1);
            if (apiSetting == null || string.IsNullOrEmpty(apiSetting.ServerUrl) || string.IsNullOrEmpty(apiSetting.InstanceName) || string.IsNullOrEmpty(apiSetting.ApiKey))
            {
                XtraMessageBox.Show(Properties.Resources.Payment_ApiSettingsIncomplete);
                return;
            }

            string formattedNumber = number.Trim().Replace("+", "").Replace(" ", "");
            string caption = string.Format(Resources.Form_PaymentDetail_WhatsAppCaption, trPaymentHeader.DocumentNumber);

            Guid messageLogId = Guid.NewGuid();

            if (!CreditService.HasEnoughWhatsAppBalance())
            {
                SaveWhatsAppLog(trPaymentHeader.PaymentHeaderId, formattedNumber, memoryStream, caption, isSuccessful: false, errorMessage: Properties.Resources.Common_InsufficientBalance, messageLogId: messageLogId);
                MessageToastService.ShowUnsentToast(NotificationChannels.WhatsApp, formattedNumber, Properties.Resources.Common_InsufficientBalance, messageLogId);
                return;
            }

            try
            {
                using var client = new Foxoft.AppCode.EvolutionApiClient(apiSetting.ServerUrl, apiSetting.InstanceName, apiSetting.ApiKey);

                string response = await client.SendImageBase64Async(formattedNumber, memoryStream, caption: caption);

                SaveWhatsAppLog(trPaymentHeader.PaymentHeaderId, formattedNumber, memoryStream, caption, isSuccessful: true, messageLogId: messageLogId);

                MessageToastService.ShowSentToast(NotificationChannels.WhatsApp, formattedNumber, caption, messageLogId);
            }
            catch (Exception ex)
            {
                SaveWhatsAppLog(trPaymentHeader.PaymentHeaderId, formattedNumber, memoryStream, caption, isSuccessful: false, errorMessage: ex.Message, messageLogId: messageLogId);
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
                    MessageType = trPaymentHeader?.DcProcess?.ProcessDesc,
                    Message = message,
                    Sender = Authorization.UserName,
                    CurrAccCode = trPaymentHeader?.CurrAccCode,
                    ImageFileName = imageFileName,
                    IsSuccessful = isSuccessful,
                    LastError = errorMessage,
                    LastTryDate = DateTime.Now
                });

                if (isSuccessful)
                    ctx.TrCredits.Add(CreditService.CreateWhatsAppUsage(trPaymentHeader?.DcProcess?.ProcessDesc, receiverPhone));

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
                Debug.Print($"WhatsApp image save error: {ex.Message}");
                return null;
            }
        }

        private void UpdateWhatsAppIcon(Guid paymentHeaderId, string? documentNumber = null)
        {
            try
            {
                string? docNum = documentNumber ?? trPaymentHeader?.DocumentNumber;
                bool isSent = efMethods.IsWhatsAppSentForPayment(paymentHeaderId, docNum);

                string svgKey = isSent ? "whatsapp_sent" : "whatsapp_unsend";
                bBI_SendWhatsapp.ImageOptions.SvgImage = svgImageCollection1[svgKey];
                if (bBI_SendWhatsapp.Links != null)
                {
                    foreach (BarItemLink link in bBI_SendWhatsapp.Links)
                        link.Invalidate();
                }
            }
            catch (Exception ex)
            {
                Debug.Print($"WhatsApp icon update error: {ex.Message}");
            }
        }

        private void bBI_NewPayment_ItemClick(object sender, ItemClickEventArgs e)
        {
            ClearControlsAddNew();
        }

        private void dataLayout_KeyDown(object sender, KeyEventArgs e)
        {
            StandartKeys(e);
        }

        private void bBI_CopyPayment_ItemClick(object sender, ItemClickEventArgs e)
        {
            string CopyText = PaymentText("\n");

            Clipboard.SetText(CopyText);
        }

        private void repoBtnEdit_CashregisterCode_ButtonPressed(object sender, ButtonPressedEventArgs e)
        {
            ButtonEdit editor = (ButtonEdit)sender;

            using (FormCashRegisterList form = new(editor.EditValue?.ToString(), trPaymentHeader.StoreCode))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    string cashRegCode = form.dcCurrAcc.CurrAccCode;
                    editor.EditValue = cashRegCode;
                    gV_PaymentLine.SetFocusedRowCellValue(colCashRegisterCode, cashRegCode);
                    ApplyCashRegisterPaymentType(gV_PaymentLine, gV_PaymentLine.FocusedRowHandle, cashRegCode);
                }
            }
        }

        private void ApplyCashRegisterPaymentType(GridView view, int rowHandle, string? cashRegCode = null, bool showMessage = false)
        {
            if (rowHandle < 0)
                return;

            cashRegCode ??= view.GetRowCellValue(rowHandle, colCashRegisterCode)?.ToString();
            if (string.IsNullOrWhiteSpace(cashRegCode))
                return;

            DcCurrAcc cashReg = efMethods.SelectCashReg(cashRegCode);
            if (cashReg is null)
            {
                view.SetRowCellValue(rowHandle, colCashRegisterCode, null);

                if (showMessage)
                    XtraMessageBox.Show(Resources.Form_Payment_CashRegisterNotFound);

                return;
            }

            PaymentType paymentTypeCode = cashReg.CashRegPaymentTypeCode ?? PaymentType.Cash;
            if (paymentTypeCode == PaymentType.Bonus && !efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "BonusPayment"))
            {
                view.SetRowCellValue(rowHandle, colCashRegisterCode, null);
                if (showMessage)
                    XtraMessageBox.Show(Resources.Common_NoPermission, Resources.Common_Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int paymentMethodId = efMethods.SelectDefaultPaymentMethodId(paymentTypeCode);

            view.SetRowCellValue(rowHandle, colPaymentTypeCode, paymentTypeCode);
            view.SetRowCellValue(rowHandle, colPaymentMethodId, paymentMethodId);
        }

        private void barButtonItem1_ItemClick(object sender, ItemClickEventArgs e)
        {

        }

        private void barButtonItem2_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!String.IsNullOrEmpty(trPaymentHeader.CurrAccCode))
            {
            }
            else
                MessageBox.Show(Resources.Form_Payment_CurrAccNotSelected);
        }

        private void barButtonItem3_ItemClick(object sender, ItemClickEventArgs e)
        {
            //TwilioClass twilio = new TwilioClass();
            //twilio.AlmaDolmasi();
        }

        private void BBI_Info_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (trPaymentHeader == null || trPaymentHeader.PaymentHeaderId == Guid.Empty)
                return;

            string createdUser = efMethods.GetUserDisplayName(trPaymentHeader.CreatedUserName);

            var lines = efMethods.SelectPaymentLines(trPaymentHeader.PaymentHeaderId);
            var latestLine = lines.OrderByDescending(x => x.LastUpdatedDate).FirstOrDefault();

            DateTime lastUpdatedDate = trPaymentHeader.LastUpdatedDate;
            string lastUpdatedUserNameCode = trPaymentHeader.LastUpdatedUserName;

            if (latestLine != null && latestLine.LastUpdatedDate > lastUpdatedDate)
            {
                lastUpdatedDate = latestLine.LastUpdatedDate;
                lastUpdatedUserNameCode = latestLine.LastUpdatedUserName;
            }

            string updatedUser = efMethods.GetUserDisplayName(lastUpdatedUserNameCode);

            string createdUserName = ReflectionExt.GetDisplayName<TrPaymentHeader>(x => x.CreatedUserName) + ": " + createdUser;
            string createdDate = ReflectionExt.GetDisplayName<TrPaymentHeader>(x => x.CreatedDate) + ": " + trPaymentHeader.CreatedDate.ToString();
            string updatedUserName = ReflectionExt.GetDisplayName<TrPaymentHeader>(x => x.LastUpdatedUserName) + ": " + updatedUser;
            string updatedDateText = ReflectionExt.GetDisplayName<TrPaymentHeader>(x => x.LastUpdatedDate) + ": " + lastUpdatedDate.ToString();

            XtraMessageBox.Show(createdUserName + "\n\n" + createdDate + "\n\n" + updatedUserName + "\n\n" + updatedDateText,
                                Resources.Form_PaymentDetail_Info_Caption,
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
        }

        private void gV_PaymentLine_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            GridView gV = (GridView)sender;

            if (gV is not null)
            {
                if (e.Column != colLastUpdatedDate && e.Column != colLastUpdatedUserName && !e.Column.ReadOnly && e.Column.OptionsColumn.AllowEdit)
                {
                    object oldvalue1 = gV.ActiveEditor?.OldEditValue;

                    if (!object.Equals(e.Value, oldvalue1))
                    {
                        string userName = !string.IsNullOrWhiteSpace(Authorization.UserDesc)
                            ? Authorization.UserDesc
                            : (efMethods.SelectMainUser(Authorization.CurrAccCode)?.UserDesc
                                ?? efMethods.SelectCurrAcc(Authorization.CurrAccCode)?.CurrAccDesc
                                ?? Authorization.CurrAccCode);

                        gV.SetRowCellValue(e.RowHandle, colLastUpdatedDate, DateTime.Now);
                        gV.SetRowCellValue(e.RowHandle, colLastUpdatedUserName, userName);
                    }
                }

                if (e.Column == colCashRegisterCode)
                    ApplyCashRegisterPaymentType(gV, e.RowHandle, showMessage: true);
            }
        }

        private void gV_PaymentLine_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            //MessageBox.Show("FocusedRowChanged");
        }

        private void gV_PaymentLine_CustomUnboundColumnData(object sender, CustomColumnDataEventArgs e)
        {
            if (new GridColumn[] { colRunningTotal, colRunningTotalBefore }.Contains(e.Column) && e.IsGetData)
            {
                GridView view = sender as GridView;
                decimal runningTotal = BalanceBefore;

                if (e.Column == colRunningTotalBefore)
                {
                    for (int i = 0; i < e.ListSourceRowIndex; i++)
                    {
                        decimal value = Math.Round(Convert.ToDecimal(view.GetListSourceRowCellValue(i, colPaymentLoc)), 2);
                        runningTotal += value;
                    }
                }
                else if (e.Column == colRunningTotal)
                {
                    for (int i = 0; i <= e.ListSourceRowIndex; i++)
                    {
                        decimal value = Math.Round(Convert.ToDecimal(view.GetListSourceRowCellValue(i, colPaymentLoc)), 2);
                        runningTotal += value;
                    }
                }

                e.Value = runningTotal;
            }
        }

        private void btnEdit_CurrAccCode_Validating(object sender, CancelEventArgs e)
        {
            object eValue = trPaymentHeader?.CurrAccCode;

            if (eValue is not null)
            {
                DcCurrAcc curr = efMethods.SelectCurrAcc(eValue.ToString());

                if (curr is null)
                    e.Cancel = true;
            }
        }

        private void btnEdit_CurrAccCode_InvalidValue(object sender, InvalidValueExceptionEventArgs e)
        {
            e.ErrorText = Resources.Form_PaymentDetail_CurrAccNotFound;
            e.ExceptionMode = ExceptionMode.DisplayError;
        }

        private void UpdateBalanceBefore()
        {
            BalanceBefore = 0;

            if (trPaymentHeader is null || string.IsNullOrWhiteSpace(trPaymentHeader.CurrAccCode))
                return;

            DateTime opDateTime = trPaymentHeader.OperationDate.Add(trPaymentHeader.OperationTime);
            BalanceBefore = Math.Round(efMethods.SelectCurrAccBalance(
                trPaymentHeader.CurrAccCode,
                opDateTime,
                null,
                trPaymentHeader.PaymentHeaderId), 2);
        }

        private void btnEdit_CurrAccCode_EditValueChanged(object sender, EventArgs e)
        {
            string eValueStr = btnEdit_CurrAccCode.EditValue?.ToString();
            lbl_CurrAccDesc.Text = "";
            BalanceBefore = 0;

            if (!string.IsNullOrEmpty(eValueStr))
            {
                DcCurrAcc curr = efMethods.SelectCurrAcc(eValueStr);
                if (trPaymentHeader != null)
                    trPaymentHeader.CurrAccCode = curr?.CurrAccCode;

                if (curr != null)
                {
                    lbl_CurrAccDesc.Text = $"{curr.CurrAccDesc} {curr.FirstName} {curr.LastName}".Trim();
                    UpdateBalanceBefore();
                }
            }

            gV_PaymentLine.LayoutChanged();
        }

        private void OperationDateDateEdit_EditValueChanged(object sender, EventArgs e)
        {
            UpdateBalanceBefore();
            gV_PaymentLine.LayoutChanged();
        }

        private void OperationTimeTimeSpanEdit_EditValueChanged(object sender, EventArgs e)
        {
            UpdateBalanceBefore();
            gV_PaymentLine.LayoutChanged();
        }

        private void LUE_StoreCode_PopupFilter(object sender, PopupFilterEventArgs e)
        {
            LUE_StoreCode.Properties.DataSource = efMethods.SelectStores();
        }

        private void gV_PaymentLine_ShownEditor(object sender, EventArgs e)
        {
            CultureInfo customCulture = (CultureInfo)CultureInfo.CurrentCulture.Clone();
            customCulture.NumberFormat.NumberDecimalSeparator = ".";

            if (gV_PaymentLine.ActiveEditor is TextEdit activeEditor &&
                (gV_PaymentLine.FocusedColumn == colExchangeRate ||
                 gV_PaymentLine.FocusedColumn == colReceivePayment ||
                 gV_PaymentLine.FocusedColumn == colMakePayment ||
                 gV_PaymentLine.FocusedColumn == colPayment ||
                 gV_PaymentLine.FocusedColumn == colPaymentLoc))
            {
                if (activeEditor != null)
                {
                    activeEditor.Properties.Mask.MaskType = MaskType.Numeric;
                    activeEditor.Properties.Mask.Culture = customCulture; ; // Ensure '.' is used
                }
            }
        }

        private void popupMenuReports_BeforePopup(object sender, CancelEventArgs e)
        {

        }

        private void popupMenuPrinters_BeforePopup(object sender, CancelEventArgs e)
        {
            if (sender is not PopupMenu menu)
            {
                e.Cancel = true;
                return;
            }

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
                MessageBox.Show(string.Format(Resources.Form_PaymentDetail_PrinterError, ex.Message));
            }

            e.Cancel = false;
        }

        private void BBI_EditPayment_ItemClick_1(object sender, ItemClickEventArgs e)
        {
            bool canEditLocked = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "EditLockedPayment");
            bool canUnlockGrace = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "UnlockGracePeriodPayment");
            if (!canEditLocked && !canUnlockGrace)
            {
                MessageBox.Show(Resources.Common_AccessDenied);
                return;
            }

            if (LCG_Payment.Enabled)
            {
                LCG_Payment.Enabled = false;
                if (trPaymentHeader is not null)
                {
                    trPaymentHeader.IsLocked = true;
                    if (efMethods.EntityExists<TrPaymentHeader>(trPaymentHeader.PaymentHeaderId))
                        efMethods.UpdatePaymentIsLocked(trPaymentHeader.PaymentHeaderId, true);
                }
            }
            else
            {
                if (!EnsurePaymentCanBeChanged())
                    return;

                LCG_Payment.Enabled = true;
                if (trPaymentHeader is not null)
                {
                    trPaymentHeader.IsLocked = false;
                    if (efMethods.EntityExists<TrPaymentHeader>(trPaymentHeader.PaymentHeaderId))
                        efMethods.UpdatePaymentIsLocked(trPaymentHeader.PaymentHeaderId, false);
                }
            }
        }

        private void BBI_Previous_ItemClick(object sender, ItemClickEventArgs e)
        {
            NavigateToAdjacentPayment(isPrevious: true);
        }

        private void BBI_Next_ItemClick(object sender, ItemClickEventArgs e)
        {
            NavigateToAdjacentPayment(isPrevious: false);
        }

        private void NavigateToAdjacentPayment(bool isPrevious)
        {
            if (trPaymentHeader == null)
                return;

            using var ctx = new subContext();

            TrPaymentHeader adjacent;

            if (isPrevious)
            {
                adjacent = ctx.TrPaymentHeaders
                    .Where(x => x.ProcessCode == "PA" &&
                        (x.OperationDate < trPaymentHeader.OperationDate ||
                         (x.OperationDate == trPaymentHeader.OperationDate && x.OperationTime < trPaymentHeader.OperationTime) ||
                         (x.OperationDate == trPaymentHeader.OperationDate && x.OperationTime == trPaymentHeader.OperationTime && x.PaymentHeaderId.CompareTo(trPaymentHeader.PaymentHeaderId) < 0)))
                    .OrderByDescending(x => x.OperationDate)
                    .ThenByDescending(x => x.OperationTime)
                    .ThenByDescending(x => x.PaymentHeaderId)
                    .FirstOrDefault();
            }
            else
            {
                adjacent = ctx.TrPaymentHeaders
                    .Where(x => x.ProcessCode == "PA" &&
                        (x.OperationDate > trPaymentHeader.OperationDate ||
                         (x.OperationDate == trPaymentHeader.OperationDate && x.OperationTime > trPaymentHeader.OperationTime) ||
                         (x.OperationDate == trPaymentHeader.OperationDate && x.OperationTime == trPaymentHeader.OperationTime && x.PaymentHeaderId.CompareTo(trPaymentHeader.PaymentHeaderId) > 0)))
                    .OrderBy(x => x.OperationDate)
                    .ThenBy(x => x.OperationTime)
                    .ThenBy(x => x.PaymentHeaderId)
                    .FirstOrDefault();
            }

            if (adjacent == null)
            {
                XtraMessageBox.Show(Resources.Common_NoMoreRecords, Resources.Common_Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            LoadPayment(adjacent.PaymentHeaderId);
        }

        #region Related Documents

        private void PopulateRelatedDocumentsMenu()
        {
            BSI_RelatedDocuments.ClearLinks();

            if (trPaymentHeader is null || trPaymentHeader.PaymentHeaderId == Guid.Empty)
                return;

            using var ctx = new subContext();

            // Related invoice
            if (trPaymentHeader.InvoiceHeaderId.HasValue)
            {
                var invoice = ctx.TrInvoiceHeaders
                    .Include(x => x.DcProcess)
                    .FirstOrDefault(x => x.InvoiceHeaderId == trPaymentHeader.InvoiceHeaderId.Value);

                if (invoice is not null)
                {
                    var item = new BarButtonItem();
                    string processDesc = invoice.DcProcess?.ProcessDesc ?? invoice.ProcessCode;
                    string returnMark = invoice.IsReturn ? "-" + Resources.Entity_InvoiceHeader_IsReturn : "";
                    item.Caption = $"{processDesc}{returnMark} - {invoice.DocumentNumber} ({invoice.DocumentDate:dd.MM.yyyy})";
                    item.ImageOptions.SvgImage = svgImageCollection1["relatedInvoice"];
                    item.Tag = new RelatedDocumentTag { DocumentType = "Invoice", DocumentId = invoice.InvoiceHeaderId };
                    item.ItemClick += BSI_RelatedDocuments_ItemClick;
                    BSI_RelatedDocuments.AddItem(item);
                }

                // Sibling payments (other payments for the same invoice)
                var siblingPayments = ctx.TrPaymentHeaders
                    .Include(x => x.DcCurrAcc)
                    .Where(x => x.InvoiceHeaderId == trPaymentHeader.InvoiceHeaderId.Value
                             && x.PaymentHeaderId != trPaymentHeader.PaymentHeaderId)
                    .OrderBy(x => x.DocumentDate)
                    .ThenBy(x => x.DocumentNumber)
                    .ToList();

                foreach (var sibling in siblingPayments)
                {
                    var item = new BarButtonItem();
                    item.Caption = $"{Resources.Entity_PaymentHeader} - {sibling.DocumentNumber} ({sibling.DocumentDate:dd.MM.yyyy})";
                    item.ImageOptions.SvgImage = svgImageCollection1["relatedPayment"];
                    item.Tag = new RelatedDocumentTag { DocumentType = "Payment", DocumentId = sibling.PaymentHeaderId };
                    item.ItemClick += BSI_RelatedDocuments_ItemClick;
                    BSI_RelatedDocuments.AddItem(item);
                }
            }
        }

        private void BSI_RelatedDocuments_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.Item.Tag is not RelatedDocumentTag tag)
                return;

            FormERP formERP = Application.OpenForms[nameof(FormERP)] as FormERP;

            if (tag.DocumentType == "Invoice")
            {
                Guid invoiceHeaderId = tag.DocumentId;

                // Check if already open
                if (formERP is not null)
                {
                    foreach (Form child in formERP.MdiChildren)
                    {
                        if (child is FormInvoice frm &&
                            frm.trInvoiceHeader.InvoiceHeaderId == invoiceHeaderId)
                        {
                            frm.Activate();
                            return;
                        }
                    }
                }

                TrInvoiceHeader relatedHeader = efMethods.SelectInvoiceHeader(invoiceHeaderId);
                if (relatedHeader is null)
                    return;

                string claim = CustomExtensions.GetClaim(relatedHeader.ProcessCode);
                if (!efMethods.CurrAccHasClaims(Authorization.CurrAccCode, claim))
                {
                    XtraMessageBox.Show(Resources.Common_AccessDenied);
                    return;
                }

                byte[] bytes = CustomExtensions.GetProductTypeArray(relatedHeader.ProcessCode);
                FormInvoice invoiceFrm = new(relatedHeader.ProcessCode, null, bytes, null, invoiceHeaderId);

                if (formERP is not null)
                {
                    invoiceFrm.MdiParent = formERP;
                    invoiceFrm.WindowState = FormWindowState.Maximized;
                    invoiceFrm.Show();

                    if (formERP.parentRibbonControl.MergedPages.Count > 0)
                        formERP.parentRibbonControl.SelectedPage = formERP.parentRibbonControl.MergedPages[0];
                }
                else
                {
                    invoiceFrm.Show(this);
                }
            }
            else if (tag.DocumentType == "Payment")
            {
                Guid paymentHeaderId = tag.DocumentId;

                // Check if already open
                if (formERP is not null)
                {
                    foreach (Form child in formERP.MdiChildren)
                    {
                        if (child is FormPaymentDetail frm &&
                            frm.trPaymentHeader?.PaymentHeaderId == paymentHeaderId)
                        {
                            frm.Activate();
                            return;
                        }
                    }
                }

                FormPaymentDetail paymentFrm = new(paymentHeaderId);

                if (formERP is not null)
                {
                    paymentFrm.MdiParent = formERP;
                    paymentFrm.WindowState = FormWindowState.Maximized;
                    paymentFrm.Show();

                    if (formERP.parentRibbonControl.MergedPages.Count > 0)
                        formERP.parentRibbonControl.SelectedPage = formERP.parentRibbonControl.MergedPages[0];
                }
                else
                {
                    paymentFrm.Show(this);
                }
            }
        }

        private class RelatedDocumentTag
        {
            public string DocumentType { get; set; }
            public Guid DocumentId { get; set; }
        }

        #endregion
    }
}
