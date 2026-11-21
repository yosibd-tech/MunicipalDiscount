namespace MunicipalDiscount
{
    partial class frMemoEdit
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
            memoEdit = new DevExpress.XtraEditors.MemoEdit();
            panelButtons = new DevExpress.XtraEditors.PanelControl();
            btnEdit = new DevExpress.XtraEditors.SimpleButton();
            btnOk = new DevExpress.XtraEditors.SimpleButton();
            btnCancel = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)memoEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)panelButtons).BeginInit();
            panelButtons.SuspendLayout();
            SuspendLayout();
            //
            // memoEdit
            //
            memoEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            memoEdit.Location = new System.Drawing.Point(0, 0);
            memoEdit.Name = "memoEdit";
            memoEdit.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10F);
            memoEdit.Properties.Appearance.Options.UseFont = true;
            memoEdit.Properties.ReadOnly = true;
            memoEdit.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            memoEdit.Size = new System.Drawing.Size(600, 360);
            memoEdit.TabIndex = 0;
            memoEdit.DoubleClick += memoEdit_DoubleClick;
            //
            // panelButtons
            //
            panelButtons.Controls.Add(btnEdit);
            panelButtons.Controls.Add(btnOk);
            panelButtons.Controls.Add(btnCancel);
            panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            panelButtons.Location = new System.Drawing.Point(0, 360);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new System.Drawing.Size(600, 40);
            panelButtons.TabIndex = 1;
            //
            // btnEdit
            //
            btnEdit.Location = new System.Drawing.Point(10, 6);
            btnEdit.Name = "btnEdit";
            toolTipTitleItem1.Text = "ערוך";
            toolTipItem1.Text = "מעבר לעריכת הטקסט. אפשר גם בלחיצה כפולה על הטקסט.";
            superToolTip1.Items.Add(toolTipTitleItem1);
            superToolTip1.Items.Add(toolTipItem1);
            btnEdit.SuperTip = superToolTip1;
            btnEdit.Size = new System.Drawing.Size(90, 28);
            btnEdit.TabIndex = 0;
            btnEdit.Text = "ערוך";
            btnEdit.Click += btnEdit_Click;
            //
            // btnOk
            //
            btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            btnOk.Enabled = false;
            btnOk.Location = new System.Drawing.Point(110, 6);
            btnOk.Name = "btnOk";
            toolTipTitleItem2.Text = "אישור";
            toolTipItem2.Text = "שמירת הטקסט שנערך.";
            superToolTip2.Items.Add(toolTipTitleItem2);
            superToolTip2.Items.Add(toolTipItem2);
            btnOk.SuperTip = superToolTip2;
            btnOk.Size = new System.Drawing.Size(90, 28);
            btnOk.TabIndex = 1;
            btnOk.Text = "אישור";
            //
            // btnCancel
            //
            btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnCancel.Location = new System.Drawing.Point(210, 6);
            btnCancel.Name = "btnCancel";
            toolTipTitleItem3.Text = "סגור";
            toolTipItem3.Text = "סגירת החלון. בזמן עריכה – ביטול השינויים.";
            superToolTip3.Items.Add(toolTipTitleItem3);
            superToolTip3.Items.Add(toolTipItem3);
            btnCancel.SuperTip = superToolTip3;
            btnCancel.Size = new System.Drawing.Size(90, 28);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "סגור";
            //
            // frMemoEdit
            //
            AcceptButton = btnOk;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new System.Drawing.Size(600, 400);
            Controls.Add(memoEdit);
            Controls.Add(panelButtons);
            Font = new System.Drawing.Font("Tahoma", 9F);
            Name = "frMemoEdit";
            RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            ((System.ComponentModel.ISupportInitialize)memoEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)panelButtons).EndInit();
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.MemoEdit memoEdit;
        private DevExpress.XtraEditors.PanelControl panelButtons;
        private DevExpress.XtraEditors.SimpleButton btnEdit;
        private DevExpress.XtraEditors.SimpleButton btnOk;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
    }
}
