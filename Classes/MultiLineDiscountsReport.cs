using System;
using System.Data;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using Microsoft.Data.SqlClient;

namespace MunicipalDiscount.Classes
{
    /// <summary>
    /// נכסים שיש להם יותר משורת הנחה אחת בשנה — קובץ אקסל נפרד שנוצר אחרי
    /// קליטת הנחות השנה השוטפת, לטיפול.
    ///
    /// One row per discount line of such an asset, with the code's category
    /// (tbDiscountsCodes.Categories) and, per asset, whether its total is OK:
    ///
    ///   net      = −(sum of the asset's amounts)
    ///   allowed  = the most generous of the asset's codes, over the rate
    ///              versions in force at any time during the year, figured as
    ///              the audit report does (docs/CurrentYearDiscountReport.md):
    ///              percent capped at the legal ceiling (MaximumDiscount — an
    ///              80% code with a 70% ceiling gives 70%), applied to the
    ///              billing, and to MaximumArea m² only when the asset is larger
    ///   לא תקין  when net > allowed + 1 point of the billing
    ///   לא ידוע  when the asset has no billing, or one of its codes no rate
    ///
    /// Two codes on one asset are often legitimate — after the mid-2026 law
    /// change 546 at 80% became 577 at 70%, both on the same asset — which is
    /// why the verdict is about the SUM and not about the number of lines.
    /// Read from the database after the import, so it shows what was loaded.
    /// </summary>
    public static class MultiLineDiscountsReport
    {
        /// <summary>One percentage point of tolerance, as in the old כפל הנחות check.</summary>
        private const decimal Tolerance = 0.01m;

        public const string NotOk = "לא תקין";
        public const string Unknown = "לא ידוע";
        public const string Ok = "תקין";

        public record Result(string? Path, int Assets, int NotOkAssets, int UnknownAssets);

        public static Result Generate(string connectionString, int year)
        {
            DataTable lines = Load(connectionString, year);
            if (lines.Rows.Count == 0)
                return new Result(null, 0, 0, 0);

            // The verdict, once per asset.
            var verdicts = lines.AsEnumerable()
                .GroupBy(r => r.Field<int>("YearlyId"))
                .ToDictionary(g => g.Key, g =>
                {
                    decimal? billing = g.First().Field<decimal?>("AnnualBilling");
                    decimal? size = g.First().Field<decimal?>("AssetSize");
                    bool noRate = g.Any(r => r.Field<decimal?>("MaxPercent") is null);
                    decimal net = -g.Sum(r => r.Field<decimal>("Amount"));

                    if (billing is null || billing == 0 || noRate)
                        return (Verdict: Unknown, Net: net, Actual: (decimal?)null,
                                Limit: (decimal?)null, LimitArea: (decimal?)null, Allowed: (decimal?)null);

                    // the code that allows the most money on this asset: its
                    // percent (capped at the legal ceiling), and its maximum area
                    // when the asset is larger than that
                    var best = g.Select(r =>
                    {
                        decimal pct = r.Field<decimal>("MaxPercent");
                        decimal? area = r.Field<decimal?>("MaxArea");
                        bool capped = area is > 0 && size is > 0 && size > area;
                        decimal money = capped
                            ? billing.Value / size!.Value * area!.Value * pct
                            : billing.Value * pct;
                        return (Pct: pct, Area: capped ? area : null, Money: money);
                    }).OrderByDescending(x => x.Money).First();

                    decimal actual = net / billing.Value;
                    return (Verdict: net > best.Money + Tolerance * billing.Value ? NotOk : Ok,
                            Net: net, Actual: (decimal?)actual,
                            Limit: (decimal?)best.Pct, LimitArea: best.Area, Allowed: (decimal?)best.Money);
                });

            string folder = ManParameters.ReportsPath;
            Directory.CreateDirectory(folder);
            string path = System.IO.Path.Combine(folder,
                $"נכסים_עם_כמה_שורות_הנחה_{year}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");

            string[] headers =
            {
                "מס' לקוח", "שם לקוח", "מס' נכס", "אזור", "קוד", "שם ההנחה", "קטגוריה",
                "סכום", "סה\"כ הנחה לנכס", "חיוב שנתי", "שטח הנכס", "שטח מרבי להנחה",
                "אחוז בפועל", "אחוז מרבי",
                "הנחה מרבית (₪)", "עודף הנחה (₪)", "סכום ההנחה",
            };

            static int Order(string v) => v == NotOk ? 0 : v == Unknown ? 1 : 2;

            var ordered = lines.AsEnumerable()
                .OrderBy(r => Order(verdicts[r.Field<int>("YearlyId")].Verdict))
                // the biggest excess first among the לא תקין
                .ThenByDescending(r => verdicts[r.Field<int>("YearlyId")] is var v && v.Allowed is decimal a
                                       ? v.Net - a : 0m)
                .ThenBy(r => r.Field<string>("ClientNumber"))
                .ThenBy(r => r.Field<string>("AssetNumber"))
                .ThenBy(r => r.Field<int>("Code"))
                .ToList();

            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("נכסים עם כמה שורות");
                ws.RightToLeft = true;

                for (int c = 0; c < headers.Length; c++)
                {
                    var cell = ws.Cell(1, c + 1);
                    cell.Value = headers[c];
                    cell.Style.Font.Bold = true;
                    cell.Style.Font.FontColor = XLColor.White;
                    cell.Style.Fill.BackgroundColor = XLColor.FromArgb(42, 82, 152);
                }

                int row = 2;
                int? previousAsset = null;
                foreach (var r in ordered)
                {
                    int yearlyId = r.Field<int>("YearlyId");
                    var v = verdicts[yearlyId];

                    ws.Cell(row, 1).Value = r.Field<string>("ClientNumber");
                    ws.Cell(row, 2).Value = r.Field<string>("ClientName");
                    ws.Cell(row, 3).Value = r.Field<string>("AssetNumber");
                    if (r.Field<int?>("Area") is int area) ws.Cell(row, 4).Value = area;
                    ws.Cell(row, 5).Value = r.Field<int>("Code");
                    ws.Cell(row, 6).Value = r.Field<string>("CodeName");
                    ws.Cell(row, 7).Value = r.Field<string>("Category");
                    ws.Cell(row, 8).Value = r.Field<decimal>("Amount");

                    // The asset's own figures (total, billing, percents, allowed,
                    // excess) only on its first line — repeated on every line they
                    // read as if each line had them, and a column sum would count
                    // them twice. The verdict stays on every line so a filter on
                    // it keeps all of an asset's lines.
                    bool firstOfAsset = previousAsset != yearlyId;
                    if (firstOfAsset)
                    {
                        ws.Cell(row, 9).Value = v.Net;
                        if (r.Field<decimal?>("AnnualBilling") is decimal billing) ws.Cell(row, 10).Value = billing;
                        if (r.Field<decimal?>("AssetSize") is decimal assetSize) ws.Cell(row, 11).Value = assetSize;
                        // only when it limits the discount (the asset is larger)
                        if (v.LimitArea is decimal limitArea) ws.Cell(row, 12).Value = limitArea;
                        if (v.Actual is decimal actual) ws.Cell(row, 13).Value = actual;
                        if (v.Limit is decimal limit) ws.Cell(row, 14).Value = limit;
                        if (v.Allowed is decimal allowedAmount)
                        {
                            ws.Cell(row, 15).Value = Math.Round(allowedAmount, 2);
                            ws.Cell(row, 16).Value = Math.Round(v.Net - allowedAmount, 2);
                        }
                    }

                    var verdictCell = ws.Cell(row, 17);
                    verdictCell.Value = v.Verdict;
                    verdictCell.Style.Font.Bold = v.Verdict != Ok;
                    verdictCell.Style.Fill.BackgroundColor =
                        v.Verdict == NotOk ? XLColor.FromArgb(250, 226, 222)
                        : v.Verdict == Unknown ? XLColor.FromArgb(253, 243, 219)
                        : XLColor.FromArgb(228, 243, 234);
                    verdictCell.Style.Font.FontColor =
                        v.Verdict == NotOk ? XLColor.FromArgb(140, 30, 20)
                        : v.Verdict == Unknown ? XLColor.FromArgb(125, 85, 5)
                        : XLColor.FromArgb(25, 95, 60);

                    // a line between assets, so the lines of one asset read together
                    if (previousAsset is not null && previousAsset != yearlyId)
                        ws.Range(row, 1, row, headers.Length).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    previousAsset = yearlyId;
                    row++;
                }

                int last = row - 1;
                ws.Range(2, 8, last, 10).Style.NumberFormat.Format = "#,##0.00";
                ws.Range(2, 11, last, 12).Style.NumberFormat.Format = "#,##0.00";
                ws.Range(2, 13, last, 14).Style.NumberFormat.Format = "0.00%";
                ws.Range(2, 15, last, 16).Style.NumberFormat.Format = "#,##0.00";

                var range = ws.Range(1, 1, last, headers.Length);
                range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                range.SetAutoFilter();
                ws.SheetView.FreezeRows(1);
                ws.Columns().AdjustToContents();
                for (int c = 1; c <= headers.Length; c++)
                    if (ws.Column(c).Width > 40) ws.Column(c).Width = 40;
                range.Style.Alignment.WrapText = true;
                range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;

                workbook.SaveAs(path);
            }

            return new Result(path, verdicts.Count,
                verdicts.Values.Count(v => v.Verdict == NotOk),
                verdicts.Values.Count(v => v.Verdict == Unknown));
        }

        private static DataTable Load(string connectionString, int year)
        {
            const string sql = @"
                WITH lines AS (
                    SELECT y.ID AS YearlyId, c.ClientNumber, c.ClientName, y.AssetNumber, y.Area,
                           y.AnnualBilling, y.AssetSize, ISNULL(r.MunicipalDiscountCode, 0) AS Code,
                           r.MunicipalDiscountCodeName, r.ActualDiscountAmount AS Amount
                    FROM   tbDiscountRequests r
                    INNER  JOIN tbYearlyDiscounts y ON y.ID = r.YearlyDiscountId
                    INNER  JOIN tbClients c         ON c.ID = y.ClientId
                    WHERE  y.Year_ = @year
                      AND  r.ActualDiscountAmount IS NOT NULL),
                multi AS (
                    SELECT YearlyId FROM lines GROUP BY YearlyId HAVING COUNT(*) >= 2),
                rates AS (
                    -- every rate version in force at some time during the year; the
                    -- percent capped at the legal ceiling, as the audit report does
                    SELECT v.MunicipalDiscountCode AS Code,
                           MAX(CASE WHEN v.MaximumDiscount < v.DiscountPercent
                                    THEN v.MaximumDiscount ELSE v.DiscountPercent END) AS MaxPercent,
                           MAX(v.MaximumArea) AS MaxArea
                    FROM   vwDiscountRateAsOf v
                    WHERE  v.RateFrom <= DATEFROMPARTS(@year, 12, 31)
                      AND (v.RateUntil IS NULL OR v.RateUntil > DATEFROMPARTS(@year, 1, 1))
                    GROUP BY v.MunicipalDiscountCode)
                SELECT l.YearlyId, l.ClientNumber, l.ClientName, l.AssetNumber, l.Area,
                       l.AnnualBilling, l.AssetSize, l.Code,
                       COALESCE(dc.DiscountName, l.MunicipalDiscountCodeName) AS CodeName,
                       dc.Categories AS Category,
                       l.Amount, rt.MaxPercent, rt.MaxArea
                FROM   lines l
                INNER  JOIN multi m ON m.YearlyId = l.YearlyId
                LEFT   JOIN rates rt ON rt.Code = l.Code
                OUTER  APPLY (SELECT TOP 1 d.DiscountName, d.Categories
                              FROM tbDiscountsCodes d
                              WHERE d.MunicipalDiscountCode = l.Code) dc";

            var table = new DataTable();
            using var conn = new SqlConnection(connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@year", SqlDbType.Int).Value = year;
            conn.Open();
            using var adapter = new SqlDataAdapter(cmd);
            adapter.Fill(table);
            return table;
        }
    }
}
