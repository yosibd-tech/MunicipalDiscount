namespace MunicipalDiscount
{
    partial class frLicense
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
            lblStatus = new DevExpress.XtraEditors.LabelControl();
            tlpDetails = new System.Windows.Forms.TableLayoutPanel();
            lblMunicipality = new DevExpress.XtraEditors.LabelControl();
            txtMunicipality = new DevExpress.XtraEditors.TextEdit();
            lblExpiry = new DevExpress.XtraEditors.LabelControl();
            txtExpiry = new DevExpress.XtraEditors.TextEdit();
            lblFingerprint = new DevExpress.XtraEditors.LabelControl();
            txtFingerprint = new DevExpress.XtraEditors.TextEdit();
            lblContact = new DevExpress.XtraEditors.LabelControl();
            panelButtons = new DevExpress.XtraEditors.PanelControl();
            btnCopyFingerprint = new DevExpress.XtraEditors.SimpleButton();
            btnLoadLicense = new DevExpress.XtraEditors.SimpleButton();
            btnClose = new DevExpress.XtraEditors.SimpleButton();
            openFileDialogLicense = new System.Windows.Forms.OpenFileDialog();
            tlpDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtMunicipality.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtExpiry.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtFingerprint.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)panelButtons).BeginInit();
            panelButtons.SuspendLayout();
            SuspendLayout();
            //
            // lblStatus
            //
            lblStatus.Appearance.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            lblStatus.Appearance.Options.UseFont = true;
            lblStatus.Appearance.Options.UseTextOptions = true;
            lblStatus.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblStatus.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblStatus.Dock = System.Windows.Forms.DockStyle.Top;
            lblStatus.Location = new System.Drawing.Point(0, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Padding = new System.Windows.Forms.Padding(10);
            lblStatus.Size = new System.Drawing.Size(580, 90);
            lblStatus.TabIndex = 0;
            //
            // tlpDetails
            //
            tlpDetails.ColumnCount = 2;
            tlpDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            tlpDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 75F));
            tlpDetails.Controls.Add(lblMunicipality, 0, 0);
            tlpDetails.Controls.Add(txtMunicipality, 1, 0);
            tlpDetails.Controls.Add(lblExpiry, 0, 1);
            tlpDetails.Controls.Add(txtExpiry, 1, 1);
            tlpDetails.Controls.Add(lblFingerprint, 0, 2);
            tlpDetails.Controls.Add(txtFingerprint, 1, 2);
            tlpDetails.Dock = System.Windows.Forms.DockStyle.Top;
            tlpDetails.Location = new System.Drawing.Point(0, 90);
            tlpDetails.Name = "tlpDetails";
            tlpDetails.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            tlpDetails.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            tlpDetails.RowCount = 3;
            tlpDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            tlpDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            tlpDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            tlpDetails.Size = new System.Drawing.Size(580, 96);
            tlpDetails.TabIndex = 1;
            //
            // lblMunicipality
            //
            lblMunicipality.Anchor = System.Windows.Forms.AnchorStyles.Right;
            lblMunicipality.Name = "lblMunicipality";
            lblMunicipality.TabIndex = 0;
            lblMunicipality.Text = "רשות:";
            //
            // txtMunicipality
            //
            txtMunicipality.Dock = System.Windows.Forms.DockStyle.Fill;
            txtMunicipality.Name = "txtMunicipality";
            txtMunicipality.Properties.ReadOnly = true;
            txtMunicipality.TabIndex = 1;
            //
            // lblExpiry
            //
            lblExpiry.Anchor = System.Windows.Forms.AnchorStyles.Right;
            lblExpiry.Name = "lblExpiry";
            lblExpiry.TabIndex = 2;
            lblExpiry.Text = "בתוקף עד:";
            //
            // txtExpiry
            //
            txtExpiry.Dock = System.Windows.Forms.DockStyle.Fill;
            txtExpiry.Name = "txtExpiry";
            txtExpiry.Properties.ReadOnly = true;
            txtExpiry.TabIndex = 3;
            //
            // lblFingerprint
            //
            lblFingerprint.Anchor = System.Windows.Forms.AnchorStyles.Right;
            lblFingerprint.Name = "lblFingerprint";
            lblFingerprint.TabIndex = 4;
            lblFingerprint.Text = "טביעת אצבע של השרת:";
            //
            // txtFingerprint
            //
            txtFingerprint.Dock = System.Windows.Forms.DockStyle.Fill;
            txtFingerprint.Name = "txtFingerprint";
            txtFingerprint.Properties.Appearance.Font = new System.Drawing.Font("Consolas", 10F);
            txtFingerprint.Properties.Appearance.Options.UseFont = true;
            txtFingerprint.Properties.ReadOnly = true;
            txtFingerprint.RightToLeft = System.Windows.Forms.RightToLeft.No;
            txtFingerprint.TabIndex = 5;
            //
            // lblContact
            //
            lblContact.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblContact.Dock = System.Windows.Forms.DockStyle.Top;
            lblContact.Location = new System.Drawing.Point(0, 186);
            lblContact.Name = "lblContact";
            lblContact.Padding = new System.Windows.Forms.Padding(10, 6, 10, 0);
            lblContact.Size = new System.Drawing.Size(580, 30);
            lblContact.TabIndex = 2;
            //
            // panelButtons
            //
            panelButtons.Controls.Add(btnCopyFingerprint);
            panelButtons.Controls.Add(btnLoadLicense);
            panelButtons.Controls.Add(btnClose);
            panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            panelButtons.Location = new System.Drawing.Point(0, 230);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new System.Drawing.Size(580, 48);
            panelButtons.TabIndex = 3;
            //
            // btnCopyFingerprint
            //
            btnCopyFingerprint.Location = new System.Drawing.Point(10, 10);
            btnCopyFingerprint.Name = "btnCopyFingerprint";
            btnCopyFingerprint.Size = new System.Drawing.Size(150, 28);
            btnCopyFingerprint.TabIndex = 0;
            btnCopyFingerprint.Text = "העתק טביעת אצבע";
            btnCopyFingerprint.Click += btnCopyFingerprint_Click;
            //
            // btnLoadLicense
            //
            btnLoadLicense.Location = new System.Drawing.Point(170, 10);
            btnLoadLicense.Name = "btnLoadLicense";
            btnLoadLicense.Size = new System.Drawing.Size(150, 28);
            btnLoadLicense.TabIndex = 1;
            btnLoadLicense.Text = "טעינת קובץ רישיון...";
            btnLoadLicense.Click += btnLoadLicense_Click;
            //
            // btnClose
            //
            btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnClose.Location = new System.Drawing.Point(330, 10);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(90, 28);
            btnClose.TabIndex = 2;
            btnClose.Text = "סגור";
            btnClose.Click += btnClose_Click;
            //
            // openFileDialogLicense
            //
            openFileDialogLicense.Filter = "קובץ רישיון (*.golic)|*.golic";
            openFileDialogLicense.Title = "בחירת קובץ רישיון";
            //
            // frLicense
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new System.Drawing.Size(580, 278);
            Controls.Add(lblContact);
            Controls.Add(tlpDetails);
            Controls.Add(lblStatus);
            Controls.Add(panelButtons);
            Font = new System.Drawing.Font("Tahoma", 9F);
            MinimumSize = new System.Drawing.Size(560, 300);
            Name = "frLicense";
            RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "רישיון";
            Load += frLicense_Load;
            tlpDetails.ResumeLayout(false);
            tlpDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtMunicipality.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtExpiry.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtFingerprint.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)panelButtons).EndInit();
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblStatus;
        private System.Windows.Forms.TableLayoutPanel tlpDetails;
        private DevExpress.XtraEditors.LabelControl lblMunicipality;
        private DevExpress.XtraEditors.TextEdit txtMunicipality;
        private DevExpress.XtraEditors.LabelControl lblExpiry;
        private DevExpress.XtraEditors.TextEdit txtExpiry;
        private DevExpress.XtraEditors.LabelControl lblFingerprint;
        private DevExpress.XtraEditors.TextEdit txtFingerprint;
        private DevExpress.XtraEditors.LabelControl lblContact;
        private DevExpress.XtraEditors.PanelControl panelButtons;
        private DevExpress.XtraEditors.SimpleButton btnCopyFingerprint;
        private DevExpress.XtraEditors.SimpleButton btnLoadLicense;
        private DevExpress.XtraEditors.SimpleButton btnClose;
        private System.Windows.Forms.OpenFileDialog openFileDialogLicense;
    }
}
