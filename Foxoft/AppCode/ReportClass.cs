using DevExpress.Data.Filtering;
using DevExpress.DataAccess.ConnectionParameters;
using DevExpress.DataAccess.Sql;
using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using Foxoft.Models;
using Foxoft.Models.Entity.Report;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text.RegularExpressions;

namespace Foxoft
{
    class ReportClass
    {
        EfMethods efMethods = new();

        string designFolder;
        private string subConnString = Foxoft.AppCode.SqlLanguageHelper.GetLocalizedConnectionString(Properties.Settings.Default.SubConnString);
        public string SubConnString => subConnString;

        public ReportClass()
        {
        }

        public ReportClass(string designFolder)
        {
            this.designFolder = designFolder;
        }

        public string SelectDesign()
        {
            string fileExt = string.Empty;
            OpenFileDialog file = new();
            file.InitialDirectory = designFolder;
            if (file.ShowDialog() == DialogResult.OK)
            {
                fileExt = Path.GetExtension(file.FileName);
                if (fileExt.CompareTo(".repx") == 0)
                    return file.FileName;
                else
                {
                    XtraMessageBox.Show(Properties.Resources.Report_OnlyRepxAllowed, Properties.Resources.Common_Attention, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return "";
                }
            }
            else
                return "";
        }

        public XtraReport CreateReport(object datasource, string repxFileName)
        {
            string designPath = string.Empty;
            if (Path.IsPathRooted(repxFileName))
                designPath = repxFileName;
            else if (!string.IsNullOrEmpty(designFolder) && CustomExtensions.DirectoryExist(designFolder))
                designPath = Path.Combine(designFolder, repxFileName);

            if (!File.Exists(designPath))
                designPath = SelectDesign();
            if (File.Exists(designPath))
            {
                XtraReport report = new();
                report.LoadLayoutFromXml(designPath);

                report.DataSource = datasource;
                report.ShowPrintMarginsWarning = false;

                return report;
            }
            else
            {
                return null;
            }
        }

        public XtraReport GetReport(string dataSourceName, string repxFileName, IEnumerable<SqlQuery> sqlQueries)
        {
            SqlDataSource.DisableCustomQueryValidation = true;

            using (SqlDataSource dataSource = new(new CustomStringConnectionParameters(subConnString)))
            {
                dataSource.Name = dataSourceName;
                dataSource.Queries.AddRange(sqlQueries);
                dataSource.Fill();

                return CreateReport(dataSource, repxFileName);
            }
        }

        public void ShowReport(DcReport dcReport, string filter, Form parent = null)
        {
            //string filter = CriteriaToWhereClauseHelper.GetMsSqlWhere(filterControl_Outer.FilterCriteria);
            switch (dcReport.ReportTypeId)
            {
                case 1: OpenGridReport(dcReport, filter, parent); break;
                case 2: OpenDetailReport(dcReport, filter, parent); break;
                default: OpenGridReport(dcReport, filter, parent); break;
            }
        }

        private void OpenGridReport(DcReport dcReport, string filter, Form parent = null)
        {
            try
            {
                FormReportGrid myform = new(dcReport.ReportQuery, filter, dcReport);

                myform.MdiParent = parent;
                myform.Show();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.ToString());
            }
        }

        private void OpenDetailReport(DcReport dcReport, string filter, Form parent = null)
        {
            if (!string.IsNullOrEmpty(dcReport.ReportQuery))
            {
                FormReportPreview frm = new(dcReport.ReportQuery, filter, dcReport);
                frm.MdiParent = parent;
                frm.Show();
                frm.WindowState = FormWindowState.Maximized;
                //this.ParentForm.parentRibbonControl.SelectedPage = parentRibbonControl.MergedPages[0];
            }
        }


        public string ApplyFilter(DcReport dcReport, string query, string filter, out SqlParameter[] sqlParameters, int topCount = int.MaxValue)
        {
            string queryTop = AddTop(query, topCount);

            if (!string.IsNullOrEmpty(filter))
                queryTop = AddFilter(queryTop, filter);

            string queryReady = ReplaceFilters(queryTop, dcReport);

            sqlParameters = GetParameters(dcReport);

            return queryReady;
        }

        private static string AddFilter(string queryTop, string filter)
        {
            string userQuery = @$" SELECT *, ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS RowNum FROM ({queryTop + Environment.NewLine}) AS UserQuery";

            filter = !string.IsNullOrEmpty(filter) ? "WHERE " + filter : filter;

            string queryMaster = $@"SELECT * FROM ({userQuery}) AS queryMaster {filter} ORDER BY queryMaster.RowNum";
            return queryMaster;
        }

        public List<QueryParameter> ConvertSqlParametersToQueryParameters(SqlParameter[] sqlParameters)
        {
            List<QueryParameter> queryParameters = new List<QueryParameter>();

            foreach (var sqlParam in sqlParameters)
            {
                QueryParameter queryParam = new QueryParameter
                {
                    Name = sqlParam.ParameterName,
                    Type = ConvertSqlDbTypeToType(sqlParam.SqlDbType), // This maps SQL type from SqlParameter
                    Value = sqlParam.Value
                };

                queryParameters.Add(queryParam);
            }

            return queryParameters;
        }

        public string AddTop(string query, int topCount)
        {
            string trimmedQuery = query.Trim();
            int selectIndex = trimmedQuery.ToUpper().IndexOf("SELECT");

            if (selectIndex != -1 && trimmedQuery.ToUpper().Contains("ORDER BY"))
            {
                int orderByIndex = trimmedQuery.ToUpper().LastIndexOf("ORDER BY");

                if (orderByIndex != -1 && trimmedQuery.Substring(orderByIndex).Trim().ToUpper().StartsWith("ORDER BY"))// Ensure the "ORDER BY" is at the end of the query or followed by only valid SQL syntax
                {
                    string modifiedQuery = trimmedQuery.Insert(selectIndex + 6, $" TOP ({topCount})");
                    return modifiedQuery;
                }
            }

            return query;
        }

        public string RemoveComments(string sql)
        {
            // Remove single-line comments (--) and multi-line comments (/* */)
            string noComments = Regex.Replace(sql, @"(--[^\r\n]*|/\*.*?\*/)", string.Empty, RegexOptions.Singleline);
            return noComments;
        }

        public SqlParameter[] GetParameters(DcReport report)
        {
            List<SqlParameter> sqlParameterList = new();
            foreach (DcReportVariable rf in report.DcReportVariables)
            {
                if (rf.VariableTypeId == 1)
                    sqlParameterList.Add(new SqlParameter()
                    {
                        ParameterName = rf.Representative,
                        Value = GetTypedValue(rf.VariableValue, rf.VariableValueType),
                        DbType = GetDbType(rf.VariableValueType)
                    });
            }

            return sqlParameterList.ToArray();
        }

        private static object GetTypedValue(string variableValue, string variableValueType)
        {
            if (variableValueType == "System.Guid")
            {
                return Guid.Parse(variableValue); // Explicitly parse Guid
            }

            return Convert.ChangeType(variableValue, Type.GetType(variableValueType));
        }

        public string ReplaceFilters(string sqlQuery, DcReport report)
        {
            CriteriaOperator[] criteriaOperators = new CriteriaOperator[report.DcReportVariables.Count];
            int index = 0;
            foreach (DcReportVariable rf in report.DcReportVariables)
            {
                if (rf.VariableTypeId == 2)
                {
                    BinaryOperatorType operatorType = ConvertOperatorType(rf.VariableOperator);

                    string variableValue = rf.VariableValue;
                    if (rf.VariableValueType == "System.DateTime")
                        variableValue = DateTime.Parse(rf.VariableValue).ToString("yyyyMMdd");

                    criteriaOperators[index] = new BinaryOperator(rf.VariableProperty, variableValue, operatorType);

                    string filterSql = CriteriaToWhereClauseHelper.GetMsSqlWhere(criteriaOperators[index]);
                    filterSql = filterSql.Replace("\"", "").Replace("[", "").Replace("]", "");
                    sqlQuery = sqlQuery.Replace(rf.Representative, " and " + filterSql); //filter sorgunun icinde temsilci ile deyisdirilir

                    index++;
                }
            }
            return sqlQuery;
        }

        public string AddRelation(string mainQuery, TrReportSubQuery reportSubQuery, string subQueryText = null)
        {
            string actualSubQueryText = subQueryText ?? reportSubQuery.SubQueryText;
            string subQueryTxt = $"select * from ({actualSubQueryText} \n ) as [{reportSubQuery.SubQueryName}] where 1=1";

            foreach (TrReportSubQueryRelationColumn relationColumn in reportSubQuery.TrReportSubQueryRelationColumns)
            {
                string mainQueryTxt = $@"select {relationColumn.ParentColumnName} from ({mainQuery}) as main";
                subQueryTxt += $" and [{reportSubQuery.SubQueryName}].{relationColumn.SubColumnName} in ({mainQueryTxt})";
            }

            return subQueryTxt;
        }


        private Type ConvertSqlDbTypeToType(SqlDbType sqlDbType)
        {
            switch (sqlDbType)
            {
                case SqlDbType.Int:
                    return typeof(int);
                case SqlDbType.VarChar:
                case SqlDbType.NVarChar:
                case SqlDbType.Char:
                case SqlDbType.NChar:
                    return typeof(string);
                case SqlDbType.UniqueIdentifier:
                    return typeof(Guid);
                case SqlDbType.Decimal:
                case SqlDbType.Money:
                case SqlDbType.SmallMoney:
                    return typeof(decimal);
                case SqlDbType.Bit:
                    return typeof(bool);
                case SqlDbType.DateTime:
                case SqlDbType.SmallDateTime:
                case SqlDbType.Date:
                case SqlDbType.Time:
                    return typeof(DateTime);
                case SqlDbType.Float:
                    return typeof(double);
                case SqlDbType.Binary:
                case SqlDbType.VarBinary:
                    return typeof(byte[]);
                default:
                    throw new ArgumentOutOfRangeException(nameof(sqlDbType), $"No mapping exists for SqlDbType {sqlDbType}");
            }
        }

        public new List<string> VariableValueTypes = new List<string>
        {
            "System.Int32",
            "System.Decimal",
            "System.Bool",
            "System.String",
            "System.Guid",
            "System.DateTime"
        };

        public new List<string> VariableOperators = new List<string>
        {
            "=",
            ">",
            ">=",
            "<",
            "<=",
            "!=",
            "<>",
        };

        private DbType GetDbType(string type)
        {
            return type switch
            {
                "System.Byte" => DbType.Byte,
                "System.Sbyte" => DbType.SByte,
                "System.Short" => DbType.Int16,
                "System.Ushort" => DbType.UInt16,
                "System.Int32" => DbType.Int32,
                "System.Uint" => DbType.UInt32,
                "System.Long" => DbType.Int64,
                "System.Ulong" => DbType.UInt64,
                "System.Float" => DbType.Single,
                "System.Double" => DbType.Double,
                "System.Decimal" => DbType.Decimal,
                "System.Bool" => DbType.Boolean,
                "System.String" => DbType.String,
                "System.Char" => DbType.StringFixedLength,
                "System.Guid" => DbType.Guid,
                "System.DateTime" => DbType.DateTime,
                "System.DateTimeOffset" => DbType.DateTimeOffset,
                "System.Byte[]" => DbType.Binary,
                "byte?" => DbType.Byte,
                "sbyte?" => DbType.SByte,
                "short?" => DbType.Int16,
                "ushort?" => DbType.UInt16,
                "int?" => DbType.Int32,
                "uint?" => DbType.UInt32,
                "long?" => DbType.Int64,
                "ulong?" => DbType.UInt64,
                "float?" => DbType.Single,
                "double?" => DbType.Double,
                "decimal?" => DbType.Decimal,
                "bool?" => DbType.Boolean,
                "char?" => DbType.StringFixedLength,
                "Guid?" => DbType.Guid,
                "DateTime?" => DbType.DateTime,
                "DateTimeOffset?" => DbType.DateTimeOffset,
                _ => DbType.String
            };
        }

        private BinaryOperatorType ConvertOperatorType(string filterOperatorType)
        {
            return filterOperatorType switch
            {
                "+" => BinaryOperatorType.Plus,
                "&" => BinaryOperatorType.BitwiseAnd,
                "/" => BinaryOperatorType.Divide,
                "==" => BinaryOperatorType.Equal,
                ">" => BinaryOperatorType.Greater,
                ">=" => BinaryOperatorType.GreaterOrEqual,
                "<" => BinaryOperatorType.Less,
                "<=" => BinaryOperatorType.LessOrEqual,
                "%" => BinaryOperatorType.Modulo,
                "*" => BinaryOperatorType.Multiply,
                "!=" => BinaryOperatorType.NotEqual,
                "|" => BinaryOperatorType.BitwiseOr,
                "-" => BinaryOperatorType.Minus,
                "^" => BinaryOperatorType.BitwiseXor,
                _ => BinaryOperatorType.Equal,
            };
        }

        public string ClearVariablesFromQuery(string querySql)
        {
            if (querySql is not null)

                if (querySql.Contains("{"))
                {
                    int startindex = querySql.IndexOf('{');
                    int endindex = querySql.IndexOf('}');
                    string outputstring = querySql.Substring(startindex, endindex - startindex + 1);
                    string newQuerySql = querySql.Replace(outputstring, "");
                    return newQuerySql;
                }
                else
                    return querySql;
            else return null;
        }

        internal static string UsageName(UseReportAs usage) => usage switch
        {
            UseReportAs.CopyToClipboard => Properties.Resources.Entity_FormReport_UseReportAs_CopyToClipboard,
            UseReportAs.CopyToClipboardAndOpenPreview => Properties.Resources.Entity_FormReport_UseReportAs_CopyToClipboardAndOpenPreview,
            UseReportAs.PrintDialog => Properties.Resources.Entity_FormReport_UseReportAs_PrintDialog,
            _ => Properties.Resources.Entity_FormReport_UseReportAs_OpenPreview
        };

        internal static IEnumerable<(TrFormReport Report, string Caption)> MenuReports(IEnumerable<TrFormReport> reports)
        {
            foreach (var group in reports.GroupBy(x => x.ReportId))
            {
                bool multiple = group.Count() > 1;
                foreach (var report in group)
                {
                    string name = report.DcReport.ReportName ?? report.ReportId.ToString();
                    yield return (report, multiple ? $"{name} ({UsageName(report.UseReportAs)})" : name);
                }
            }
        }

        public void AddReports(BarSubItem BSI, string formCode, string columnName = null, GridView gV = null, string activeFilterStr = null)
        {
            SvgImageCollection svg = new();
            svg.Add("report", "image://svgimages/business objects/bo_report.svg");
            svg.Add("setting", "image://svgimages/dashboards/scatterchartlabeloptions.svg");

            BSI.AddItem(new BarHeaderItem { Caption = formCode });

            List<TrFormReport> trFormReports = efMethods.SelectFormReports(formCode);

            foreach (var (formReport, caption) in MenuReports(trFormReports))
            {
                BarButtonItem BBI = new BarButtonItem
                {
                    Caption = caption,
                    ImageOptions = { SvgImage = svg["report"] },
                    Name = $"FormReport_{formReport.FormReportId}",
                    ItemShortcut = ConvertToShortCut(formReport.Shortcut)
                };

                BBI.ItemClick += (sender, e) =>
                {
                    DcReport dcReport = formReport.DcReport;
                    if (!efMethods.CurrAccHasClaims(Authorization.CurrAccCode, dcReport.ReportId.ToString()))
                    {
                        XtraMessageBox.Show(Properties.Resources.Report_NoPermission, Properties.Resources.Common_Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    UseReportAs useReportAs = NormalizeUseReportAs(formReport.UseReportAs);
                    // The menu only loads variables. Printing also needs subqueries and their relations.
                    if (useReportAs.HasFlag(UseReportAs.PrintDialog) && dcReport.ReportTypeId == 2)
                        dcReport = efMethods.SelectReport(dcReport.ReportId);

                    string filter = "";
                    if (gV != null)
                    {
                        string columnValue = gV.GetFocusedRowCellValue(columnName)?.ToString();

                        if (!string.IsNullOrEmpty(columnValue))
                            filter = $"{columnName} = '{columnValue}'";
                        else
                        {
                            int rowCount = gV.DataRowCount;
                            if (rowCount > 0)
                            {
                                string[] columnValueArr = new string[rowCount];

                                for (int i = 0; i < rowCount; i++)
                                {
                                    object value = gV.GetRowCellValue(i, columnName);
                                    if (value != null)
                                        columnValueArr[i] = value.ToString();
                                }

                                string combinedValues = string.Join(",", columnValueArr.Select(value => $"'{value}'"));
                                filter = $"{columnName} IN ({combinedValues})";
                            }
                        }

                        foreach (var item in dcReport.DcReportVariables.Where(x => x.ReportId == dcReport.ReportId))
                        {
                            if (!string.IsNullOrEmpty(columnValue) && (item.VariableProperty == columnName || item.VariableProperty.Contains($".{columnName}")))
                            {
                                item.VariableValue = columnValue;
                            }
                        }
                    }

                    if (useReportAs.HasFlag(UseReportAs.CopyToClipboard) && dcReport.ReportTypeId == 2)
                    {
                        CopyReportToClipboard(dcReport, filter);
                    }

                    if (useReportAs.HasFlag(UseReportAs.PrintDialog))
                    {
                        ShowPrintDialog(dcReport, filter, activeFilterStr);
                    }
                    else if (useReportAs.HasFlag(UseReportAs.OpenPreview))
                    {
                        ShowReportForm(dcReport, filter, activeFilterStr);
                    }
                };
                BSI.ItemLinks.Add(BBI);
            }

            BarButtonItem BBI_manage = new BarButtonItem
            {
                Caption = Properties.Resources.Common_Manage,
                ImageOptions = { SvgImage = svg["setting"] },
                Name = "Manage"
            };

            BBI_manage.ItemClick += (sender, e) =>
            {
                using FormFormReportList form = new(formCode);
                try
                {
                    form.ShowDialog();

                    if (form.IsChanged)
                    {
                        BSI.ItemLinks.Clear();
                        AddReports(BSI, formCode, columnName, gV, activeFilterStr);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            };

            BSI.ItemLinks.Add(BBI_manage, true);
        }

        private void CopyReportToClipboard(DcReport dcReport, string filter)
        {
            using XtraReport xReport = CreateDetailReport(dcReport, filter);

            if (xReport is null)
                return;

            using MemoryStream ms = new();

            xReport.ExportToImage(ms, new ImageExportOptions()
            {
                Format = ImageFormat.Png,
                PageRange = "1-30",
                ExportMode = ImageExportMode.SingleFilePageByPage,
                Resolution = 480
            });

            if (ms.CanSeek)
                ms.Position = 0;

            using Image image = Image.FromStream(ms);
            Clipboard.SetImage(new Bitmap(image));
        }

        private static UseReportAs NormalizeUseReportAs(UseReportAs useReportAs)
        {
            return useReportAs == 0 ? UseReportAs.OpenPreview : useReportAs;
        }

        private XtraReport CreateDetailReport(DcReport dcReport, string filter)
        {
            SqlParameter[] sqlParameters;

            string query = ApplyFilter(dcReport, dcReport.ReportQuery, filter, out sqlParameters);
            List<QueryParameter> qryParams = ConvertSqlParametersToQueryParameters(sqlParameters);

            CustomSqlQuery mainQuery = new("Main", query);
            mainQuery.Parameters.AddRange(qryParams);

            List<CustomSqlQuery> sqlQueries = new(new[] { mainQuery });

            foreach (TrReportSubQuery reportSubQuery in dcReport.TrReportSubQueries)
            {
                SqlParameter[] sqlParameters1;
                string subQueryText = ApplyFilter(dcReport, reportSubQuery.SubQueryText, null, out sqlParameters1);
                subQueryText = AddRelation(query, reportSubQuery, subQueryText);

                List<QueryParameter> subQryParams = ConvertSqlParametersToQueryParameters(sqlParameters1);
                CustomSqlQuery subQuery = new(reportSubQuery.SubQueryName, subQueryText);
                subQuery.Parameters.AddRange(subQryParams);

                sqlQueries.Add(subQuery);
            }

            SettingStore settingStore = efMethods.SelectSettingStore(Authorization.StoreCode);
            ReportClass reportClass = new(settingStore?.DesignFileFolder ?? string.Empty);
            XtraReport xReport = reportClass.GetReport(dcReport.ReportName, dcReport.ReportName + ".repx", sqlQueries);

            SetReportHeaderParameters(xReport, settingStore);

            return xReport;
        }

        private static void SetReportHeaderParameters(XtraReport report, SettingStore settingStore)
        {
            if (report is null || settingStore is null)
                return;

            AddOrSetParameter(report, "ImageRootPath", settingStore.ImageFolder);
            AddOrSetParameter(report, "StoreName", settingStore.DcStore?.CurrAccDesc);
        }

        private static void AddOrSetParameter(XtraReport report, string parameterName, object value)
        {
            DevExpress.XtraReports.Parameters.Parameter parameter = report.Parameters[parameterName];

            if (parameter is null)
            {
                parameter = new DevExpress.XtraReports.Parameters.Parameter()
                {
                    Name = parameterName,
                    Type = typeof(string),
                    Visible = false
                };

                report.Parameters.Add(parameter);
            }

            parameter.Value = value?.ToString() ?? string.Empty;
        }

        private static BarShortcut ConvertToShortCut(string shortCut)
        {
            if (!string.IsNullOrEmpty(shortCut))
            {
                KeysConverter converter = new();
                Keys key = Keys.None;

                // Split the shortcut by '+'
                string[] keys = shortCut.Split('+');

                foreach (string keyPart in keys)
                {
                    string trimmedKeyPart = keyPart.Trim().ToUpper();

                    switch (trimmedKeyPart)
                    {
                        case "CTRL":
                        case "CONTROL":
                            key |= Keys.Control;
                            break;
                        case "SHIFT":
                            key |= Keys.Shift;
                            break;
                        case "ALT":
                            key |= Keys.Alt;
                            break;
                        default:
                            key |= (Keys)converter.ConvertFromString(trimmedKeyPart);
                            break;
                    }
                }

                return new BarShortcut(key);
            }

            return null;
        }

        internal void ShowPrintDialog(DcReport dcReport, string filter, string? activeFilterStr = null)
        {
            if (dcReport.ReportTypeId == 1)
            {
                using FormReportGrid grid = new(dcReport.ReportQuery, filter, dcReport, activeFilterStr);
                grid.ShowPrintDialog();
            }
            else if (dcReport.ReportTypeId == 2)
            {
                using XtraReport report = CreateDetailReport(dcReport, filter);
                report?.PrintDialog();
            }
        }

        private void ShowReportForm(DcReport dcReport, string filter, string activeFilterStr)
        {
            if (dcReport.ReportTypeId == 1)
            {
                FormReportGrid formGrid = new(dcReport.ReportQuery, filter, dcReport, activeFilterStr);
                formGrid.Show();
            }
            else if (dcReport.ReportTypeId == 2)
            {
                FormReportPreview form = new(dcReport.ReportQuery, filter, dcReport)
                {
                    WindowState = FormWindowState.Maximized
                };
                form.Show();
            }
        }

    }
}
