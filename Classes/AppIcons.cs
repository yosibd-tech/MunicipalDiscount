using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DevExpress.Utils.Svg;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;

namespace MunicipalDiscount.Classes
{
    /// <summary>
    /// The application's icon set, as in MonicipalYBD: Resources\Icons\*.svg,
    /// embedded as "Icons.&lt;file&gt;" (see MunicipalDiscount.csproj). The icons
    /// use the DevExpress palette classes, so they recolour with the skin.
    ///
    /// MainForm's ribbon picks its icons by name (MainForm.AssignIcons). Every
    /// screen button gets its icon here BY CAPTION, from ThemeHelper.ApplyTheme,
    /// so the same action has the same icon on every screen — including
    /// screens added later. A new caption only needs a line in ByCaption.
    ///
    /// The returned SvgImage instances are process-lifetime singletons shared
    /// across controls — do not dispose them.
    /// </summary>
    public static class AppIcons
    {
        private const string Prefix = "Icons.";
        private static readonly ConcurrentDictionary<string, SvgImage?> _cache = new();
        private static Icon? _appIcon;

        /// <summary>
        /// Load (and cache) an embedded icon by its file name without extension.
        ///
        /// Returns null when the icon cannot be produced. An icon is decoration:
        /// a form that opens without one is a cosmetic fault, while throwing here
        /// takes the whole form down and reads to the user as though the screen
        /// itself is broken. A failure is cached like a success: the resource
        /// cannot appear later in the same process.
        /// </summary>
        public static SvgImage? Get(string name) => _cache.GetOrAdd(name, Load);

        private static SvgImage? Load(string name)
        {
            string resourceName = Prefix + name + ".svg";
            try
            {
                using Stream? stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
                if (stream == null)
                {
                    Debug.WriteLine($"AppIcons: embedded icon not found — {resourceName}. " +
                                    "Is bin\\ from a build that failed to copy?");
                    return null;
                }
                return SvgImage.FromStream(stream);
            }
            catch (Exception ex)
            {
                // A malformed or truncated .svg must not stop a screen opening either.
                Debug.WriteLine($"AppIcons: could not load {resourceName} — {ex.Message}");
                return null;
            }
        }

        /// <summary>The application icon (.ico) — the same one the .exe carries.</summary>
        public static Icon? AppIcon
        {
            get
            {
                if (_appIcon != null) return _appIcon;
                try
                {
                    using Stream? stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(Prefix + "app_icon.ico");
                    if (stream != null) _appIcon = new Icon(stream);
                }
                catch { }
                return _appIcon;
            }
        }

        // Screen / window icons
        public static SvgImage? App             => Get("app");
        public static SvgImage? Eligibility     => Get("eligibility");
        public static SvgImage? DiscountHeaders => Get("discount-headers");
        public static SvgImage? DiscountCodes   => Get("discount-codes");
        public static SvgImage? IncomeCriteria  => Get("income-criteria");
        public static SvgImage? MinimumWage     => Get("minimum-wage");
        public static SvgImage? Parameters      => Get("parameters");
        public static SvgImage? OpenYear        => Get("open-year");
        public static SvgImage? UserPermissions => Get("user-permissions");
        public static SvgImage? AddClient       => Get("add-client");
        public static SvgImage? CategoryManager => Get("category-manager");
        public static SvgImage? MemoEdit        => Get("memo-edit");
        public static SvgImage? Login           => Get("login");
        public static SvgImage? User            => Get("user");

        // Buttons whose caption alone doesn't decide the icon: "<form class>.<button>".
        private static readonly Dictionary<string, string> ByButton = new()
        {
            ["frMemoEdit.btnCancel"] = "close",                       // caption turns to ביטול while editing
            ["DiscountEligibilityChecks.btnAddNewClient"] = "add-client", // caption is just "+"
        };

        // Caption → icon. Captions are compared with the spaces and line breaks
        // squeezed, and without a trailing "..." or ":".
        private static readonly Dictionary<string, string> ByCaption = new()
        {
            ["סגור"] = "close",
            ["ביטול"] = "close",

            ["אישור"] = "ok",
            ["כניסה"] = "login",

            ["שמור"] = "save",
            ["עדכן"] = "save",

            ["הוסף"] = "add",
            ["+ הוסף"] = "add",
            ["חדש"] = "add",

            ["ערוך"] = "edit",

            ["מחק"] = "delete",
            ["מחק שורות שסומנו"] = "delete",
            ["מחק נבחרת"] = "delete",
            ["- הסר"] = "delete",

            ["נקה טופס"] = "clear",

            ["רענן"] = "refresh",
            ["בדוק שוב"] = "refresh",

            ["ייצוא לאקסל"] = "export-excel",
            ["יצוא לאקסל"] = "export-excel",
            ["יצוא קודים לאקסל"] = "export-excel",
            ["יצוא תעריפים לאקסל"] = "export-excel",

            ["קליטה מאקסל"] = "import-excel",
            ["קליטת קודים ותעריפים מאקסל"] = "import-excel",
            ["טען קובץ אקסל"] = "import-excel",

            ["הדפסה"] = "print",
            ["שמור PDF"] = "pdf",

            ["שלח דוח למנהלים"] = "send-mail",
            ["שלח הודעת בדיקה"] = "send-mail",
            ["יבוא הגדרות מתוכנת ניהול גביה"] = "mail-settings",
            ["ייבא מ-MonicipalYBD"] = "mail-settings",

            ["בדוק חיבור"] = "db-connection",

            ["חשב הנחה"] = "calculate-discount",
            ["אישור הנחה"] = "approve-discount",

            // the code's texts (frDiscountsCodes)
            ["מסמכים נדרשים"] = "doc-required",
            ["הסברים"] = "doc-remark",
            ["כללים"] = "doc-rules",
            ["תנאים"] = "doc-conditions",
            ["מקור החוק"] = "doc-law",
            ["ניהול קטגוריות"] = "category-manager",
        };

        private static string? NameFor(Form form, string buttonName, string? text)
        {
            if (ByButton.TryGetValue(form.GetType().Name + "." + buttonName, out var name))
                return name;
            string caption = Regex.Replace(text ?? "", @"\s+", " ").Trim();
            if (caption.EndsWith("...")) caption = caption[..^3].TrimEnd();
            caption = caption.TrimEnd(':').Trim();
            return ByCaption.TryGetValue(caption, out name) ? name : null;
        }

        /// <summary>
        /// Gives every SimpleButton on the form (inside panels and tabs too), and
        /// every item of a screen's own ribbon, its icon. A button that already
        /// has an icon (set in the designer) keeps it.
        /// </summary>
        public static void ApplyToButtons(Form form) => Apply(form, form.Controls);

        private static void Apply(Form form, Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                if (c is SimpleButton btn && btn.ImageOptions.SvgImage == null && btn.ImageOptions.Image == null)
                {
                    var svg = NameFor(form, btn.Name, btn.Text) is string name ? Get(name) : null;
                    if (svg != null)
                    {
                        btn.ImageOptions.SvgImage = svg;
                        btn.ImageOptions.SvgImageSize = new Size(16, 16);
                        btn.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
                    }
                }
                // A screen's own ribbon (not MainForm's, which sets its icons itself).
                if (c is RibbonControl ribbon && form is not RibbonForm)
                {
                    foreach (BarItem item in ribbon.Items)
                    {
                        if (item is not BarButtonItem bi || bi.ImageOptions.SvgImage != null || bi.ImageOptions.Image != null)
                            continue;
                        var svg = NameFor(form, bi.Name, bi.Caption) is string name ? Get(name) : null;
                        if (svg != null) bi.ImageOptions.SvgImage = svg;
                    }
                }
                if (c.HasChildren) Apply(form, c.Controls);
            }
        }
    }
}
