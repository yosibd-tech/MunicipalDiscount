using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

namespace MunicipalDiscount.Classes
{
    /// <summary>
    /// Remembers a grid's columns - widths, order, sorting - from one opening
    /// of the screen to the next. The same behavior as MonicipalYBD's
    /// GridLayoutHelper.Track (user, 2026-11-27: both apps the same way).
    /// Saved per Windows user beside the screen sizes (FormSizeHelper.LayoutDir).
    /// </summary>
    public static class GridLayoutHelper
    {
        private static string GetPath(string layoutName) =>
            Path.Combine(FormSizeHelper.LayoutDir, layoutName + "_grid.xml");

        /// <summary>
        /// One call from the constructor or Load. Restored once, as soon as the
        /// grid has columns (when the screen is shown, or after its data is first
        /// bound), a moment later so the screen's own column setup is done. The
        /// columns the code hides stay hidden and the captions stay the code's, so
        /// an old file never hides a new version's column. Every screen opens
        /// unfiltered: the filter the user left is not brought back. Saved when
        /// the screen closes, unless the grid never got columns.
        /// </summary>
        public static void Track(Form form, GridView view, string layoutName)
        {
            bool restored = false;

            void TryRestore()
            {
                if (restored || view.Columns.Count == 0) return;
                restored = true;
                string path = GetPath(layoutName);
                if (!File.Exists(path)) return;

                var setup = view.Columns.Cast<GridColumn>()
                    .Select(c => (Column: c, c.Visible, c.Caption))
                    .ToList();
                var newItemRow = view.OptionsView.NewItemRowPosition;
                var editable = view.OptionsBehavior.Editable;
                var groupPanel = view.OptionsView.ShowGroupPanel;

                try { view.RestoreLayoutFromXml(path); }
                catch { return; }

                view.OptionsView.NewItemRowPosition = newItemRow;
                view.OptionsBehavior.Editable = editable;
                view.OptionsView.ShowGroupPanel = groupPanel;
                foreach (var (column, visible, caption) in setup)
                {
                    if (!view.Columns.Contains(column)) continue;
                    column.Caption = caption;
                    if (!visible && column.Visible) column.Visible = false;
                }

                view.ActiveFilter.Clear();
                view.ActiveFilterString = "";
                view.ApplyFindFilter(string.Empty);
            }

            void Later()
            {
                if (form.IsHandleCreated && !form.IsDisposed)
                    form.BeginInvoke((Action)TryRestore);
            }

            view.DataSourceChanged += (s, e) => Later();
            form.Shown += (s, e) => Later();
            form.FormClosing += (s, e) =>
            {
                if (view.Columns.Count == 0) return;
                try
                {
                    Directory.CreateDirectory(FormSizeHelper.LayoutDir);
                    view.SaveLayoutToXml(GetPath(layoutName));
                }
                catch { }
            };
        }
    }
}
