"""tbImportLog (migration 0016) — one row per import, written by the Python
imports inside their own transaction, just before commit.

The same row the C# imports write through DiscountRepository.WriteImportLog:
what the file held, and what the database holds for that import type and year
(dbo.fnImportSnapshot). The system check screen (AdminForm) runs the function
again and compares.

On a database without the migration it writes nothing and returns False: an
import must not fail for want of its log.
"""
import os

BILLING = 1
CURRENT_YEAR_DISCOUNTS = 2
PREVIOUS_YEAR_DISCOUNTS = 3
REQUEST_DATES = 4


def write_import_log(cursor, import_type, year, file_path, user_id,
                     file_lines, file_amount, other_year_lines=0, other_year_amount=None,
                     skipped_lines=0, notes=None, period=None):
    cursor.execute(
        "SELECT CASE WHEN OBJECT_ID(N'dbo.tbImportLog', N'U') IS NOT NULL "
        "AND OBJECT_ID(N'dbo.fnImportSnapshot') IS NOT NULL THEN 1 ELSE 0 END")
    if cursor.fetchone()[0] == 0:
        return False

    cursor.execute(
        """
        INSERT INTO tbImportLog
               (ImportType, Year_, Period, FileName, UserId,
                FileLines, FileAmount, OtherYearLines, OtherYearAmount, SkippedLines,
                LoadedLines, LoadedAmount, UnplacedLines, UnplacedAmount, Notes)
        SELECT ?, ?, ?, ?, ?,
               ?, CAST(? AS DECIMAL(18,2)), ?, CAST(? AS DECIMAL(18,2)), ?,
               s.LoadedLines, s.LoadedAmount, s.UnplacedLines, s.UnplacedAmount, ?
        FROM   dbo.fnImportSnapshot(?, ?) s
        """,
        import_type, year, period, os.path.basename(file_path)[:260], user_id,
        int(file_lines), None if file_amount is None else round(float(file_amount), 2),
        int(other_year_lines), None if other_year_amount is None else round(float(other_year_amount), 2),
        int(skipped_lines), None if notes is None else str(notes)[:1000],
        import_type, year)
    return True
