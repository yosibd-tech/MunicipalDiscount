using System.Drawing;
using System.Text.Json;

namespace MunicipalDiscount.Classes
{
    /// <summary>
    /// Remembers a screen's size from one opening to the next - the same
    /// behavior as MonicipalYBD's FormSizeHelper (user, 2026-11-27: both apps
    /// the same way). One call per screen, from the constructor or from Load.
    ///
    /// - The size the user left is restored; a maximized top-level window
    ///   comes back maximized.
    /// - A window inside MainForm (MDI child) is never maximized: MainForm's
    ///   ribbon does not merge (MdiMergeStyle = Never), so a maximized child
    ///   would lose its title bar and with it the close button. A maximize is
    ///   turned into "fill MainForm's work area".
    /// - Centered once its size is final: a child in MainForm's work area,
    ///   any other window on its screen.
    ///
    /// Saved per Windows user in %LocalAppData%\MunicipalDiscount, so an app
    /// update leaves it alone.
    /// </summary>
    public static class FormSizeHelper
    {
        public static readonly string LayoutDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "MunicipalDiscount");

        private static string GetPath(Form form) =>
            Path.Combine(LayoutDir, $"{form.Name}_size.json");

        public static void Register(Form form)
        {
            // Called from a constructor the form is not yet a child of MainForm
            // (MdiParent is set after "new"), so the work waits for Load.
            if (!form.IsHandleCreated)
            {
                form.Load += (s, e) => RegisterLoaded(form);
                return;
            }
            RegisterLoaded(form);
        }

        private static void RegisterLoaded(Form form)
        {
            if (form.IsMdiChild)
            {
                form.MaximizeBox = false;
                form.Resize += (s, e) =>
                {
                    if (form.WindowState != FormWindowState.Maximized) return;
                    form.WindowState = FormWindowState.Normal;
                    var area = MdiArea(form);
                    if (area != null)
                        form.Bounds = new Rectangle(Point.Empty, area.ClientSize);
                };
            }

            Restore(form);

            // Restoring once is not enough: after Load the form is still re-scaled
            // from its designer size (AutoScaleMode.Font and the theme's font),
            // which throws the restored size away. Applied again once on screen.
            form.Shown += (s, e) =>
            {
                Restore(form);
                Center(form);
            };

            form.FormClosing += (s, e) => Save(form);
        }

        private static MdiClient? MdiArea(Form form) =>
            form.MdiParent?.Controls.OfType<MdiClient>().FirstOrDefault();

        private static void Center(Form form)
        {
            if (form.WindowState != FormWindowState.Normal) return;

            if (form.IsMdiChild)
            {
                var client = MdiArea(form);
                if (client == null) return;
                form.Location = new Point(
                    Math.Max(0, (client.ClientSize.Width - form.Width) / 2),
                    Math.Max(0, (client.ClientSize.Height - form.Height) / 2));
                return;
            }

            Rectangle screen = Screen.FromControl(form.Owner ?? form).WorkingArea;
            form.Location = new Point(
                screen.Left + Math.Max(0, (screen.Width - form.Width) / 2),
                screen.Top + Math.Max(0, (screen.Height - form.Height) / 2));
        }

        private static void Save(Form form)
        {
            try
            {
                bool maximized = form.WindowState == FormWindowState.Maximized;

                // A maximized form's Size is the screen's; RestoreBounds holds the
                // size the user chose.
                Size size = form.WindowState == FormWindowState.Normal
                    ? form.Size
                    : form.RestoreBounds.Size;

                Directory.CreateDirectory(LayoutDir);
                var data = new { Width = size.Width, Height = size.Height, Maximized = maximized };
                File.WriteAllText(GetPath(form), JsonSerializer.Serialize(data));
            }
            catch { }
        }

        private static void Restore(Form form)
        {
            try
            {
                string path = GetPath(form);
                if (!File.Exists(path)) return;
                using var doc = JsonDocument.Parse(File.ReadAllText(path));
                int w = doc.RootElement.GetProperty("Width").GetInt32();
                int h = doc.RootElement.GetProperty("Height").GetInt32();

                // A child must fit MainForm's work area.
                Size? area = form.IsMdiChild ? MdiArea(form)?.ClientSize : null;
                if (area.HasValue)
                {
                    w = Math.Min(w, area.Value.Width);
                    h = Math.Min(h, area.Value.Height);
                }
                if (w >= form.MinimumSize.Width && h >= form.MinimumSize.Height)
                    form.Size = new Size(w, h);

                if (!form.IsMdiChild
                    && doc.RootElement.TryGetProperty("Maximized", out var m) && m.GetBoolean())
                    form.WindowState = FormWindowState.Maximized;
            }
            catch { }
        }
    }
}
