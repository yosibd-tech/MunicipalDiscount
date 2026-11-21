namespace MunicipalDiscount
{
    partial class LoginForm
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
            lblTitle = new DevExpress.XtraEditors.LabelControl();
            lblUsername = new DevExpress.XtraEditors.LabelControl();
            txtUsername = new DevExpress.XtraEditors.TextEdit();
            lblPassword = new DevExpress.XtraEditors.LabelControl();
            txtPassword = new DevExpress.XtraEditors.TextEdit();
            btnLogin = new DevExpress.XtraEditors.SimpleButton();
            btnCancel = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtUsername.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtPassword.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Appearance.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Appearance.ForeColor = Color.FromArgb(42, 82, 152);
            lblTitle.Appearance.Options.UseFont = true;
            lblTitle.Appearance.Options.UseForeColor = true;
            lblTitle.Appearance.Options.UseTextOptions = true;
            lblTitle.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            lblTitle.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblTitle.Location = new Point(16, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(330, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ניהול הנחות - כניסה למערכת";
            // 
            // lblUsername
            // 
            lblUsername.Appearance.Font = new Font("Tahoma", 10F);
            lblUsername.Appearance.Options.UseFont = true;
            lblUsername.Location = new Point(16, 60);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(98, 21);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "שם משתמש:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(126, 58);
            txtUsername.Name = "txtUsername";
            txtUsername.Properties.Appearance.Font = new Font("Tahoma", 10F);
            txtUsername.Properties.Appearance.Options.UseFont = true;
            txtUsername.Size = new Size(220, 28);
            txtUsername.TabIndex = 2;
            // 
            // lblPassword
            // 
            lblPassword.Appearance.Font = new Font("Tahoma", 10F);
            lblPassword.Appearance.Options.UseFont = true;
            lblPassword.Location = new Point(16, 100);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(56, 21);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "סיסמה:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(126, 98);
            txtPassword.Name = "txtPassword";
            txtPassword.Properties.Appearance.Font = new Font("Tahoma", 10F);
            txtPassword.Properties.Appearance.Options.UseFont = true;
            txtPassword.Properties.PasswordChar = '*';
            txtPassword.Size = new Size(220, 28);
            txtPassword.TabIndex = 4;
            // 
            // btnLogin
            // 
            btnLogin.Appearance.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnLogin.Appearance.Options.UseFont = true;
            btnLogin.Location = new Point(246, 150);
            btnLogin.Name = "btnLogin";
            toolTipTitleItem1.Text = "כניסה";
            toolTipItem1.Text = "כניסה לתוכנה עם שם המשתמש והסיסמה.";
            superToolTip1.Items.Add(toolTipTitleItem1);
            superToolTip1.Items.Add(toolTipItem1);
            btnLogin.SuperTip = superToolTip1;
            btnLogin.Size = new Size(100, 35);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "כניסה";
            btnLogin.Click += BtnLogin_Click;
            // 
            // btnCancel
            // 
            btnCancel.Appearance.Font = new Font("Tahoma", 10F);
            btnCancel.Appearance.Options.UseFont = true;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(126, 150);
            btnCancel.Name = "btnCancel";
            toolTipTitleItem2.Text = "ביטול";
            toolTipItem2.Text = "יציאה מהתוכנה בלי להיכנס.";
            superToolTip2.Items.Add(toolTipTitleItem2);
            superToolTip2.Items.Add(toolTipItem2);
            btnCancel.SuperTip = superToolTip2;
            btnCancel.Size = new Size(100, 35);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "ביטול";
            // 
            // LoginForm
            // 
            AcceptButton = btnLogin;
            CancelButton = btnCancel;
            ClientSize = new Size(376, 211);
            Controls.Add(lblTitle);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(btnLogin);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "כניסה למערכת";
            ((System.ComponentModel.ISupportInitialize)txtUsername.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtPassword.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblTitle;
        private DevExpress.XtraEditors.LabelControl lblUsername;
        private DevExpress.XtraEditors.TextEdit txtUsername;
        private DevExpress.XtraEditors.LabelControl lblPassword;
        private DevExpress.XtraEditors.TextEdit txtPassword;
        private DevExpress.XtraEditors.SimpleButton btnLogin;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
    }
}
