using System.Drawing;
using System.Drawing.Drawing2D;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraBars.ViewInfo;

namespace MunicipalDiscount.Classes
{
    /// <summary>
    /// מצייר את כפתורי הסרגל כבולטים — מלבן עם הצללה ועומק — כדי שיובחנו
    /// מהתוויות ומשדות השנה שלידם.
    ///
    /// The skin draws a ribbon button flat until the mouse is over it, so a
    /// text-only button next to a year field ("משנה:", "בחר שנה") read as one
    /// more caption. DevExpress has no "3D" style for ribbon items; the
    /// supported way is RibbonControl.CustomDrawItem: paint the background
    /// here, then let the skin draw the glyph and the text as usual.
    ///
    /// Only buttons on the ribbon itself: edits, labels and the items inside a
    /// drop-down menu keep the skin's own look.
    /// </summary>
    public static class RaisedRibbonButtons
    {
        // פלטה בהירה וקבועה — העור WXI בהיר, והכפתור צריך להיראות זהה בכל מסך
        private static readonly Color FaceTop      = Color.FromArgb(255, 255, 255);
        private static readonly Color FaceBottom   = Color.FromArgb(214, 224, 240);
        private static readonly Color HotTop       = Color.FromArgb(240, 246, 255);
        private static readonly Color HotBottom    = Color.FromArgb(190, 210, 242);
        private static readonly Color PressedTop   = Color.FromArgb(184, 201, 230);
        private static readonly Color PressedBottom = Color.FromArgb(228, 235, 247);
        private static readonly Color Border       = Color.FromArgb(138, 156, 186);
        private static readonly Color Shadow       = Color.FromArgb(96, 112, 140);
        private static readonly Color Highlight    = Color.White;

        public static void Attach(RibbonControl ribbon) => ribbon.CustomDrawItem += OnCustomDrawItem;

        private static void OnCustomDrawItem(object sender, BarItemCustomDrawEventArgs e)
        {
            // RibbonItemInfo is null for links inside a popup menu
            if (e.RibbonItemInfo == null) return;

            BarItem? item = (e.RibbonItemInfo.Item as BarItemLink)?.Item ?? e.LinkInfo?.Link?.Item;
            if (item is not (BarBaseButtonItem or BarSubItem)) return;
            if ((e.State & BarLinkState.Disabled) != 0) return;

            bool pressed = (e.State & (BarLinkState.Pressed | BarLinkState.DropDownPressed)) != 0;
            bool hot = (e.State & (BarLinkState.Highlighted | BarLinkState.DropDownHighlighted)) != 0;

            // The box hugs the caption and the icon, not the whole slot: a large
            // item without an icon gets the full height of the group, and a box
            // that size reads as a panel rather than a button.
            Rectangle r = e.TextBounds;
            if (!e.GlyphBounds.IsEmpty)
                r = r.IsEmpty ? e.GlyphBounds : Rectangle.Union(r, e.GlyphBounds);
            if (r.IsEmpty)
                r = e.Bounds;
            r.Inflate(6, 4);
            Rectangle slot = e.Bounds;
            slot.Inflate(-1, -1);
            r = Rectangle.Intersect(r, slot);
            if (r.Width < 4 || r.Height < 4) return;

            Color top = pressed ? PressedTop : hot ? HotTop : FaceTop;
            Color bottom = pressed ? PressedBottom : hot ? HotBottom : FaceBottom;

            using (var face = new LinearGradientBrush(r, top, bottom, LinearGradientMode.Vertical))
                e.Cache.FillRectangle(face, r);

            // הבליטה: קו בהיר למעלה ומימין-שמאל, צל למטה — הפוך כשהכפתור לחוץ
            Color lightEdge = pressed ? Shadow : Highlight;
            Color darkEdge = pressed ? Highlight : Shadow;
            int left = r.Left, right = r.Right - 1, topY = r.Top, bottomY = r.Bottom - 1;

            using (var light = new Pen(lightEdge))
            {
                e.Cache.DrawLine(light, new Point(left + 1, topY + 1), new Point(right - 1, topY + 1));
                e.Cache.DrawLine(light, new Point(left + 1, topY + 1), new Point(left + 1, bottomY - 1));
            }
            using (var dark = new Pen(darkEdge))
            {
                e.Cache.DrawLine(dark, new Point(left + 1, bottomY - 1), new Point(right - 1, bottomY - 1));
                e.Cache.DrawLine(dark, new Point(right - 1, topY + 1), new Point(right - 1, bottomY - 1));
            }
            using (var border = new Pen(Border))
                e.Cache.DrawRectangle(border, new Rectangle(left, topY, right - left, bottomY - topY));

            e.DrawGlyph();
            e.DrawText();
            if (e.ShouldDrawDropDown) e.DrawArrow();
            e.Handled = true;
        }
    }
}
