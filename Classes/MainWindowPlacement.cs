using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace MunicipalDiscount.Classes
{
    /// <summary>
    /// The main window opens the way the user left it — position, size, and
    /// whether it was maximized — instead of always maximized (user,
    /// 2026-11-21). Kept per Windows user in
    /// %LocalAppData%\MunicipalDiscount\MainForm.window.json; the first run (no
    /// file) keeps the designer's Maximized. Same class in MonicipalYBD.
    /// </summary>
    public static class MainWindowPlacement
    {
        private record Placement(int X, int Y, int Width, int Height, bool Maximized);

        public static void Register(Form form, string appFolder)
        {
            string path = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                appFolder, form.Name + ".window.json");

            Placement? saved = Read(path);
            if (saved != null)
            {
                // Before the window is shown, so it opens in place without a jump.
                // Load again: the form's font scaling after the constructor can
                // still change the size.
                Apply(form, saved);
                form.Load += (s, e) => Apply(form, saved);
            }

            form.FormClosing += (s, e) => Save(form, path);
        }

        private static void Apply(Form form, Placement p)
        {
            var bounds = new Rectangle(p.X, p.Y, p.Width, p.Height);

            // A screen that was unplugged since: back to the main screen.
            if (!Screen.AllScreens.Any(sc => sc.WorkingArea.IntersectsWith(bounds)))
            {
                Rectangle area = Screen.PrimaryScreen!.WorkingArea;
                bounds = new Rectangle(area.Left + 20, area.Top + 20,
                    Math.Min(p.Width, area.Width - 40), Math.Min(p.Height, area.Height - 40));
            }

            form.StartPosition = FormStartPosition.Manual;
            form.WindowState = FormWindowState.Normal;
            form.Bounds = bounds;
            if (p.Maximized) form.WindowState = FormWindowState.Maximized;
        }

        private static Placement? Read(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                var p = JsonSerializer.Deserialize<Placement>(File.ReadAllText(path));
                return p is { Width: >= 400, Height: >= 300 } ? p : null;
            }
            catch { return null; }
        }

        private static void Save(Form form, string path)
        {
            try
            {
                // Maximized or minimized: RestoreBounds is the size the user chose.
                Rectangle b = form.WindowState == FormWindowState.Normal ? form.Bounds : form.RestoreBounds;
                var p = new Placement(b.X, b.Y, b.Width, b.Height,
                    form.WindowState == FormWindowState.Maximized);
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.WriteAllText(path, JsonSerializer.Serialize(p));
            }
            catch { }
        }
    }
}
