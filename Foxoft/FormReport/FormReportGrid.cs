#region usings
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.Utils.Design;
using DevExpress.Utils.Menu;
using DevExpress.Utils.VisualEffects;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Localization;
using DevExpress.XtraGrid.Menu;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.Design;
using DevExpress.XtraReports.UI;
using DevExpress.XtraReports.UserDesigner;
using DevExpress.XtraReports.UserDesigner.Native;
using Foxoft.AppCode;
using Foxoft.AppCode.Service;
using Foxoft.Models;
using Foxoft.Models.Entity.Report;
using Foxoft.Properties;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
#endregion

namespace Foxoft
{
    public partial class FormReportGrid : RibbonForm
    {
        EfMethods efMethods = new();
        AdoMethods adoMethods = new();
        ReportClass reportClass = new();
        DcReport dcReport = new();
        SqlParameter[] sqlParameters;
        subContext dbContext = new();

        string ReportQuery = "select 0 Nothing";
        string ProductsFolder = string.Empty;

        RepositoryItemPictureEdit riPictureEdit = new();
        private DocumentLockService _lockService;
        GridColumn colImage = new();

        public FormReportGrid()
        {
            InitializeComponent();

            InitializeGVReportEvents();

            _lockService = new DocumentLockService(dbContext);

            SettingStore settingStore = efMethods.SelectSettingStore(Authorization.StoreCode);
            try
            {
                if (!string.IsNullOrWhiteSpace(settingStore?.ImageFolder) && !CustomExtensions.DirectoryExist(settingStore.ImageFolder))
                    Directory.CreateDirectory(settingStore.ImageFolder);
            }
            catch (UnauthorizedAccessException) { }

            ProductsFolder = CustomExtensions.CombinePath(settingStore?.ImageFolder, "Products");

            GridLocalizer.Active = new MyGridLocalizer();
        }

        private void InitializeGVReportEvents()
        {
            gV_Report.RowStyle += gV_Report_RowStyle;
            gV_Report.PopupMenuShowing += gV_Report_PopupMenuShowing;
            gV_Report.CalcRowHeight += gV_Report_CalcRowHeight;
            gV_Report.ShowingEditor += gV_Report_ShowingEditor;
            gV_Report.CustomUnboundColumnData += gV_Report_CustomUnboundColumnData;
        }

        public FormReportGrid(string query, string filter, DcReport dcReport)
            : this()
        {
            this.dcReport = dcReport;
            Text = dcReport.ReportName;

            ReportQuery = reportClass.ApplyFilter(dcReport, query, filter, out sqlParameters);

            LoadData();
            LoadLayout();
        }

        public FormReportGrid(string qry, string filter, DcReport dcReport, string? activeFilterStr)
           : this(qry, filter, dcReport)
        {
            gV_Report.ActiveFilterString = activeFilterStr;
        }

        Dictionary<string, Image> imageCache = new(StringComparer.OrdinalIgnoreCase);
        private void gV_Report_CustomUnboundColumnData(object sender, CustomColumnDataEventArgs e)
        {
            if (e.Column == colImage && e.IsGetData)
            {
                if (string.IsNullOrWhiteSpace(ProductsFolder))
                    return;

                GridView gV = sender as GridView;
                int rowInd = gV.GetRowHandle(e.ListSourceRowIndex);
                string productCode = gV.GetRowCellValue(rowInd, nameof(DcProduct.ProductCode)) as string ?? string.Empty;
                string path = CustomExtensions.CombinePath(ProductsFolder, productCode, productCode + ".jpg");
                if (string.IsNullOrWhiteSpace(path))
                    return;

                if (!imageCache.TryGetValue(path, out var img))
                {
                    img = GetImage(path);
                    imageCache[path] = img;
                }
                e.Value = img;
            }
        }

        Image GetImage(string path)
        {
            try
            {
                if (!File.Exists(path))
                    return null;

                using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var tmp = Image.FromStream(stream))
                {
                    // Clone so we don’t hold the file handle
                    return (Image)tmp.Clone();
                }
            }
            catch
            {
                return null;
            }
        }


        public class MyGridLocalizer : GridLocalizer
        {
            public override string GetLocalizedString(GridStringId id)
            {
                if (id == GridStringId.MenuFooterMaxFormat)
                    return "{0}";
                if (id == GridStringId.MenuFooterMinFormat)
                    return "{0}";
                if (id == GridStringId.MenuFooterSumFormat)
                    return "{0}";
                if (id == GridStringId.MenuFooterCountFormat)
                    return "{0}";
                if (id == GridStringId.MenuFooterAverageFormat)
                    return "{0}";

                return base.GetLocalizedString(id);
            }
        }

        private void LoadData()
        {
            DataTable dt = adoMethods.SqlGetDt(ReportQuery, sqlParameters, dcReport?.ReportName);
            gC_Report.DataSource = dt;
            gV_Report.MoveLast();
            gV_Report.MakeRowVisible(gV_Report.FocusedRowHandle);
        }

        private void HyperLinkColumns()
        {
            GridColumn col_DocumentNumber = gV_Report.Columns["DocumentNumber"];
            if (col_DocumentNumber is not null)
            {
                RepositoryItemHyperLinkEdit HLE_DocumentNum = new();
                HLE_DocumentNum.SingleClick = true;
                HLE_DocumentNum.OpenLink += repoHLE_DocumentNumber_OpenLink;
                col_DocumentNumber.ColumnEdit = HLE_DocumentNum;
                col_DocumentNumber.OptionsColumn.AllowEdit = true;
                col_DocumentNumber.OptionsColumn.ReadOnly = true;
            }

            GridColumn col_InvoiceNum = gV_Report.Columns["InvoiceNumber"];
            if (col_InvoiceNum is not null)
            {
                RepositoryItemHyperLinkEdit HLE_InvoiceNum = new();
                HLE_InvoiceNum.SingleClick = true;
                HLE_InvoiceNum.OpenLink += repoHLE_DocumentNumber_OpenLink;
                col_InvoiceNum.ColumnEdit = HLE_InvoiceNum;
                col_InvoiceNum.OptionsColumn.AllowEdit = true;
                col_InvoiceNum.OptionsColumn.ReadOnly = true;
            }

            GridColumn col_ProductCode = gV_Report.Columns["ProductCode"];
            if (col_ProductCode is not null)
            {
                RepositoryItemHyperLinkEdit HLE_ProductCode = new();
                HLE_ProductCode.SingleClick = true;
                HLE_ProductCode.OpenLink += repoHLE_ProductCode_OpenLink;
                col_ProductCode.ColumnEdit = HLE_ProductCode;
                col_ProductCode.OptionsColumn.AllowEdit = true;
                col_ProductCode.OptionsColumn.ReadOnly = true;

                if (gV_Report.Columns["Image"] == null)
                {
                    CreateColImage();
                    gV_Report.Columns.Add(colImage);
                }
            }

            GridColumn col_CurrAccCode = gV_Report.Columns["CurrAccCode"];
            if (col_CurrAccCode is not null)
            {
                RepositoryItemHyperLinkEdit HLE_CurrAccCode = new();
                HLE_CurrAccCode.SingleClick = true;
                HLE_CurrAccCode.OpenLink += repoHLE_CurrAccCode_OpenLink;
                col_CurrAccCode.ColumnEdit = HLE_CurrAccCode;
                col_CurrAccCode.OptionsColumn.AllowEdit = true;
                col_CurrAccCode.OptionsColumn.ReadOnly = true;
            }
        }

        private void CreateColImage()
        {
            colImage.FieldName = "Image";
            colImage.Caption = Resources.Form_ReportGrid_Column_Image;
            colImage.UnboundType = UnboundColumnType.Object;
            colImage.OptionsColumn.AllowEdit = false;
            colImage.OptionsColumn.FixedWidth = false;
            colImage.Visible = true;

            colImage.ColumnEdit = riPictureEdit;
            riPictureEdit.SizeMode = PictureSizeMode.Zoom;
            riPictureEdit.NullText = " ";
            if (!gC_Report.RepositoryItems.Contains(riPictureEdit))
                gC_Report.RepositoryItems.Add(riPictureEdit);
        }

        private void bBI_LayoutSave_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (dcReport.ReportId > 0)
            {
                using var ms = new MemoryStream();
                gV_Report.SaveLayoutToStream(ms);
                ms.Seek(0, SeekOrigin.Begin);
                using var reader = new StreamReader(ms, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, leaveOpen: false);
                string layoutTxt = reader.ReadToEnd();
                efMethods.UpdateReportLayout(dcReport.ReportId, layoutTxt);
            }
        }

        private void bBI_LayoutLoad_ItemClick(object sender, ItemClickEventArgs e)
        {
            LoadLayout();
        }

        private void LoadLayout()
        {
            dcReport = efMethods.SelectReport(dcReport.ReportId);
            if (!string.IsNullOrEmpty(dcReport.ReportLayout) && dcReport.ReportId > 0)
            {
                byte[] byteArray = Encoding.Unicode.GetBytes(dcReport.ReportLayout);
                using MemoryStream stream = new(byteArray);
                gV_Report.RestoreLayoutFromStream(stream);
            }
            TrimNumbersFormat();
            HyperLinkColumns();
        }

        private void bBI_gridOptions_ItemClick(object sender, ItemClickEventArgs e)
        {
            FormReportGridOptions gridSetting = new FormReportGridOptions(gV_Report);
            gridSetting.ShowDialog();
        }

        private void bBI_DesignClear_ItemClick(object sender, ItemClickEventArgs e)
        {
            gV_Report.PopulateColumns();
            HyperLinkColumns();
        }

        GridColumn prevColumn = null; // Disable the Immediate Edit Cell
        int prevRow = -1;
        private void gV_Report_ShowingEditor(object sender, CancelEventArgs e)
        {
            GridView view = sender as GridView;

            // Disable the Immediate Edit Cell
            if (prevColumn != view.FocusedColumn || prevRow != view.FocusedRowHandle)
                e.Cancel = true;
            prevColumn = view.FocusedColumn;
            prevRow = view.FocusedRowHandle;
        }

        private void repoHLE_ProductCode_OpenLink(object sender, OpenLinkEventArgs e)
        {
            prevColumn = null;
            prevRow = -1;
            e.Handled = true;
            object objProductCode = e.EditValue ?? gV_Report.GetFocusedRowCellValue("ProductCode");
            string productCode = objProductCode?.ToString();
            if (!String.IsNullOrEmpty(productCode))
                OpenFormProduct(productCode);
        }

        private void repoHLE_CurrAccCode_OpenLink(object sender, OpenLinkEventArgs e)
        {
            prevColumn = null;
            prevRow = -1;
            e.Handled = true;
            object objCurrAccCode = e.EditValue ?? gV_Report.GetFocusedRowCellValue("CurrAccCode");
            string currAccCode = objCurrAccCode?.ToString();
            if (!String.IsNullOrEmpty(currAccCode))
                OpenFormCurrAcc(currAccCode);
        }

        private void repoHLE_DocumentNumber_OpenLink(object sender, OpenLinkEventArgs e)
        {
            prevColumn = null;
            prevRow = -1;
            e.Handled = true;
            string strDocNum = e.EditValue?.ToString();
            if (string.IsNullOrEmpty(strDocNum))
            {
                object objDocNum = gV_Report.GetFocusedRowCellValue("DocumentNumber")
                                ?? gV_Report.GetFocusedRowCellValue("InvoiceNumber")
                                ?? gV_Report.GetFocusedValue();
                strDocNum = objDocNum?.ToString();
            }

            if (!String.IsNullOrEmpty(strDocNum))
            {
                bool isOpen = InvoiceIsOpen(strDocNum);

                if (!isOpen)
                    OpenFormInvoice(strDocNum);
            }
        }

        private bool InvoiceIsOpen(string docNum)
        {
            bool isOpen = false;
            Process[]? processes = Process.GetProcessesByName("Foxoft");
            foreach (Process? process in processes)
            {
                List<WindowInfo> childWindows = WindowsAPI.GetMDIChildWindowsOfProcess(process);
                foreach (WindowInfo? window in childWindows)
                {
                    if (window.Tag == docNum)
                    {
                        isOpen = true;
                        XtraMessageBox.Show(Resources.Form_ReportGrid_Message_InvoiceIsOpen);
                    }
                }
            }

            return isOpen;
        }

        private void OpenFormInvoice(string strDocNum)
        {
            TrPaymentHeader trPaymentHeader = efMethods.SelectPaymentHeaderByDocNum(strDocNum);
            TrInvoiceHeader trInvoiceHeader = efMethods.SelectInvoiceHeaderByDocNum(strDocNum);
            TrPayrollHeader trPayrollHeader = null;

            object objCurrAcc = gV_Report.GetRowCellValue(gV_Report.FocusedRowHandle, "CurrAccCode");
            string currAccCode = objCurrAcc?.ToString();

            object objPayrollId = gV_Report.GetRowCellValue(gV_Report.FocusedRowHandle, "PayrollHeaderId");
            if (objPayrollId is Guid gId && gId != Guid.Empty)
                trPayrollHeader = efMethods.SelectEntityByIdWithLine(gId);
            else if (objPayrollId is string sId && Guid.TryParse(sId, out Guid parsedGId) && parsedGId != Guid.Empty)
                trPayrollHeader = efMethods.SelectEntityByIdWithLine(parsedGId);

            if (trPayrollHeader == null)
                trPayrollHeader = efMethods.SelectPayrollHeaderByDocNum(strDocNum, currAccCode);

            if (trInvoiceHeader is null && trPaymentHeader is null && trPayrollHeader is null)
            {
                object fallbackDoc = gV_Report.GetRowCellValue(gV_Report.FocusedRowHandle, "DocumentNumber");
                if (fallbackDoc != null && fallbackDoc.ToString() != strDocNum)
                {
                    strDocNum = fallbackDoc.ToString();
                    trPaymentHeader = efMethods.SelectPaymentHeaderByDocNum(strDocNum);
                    trInvoiceHeader = efMethods.SelectInvoiceHeaderByDocNum(strDocNum);
                    if (trPayrollHeader == null)
                        trPayrollHeader = efMethods.SelectPayrollHeaderByDocNum(strDocNum, currAccCode);
                }
            }

            if (trInvoiceHeader is not null)
            {
                string claim = CustomExtensions.GetClaim(trInvoiceHeader.ProcessCode);

                bool currAccHasClaims = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, claim);
                if (!currAccHasClaims)
                {
                    MessageBox.Show(Resources.Common_AccessDenied);
                    return;
                }

                FormERP formERP = Application.OpenForms[nameof(FormERP)] as FormERP;

                Guid formInstanceId = Guid.NewGuid();
                byte[] bytes = CustomExtensions.GetProductTypeArray(trInvoiceHeader.ProcessCode);

                if (TryAcquireInvoiceLockForEdit(trInvoiceHeader.InvoiceHeaderId, formERP, formInstanceId))
                {
                    FormInvoice frm = new(trInvoiceHeader.ProcessCode, null, bytes, null, trInvoiceHeader.InvoiceHeaderId);
                    frm._formInstanceId = formInstanceId;
                    frm.MdiParent = formERP;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                    formERP.parentRibbonControl.SelectedPage = formERP.parentRibbonControl.MergedPages[0];
                }
            }
            else if (trPaymentHeader is not null)
            {
                bool currAccHasMakePaymentClaims = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "MakePayment");
                bool currAccHasReceivePaymentClaims = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "ReceivePayment");

                if (!(currAccHasMakePaymentClaims || currAccHasReceivePaymentClaims))
                {
                    MessageBox.Show(Resources.Common_AccessDenied);
                    return;
                }

                if (trPaymentHeader.ProcessCode == "PA")
                {
                    FormPaymentDetail frm = new(trPaymentHeader.PaymentHeaderId);
                    FormERP formERP = Application.OpenForms[nameof(FormERP)] as FormERP;
                    frm.MdiParent = formERP;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                    if (formERP.parentRibbonControl.MergedPages.Count > 0)
                        formERP.parentRibbonControl.SelectedPage = formERP.parentRibbonControl.MergedPages[0];
                }
                else if (trPaymentHeader.ProcessCode == "CT")
                {
                    FormMoneyTransfer frm = new(trPaymentHeader.PaymentHeaderId);
                    FormERP formERP = Application.OpenForms[nameof(FormERP)] as FormERP;
                    frm.MdiParent = formERP;
                    frm.WindowState = FormWindowState.Maximized;
                    frm.Show();
                    formERP.parentRibbonControl.SelectedPage = formERP.parentRibbonControl.MergedPages[0];
                }
            }
            else if (trPayrollHeader is not null)
            {
                bool currAccHasClaims = efMethods.CurrAccHasClaims(Authorization.CurrAccCode, "PayrollList");
                if (!currAccHasClaims)
                {
                    MessageBox.Show(Resources.Common_AccessDenied);
                    return;
                }

                using FormPayrollEdit frm = new(trPayrollHeader.Id);
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    LoadData();
                }
            }
            else
                MessageBox.Show(Resources.Common_NotFound);
        }
        private bool TryActivateOpenInvoiceWindow(Guid invoiceHeaderId, FormERP formERP)
        {
            if (formERP == null)
                return false;

            foreach (Form child in formERP.MdiChildren)
            {
                if (child is FormInvoice frm &&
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


        private bool TryAcquireInvoiceLockForEdit(Guid invoiceHeaderId, FormERP formERP, Guid formInstanceId)
        {

            var res = _lockService.TryAcquireLock(
                documentType: "Invoice",
                documentId: invoiceHeaderId,
                userId: Authorization.CurrAccCode,
                machineName: Environment.MachineName,
                appInstanceId: formERP._appInstanceId,
                formInstanceId: formInstanceId,
                clientProcessId: Process.GetCurrentProcess().Id,
                timeout: TimeSpan.FromMinutes(10),
                reason: "Edit invoice");

            if (!res.Acquired)
            {
                if (res.LockedBy == Authorization.CurrAccCode &&
                    res.AppInstanceId == formERP._appInstanceId)
                {
                    if (TryActivateOpenInvoiceWindow(invoiceHeaderId, formERP))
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
                            documentId: invoiceHeaderId,
                            newUserId: Authorization.CurrAccCode,
                            machineName: Environment.MachineName,
                            appInstanceId: formERP._appInstanceId,
                            formInstanceId: formInstanceId,
                            clientProcessId: Process.GetCurrentProcess().Id,
                            reason: "Force takeover by authorized user");

                        if (takeoverRes.Acquired)
                            return true;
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

            return true;
        }


        private void gV_Report_RowStyle(object sender, RowStyleEventArgs e)
        {
            GridView view = sender as GridView;

            if (e.RowHandle >= 0)
            {
                object isReturn = view.GetRowCellValue(e.RowHandle, view.Columns["IsReturn"]);

                if (isReturn is not null)
                {
                    bool value = (bool)isReturn;

                    if (value)
                        e.Appearance.BackColor = Color.MistyRose;
                }
            }
        }

        private void bBI_ExportXlsx_ItemClick(object sender, ItemClickEventArgs e)
        {
            CustomExtensions.ExportToExcel(this, dcReport.ReportName, gC_Report);
        }

        private void BBI_ExportExcel_ItemClick(object sender, ItemClickEventArgs e)
        {
            using var sFD = new XtraSaveFileDialog
            {
                Filter = Resources.Common_File_ExcelFilter,
                Title = Resources.Common_File_SaveExcel,
                FileName = dcReport.ReportName,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                DefaultExt = "*.xlsx",
            };

            if (sFD.ShowDialog() == DialogResult.OK)
            {
                gV_Report.ExportToXlsx(sFD.FileName);

                if (XtraMessageBox.Show(
                        this,
                        Resources.Form_ReportGrid_Message_OpenExportedFileQuestion,
                        Resources.Common_Attention,
                        MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    using var p = new Process
                    {
                        StartInfo = new ProcessStartInfo(sFD.FileName) { UseShellExecute = true }
                    };
                    p.Start();
                }
            }
        }

        private void bBI_Refresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            LoadData();
        }

        private void gC_Report_ProcessGridKey(object sender, KeyEventArgs e)
        {
            GridControl gC = sender as GridControl;
            GridView gV = gC.MainView as GridView;

            if (e.KeyCode == Keys.C && e.Control)
            {
                string cellValue = gV.GetFocusedValue().ToString();
                Clipboard.SetText(cellValue);
                e.Handled = true;
            }
        }

        private void gV_Report_CalcRowHeight(object sender, RowHeightEventArgs e)
        {
            GridView gV = sender as GridView;
            if (e.RowHandle == GridControl.AutoFilterRowHandle)
                e.RowHeight = 25;
            if (colImage is not null)
                colImage.Width = gV.RowHeight;
        }

        private void barButtonItem1_ItemClick(object sender, ItemClickEventArgs e)
        {
        }

        private void TrimNumbersFormat()
        {
            foreach (var item in gV_Report.Columns)
            {
                GridColumn gridColumn = (GridColumn)item;
                if (gridColumn.ColumnType.Name == "Decimal")
                {
                    gridColumn.DisplayFormat.FormatType = FormatType.Numeric;
                    gridColumn.DisplayFormat.FormatString = "0.00";
                }
            }
        }

        private void customItem_ItemClick(object sender, ItemClickEventArgs e)
        {
            // Implement the custom action.
            // ...
        }

        private void gV_Report_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            GridViewColumnMenu menu = e.Menu as GridViewColumnMenu;

            if (e.MenuType == GridMenuType.Column)
            {
                if (menu.Column != null)
                {
                    menu.Items.Add(CreateItemExpression(
                        Resources.Form_ReportGrid_Menu_Expression,
                        e.HitInfo.RowHandle,
                        menu.Column,
                        null));

                    if (menu.Column.UnboundDataType != null)
                    {
                        DXMenuItem removeItem = new DXMenuItem("Sütunu Sil", (s, args) =>
                        {
                            gV_Report.Columns.Remove(menu.Column);
                        });
                        removeItem.BeginGroup = true;
                        menu.Items.Add(removeItem);
                    }

                    DXSubMenuItem menuSubItem = CreateSubMenuReports(e.HitInfo.Column, e.HitInfo.RowHandle);
                    menuSubItem.BeginGroup = true;

                    if (menuSubItem.Items.Count > 0)
                        menu.Items.Add(menuSubItem);
                }
            }
            else if (e.MenuType == GridMenuType.Row)
            {
                e.Menu.Items.Clear();

                CreateMenuItemEdit(e);

                DXSubMenuItem menuSubItem = CreateSubMenuReports(e.HitInfo.Column, e.HitInfo.RowHandle);
                menuSubItem.BeginGroup = true;

                if (menuSubItem.Items.Count > 0)
                    e.Menu.Items.Add(menuSubItem);
            }
        }

        DXMenuItem CreateMenuItemEdit(PopupMenuShowingEventArgs eMenu)
        {
            int rowHandle = eMenu.HitInfo.RowHandle;
            GridColumn gridColumn = eMenu.HitInfo.Column;

            DXMenuItem menuItem = new(Resources.Common_Edit);
            menuItem.ImageOptions.SvgImage = svgImageCollection1[1];

            object objCellValue = gV_Report.GetRowCellValue(rowHandle, gridColumn);
            string cellValue = objCellValue?.ToString();

            if (!String.IsNullOrEmpty(cellValue))
            {
                if (gridColumn.FieldName == "ProductCode")
                {
                    menuItem.Click += (sender, e) =>
                    {
                        OpenFormProduct(cellValue);
                    };
                    eMenu.Menu.Items.Add(menuItem);
                }
                else if (gridColumn.FieldName == "CurrAccCode")
                {
                    menuItem.Click += (sender, e) =>
                    {
                        OpenFormCurrAcc(cellValue);
                    };
                    eMenu.Menu.Items.Add(menuItem);
                }
                else if (new string[] { "DocumentNumber", "InvoiceNumber" }.Contains(gridColumn.FieldName))
                {
                    menuItem.Click += (sender, e) =>
                    {
                        OpenFormInvoice(cellValue);
                    };
                    eMenu.Menu.Items.Add(menuItem);
                }
            }

            return menuItem;
        }

        private void OpenFormCurrAcc(string currAccCode)
        {
            FormCurrAcc formCurrAcc = new(currAccCode);
            if (formCurrAcc.ShowDialog(this) == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void OpenFormProduct(string productCode)
        {
            using (var formProduct = new FormProduct(0, productCode))
            {
                if (formProduct.ShowDialog(this) == DialogResult.OK)
                {
                    string path = CustomExtensions.CombinePath(ProductsFolder, productCode, productCode + ".jpg");

                    if (!string.IsNullOrWhiteSpace(path) && imageCache.TryGetValue(path, out var oldImg))
                    {
                        oldImg?.Dispose();      // dispose FIRST
                        imageCache.Remove(path); // then remove
                    }

                    LoadData();
                }
            }
        }

        DXSubMenuItem CreateSubMenuReports(GridColumn gridColumn, int rowHandle)
        {
            DXSubMenuItem subMenu = new(Resources.ERP_BSI_Reports);

            subMenu.ImageOptions.SvgImage = svgImageCollection1[0];

            List<TrFormReport> trFormReports = new List<TrFormReport>();
            if (gridColumn?.FieldName == "ProductCode")
                trFormReports = efMethods.SelectFormReports("Products");
            else if (gridColumn?.FieldName == "CurrAccCode")
                trFormReports = efMethods.SelectFormReports("CurrAccs");

            foreach (var (report, caption) in ReportClass.MenuReports(trFormReports))
            {
                DXMenuItem dxItem = new(caption);
                dxItem.Tag = new CellInfo(rowHandle, gridColumn);
                dxItem.ImageOptions.SvgImage = svgImageCollection1[0];
                subMenu.Items.Add(dxItem);

                dxItem.Click += (sender, e) =>
                {
                    DcReport dcReport = efMethods.SelectReport(report.DcReport.ReportId);

                    List<DataRowView> mydata = GetFilteredData<DataRowView>(gV_Report).ToList();

                    string filter = "";

                    string columnValue = gV_Report.GetRowCellValue(rowHandle, gridColumn)?.ToString();

                    if (rowHandle >= 0)
                        filter = gridColumn.FieldName + " = '" + columnValue + "' ";
                    else
                    {
                        var combined = "";
                        foreach (DataRowView rowView in mydata)
                            combined += "'" + rowView[gridColumn.FieldName].ToString() + "',";

                        combined = combined.Substring(0, combined.Length - 1);
                        filter = "[" + gridColumn.FieldName + "] in ( " + combined + ")";
                    }

                    foreach (var item in dcReport.DcReportVariables.Where(x => x.ReportId == report.DcReport.ReportId))
                    {
                        if (item.VariableProperty == gridColumn?.FieldName && !string.IsNullOrEmpty(columnValue))
                        {
                            item.VariableValue = columnValue;
                        }
                    }

                    if (report.UseReportAs.HasFlag(UseReportAs.PrintDialog))
                    {
                        reportClass.ShowPrintDialog(dcReport, filter);
                    }
                    else if (dcReport.ReportTypeId == 1)
                    {
                        FormReportGrid formGrid = new(dcReport.ReportQuery, filter, dcReport);
                        formGrid.Show();
                    }
                    else if (dcReport.ReportTypeId == 2)
                    {
                        FormReportPreview form = new(dcReport.ReportQuery, filter, dcReport);
                        form.WindowState = FormWindowState.Maximized;
                        form.Show();
                    }
                };
            }

            return subMenu;
        }

        public static List<T> GetFilteredData<T>(ColumnView view)
        {
            List<T> resp = new List<T>();
            for (int i = 0; i < view.DataRowCount; i++)
                resp.Add((T)view.GetRow(i));

            return resp;
        }

        DXMenuItem CreateItemExpression(string caption, int rowHandle, GridColumn column, Image image)
        {
            DXMenuItem item = new(caption, new EventHandler(DXMenuItemExpression_ItemClick), image);
            item.Tag = new CellInfo(rowHandle, column);
            return item;
        }

        void DXMenuItemExpression_ItemClick(object sender, EventArgs e)
        {
            DXMenuItem item = sender as DXMenuItem;
            CellInfo info = item.Tag as CellInfo;
            if (info == null) return;

            GridColumn col = info.Column;
            col.UnboundType = UnboundColumnType.Object;
            using (XRDesignFormEx designForm = new())
            {
                XtraReport report = new();
                report.DataSource = gC_Report.DataSource;
                CalculatedField calcField = new();
                calcField.Expression = col.UnboundExpression;
                report.CalculatedFields.Add(calcField);
                designForm.OpenReport(report);
                XRDesignerHost host = designForm.DesignPanel.GetService(typeof(IDesignerHost)) as XRDesignerHost;
                IDesigner designer = host.GetDesigner(calcField);
                string newExpression = Convert.ToString(EditorContextHelper.EditValue(designer, calcField, XRComponentPropertyNames.Expression));
                col.UnboundExpression = calcField.Expression;
            }
        }

        class CellInfo
        {
            public CellInfo(int rowHandle, GridColumn column)
            {
                this.RowHandle = rowHandle;
                this.Column = column;
            }

            public int RowHandle;
            public GridColumn Column;
        }

        private void barButtonItem2_ItemClick(object sender, ItemClickEventArgs e)
        {
        }

        internal void ShowPrintDialog()
        {
            gC_Report.ForceInitialize();
            using PrintingSystem printingSystem = new();
            using PrintableComponentLink link = new(printingSystem) { Component = gC_Report };
            link.CreateDocument();
            link.PrintDlg();
        }

        private void BBI_PrintPreview_ItemClick(object sender, ItemClickEventArgs e)
        {
            gC_Report.ShowPrintPreview();
        }

        private void gV_Report_PrintInitialize(object sender, PrintInitializeEventArgs e)
        {
            //PrintingSystemBase pb = e.PrintingSystem as PrintingSystemBase;
            //pb.PageSettings.Landscape = true;
            //pb.PageSettings.PaperKind = System.Drawing.Printing.PaperKind.A4;
            //pb.PageSettings.TopMarginF = 0.75f;
            //pb.PageSettings.BottomMarginF = 0.75f;
            //pb.PageSettings.RightMarginF = 0.75f;
            //pb.PageSettings.LeftMarginF = 0.75f;
        }

        private void AddColumn_ItemClick(object sender, ItemClickEventArgs e)
        {
            BarButtonItem clickedItem = e.Item as BarButtonItem;
            if (clickedItem != null)
            {
                string title = Resources.Form_ReportGrid_Input_AddColumnTitle;
                string defaultName = Resources.Form_ReportGrid_DefaultColumnNamePrefix + gV_Report.Columns.Count;
                string input = Interaction.InputBox(clickedItem.Caption, title, defaultName);
                if (string.IsNullOrWhiteSpace(input))
                    return;

                GridColumn col = gV_Report.Columns.AddVisible(input);
                col.UnboundDataType = Type.GetType(clickedItem.Caption);
            }
        }

        private void FormReportGrid_FormClosing(object sender, FormClosingEventArgs e)
        {
        }

        private void FormReportGrid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                Close();
        }
    }
}
