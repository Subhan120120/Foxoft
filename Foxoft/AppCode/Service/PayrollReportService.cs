using DevExpress.DataAccess.Sql;
using DevExpress.XtraEditors;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using Foxoft.Models;
using Foxoft.Models.Entity.Report;
using Foxoft.Properties;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Foxoft.AppCode.Service
{
    public static class PayrollReportService
    {
        public const string PayrollReportName = "Report_Embedded_PayrollReport";

        public static DcReport GetPayrollReportDefinition(Guid payrollHeaderId)
        {
            EfMethods efMethods = new();
            DcReport? dcReport = efMethods.SelectReportByName(PayrollReportName);

            if (dcReport == null)
            {
                string sql = new CustomMethods().GetDataFromFile("Foxoft.AppCode.Report." + PayrollReportName + ".sql");
                dcReport = new DcReport
                {
                    ReportId = 10,
                    ReportTypeId = 0,
                    ReportName = PayrollReportName,
                    ReportQuery = sql,
                    DcReportVariables = new List<DcReportVariable>
                    {
                        new DcReportVariable
                        {
                            VariableId = 5,
                            ReportId = 10,
                            VariableProperty = "PayrollHeaderId",
                            Representative = "@PayrollHeaderId",
                            VariableTypeId = 1,
                            VariableValueType = "System.Guid",
                            VariableValue = payrollHeaderId.ToString()
                        }
                    }
                };
            }
            else
            {
                if (string.IsNullOrWhiteSpace(dcReport.ReportQuery))
                {
                    dcReport.ReportQuery = new CustomMethods().GetDataFromFile("Foxoft.AppCode.Report." + PayrollReportName + ".sql");
                }

                bool found = false;
                foreach (var item in dcReport.DcReportVariables)
                {
                    if (string.Equals(item.VariableProperty, "PayrollHeaderId", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(item.VariableProperty, "Id", StringComparison.OrdinalIgnoreCase))
                    {
                        item.VariableValue = payrollHeaderId.ToString();
                        found = true;
                    }
                }

                if (!found)
                {
                    dcReport.DcReportVariables.Add(new DcReportVariable
                    {
                        VariableProperty = "PayrollHeaderId",
                        Representative = "@PayrollHeaderId",
                        VariableTypeId = 1,
                        VariableValueType = "System.Guid",
                        VariableValue = payrollHeaderId.ToString()
                    });
                }
            }

            return dcReport;
        }


        public static XtraReport? GetPayrollReport(Guid payrollHeaderId)
        {
            try
            {
                EfMethods efMethods = new();
                SettingStore settingStore = efMethods.SelectSettingStore(Authorization.StoreCode);
                ReportClass reportClass = new(settingStore?.DesignFileFolder ?? string.Empty);
                DcReport dcReport = GetPayrollReportDefinition(payrollHeaderId);

                SqlParameter[] sqlParameters;
                string query = reportClass.ApplyFilter(dcReport, dcReport.ReportQuery, "", out sqlParameters);
                List<QueryParameter> qryParams = reportClass.ConvertSqlParametersToQueryParameters(sqlParameters);
                CustomSqlQuery mainQuery = new("Main", query);
                mainQuery.Parameters.AddRange(qryParams);
                List<CustomSqlQuery> sqlQueries = new(new[] { mainQuery });

                return reportClass.GetReport(dcReport.ReportName, dcReport.ReportName + ".repx", sqlQueries);
            }
            catch (Exception ex)
            {
                Debug.Print($"GetPayrollReport repx load error: {ex.Message}");
                return null;
            }
        }


        public static MemoryStream? GetPayrollReportImg(Guid payrollHeaderId)
        {
            XtraReport? report = GetPayrollReport(payrollHeaderId);
            if (report == null)
                return null;

            MemoryStream ms = new();
            report.ExportToImage(ms, new ImageExportOptions
            {
                Format = ImageFormat.Png,
                PageRange = "1",
                ExportMode = ImageExportMode.SingleFile,
                Resolution = 240
            });
            report.Dispose();

            if (ms.CanSeek) ms.Position = 0;
            return ms;
        }

        public static void ShowPayrollReportPreview(Guid payrollHeaderId)
        {
            EfMethods efMethods = new();
            DcReport? dcReport = efMethods.SelectReportByName(PayrollReportName);

            if (dcReport == null)
            {
                XtraMessageBox.Show(Resources.Report_NotFound);
                return;
            }

            if (string.IsNullOrWhiteSpace(dcReport.ReportQuery))
                dcReport.ReportQuery = new CustomMethods().GetDataFromFile("Foxoft.AppCode.Report." + PayrollReportName + ".sql");

            foreach (var item in dcReport.DcReportVariables)
            {
                if (string.Equals(item.VariableProperty, "PayrollHeaderId", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(item.VariableProperty, "Id", StringComparison.OrdinalIgnoreCase))
                {
                    item.VariableValue = payrollHeaderId.ToString();
                }
            }

            FormReportPreview form = new(dcReport.ReportQuery, "", dcReport);
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }

        public static void SendWhatsAppWeb(string number, string message, MemoryStream? imageStream = null)
        {
            number = number?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(number))
            {
                XtraMessageBox.Show(Resources.Form_PaymentDetail_PhoneNotFound);
                return;
            }

            if (imageStream != null && imageStream.Length > 0)
            {
                try
                {
                    if (imageStream.CanSeek) imageStream.Position = 0;
                    using Image image = Image.FromStream(imageStream);
                    Clipboard.SetImage(image);
                }
                catch (Exception ex)
                {
                    Debug.Print($"Clipboard copy error: {ex.Message}");
                }
            }

            string link = $"https://web.whatsapp.com/send?phone={number}&text={Uri.EscapeDataString(message)}";
            Process myProcess = new();
            myProcess.StartInfo.UseShellExecute = true;
            myProcess.StartInfo.FileName = link;
            myProcess.Start();
        }
    }
}
