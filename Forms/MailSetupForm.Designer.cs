using DevExpress.XtraEditors;
using System.Drawing;
using System.Windows.Forms;

namespace MunicipalDiscount
{
    partial class MailSetupForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DevExpress.Utils.SuperToolTip superToolTip1 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem1 = new DevExpress.Utils.ToolTipTitleItem();
            DevExpress.Utils.ToolTipItem toolTipItem1 = new DevExpress.Utils.ToolTipItem();
            DevExpress.Utils.SuperToolTip superToolTip2 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem2 = new DevExpress.Utils.ToolTipTitleItem();
            DevExpress.Utils.ToolTipItem toolTipItem2 = new DevExpress.Utils.ToolTipItem();
            DevExpress.Utils.SuperToolTip superToolTip3 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem3 = new DevExpress.Utils.ToolTipTitleItem();
            DevExpress.Utils.ToolTipItem toolTipItem3 = new DevExpress.Utils.ToolTipItem();
            DevExpress.Utils.SuperToolTip superToolTip4 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem4 = new DevExpress.Utils.ToolTipTitleItem();
            DevExpress.Utils.ToolTipItem toolTipItem4 = new DevExpress.Utils.ToolTipItem();
            ribbonControl = new DevExpress.XtraBars.Ribbon.RibbonControl();
            btnSave = new DevExpress.XtraBars.BarButtonItem();
            btnImport = new DevExpress.XtraBars.BarButtonItem();
            btnTest = new DevExpress.XtraBars.BarButtonItem();
            btnClose = new DevExpress.XtraBars.BarButtonItem();
            ribbonPageMain = new DevExpress.XtraBars.Ribbon.RibbonPage();
            rpgSettings = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            rpgTest = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            rpgScreen = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grpMethod = new GroupControl();
            radioMethod = new RadioGroup();
            grpServer = new GroupControl();
            lblPasswordNote = new LabelControl();
            txtPassword = new ButtonEdit();
            lblPassword = new LabelControl();
            lblUserNote = new LabelControl();
            txtUser = new TextEdit();
            lblUser = new LabelControl();
            txtFrom = new TextEdit();
            lblFrom = new LabelControl();
            chkSsl = new CheckEdit();
            spinPort = new SpinEdit();
            lblPort = new LabelControl();
            txtHost = new TextEdit();
            lblHost = new LabelControl();
            grpTest = new GroupControl();
            txtTestTo = new TextEdit();
            lblTestTo = new LabelControl();
            memStatus = new MemoEdit();
            ((System.ComponentModel.ISupportInitialize)ribbonControl).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpMethod).BeginInit();
            grpMethod.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)radioMethod.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpServer).BeginInit();
            grpServer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtPassword.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtUser.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtFrom.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chkSsl.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spinPort.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtHost.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpTest).BeginInit();
            grpTest.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtTestTo.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memStatus.Properties).BeginInit();
            SuspendLayout();
            // 
            // ribbonControl
            // 
            ribbonControl.AllowMinimizeRibbon = false;
            ribbonControl.ExpandCollapseItem.Id = 0;
            ribbonControl.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbonControl.ExpandCollapseItem, btnSave, btnImport, btnTest, btnClose });
            ribbonControl.Location = new Point(0, 0);
            ribbonControl.MaxItemId = 5;
            ribbonControl.Name = "ribbonControl";
            ribbonControl.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPageMain });
            ribbonControl.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonControlStyle.Office2019;
            ribbonControl.RightToLeft = RightToLeft.Yes;
            ribbonControl.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
            ribbonControl.ShowDisplayOptionsMenuButton = DevExpress.Utils.DefaultBoolean.False;
            ribbonControl.ShowExpandCollapseButton = DevExpress.Utils.DefaultBoolean.False;
            ribbonControl.ShowPageHeadersMode = DevExpress.XtraBars.Ribbon.ShowPageHeadersMode.Hide;
            ribbonControl.ShowQatLocationSelector = false;
            ribbonControl.ShowToolbarCustomizeItem = false;
            ribbonControl.Size = new Size(620, 122);
            ribbonControl.Toolbar.ShowCustomizeItem = false;
            ribbonControl.ToolbarLocation = DevExpress.XtraBars.Ribbon.RibbonQuickAccessToolbarLocation.Hidden;
            // 
            // btnSave
            // 
            btnSave.Caption = "שמור";
            btnSave.Id = 1;
            btnSave.Name = "btnSave";
            toolTipTitleItem1.Text = "שמור";
            toolTipItem1.Text = "שמירת הגדרות הדואר.";
            superToolTip1.Items.Add(toolTipTitleItem1);
            superToolTip1.Items.Add(toolTipItem1);
            btnSave.SuperTip = superToolTip1;
            btnSave.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnSave.ItemClick += btnSave_Click;
            // 
            // btnImport
            // 
            btnImport.Caption = "יבוא הגדרות מתוכנת ניהול גביה\r\n";
            btnImport.Id = 2;
            btnImport.Name = "btnImport";
            toolTipTitleItem2.Text = "יבוא הגדרות מתוכנת ניהול גביה";
            toolTipItem2.Text = "מילוי השדות בהגדרות הדואר שכבר עובדות בתוכנת ניהול הגביה. אחר כך בודקים ולוחצים שמור.";
            superToolTip2.Items.Add(toolTipTitleItem2);
            superToolTip2.Items.Add(toolTipItem2);
            btnImport.SuperTip = superToolTip2;
            btnImport.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnImport.ItemClick += btnImport_Click;
            // 
            // btnTest
            // 
            btnTest.Caption = "שלח הודעת בדיקה";
            btnTest.Id = 3;
            btnTest.Name = "btnTest";
            toolTipTitleItem3.Text = "שלח הודעת בדיקה";
            toolTipItem3.Text = "שליחת הודעת בדיקה לכתובת שבשדה, עם ההגדרות שעל המסך.";
            superToolTip3.Items.Add(toolTipTitleItem3);
            superToolTip3.Items.Add(toolTipItem3);
            btnTest.SuperTip = superToolTip3;
            btnTest.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnTest.ItemClick += btnTest_Click;
            // 
            // btnClose
            // 
            btnClose.Caption = "סגור";
            btnClose.Id = 4;
            btnClose.Name = "btnClose";
            toolTipTitleItem4.Text = "סגור";
            toolTipItem4.Text = "סגירת המסך.";
            superToolTip4.Items.Add(toolTipTitleItem4);
            superToolTip4.Items.Add(toolTipItem4);
            btnClose.SuperTip = superToolTip4;
            btnClose.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnClose.ItemClick += btnClose_Click;
            // 
            // ribbonPageMain
            // 
            ribbonPageMain.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { rpgSettings, rpgTest, rpgScreen });
            ribbonPageMain.Name = "ribbonPageMain";
            ribbonPageMain.Text = "פעולות";
            // 
            // rpgSettings
            // 
            rpgSettings.AllowTextClipping = false;
            rpgSettings.CaptionButtonVisible = DevExpress.Utils.DefaultBoolean.False;
            rpgSettings.ItemLinks.Add(btnSave);
            rpgSettings.ItemLinks.Add(btnImport, true);
            rpgSettings.Name = "rpgSettings";
            // 
            // rpgTest
            // 
            rpgTest.AllowTextClipping = false;
            rpgTest.CaptionButtonVisible = DevExpress.Utils.DefaultBoolean.False;
            rpgTest.ItemLinks.Add(btnTest);
            rpgTest.Name = "rpgTest";
            // 
            // rpgScreen
            // 
            rpgScreen.AllowTextClipping = false;
            rpgScreen.CaptionButtonVisible = DevExpress.Utils.DefaultBoolean.False;
            rpgScreen.ItemLinks.Add(btnClose);
            rpgScreen.Name = "rpgScreen";
            // 
            // grpMethod
            // 
            grpMethod.Controls.Add(radioMethod);
            grpMethod.Dock = DockStyle.Top;
            grpMethod.Location = new Point(0, 122);
            grpMethod.Name = "grpMethod";
            grpMethod.RightToLeft = RightToLeft.Yes;
            grpMethod.Size = new Size(620, 76);
            grpMethod.TabIndex = 0;
            grpMethod.Text = "דרך השליחה";
            // 
            // radioMethod
            // 
            radioMethod.Anchor = AnchorStyles.Top;
            radioMethod.EditValue = "smtp";
            radioMethod.Location = new Point(14, 28);
            radioMethod.Name = "radioMethod";
            radioMethod.Properties.Appearance.BackColor = Color.Transparent;
            radioMethod.Properties.Appearance.Options.UseBackColor = true;
            radioMethod.Properties.Columns = 2;
            radioMethod.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] { new DevExpress.XtraEditors.Controls.RadioGroupItem("smtp", "שרת SMTP"), new DevExpress.XtraEditors.Controls.RadioGroupItem("outlook", "Outlook המותקן במחשב") });
            radioMethod.RightToLeft = RightToLeft.Yes;
            radioMethod.Size = new Size(590, 36);
            radioMethod.TabIndex = 0;
            radioMethod.SelectedIndexChanged += radioMethod_SelectedIndexChanged;
            // 
            // grpServer
            // 
            grpServer.Controls.Add(lblPasswordNote);
            grpServer.Controls.Add(txtPassword);
            grpServer.Controls.Add(lblPassword);
            grpServer.Controls.Add(lblUserNote);
            grpServer.Controls.Add(txtUser);
            grpServer.Controls.Add(lblUser);
            grpServer.Controls.Add(txtFrom);
            grpServer.Controls.Add(lblFrom);
            grpServer.Controls.Add(chkSsl);
            grpServer.Controls.Add(spinPort);
            grpServer.Controls.Add(lblPort);
            grpServer.Controls.Add(txtHost);
            grpServer.Controls.Add(lblHost);
            grpServer.Dock = DockStyle.Top;
            grpServer.Location = new Point(0, 198);
            grpServer.Name = "grpServer";
            grpServer.RightToLeft = RightToLeft.Yes;
            grpServer.Size = new Size(620, 272);
            grpServer.TabIndex = 1;
            grpServer.Text = "שרת הדואר היוצא";
            // 
            // lblPasswordNote
            // 
            lblPasswordNote.Anchor = AnchorStyles.Top;
            lblPasswordNote.Appearance.ForeColor = Color.FromArgb(110, 110, 110);
            lblPasswordNote.Appearance.Options.UseForeColor = true;
            lblPasswordNote.Location = new Point(150, 240);
            lblPasswordNote.Name = "lblPasswordNote";
            lblPasswordNote.Size = new Size(362, 16);
            lblPasswordNote.TabIndex = 12;
            lblPasswordNote.Text = "הסיסמה נשמרת מוצפנת, וניתנת לפענוח במחשב הזה בלבד.";
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Top;
            txtPassword.Location = new Point(150, 213);
            txtPassword.Name = "txtPassword";
            txtPassword.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph) });
            txtPassword.Properties.UseSystemPasswordChar = true;
            txtPassword.Properties.ButtonClick += txtPassword_ButtonClick;
            txtPassword.Size = new Size(330, 22);
            txtPassword.TabIndex = 11;
            // 
            // lblPassword
            // 
            lblPassword.Anchor = AnchorStyles.Top;
            lblPassword.Location = new Point(490, 216);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(47, 16);
            lblPassword.TabIndex = 10;
            lblPassword.Text = "סיסמה:";
            // 
            // lblUserNote
            // 
            lblUserNote.Anchor = AnchorStyles.Top;
            lblUserNote.Appearance.ForeColor = Color.FromArgb(110, 110, 110);
            lblUserNote.Appearance.Options.UseForeColor = true;
            lblUserNote.Location = new Point(150, 192);
            lblUserNote.Name = "lblUserNote";
            lblUserNote.Size = new Size(414, 16);
            lblUserNote.TabIndex = 9;
            lblUserNote.Text = "כתובת דואר מלאה, לא שם המשתמש בתוכנה. ריק — כתובת השולח.";
            // 
            // txtUser
            // 
            txtUser.Anchor = AnchorStyles.Top;
            txtUser.Location = new Point(150, 165);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(330, 22);
            txtUser.TabIndex = 8;
            // 
            // lblUser
            // 
            lblUser.Anchor = AnchorStyles.Top;
            lblUser.Location = new Point(490, 168);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(121, 16);
            lblUser.TabIndex = 7;
            lblUser.Text = "שם משתמש בשרת:";
            // 
            // txtFrom
            // 
            txtFrom.Anchor = AnchorStyles.Top;
            txtFrom.Location = new Point(150, 133);
            txtFrom.Name = "txtFrom";
            txtFrom.Size = new Size(330, 22);
            txtFrom.TabIndex = 6;
            // 
            // lblFrom
            // 
            lblFrom.Anchor = AnchorStyles.Top;
            lblFrom.Location = new Point(490, 136);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(82, 16);
            lblFrom.TabIndex = 5;
            lblFrom.Text = "כתובת שולח:";
            // 
            // chkSsl
            // 
            chkSsl.Anchor = AnchorStyles.Top;
            chkSsl.EditValue = true;
            chkSsl.Location = new Point(150, 101);
            chkSsl.Name = "chkSsl";
            chkSsl.Properties.Caption = "שימוש ב-SSL/TLS";
            chkSsl.RightToLeft = RightToLeft.Yes;
            chkSsl.Size = new Size(330, 24);
            chkSsl.TabIndex = 4;
            // 
            // spinPort
            // 
            spinPort.Anchor = AnchorStyles.Top;
            spinPort.EditValue = new decimal(new int[] { 587, 0, 0, 0 });
            spinPort.Location = new Point(380, 69);
            spinPort.Name = "spinPort";
            spinPort.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spinPort.Properties.IsFloatValue = false;
            spinPort.Properties.MaskSettings.Set("mask", "N00");
            spinPort.Properties.MaxValue = new decimal(new int[] { 65535, 0, 0, 0 });
            spinPort.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
            spinPort.Size = new Size(100, 24);
            spinPort.TabIndex = 3;
            // 
            // lblPort
            // 
            lblPort.Anchor = AnchorStyles.Top;
            lblPort.Location = new Point(490, 72);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(35, 16);
            lblPort.TabIndex = 2;
            lblPort.Text = "פורט:";
            // 
            // txtHost
            // 
            txtHost.Anchor = AnchorStyles.Top;
            txtHost.Location = new Point(150, 37);
            txtHost.Name = "txtHost";
            txtHost.Size = new Size(330, 22);
            txtHost.TabIndex = 1;
            // 
            // lblHost
            // 
            lblHost.Anchor = AnchorStyles.Top;
            lblHost.Location = new Point(490, 40);
            lblHost.Name = "lblHost";
            lblHost.Size = new Size(71, 16);
            lblHost.TabIndex = 0;
            lblHost.Text = "שרת SMTP:";
            // 
            // grpTest
            // 
            grpTest.Controls.Add(txtTestTo);
            grpTest.Controls.Add(lblTestTo);
            grpTest.Dock = DockStyle.Top;
            grpTest.Location = new Point(0, 470);
            grpTest.Name = "grpTest";
            grpTest.RightToLeft = RightToLeft.Yes;
            grpTest.Size = new Size(620, 72);
            grpTest.TabIndex = 2;
            grpTest.Text = "בדיקה";
            // 
            // txtTestTo
            // 
            txtTestTo.Anchor = AnchorStyles.Top;
            txtTestTo.Location = new Point(150, 33);
            txtTestTo.Name = "txtTestTo";
            txtTestTo.Size = new Size(330, 22);
            txtTestTo.TabIndex = 1;
            // 
            // lblTestTo
            // 
            lblTestTo.Anchor = AnchorStyles.Top;
            lblTestTo.Location = new Point(490, 36);
            lblTestTo.Name = "lblTestTo";
            lblTestTo.Size = new Size(110, 16);
            lblTestTo.TabIndex = 0;
            lblTestTo.Text = "לשלוח בדיקה אל:";
            // 
            // memStatus
            // 
            memStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            memStatus.Location = new Point(14, 532);
            memStatus.Name = "memStatus";
            memStatus.Properties.Appearance.BackColor = Color.Transparent;
            memStatus.Properties.Appearance.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            memStatus.Properties.Appearance.Options.UseBackColor = true;
            memStatus.Properties.Appearance.Options.UseFont = true;
            memStatus.Properties.Appearance.Options.UseForeColor = true;
            memStatus.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            memStatus.Properties.ReadOnly = true;
            memStatus.Size = new Size(590, 60);
            memStatus.TabIndex = 3;
            // 
            // MailSetupForm
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(620, 600);
            Controls.Add(memStatus);
            Controls.Add(grpTest);
            Controls.Add(grpServer);
            Controls.Add(grpMethod);
            Controls.Add(ribbonControl);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MailSetupForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "הגדרות דואר יוצא";
            Load += MailSetupForm_Load;
            ((System.ComponentModel.ISupportInitialize)ribbonControl).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpMethod).EndInit();
            grpMethod.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)radioMethod.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpServer).EndInit();
            grpServer.ResumeLayout(false);
            grpServer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtPassword.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtUser.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtFrom.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)chkSsl.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spinPort.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtHost.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpTest).EndInit();
            grpTest.ResumeLayout(false);
            grpTest.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtTestTo.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)memStatus.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPageMain;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgSettings;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgTest;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgScreen;
        private DevExpress.XtraBars.BarButtonItem btnSave;
        private DevExpress.XtraBars.BarButtonItem btnImport;
        private DevExpress.XtraBars.BarButtonItem btnTest;
        private DevExpress.XtraBars.BarButtonItem btnClose;
        private GroupControl grpMethod;
        private RadioGroup radioMethod;
        private GroupControl grpServer;
        private LabelControl lblHost;
        private TextEdit txtHost;
        private LabelControl lblPort;
        private SpinEdit spinPort;
        private CheckEdit chkSsl;
        private LabelControl lblFrom;
        private TextEdit txtFrom;
        private LabelControl lblUser;
        private TextEdit txtUser;
        private LabelControl lblUserNote;
        private LabelControl lblPassword;
        private ButtonEdit txtPassword;
        private LabelControl lblPasswordNote;
        private GroupControl grpTest;
        private LabelControl lblTestTo;
        private TextEdit txtTestTo;
        private MemoEdit memStatus;
    }
}
