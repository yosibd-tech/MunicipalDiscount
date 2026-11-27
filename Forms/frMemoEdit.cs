using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using MunicipalDiscount.Classes;

namespace MunicipalDiscount
{
    public partial class frMemoEdit : XtraForm
    {
        public string EditedText => memoEdit.Text;

        public frMemoEdit(string title, string currentText)
        {
            InitializeComponent();

            this.Text = title;
            memoEdit.Text = currentText;

            // הטופס נפתח לקריאה בלבד (ReadOnly בדיזיינר). הטקסט נצפה לרוב ולא
            // נערך, והוא נשמר לבסיס הנתונים מיד עם אישור — ולכן עריכה מחייבת
            // בחירה מפורשת. ReadOnly ולא Enabled=false: כך אפשר עדיין לגלול,
            // לסמן ולהעתיק. "אישור" כבוי עד שנכנסים לעריכה — אין מה לאשר, וכך
            // גם נמנע עדכון מיותר של הטבלה בכל פתיחה של הטופס.

            this.IconOptions.SvgImage = MunicipalDiscount.Classes.AppIcons.MemoEdit;
            this.IconOptions.SvgImageSize = new System.Drawing.Size(32, 32);
            this.IconOptions.ShowIcon = true;

            ThemeHelper.ApplyTheme(this);
            FormSizeHelper.Register(this);
        }

        private void btnEdit_Click(object sender, EventArgs e) => EnterEditMode();

        // לחיצה כפולה על הטקסט היא דרך מקוצרת לעריכה
        private void memoEdit_DoubleClick(object sender, EventArgs e) => EnterEditMode();

        /// <summary>
        /// מעבר ממצב צפייה למצב עריכה: רק אז אפשר לשנות את הטקסט ולאשר.
        /// </summary>
        private void EnterEditMode()
        {
            if (!memoEdit.Properties.ReadOnly) return;

            memoEdit.Properties.ReadOnly = false;
            btnEdit.Enabled = false;
            btnOk.Enabled = true;
            btnCancel.Text = "ביטול";
            memoEdit.Focus();
            memoEdit.SelectionStart = memoEdit.Text.Length;
        }
    }
}
