namespace MunicipalDiscount
{
    partial class frAppHelp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frAppHelp));
            memoHelp = new DevExpress.XtraEditors.MemoEdit();
            panelButtons = new DevExpress.XtraEditors.PanelControl();
            btnClose = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)memoHelp.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)panelButtons).BeginInit();
            panelButtons.SuspendLayout();
            SuspendLayout();
            // 
            // memoHelp
            // 
            memoHelp.Dock = DockStyle.Fill;
            memoHelp.EditValue = resources.GetString("memoHelp.EditValue");
            memoHelp.Location = new Point(0, 0);
            memoHelp.Name = "memoHelp";
            memoHelp.Properties.Appearance.Font = new Font("Tahoma", 10.5F);
            memoHelp.Properties.Appearance.Options.UseFont = true;
            memoHelp.Properties.ReadOnly = true;
            memoHelp.RightToLeft = RightToLeft.Yes;
            memoHelp.Size = new Size(720, 600);
            memoHelp.TabIndex = 1;
            // 
            // panelButtons
            // 
            panelButtons.Controls.Add(btnClose);
            panelButtons.Dock = DockStyle.Bottom;
            panelButtons.Location = new Point(0, 600);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(720, 46);
            panelButtons.TabIndex = 0;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(12, 9);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(100, 28);
            btnClose.TabIndex = 0;
            btnClose.Text = "סגור";
            btnClose.Click += btnClose_Click;
            // 
            // frAppHelp
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(720, 646);
            Controls.Add(memoHelp);
            Controls.Add(panelButtons);
            MinimizeBox = false;
            MinimumSize = new Size(400, 300);
            Name = "frAppHelp";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "עזרה — הנחות ארנונה";
            ((System.ComponentModel.ISupportInitialize)memoHelp.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)panelButtons).EndInit();
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.MemoEdit memoHelp;
        private DevExpress.XtraEditors.PanelControl panelButtons;
        private DevExpress.XtraEditors.SimpleButton btnClose;
    }
}
