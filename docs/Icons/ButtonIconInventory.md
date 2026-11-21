# MunicipalDiscount — button icon inventory

Read-only inventory, 2026-10-25. **79 buttons** on 15 screens; **9 have an icon**, **70 have none**.

Scope: every `SimpleButton` and ribbon / toolbar `BarButtonItem` that is actually on screen, from the forms' `.Designer.cs` and `.cs`. Icons were looked for in the designer (ImageOptions / resx) and in code (`AppIcons`). Not included: buttons inside grid cells / editors.

Captions are the Hebrew text exactly as on the button.

## How icons work in this app (for whoever draws them)

This app already has its own icon set, so new icons should be **delivered as SVG files**, not picked from a gallery:

- Files live in `Assets\Icons\*.svg` and are embedded into the assembly (`<EmbeddedResource Include="Assets\Icons\*.svg" />`).
- Code loads them by file name: `AppIcons.Get("discount-codes")` → `Assets\Icons\discount-codes.svg`. File names are **lower-case kebab-case**, English.
- Every file has `viewBox="0 0 32 32"` and the **DevExpress palette style block**, so it recolours with the skin:

```xml
<?xml version="1.0" encoding="UTF-8"?>
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 32 32" width="32" height="32">
  <style type="text/css">.Blue{fill:#1177D7;}.Yellow{fill:#FFB115;}.Red{fill:#D11C1C;}.Green{fill:#039C23;}.Black{fill:#727272;}.White{fill:#FFFFFF;}.st0{opacity:0.5;}.st1{opacity:0.75;}</style>
  <!-- shapes use class="Blue" / "Yellow" / ... — never a hard-coded fill -->
</svg>
```

- The same SVG serves 32×32 on the ribbon and 16×16 on screen buttons, so shapes must still read at 16 px (few, bold shapes; no thin lines or text).

**Existing set (14 files):** `app`, `eligibility`, `discount-headers`, `discount-codes`, `income-criteria`, `minimum-wage`, `parameters`, `open-year`, `user-permissions`, `add-client`, `category-manager`, `memo-edit`, `login`, `user`. Today these are used mostly as **window icons** (title bar) and on 6 ribbon buttons. New icons should match their look: flat, palette colours, Blue as the main colour.

## Where the screens are

All forms are in one folder, `Forms\`. Grouped by area of the app:

| Area | Screens |
|---|---|
| Main window, login | MainForm (ribbon), LoginForm |
| Discount codes and their tables | frDiscountsCodes, frCategoryManager, frMemoEdit, DiscountHeadersForm, IncomeDiscountCriteriaForm, MinimumWageForm |
| Eligibility check (being retired — replaced by the web app) | DiscountEligibilityChecks, frmAddNewClient |
| Request dates | RequestDateForm |
| Settings, system | ManParametersForm, MailSetupForm, ConnectionSetupForm, AdminForm |

Ribbon pages (MainForm), in order: ראשי, יבוא נתונים למערכת, עידכון תאריך בקשת הנחה, מבחן הכנסה, טבלאות המערכת, דוחות.

Users and permissions are no longer managed in this app: its screen was removed on 2026-10-26, and MonicipalYBD's `frUserPermissions` manages them for all three apps.

## A) Icon style already in use

**Mixed — two sources:**

| # | Source | Format | Where | Look |
|---|---|---|---|---|
| 1 | App's own SVG set `Assets\Icons` via `AppIcons`, set in code | SVG 32×32, palette classes | 6 ribbon buttons + the window icon of 14 screens | Flat vector, DevExpress palette, recolours with the skin. **This is the house style.** |
| 2 | Visual-Studio-style SVG, embedded in MainForm.resx | SVG 16×16, **hard-coded colours** (`#54B054` …) | The 3 import buttons (one Excel-sheet icon shared by all three) | Flat, but fixed colours — does **not** recolour with the skin. |

Observations:

- **No icon on any screen button.** All 63 `SimpleButton`s on the 14 screens are text-only; icons exist only on the MainForm ribbon.
- **One icon reused for unrelated actions:** the Excel-sheet SVG on all three import buttons (previous-year discounts, current-year discounts, billing). `parameters` is the window icon of three different screens (ManParametersForm, AdminForm, MailSetupForm).
- **Designer and code disagree on one button:** `בדיקת זכאות להנחה` has a gallery SVG (*Person*) in the resx, which the code then overrides with `AppIcons.Eligibility`. The designer shows the wrong one.
- `ribbonPageGroupMinimumWage` (a ribbon *group*, not a button) has a gallery SVG (*Sale Item*); it shows only when the ribbon is collapsed.
- Every screen sets a window icon from `AppIcons` except `ConnectionSetupForm`, which has none.

**Recommendation for the designer:** extend the app's own set (source 1): one SVG per action, palette colours, 32×32 viewBox, delivered as files named as proposed in section B. Replace source 2 with it too, so the ribbon has one look.


## Full inventory

### MainForm  (ribbon)

| Button | Ribbon page | Caption | What it does | Icon? | Icon source / name |
|---|---|---|---|---|---|
| `barButAdmin` | ראשי | ניהול מערכת | Opens the installation health-check screen (AdminForm) | no |  |
| `barButConnection` | ראשי | הגדרות חיבור | Opens database connection settings (admins only) | no |  |
| `barButImportPreviouseYearData` | יבוא נתונים למערכת | יבוא נתוני ש.קודמת | Imports the previous-year discounts file | yes | SVG in resx, hard-coded colours (Excel sheet) — shared |
| `barButImportCurrentYearData` | יבוא נתונים למערכת | יבוא נתוני שנה שוטפת | Imports the current-year discounts file (report 203) as requests | yes | SVG in resx, hard-coded colours (Excel sheet) — shared |
| `barButImportBilling` | יבוא נתונים למערכת | יבוא חיוב שנתי/תקופתי | Imports the annual / periodic billing file | yes | SVG in resx, hard-coded colours (Excel sheet) — shared |
| `barButtonItem2` | עידכון תאריך בקשת הנחה | פתח טופס | Opens the manual request-date entry screen (RequestDateForm) | no |  |
| `barButImportRequestDates` | עידכון תאריך בקשת הנחה | קליטת תאריכים מקובץ תנועות | Fills request dates from the movements file | no |  |
| `barBtnDiscountEligibility` | מבחן הכנסה | בדיקת זכאות להנחה | Opens the eligibility check screen | yes | SVG `AppIcons.Eligibility`, set in code (resx also has gallery *Person*, overridden) |
| `barButSysTables` | טבלאות המערכת | כותרות קובץ הנחות | Opens the discounts-file column headers table | yes | SVG `AppIcons.DiscountHeaders`, set in code |
| `barButDiscountCodes` | טבלאות המערכת | קודי הנחות | Opens discount codes and rates | yes | SVG `AppIcons.DiscountCodes`, set in code |
| `barButCriterias` | טבלאות המערכת | קרטריונים למבחן הכנסה | Opens the income-test criteria table | yes | SVG `AppIcons.IncomeCriteria`, set in code |
| `barButMinimumWage` | טבלאות המערכת | עדכון שכר מינימום | Opens the minimum wage table | yes | SVG `AppIcons.MinimumWage`, set in code |
| `barButParameters` | טבלאות המערכת | עידכון פרמטרים | Opens the app parameters | yes | SVG `AppIcons.Parameters`, set in code |
| `barButMailSetup` | טבלאות המערכת | הגדרת דואר | Opens outgoing mail settings (admins only) | no |  |
| `barButReportPreviouseYear` | דוחות | סיכום הנחות שניתנו | Report: summary of discounts granted | no |  |
| `barButReportCurrentYear` | דוחות | ניתוח הנחות מול המגיע | Report: discounts granted vs. entitled (audit) | no |  |

### LoginForm

| Button | Caption | What it does | Icon? |
|---|---|---|---|
| `btnLogin` | כניסה | Logs in | no |
| `btnCancel` | ביטול | Exits without logging in | no |

### frDiscountsCodes  (toolbar + buttons)

| Button | Caption | What it does | Icon? |
|---|---|---|---|
| `btnManageCategories` | ניהול קטגוריות | Opens the category manager | no |
| `btnDocuments` | מסמכים נדרשים | Edits the code's required-documents text | no |
| `btnRemark` | הסברים | Edits the code's explanations text | no |
| `btnRules` | כללים | Edits the code's rules text | no |
| `btnConditions` | תנאים | Edits the code's conditions text | no |
| `btnLawInForce` | מקור החוק | Edits the code's legal-source text | no |
| `btnExportExcel` | יצוא קודים לאקסל | Exports the codes to Excel | no |
| `btnExportCodes` | יצוא תעריפים לאקסל | Exports the rates to Excel | no |
| `btnImportCodes` | קליטת קודים ותעריפים מאקסל | Imports codes and rates from the two workbooks | no |
| `btnAdd` | הוסף | Adds a new code / rate row | no |
| `btnSave` | עדכן | Saves the changes | no |
| `btnDelete` | מחק שורות שסומנו | Deletes the ticked codes (with their rates) | no |
| `btnRefresh` | רענן | Reloads from the database | no |
| `btnClose` | סגור | Closes the screen | no |

### frCategoryManager

| Button | Caption | What it does | Icon? |
|---|---|---|---|
| `btnAdd` | הוסף | Adds a category | no |
| `btnDelete` | מחק נבחרת | Deletes the selected category | no |
| `btnOk` | אישור | Closes and returns the list | no |

### frMemoEdit

| Button | Caption | What it does | Icon? |
|---|---|---|---|
| `btnEdit` | ערוך | Switches the text from view to edit | no |
| `btnOk` | אישור | Accepts the edited text | no |
| `btnCancel` | סגור / ביטול | Closes (caption changes to ביטול while editing) | no |

### DiscountHeadersForm

| Button | Caption | What it does | Icon? |
|---|---|---|---|
| `btnLoadExcel` | טען קובץ אקסל... | Reads column headers from an Excel file | no |
| `btnNew` | חדש | Clears the fields for a new row | no |
| `btnSave` | שמור | Saves | no |
| `btnDelete` | מחק | Deletes the selected row | no |
| `btnClose` | סגור | Closes the screen | no |

### IncomeDiscountCriteriaForm

| Button | Caption | What it does | Icon? |
|---|---|---|---|
| `btnNew` | חדש | Adds a new criterion row | no |
| `btnSave` | שמור | Saves | no |
| `btnDelete` | מחק | Deletes the selected row | no |
| `btnRefresh` | רענן | Reloads from the database | no |
| `btnImportExcel` | קליטה מאקסל | Imports the criteria from Excel | no |
| `btnExportExcel` | ייצוא לאקסל | Exports the criteria to Excel | no |

### MinimumWageForm

| Button | Caption | What it does | Icon? |
|---|---|---|---|
| `btnSave` | שמור | Saves | no |
| `btnDelete` | מחק | Deletes the selected year | no |
| `btnClose` | סגור | Closes the screen | no |

### DiscountEligibilityChecks  (being retired)

| Button | Caption | What it does | Icon? |
|---|---|---|---|
| `btnAddNewClient` | + | Opens "add new client" | no |
| `btnAddMember` | + הוסף | Adds a household member | no |
| `btnRemoveMember` | - הסר | Removes a household member | no |
| `btnCalculate` | חשב הנחה | Calculates the discount | no |
| `btnConfirm` | אישור הנחה | Approves the discount | no |
| `btnPrint` | הדפסה | Prints the result | no |
| `btnSavePdf` | שמור PDF | Saves the result as PDF | no |
| `btnClear` | נקה טופס | Clears the form | no |
| `btnClose` | סגור | Closes the screen | no |

### frmAddNewClient

| Button | Caption | What it does | Icon? |
|---|---|---|---|
| `btnSave` | שמור | Saves the new client | no |
| `btnCancel` | ביטול | Closes without saving | no |

### RequestDateForm

| Button | Caption | What it does | Icon? |
|---|---|---|---|
| `btnSave` | שמור | Writes every date in the lower grid | no |

### ManParametersForm

| Button | Caption | What it does | Icon? |
|---|---|---|---|
| `btnNew` | חדש | Clears the fields for a new parameter | no |
| `btnSave` | שמור | Saves | no |
| `btnDelete` | מחק | Deletes the selected parameter | no |
| `btnClose` | סגור | Closes the screen | no |

### MailSetupForm

| Button | Caption | What it does | Icon? |
|---|---|---|---|
| `btnImport` | ייבא מ-MonicipalYBD | Copies the mail settings from the YBD app | no |
| `btnTest` | שלח הודעת בדיקה | Sends a test message | no |
| `btnSave` | שמור | Saves | no |
| `btnClose` | סגור | Closes the screen | no |

### ConnectionSetupForm

| Button | Caption | What it does | Icon? |
|---|---|---|---|
| `btnTest` | בדוק חיבור | Tests the database connection | no |
| `btnSave` | שמור | Saves the connection settings | no |
| `btnCancel` | ביטול | Closes without saving | no |

### AdminForm

| Button | Caption | What it does | Icon? |
|---|---|---|---|
| `btnRefresh` | בדוק שוב | Re-runs the health checks | no |
| `btnExcel` | ייצוא לאקסל | Exports the results to Excel | no |
| `btnMail` | שלח דוח למנהלים | Mails the ticked checks to the administrators | no |
| `btnClose` | סגור | Closes the screen | no |

## B) Buttons with NO icon — grouped by action, with an icon idea

One icon per group; the proposed file name is what the SVG should be called in `Assets\Icons`. Groups that YBD also has (close, save, delete …) can use the **same drawing** in both apps.

| Action | Count | Buttons (screen) | Icon idea | File name |
|---|---|---|---|---|
| Close / cancel | 11 | סגור (frDiscountsCodes, DiscountHeaders, MinimumWage, Eligibility, ManParameters, MailSetup, Admin), ביטול (Login, AddNewClient, ConnectionSetup), סגור/ביטול (frMemoEdit) | Door + arrow out / ✕ | `close` |
| Confirm / OK | 3 | אישור (frCategoryManager, frMemoEdit), כניסה (Login) | Check mark (כניסה: key + arrow) | `ok`, `login` exists |
| Save | 9 | שמור / עדכן (frDiscountsCodes, DiscountHeaders, IncomeCriteria, MinimumWage, AddNewClient, RequestDate, ManParameters, MailSetup, ConnectionSetup) | Floppy disk | `save` |
| Add / new | 7 | הוסף (frDiscountsCodes, frCategoryManager), חדש (DiscountHeaders, IncomeCriteria, ManParameters), + הוסף (Eligibility), + (Eligibility — new client) | Plus on a sheet (new client: `add-client` exists) | `add` |
| Edit | 1 | ערוך (frMemoEdit) | Pencil | `edit` |
| Delete / remove | 7 | מחק (DiscountHeaders, IncomeCriteria, MinimumWage, ManParameters), מחק שורות שסומנו (frDiscountsCodes), מחק נבחרת (frCategoryManager), - הסר (Eligibility) | Red ✕ / bin | `delete` |
| Clear form | 1 | נקה טופס (Eligibility) | Eraser | `clear` |
| Refresh / re-check | 3 | רענן (frDiscountsCodes, IncomeCriteria), בדוק שוב (Admin) | Circular arrows | `refresh` |
| Export to Excel | 4 | יצוא קודים לאקסל, יצוא תעריפים לאקסל (frDiscountsCodes), ייצוא לאקסל (IncomeCriteria, Admin) | Green sheet + arrow out | `export-excel` |
| Import from Excel | 3 | קליטת קודים ותעריפים מאקסל (frDiscountsCodes), קליטה מאקסל (IncomeCriteria), טען קובץ אקסל... (DiscountHeaders) | Green sheet + arrow in | `import-excel` |
| Print / PDF | 2 | הדפסה, שמור PDF (Eligibility) | Printer / red PDF sheet | `print`, `pdf` |
| Send mail | 2 | שלח דוח למנהלים (Admin), שלח הודעת בדיקה (MailSetup) | Envelope + arrow | `send-mail` |
| Test connection | 1 | בדוק חיבור (ConnectionSetup) | Database cylinder + plug | `db-connection` |
| Copy from other app | 1 | ייבא מ-MonicipalYBD (MailSetup) | Envelope + gear + arrow in | `import-mail-settings` |
| Calculate | 1 | חשב הנחה (Eligibility) | Calculator + % | `calculate-discount` |
| Approve discount | 1 | אישור הנחה (Eligibility) | Stamp / seal with ✓ | `approve-discount` |
| Category manager | 1 | ניהול קטגוריות (frDiscountsCodes) | `category-manager` exists | — |
| Code texts (memo) | 5 | מסמכים נדרשים, הסברים, כללים, תנאים, מקור החוק (frDiscountsCodes) | One sheet + a distinct mark each: paper clip / "i" / list / checklist / scales | `doc-required`, `doc-remark`, `doc-rules`, `doc-conditions`, `doc-law` |

### Ribbon buttons (MainForm) with no icon

| Button | Caption | Icon idea | File name |
|---|---|---|---|
| `barButAdmin` | ניהול מערכת | Shield with ✓ (health check) | `system-check` |
| `barButConnection` | הגדרות חיבור | Database cylinder + plug | `db-connection` |
| `barButtonItem2` | פתח טופס | Calendar + pencil (type dates by hand) | `request-date-entry` |
| `barButImportRequestDates` | קליטת תאריכים מקובץ תנועות | Calendar + green sheet arrow in | `import-request-dates` |
| `barButMailSetup` | הגדרת דואר | Envelope + gear | `mail-settings` |
| `barButReportPreviouseYear` | סיכום הנחות שניתנו | Report sheet + Σ | `report-granted` |
| `barButReportCurrentYear` | ניתוח הנחות מול המגיע | Report sheet + scales / ≠ (granted vs. entitled) | `report-audit` |

### Ribbon buttons that have an icon but should get a distinct one

| Button | Caption | Now | Suggested | File name |
|---|---|---|---|---|
| `barButImportPreviouseYearData` | יבוא נתוני ש.קודמת | Excel sheet, fixed colours (shared ×3) | % tag + sheet arrow in + "back" clock | `import-prev-discounts` |
| `barButImportCurrentYearData` | יבוא נתוני שנה שוטפת | Excel sheet, fixed colours (shared ×3) | % tag + sheet arrow in | `import-curr-discounts` |
| `barButImportBilling` | יבוא חיוב שנתי/תקופתי | Excel sheet, fixed colours (shared ×3) | Invoice / coins + sheet arrow in | `import-billing` |
| `barBtnDiscountEligibility` | בדיקת זכאות להנחה | OK (`eligibility`) — only remove the stale gallery SVG from the resx | — | — |

---
Generated read-only from the `.Designer.cs` / `.cs` files; no code was changed.
