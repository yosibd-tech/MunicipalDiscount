using System;
using System.Drawing;
using DevExpress.XtraEditors;
using MunicipalDiscount.Classes;

namespace MunicipalDiscount
{
    /// <summary>
    /// עזרה כללית: מה התוכנה עושה, סדר הקליטה בכל שנה והערות חשובות.
    /// הטקסט כולו בדיזיינר (memoHelp.Text) ונערך שם — אין כאן טקסט.
    /// </summary>
    public partial class frAppHelp : XtraForm
    {
        public frAppHelp()
        {
            InitializeComponent();

            // ThemeHelper.ApplyTheme is deliberately not called: it resets the
            // fonts of text boxes, and the help text's larger font is the point.
            AppIcons.ApplyToButtons(this);
            FormSizeHelper.Register(this);

            IconOptions.SvgImage = AppIcons.Get("help");
            IconOptions.SvgImageSize = new Size(32, 32);
            IconOptions.ShowIcon = true;
        }

        private void btnClose_Click(object sender, EventArgs e) => Close();
    }
}
