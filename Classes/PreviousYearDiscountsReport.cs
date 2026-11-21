using ClosedXML.Excel;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;

namespace MunicipalDiscount.Classes
{
    /// <summary>
    /// "סיכום הנחות שניתנו" — every discount the municipality gave, by code, the
    /// selected year beside the one before it.
    ///
    /// User, 2026-11-13: the totals must add up to the municipal discount file
    /// (report 203). So beside the residential lines the import loaded
    /// (tbDiscountRequests) the report also counts the lines it did not load
    /// (tbUnplacedDiscounts) — non-residential assets, and residential lines
    /// whose asset is under another client or missing. A second sheet,
    /// "חריגים", lists those not-loaded lines, one row per asset, with the
    /// reason, and reconciles the year to the file.
    /// </summary>
    public class PreviousYearDiscountsReport
    {
        private readonly string connectionString = DatabaseConfig.ConnectionString;

        /// <summary>
        /// tbGAssetKinds.Category של נכסי מגורים — קודים 100 (מגורים) ו-110
        /// (מחסן).
        /// </summary>
        private const string ResidentialCategory = "מגורים";
        // Was a hard-coded path under one machine's Documents folder.
        private static string OutputFolder => ManParameters.ReportsPath;

        // Column layout of the main table, shared by the Excel and the PDF (0-based).
        private const int KindCol = 2;
        private static readonly int[] AmountCols  = { 3, 6 };
        private static readonly int[] ClientCols  = { 4, 7 };
        private static readonly int[] PercentCols = { 5, 8 };

        private const string KindResidential = "מגורים";
        private const string KindNonResidential = "לא מגורים";
        private const string KindMixed = "מגורים + לא מגורים";

        private static readonly Dictionary<int, string> ReasonTypes = new()
        {
            [1] = "נכס שאינו מגורים",
            [2] = "בעלות שונה מקובץ החיוב",
            [3] = "הנכס אינו בנתוני החיוב כמגורים"
        };

        private static string[] Headers(int reportYear) => new[]
        {
            "קוד הנחה", "תאור הנחה", "סוג נכסים",
            $"סה\"כ הנחה {reportYear - 1}", $"לקוחות {reportYear - 1}", $"% {reportYear - 1}",
            $"סה\"כ הנחה {reportYear}",     $"לקוחות {reportYear}",     $"% {reportYear}"
        };

        private static string Title(int reportYear) =>
            $"ניתוח הנחות {reportYear - 1} מול {reportYear}";

        public string GenerateReport(int reportYear)
        {
            DataTable data = GetReportData(reportYear);

            if (data.Rows.Count == 0)
                return null;

            DataTable exceptions = GetExceptions(reportYear);
            Reconciliation recon = GetReconciliation(reportYear);

            Directory.CreateDirectory(OutputFolder);

            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string baseName = $"ניתוח_הנחות_שק_{reportYear}_{timestamp}";
            string excelPath = Path.Combine(OutputFolder, baseName + ".xlsx");
            string pdfPath = Path.Combine(OutputFolder, baseName + ".pdf");

            ExportToExcel(data, exceptions, recon, excelPath, reportYear);
            ExportToPdf(data, pdfPath, reportYear);

            return excelPath;
        }

        // ------------------------------------------------------------------
        // Data
        // ------------------------------------------------------------------

        private DataTable GetReportData(int reportYear)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // One row per discount code, the previous year (@year − 1) beside
                // the selected year. "lines" is everything the municipality gave:
                //   - the loaded lines (tbDiscountRequests, residential assets);
                //   - the lines the import did not load (tbUnplacedDiscounts).
                //     Reason 1 is a non-residential asset; reasons 2 and 3 are
                //     residential lines whose asset is under another client or
                //     missing, so they count as residential.
                // % = the code's share of that year's total discount.
                // Sorted ascending by the selected year's amount. Discounts are
                // negative in the file, so the largest discount comes first.
                string query = @"
                    WITH lines AS (
                        SELECT y.Year_,
                               r.MunicipalDiscountCode            AS Code,
                               ISNULL(r.ActualDiscountAmount, 0)  AS Amount,
                               c.ClientNumber,
                               0                                  AS NonResidential
                        FROM   tbDiscountRequests r
                        INNER  JOIN tbYearlyDiscounts y ON y.ID = r.YearlyDiscountId
                        INNER  JOIN tbClients         c ON c.ID = y.ClientId
                        INNER  JOIN tbGAssetKinds     k ON k.Code = y.AssetCode
                                                       AND k.Category = @residential
                        WHERE  y.Year_ IN (@year - 1, @year)

                        UNION ALL

                        SELECT u.Year_, u.DiscountCode, u.Amount, u.ClientNumber,
                               CASE WHEN u.Reason = 1 THEN 1 ELSE 0 END
                        FROM   tbUnplacedDiscounts u
                        WHERE  u.Year_ IN (@year - 1, @year)
                    ),
                    byYear AS (
                        SELECT Year_, Code,
                               SUM(Amount)                  AS Total,
                               COUNT(DISTINCT ClientNumber) AS Clients
                        FROM   lines
                        GROUP  BY Year_, Code
                    ),
                    codes AS (
                        SELECT Code,
                               MAX(NonResidential) AS AnyNonResidential,
                               MIN(NonResidential) AS AllNonResidential
                        FROM   lines
                        GROUP  BY Code
                    )
                    SELECT
                        c.Code AS MunicipalDiscountCode,
                        COALESCE(dc.DiscountName,
                                 (SELECT TOP 1 u.DiscountName FROM tbUnplacedDiscounts u
                                  WHERE u.DiscountCode = c.Code AND u.DiscountName IS NOT NULL)) AS DiscountName,
                        CASE WHEN c.AllNonResidential = 1 THEN @kindNon
                             WHEN c.AnyNonResidential = 1 THEN @kindMixed
                             ELSE @kindRes END AS AssetKinds,
                        ISNULL(p.Total, 0)   AS PreviousTotal,
                        ISNULL(p.Clients, 0) AS PreviousClients,
                        CAST(ISNULL(p.Total, 0)
                             / NULLIF(SUM(ISNULL(p.Total, 0)) OVER (), 0) AS decimal(9, 6)) AS PreviousPercent,
                        ISNULL(n.Total, 0)   AS CurrentTotal,
                        ISNULL(n.Clients, 0) AS CurrentClients,
                        CAST(ISNULL(n.Total, 0)
                             / NULLIF(SUM(ISNULL(n.Total, 0)) OVER (), 0) AS decimal(9, 6)) AS CurrentPercent
                    FROM codes c
                    LEFT JOIN byYear p ON p.Code = c.Code AND p.Year_ = @year - 1
                    LEFT JOIN byYear n ON n.Code = c.Code AND n.Year_ = @year
                    LEFT JOIN tbDiscountsCodes dc ON dc.MunicipalDiscountCode = c.Code
                    ORDER BY ISNULL(n.Total, 0), c.Code";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.Add("@year", SqlDbType.Int).Value = reportYear;
                adapter.SelectCommand.Parameters.Add("@residential", SqlDbType.NVarChar, 255).Value = ResidentialCategory;
                adapter.SelectCommand.Parameters.Add("@kindRes", SqlDbType.NVarChar, 50).Value = KindResidential;
                adapter.SelectCommand.Parameters.Add("@kindNon", SqlDbType.NVarChar, 50).Value = KindNonResidential;
                adapter.SelectCommand.Parameters.Add("@kindMixed", SqlDbType.NVarChar, 50).Value = KindMixed;
                adapter.Fill(dt);
            }

            return dt;
        }

        /// <summary>
        /// The selected year's not-loaded lines, one row per asset + client.
        /// The two collection columns come from tbGOutstandingBalances (every
        /// asset of every kind, from the year's first billing file and Report
        /// 24) and explain a reason-3 asset.
        /// </summary>
        private DataTable GetExceptions(int reportYear)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    WITH g AS (
                        SELECT u.AssetNumber, u.ClientNumber,
                               MAX(u.ClientName)          AS ClientName,
                               MAX(u.AssetKind)           AS AssetKind,
                               COUNT(*)                   AS Lines,
                               SUM(u.Amount)              AS Amount,
                               MIN(u.Reason)              AS Reason,
                               MAX(u.BillingClientNumber) AS BillingClientNumber
                        FROM   tbUnplacedDiscounts u
                        WHERE  u.Year_ = @year
                        GROUP  BY u.AssetNumber, u.ClientNumber
                    )
                    SELECT g.AssetNumber, g.ClientNumber, g.ClientName, g.AssetKind,
                           k.Name     AS KindName,
                           k.Category AS KindCategory,
                           (SELECT STRING_AGG(CAST(x.DiscountCode AS nvarchar(10)), N', ')
                                   WITHIN GROUP (ORDER BY x.DiscountCode)
                            FROM  (SELECT DISTINCT u2.DiscountCode
                                   FROM   tbUnplacedDiscounts u2
                                   WHERE  u2.Year_ = @year
                                     AND  ISNULL(u2.AssetNumber, N'') = ISNULL(g.AssetNumber, N'')
                                     AND  u2.ClientNumber = g.ClientNumber) x) AS Codes,
                           g.Lines, g.Amount, g.Reason, g.BillingClientNumber,
                           (SELECT STRING_AGG(CONCAT(N'לקוח ', o.ClientNumber, N' סוג ', o.AssetType), N', ')
                            FROM   tbGOutstandingBalances o
                            WHERE  o.OriginalYear = @year
                              AND  o.AssetNumber  = TRY_CAST(g.AssetNumber AS bigint)) AS CollectionList,
                           (SELECT TOP 1 o.AssetType
                            FROM   tbGOutstandingBalances o
                            INNER  JOIN tbGAssetKinds ok ON ok.Code = o.AssetType
                                                        AND ok.Category = @residential
                            WHERE  o.OriginalYear = @year
                              AND  o.AssetNumber  = TRY_CAST(g.AssetNumber AS bigint)
                              AND  CAST(o.ClientNumber AS nvarchar(20)) = g.ClientNumber) AS CollectionResidentialKind
                    FROM   g
                    LEFT   JOIN tbGAssetKinds k ON k.Code = g.AssetKind
                    ORDER  BY g.Reason, g.Amount";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.Add("@year", SqlDbType.Int).Value = reportYear;
                adapter.SelectCommand.Parameters.Add("@residential", SqlDbType.NVarChar, 255).Value = ResidentialCategory;
                adapter.Fill(dt);
            }

            return dt;
        }

        private sealed class Reconciliation
        {
            public int LoadedLines;
            public decimal LoadedAmount;
            public readonly int[] Lines = new int[4];
            public readonly decimal[] Amounts = new decimal[4];
            public int FileLines => LoadedLines + Lines.Sum();
            public decimal FileAmount => LoadedAmount + Amounts.Sum();
        }

        /// <summary>
        /// The selected year against the municipal file: what was loaded plus
        /// what was not, by reason, is the file. The file itself is deleted
        /// after the import, so its total is that sum.
        /// </summary>
        private Reconciliation GetReconciliation(int reportYear)
        {
            var recon = new Reconciliation();

            using var conn = new SqlConnection(connectionString);
            conn.Open();

            using (var loaded = new SqlCommand(@"
                SELECT COUNT(*), ISNULL(SUM(ISNULL(r.ActualDiscountAmount, 0)), 0)
                FROM   tbDiscountRequests r
                INNER  JOIN tbYearlyDiscounts y ON y.ID = r.YearlyDiscountId
                INNER  JOIN tbGAssetKinds     k ON k.Code = y.AssetCode
                                               AND k.Category = @residential
                WHERE  y.Year_ = @year", conn))
            {
                loaded.Parameters.Add("@year", SqlDbType.Int).Value = reportYear;
                loaded.Parameters.Add("@residential", SqlDbType.NVarChar, 255).Value = ResidentialCategory;
                using var rd = loaded.ExecuteReader();
                if (rd.Read())
                {
                    recon.LoadedLines = rd.GetInt32(0);
                    recon.LoadedAmount = rd.GetDecimal(1);
                }
            }

            using (var unplaced = new SqlCommand(@"
                SELECT Reason, COUNT(*), SUM(Amount)
                FROM   tbUnplacedDiscounts
                WHERE  Year_ = @year
                GROUP  BY Reason", conn))
            {
                unplaced.Parameters.Add("@year", SqlDbType.Int).Value = reportYear;
                using var rd = unplaced.ExecuteReader();
                while (rd.Read())
                {
                    int reason = Convert.ToInt32(rd.GetValue(0));
                    if (reason < 1 || reason > 3) continue;
                    recon.Lines[reason] = rd.GetInt32(1);
                    recon.Amounts[reason] = rd.GetDecimal(2);
                }
            }

            return recon;
        }

        /// <summary>The "פירוט" text of one exceptions row.</summary>
        private static string ExceptionDetails(DataRow r)
        {
            int reason = Convert.ToInt32(r["Reason"]);
            string client = r["ClientNumber"].ToString();
            string kind = r["AssetKind"] == DBNull.Value ? "" : r["AssetKind"].ToString();
            string kindName = r["KindName"] == DBNull.Value ? "" : r["KindName"].ToString().Trim();
            string category = r["KindCategory"] == DBNull.Value ? "" : r["KindCategory"].ToString().Trim();

            switch (reason)
            {
                case 1:
                    if (kind == "")
                        return "סוג הנכס חסר בקובץ";
                    string text = $"סוג נכס {kind} ({(kindName == "" ? "לא מוכר" : kindName)})";
                    if (category != "")
                        return text + " — " + category;
                    return text + $"; לסוג נכס {kind} אין קטגוריה בטבלת סוגי הנכסים — לבדוק את הסיווג";

                case 2:
                    return $"בנתוני החיוב הנכס רשום על לקוח {r["BillingClientNumber"]}. " +
                           $"ההנחה ניתנה ללקוח {client} — לא נקלטה";

                default:
                    if (r["CollectionResidentialKind"] != DBNull.Value)
                        return $"בנתוני הגבייה הנכס רשום כמגורים (סוג {r["CollectionResidentialKind"]}) " +
                               "על שם הלקוח, אך אין לו שורת מגורים במערכת ההנחות";
                    if (r["CollectionList"] != DBNull.Value)
                        return "בנתוני הגבייה: " + r["CollectionList"];
                    return "הנכס אינו בקובץ החיוב ואינו בנתוני הגבייה";
            }
        }

        // ------------------------------------------------------------------
        // Excel
        // ------------------------------------------------------------------

        private static readonly XLColor HeaderColor = XLColor.FromArgb(42, 82, 152);
        private static readonly XLColor NonResidentialColor = XLColor.FromArgb(255, 244, 224);
        private static readonly XLColor[] ReasonColors =
        {
            XLColor.White, XLColor.White, XLColor.FromArgb(255, 244, 224), XLColor.FromArgb(253, 232, 232)
        };

        private static void StyleHeader(IXLCell cell)
        {
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = HeaderColor;
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Alignment.WrapText = true;
        }

        private static void SetValue(IXLCell cell, object value)
        {
            if (value == DBNull.Value)
                cell.Value = Blank.Value;
            else if (value is decimal d)
                cell.Value = d;
            else if (value is double dbl)
                cell.Value = dbl;
            else if (value is int intVal)
                cell.Value = intVal;
            else
                cell.Value = value.ToString();
        }

        private void ExportToExcel(DataTable data, DataTable exceptions, Reconciliation recon,
            string filePath, int reportYear)
        {
            using (var workbook = new XLWorkbook())
            {
                WriteMainSheet(workbook, data, reportYear);
                WriteExceptionsSheet(workbook, exceptions, recon, reportYear);
                workbook.SaveAs(filePath);
            }
        }

        private static void WriteMainSheet(XLWorkbook workbook, DataTable data, int reportYear)
        {
            var ws = workbook.Worksheets.Add($"דוח {reportYear}");
            ws.RightToLeft = true;

            string[] headers = Headers(reportYear);

            // Title row
            ws.Cell(1, 1).Value = Title(reportYear);
            ws.Range(1, 1, 1, headers.Length).Merge();
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 14;
            ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cell(3, i + 1).Value = headers[i];
                StyleHeader(ws.Cell(3, i + 1));
            }

            for (int row = 0; row < data.Rows.Count; row++)
            {
                bool residential = data.Rows[row][KindCol].ToString() == KindResidential;
                for (int col = 0; col < data.Columns.Count; col++)
                {
                    var cell = ws.Cell(row + 4, col + 1);
                    SetValue(cell, data.Rows[row][col]);
                    if (!residential)
                        cell.Style.Fill.BackgroundColor = NonResidentialColor;
                }
            }

            // Sum row
            int sumRow = data.Rows.Count + 4;
            ws.Cell(sumRow, 2).Value = "סה\"כ";
            ws.Cell(sumRow, 2).Style.Font.Bold = true;
            foreach (int col in AmountCols.Concat(ClientCols).Concat(PercentCols))
            {
                var cell = ws.Cell(sumRow, col + 1);
                cell.FormulaA1 = $"SUM({ws.Cell(4, col + 1).Address}:{ws.Cell(sumRow - 1, col + 1).Address})";
                cell.Style.Font.Bold = true;
            }

            foreach (int col in AmountCols)  ws.Column(col + 1).Style.NumberFormat.Format = "#,##0.00";
            foreach (int col in ClientCols)  ws.Column(col + 1).Style.NumberFormat.Format = "#,##0";
            foreach (int col in PercentCols) ws.Column(col + 1).Style.NumberFormat.Format = "0.00%";

            ws.Columns().AdjustToContents();

            var note = ws.Cell(sumRow + 2, 1);
            note.Value = "שורות ברקע כתום — הנחות על נכסים שאינם מגורים (או מעורב). " +
                         "הסכומים כוללים את כל ההנחות בקובץ העירייה, גם אלה שלא נקלטו — פירוט בגיליון \"חריגים\".";
            note.Style.Font.Italic = true;
            note.Style.Font.FontColor = XLColor.Gray;
        }

        private static void WriteExceptionsSheet(XLWorkbook workbook, DataTable rows,
            Reconciliation recon, int reportYear)
        {
            var ws = workbook.Worksheets.Add("חריגים");
            ws.RightToLeft = true;

            string[] headers = { "מספר נכס", "מספר לקוח", "שם לקוח", "סוג נכס בקובץ", "קודי הנחה",
                                 "שורות", "סכום הנחה", "סוג חריגה", "פירוט" };
            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cell(1, i + 1).Value = headers[i];
                StyleHeader(ws.Cell(1, i + 1));
            }

            int row = 2;
            foreach (DataRow r in rows.Rows)
            {
                int reason = Convert.ToInt32(r["Reason"]);
                SetValue(ws.Cell(row, 1), r["AssetNumber"]);
                SetValue(ws.Cell(row, 2), r["ClientNumber"]);
                SetValue(ws.Cell(row, 3), r["ClientName"]);
                SetValue(ws.Cell(row, 4), r["AssetKind"]);
                SetValue(ws.Cell(row, 5), r["Codes"]);
                SetValue(ws.Cell(row, 6), r["Lines"]);
                SetValue(ws.Cell(row, 7), r["Amount"]);
                ws.Cell(row, 8).Value = ReasonTypes.TryGetValue(reason, out var type) ? type : "";
                ws.Cell(row, 9).Value = ExceptionDetails(r);

                var range = ws.Range(row, 1, row, headers.Length);
                range.Style.Fill.BackgroundColor = ReasonColors[Math.Clamp(reason, 0, 3)];
                range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;
                ws.Cell(row, 9).Style.Alignment.WrapText = true;
                row++;
            }

            int lastData = row - 1;
            if (rows.Rows.Count > 0)
            {
                ws.Cell(row, 3).Value = "סה\"כ";
                ws.Cell(row, 6).FormulaA1 = $"SUM(F2:F{lastData})";
                ws.Cell(row, 7).FormulaA1 = $"SUM(G2:G{lastData})";
                ws.Range(row, 1, row, headers.Length).Style.Font.Bold = true;
                ws.Range(1, 1, lastData, headers.Length).SetAutoFilter();
            }
            else
            {
                ws.Cell(2, 1).Value = $"אין הנחות שלא נקלטו בשנת {reportYear}";
                row = 2;
            }

            ws.Column(7).Style.NumberFormat.Format = "#,##0.00";
            ws.SheetView.FreezeRows(1);

            // Reconciliation to the municipal file
            int r0 = row + 3;
            ws.Cell(r0, 1).Value = $"התאמה לקובץ העירייה — {reportYear}";
            ws.Cell(r0, 1).Style.Font.Bold = true;
            ws.Cell(r0, 1).Style.Font.FontSize = 12;

            ws.Cell(r0 + 1, 3).Value = "";
            ws.Cell(r0 + 1, 6).Value = "שורות";
            ws.Cell(r0 + 1, 7).Value = "סכום";
            StyleHeader(ws.Cell(r0 + 1, 3));
            StyleHeader(ws.Cell(r0 + 1, 6));
            StyleHeader(ws.Cell(r0 + 1, 7));

            var lines = new List<(string label, int count, decimal amount, bool bold)>
            {
                ("נקלט במערכת", recon.LoadedLines, recon.LoadedAmount, false)
            };
            for (int reason = 1; reason <= 3; reason++)
                lines.Add(($"לא נקלט: {ReasonTypes[reason]}", recon.Lines[reason], recon.Amounts[reason], false));
            lines.Add(("= סה\"כ בקובץ העירייה", recon.FileLines, recon.FileAmount, true));

            for (int i = 0; i < lines.Count; i++)
            {
                int rr = r0 + 2 + i;
                ws.Cell(rr, 3).Value = lines[i].label;
                ws.Cell(rr, 6).Value = lines[i].count;
                ws.Cell(rr, 7).Value = lines[i].amount;
                ws.Cell(rr, 7).Style.NumberFormat.Format = "#,##0.00";
                if (lines[i].bold)
                    ws.Range(rr, 3, rr, 7).Style.Font.Bold = true;
            }

            ws.Column(1).Width = 14;
            ws.Column(2).Width = 12;
            ws.Column(3).Width = 34;
            ws.Column(4).Width = 9;
            ws.Column(5).Width = 12;
            ws.Column(6).Width = 7;
            ws.Column(7).Width = 14;
            ws.Column(8).Width = 28;
            ws.Column(9).Width = 70;
        }

        // ------------------------------------------------------------------
        // PDF — the main table only; the exceptions are in the Excel.
        // ------------------------------------------------------------------

        private static string FormatCell(object value, int col)
        {
            if (value == DBNull.Value) return "";
            if (PercentCols.Contains(col)) return Convert.ToDecimal(value).ToString("P2");
            if (value is decimal dec) return dec.ToString("N2");
            if (value is double dbl)  return dbl.ToString("N2");
            if (value is int i)       return i.ToString("N0");
            return value.ToString();
        }

        private void ExportToPdf(DataTable data, string filePath, int reportYear)
        {
            string[] headers = Headers(reportYear);

            int currentRow = 0;
            int rowsPerPage = 24;

            PrintDocument printDoc = new PrintDocument();
            printDoc.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169);
            printDoc.DefaultPageSettings.Landscape = true;
            printDoc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
            printDoc.PrinterSettings.PrintToFile = true;
            printDoc.PrinterSettings.PrintFileName = filePath;

            printDoc.PrintPage += (sender, e) =>
            {
                Graphics g = e.Graphics;
                float pageWidth = e.MarginBounds.Width;
                float startX = e.MarginBounds.Left;
                float startY = e.MarginBounds.Top;
                float yPos = startY;

                Font titleFont = new Font("Tahoma", 12, FontStyle.Bold);
                Font headerFont = new Font("Tahoma", 8, FontStyle.Bold);
                Font dataFont = new Font("Tahoma", 7.5f);
                StringFormat sfCenter = new StringFormat { Alignment = StringAlignment.Center };

                Color themeColor = Color.FromArgb(42, 82, 152);
                Brush headerBrush = new SolidBrush(themeColor);
                Brush nonResidentialBrush = new SolidBrush(Color.FromArgb(255, 244, 224));
                Pen gridPen = new Pen(Color.Gray, 0.5f);

                float[] colWidths = { 45, 175, 85, 85, 50, 50, 85, 50, 50 };
                float totalWidth = 0;
                foreach (float w in colWidths) totalWidth += w;
                float scale = pageWidth / totalWidth;
                for (int i = 0; i < colWidths.Length; i++) colWidths[i] *= scale;

                // Title
                if (currentRow == 0)
                {
                    g.DrawString(Title(reportYear), titleFont, headerBrush,
                        startX + pageWidth / 2, yPos, sfCenter);
                    yPos += 30;
                    g.DrawString($"תאריך: {DateTime.Now:dd/MM/yyyy}", dataFont, Brushes.Gray,
                        startX + pageWidth / 2, yPos, sfCenter);
                    yPos += 25;
                }

                // Headers (two lines high: "סה"כ הנחה 2026" wraps in a narrow column)
                float xPos = startX + pageWidth;
                for (int i = 0; i < headers.Length; i++)
                {
                    xPos -= colWidths[i];
                    RectangleF headerRect = new RectangleF(xPos, yPos, colWidths[i], 28);
                    g.FillRectangle(headerBrush, headerRect);
                    g.DrawString(headers[i], headerFont, Brushes.White, headerRect, sfCenter);
                    g.DrawRectangle(gridPen, headerRect.X, headerRect.Y, headerRect.Width, headerRect.Height);
                }
                yPos += 28;

                // Data rows
                int rowsOnPage = 0;
                while (currentRow < data.Rows.Count && rowsOnPage < rowsPerPage)
                {
                    bool residential = data.Rows[currentRow][KindCol].ToString() == KindResidential;
                    xPos = startX + pageWidth;
                    for (int col = 0; col < headers.Length; col++)
                    {
                        xPos -= colWidths[col];
                        string text = FormatCell(data.Rows[currentRow][col], col);

                        RectangleF cellRect = new RectangleF(xPos, yPos, colWidths[col], 18);
                        if (!residential)
                            g.FillRectangle(nonResidentialBrush, cellRect);
                        g.DrawRectangle(gridPen, cellRect.X, cellRect.Y, cellRect.Width, cellRect.Height);
                        g.DrawString(text, dataFont, Brushes.Black, cellRect, sfCenter);
                    }

                    yPos += 18;
                    currentRow++;
                    rowsOnPage++;
                }

                // Sum row on last page
                if (currentRow >= data.Rows.Count)
                {
                    yPos += 5;
                    xPos = startX + pageWidth;

                    string[] sumValues = new string[headers.Length];
                    for (int col = 0; col < headers.Length; col++) sumValues[col] = "";
                    sumValues[1] = "סה\"כ";
                    foreach (int col in AmountCols.Concat(ClientCols).Concat(PercentCols))
                    {
                        decimal sum = 0;
                        foreach (DataRow dr in data.Rows)
                            if (dr[col] != DBNull.Value) sum += Convert.ToDecimal(dr[col]);

                        sumValues[col] = PercentCols.Contains(col) ? sum.ToString("P2")
                                       : ClientCols.Contains(col)  ? sum.ToString("N0")
                                       : sum.ToString("N2");
                    }

                    for (int col = 0; col < headers.Length; col++)
                    {
                        xPos -= colWidths[col];
                        RectangleF cellRect = new RectangleF(xPos, yPos, colWidths[col], 20);
                        g.DrawRectangle(gridPen, cellRect.X, cellRect.Y, cellRect.Width, cellRect.Height);
                        g.DrawString(sumValues[col], headerFont, Brushes.Black, cellRect, sfCenter);
                    }

                    yPos += 28;
                    g.DrawString("רקע כתום — הנחות על נכסים שאינם מגורים. הסכומים כוללים גם הנחות שלא נקלטו — " +
                                 "פירוט בגיליון \"חריגים\" בקובץ האקסל.",
                        dataFont, Brushes.Gray, new RectangleF(startX, yPos, pageWidth, 18),
                        new StringFormat { Alignment = StringAlignment.Near, FormatFlags = StringFormatFlags.DirectionRightToLeft });
                }

                // Footer
                g.DrawString($"עמוד {e.PageSettings.PrinterSettings.FromPage}", dataFont, Brushes.Gray,
                    startX + pageWidth / 2, e.MarginBounds.Bottom - 15, sfCenter);

                e.HasMorePages = currentRow < data.Rows.Count;

                titleFont.Dispose();
                headerFont.Dispose();
                dataFont.Dispose();
                headerBrush.Dispose();
                nonResidentialBrush.Dispose();
                gridPen.Dispose();
            };

            printDoc.Print();
        }
    }
}
