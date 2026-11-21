using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace MunicipalDiscount
{
    partial class MinimumWageForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MinimumWageForm));
            DevExpress.Utils.SuperToolTip superToolTip1 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem1 = new DevExpress.Utils.ToolTipTitleItem();
            DevExpress.Utils.ToolTipItem toolTipItem1 = new DevExpress.Utils.ToolTipItem();
            DevExpress.Utils.SuperToolTip superToolTip2 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem2 = new DevExpress.Utils.ToolTipTitleItem();
            DevExpress.Utils.ToolTipItem toolTipItem2 = new DevExpress.Utils.ToolTipItem();
            DevExpress.Utils.SuperToolTip superToolTip3 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem3 = new DevExpress.Utils.ToolTipTitleItem();
            DevExpress.Utils.ToolTipItem toolTipItem3 = new DevExpress.Utils.ToolTipItem();
            ribbonControl = new DevExpress.XtraBars.Ribbon.RibbonControl();
            btnSave = new DevExpress.XtraBars.BarButtonItem();
            btnDelete = new DevExpress.XtraBars.BarButtonItem();
            btnClose = new DevExpress.XtraBars.BarButtonItem();
            ribbonPageMain = new DevExpress.XtraBars.Ribbon.RibbonPage();
            rpgRows = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            rpgScreen = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grpDetails = new GroupControl();
            txtValidityDate = new TextEdit();
            lblValidityDate = new LabelControl();
            txtMinimumWage = new TextEdit();
            lblMinimumWage = new LabelControl();
            colID = new DevExpress.XtraGrid.Columns.GridColumn();
            colValidityDate = new DevExpress.XtraGrid.Columns.GridColumn();
            colMinimumWage = new DevExpress.XtraGrid.Columns.GridColumn();
            grpList = new GroupControl();
            gridControl = new GridControl();
            gridView = new GridView();
            ((System.ComponentModel.ISupportInitialize)ribbonControl).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpDetails).BeginInit();
            grpDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtValidityDate.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtMinimumWage.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpList).BeginInit();
            grpList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridControl).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            SuspendLayout();
            // 
            // ribbonControl
            // 
            ribbonControl.AllowMinimizeRibbon = false;
            ribbonControl.ExpandCollapseItem.Id = 0;
            ribbonControl.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbonControl.ExpandCollapseItem, btnSave, btnDelete, btnClose });
            ribbonControl.Location = new System.Drawing.Point(0, 0);
            ribbonControl.MaxItemId = 4;
            ribbonControl.Name = "ribbonControl";
            ribbonControl.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPageMain });
            ribbonControl.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonControlStyle.Office2019;
            ribbonControl.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            ribbonControl.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
            ribbonControl.ShowDisplayOptionsMenuButton = DevExpress.Utils.DefaultBoolean.False;
            ribbonControl.ShowExpandCollapseButton = DevExpress.Utils.DefaultBoolean.False;
            ribbonControl.ShowPageHeadersMode = DevExpress.XtraBars.Ribbon.ShowPageHeadersMode.Hide;
            ribbonControl.ShowQatLocationSelector = false;
            ribbonControl.ShowToolbarCustomizeItem = false;
            ribbonControl.Size = new System.Drawing.Size(719, 104);
            ribbonControl.Toolbar.ShowCustomizeItem = false;
            ribbonControl.ToolbarLocation = DevExpress.XtraBars.Ribbon.RibbonQuickAccessToolbarLocation.Hidden;
            // 
            // btnSave
            // 
            btnSave.Caption = "שמור";
            btnSave.Id = 1;
            btnSave.Name = "btnSave";
            toolTipTitleItem1.Text = "שמור";
            toolTipItem1.Text = "שמירת שכר המינימום ותאריך תחילת התוקף שהוקלדו.";
            superToolTip1.Items.Add(toolTipTitleItem1);
            superToolTip1.Items.Add(toolTipItem1);
            btnSave.SuperTip = superToolTip1;
            btnSave.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnSave.ItemClick += btnSave_Click;
            // 
            // btnDelete
            // 
            btnDelete.Caption = "מחק";
            btnDelete.Id = 2;
            btnDelete.Name = "btnDelete";
            toolTipTitleItem2.Text = "מחק";
            toolTipItem2.Text = "מחיקת השורה הנבחרת ברשימה.";
            superToolTip2.Items.Add(toolTipTitleItem2);
            superToolTip2.Items.Add(toolTipItem2);
            btnDelete.SuperTip = superToolTip2;
            btnDelete.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnDelete.ItemClick += btnDelete_Click;
            // 
            // btnClose
            // 
            btnClose.Caption = "סגור";
            btnClose.Id = 3;
            btnClose.Name = "btnClose";
            toolTipTitleItem3.Text = "סגור";
            toolTipItem3.Text = "סגירת המסך.";
            superToolTip3.Items.Add(toolTipTitleItem3);
            superToolTip3.Items.Add(toolTipItem3);
            btnClose.SuperTip = superToolTip3;
            btnClose.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnClose.ItemClick += btnClose_Click;
            // 
            // ribbonPageMain
            // 
            ribbonPageMain.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { rpgRows, rpgScreen });
            ribbonPageMain.Name = "ribbonPageMain";
            ribbonPageMain.Text = "פעולות";
            // 
            // rpgRows
            // 
            rpgRows.AllowTextClipping = false;
            rpgRows.ItemLinks.Add(btnSave);
            rpgRows.ItemLinks.Add(btnDelete);
            rpgRows.Name = "rpgRows";
            rpgRows.ShowCaptionButton = false;
            rpgRows.Text = "שכר מינימום";
            // 
            // rpgScreen
            // 
            rpgScreen.AllowTextClipping = false;
            rpgScreen.ItemLinks.Add(btnClose);
            rpgScreen.Name = "rpgScreen";
            rpgScreen.ShowCaptionButton = false;
            rpgScreen.Text = "מסך";
            // 
            // grpDetails
            // 
            grpDetails.AppearanceCaption.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            grpDetails.AppearanceCaption.ForeColor = Color.FromArgb(42, 82, 152);
            grpDetails.AppearanceCaption.Options.UseFont = true;
            grpDetails.AppearanceCaption.Options.UseForeColor = true;
            grpDetails.AppearanceCaption.Options.UseTextOptions = true;
            grpDetails.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            grpDetails.Controls.Add(txtValidityDate);
            grpDetails.Controls.Add(lblValidityDate);
            grpDetails.Controls.Add(txtMinimumWage);
            grpDetails.Controls.Add(lblMinimumWage);
            grpDetails.Location = new Point(0, 104);
            grpDetails.Name = "grpDetails";
            grpDetails.RightToLeft = RightToLeft.Yes;
            grpDetails.ShowCaption = false;
            grpDetails.Size = new Size(707, 47);
            grpDetails.TabIndex = 0;
            // 
            // txtValidityDate
            // 
            txtValidityDate.Location = new Point(477, 12);
            txtValidityDate.Name = "txtValidityDate";
            txtValidityDate.Size = new Size(120, 22);
            txtValidityDate.TabIndex = 0;
            txtValidityDate.KeyDown += DetailField_KeyDown;
            // 
            // lblValidityDate
            // 
            lblValidityDate.Location = new Point(609, 14);
            lblValidityDate.Name = "lblValidityDate";
            lblValidityDate.Size = new Size(93, 16);
            lblValidityDate.TabIndex = 8;
            lblValidityDate.Text = "בתוקף מתאריך";
            // 
            // txtMinimumWage
            // 
            txtMinimumWage.Location = new Point(250, 9);
            txtMinimumWage.Name = "txtMinimumWage";
            txtMinimumWage.Properties.Mask.EditMask = "n2";
            txtMinimumWage.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            txtMinimumWage.Properties.Mask.UseMaskAsDisplayFormat = true;
            txtMinimumWage.RightToLeft = RightToLeft.Yes;
            txtMinimumWage.Size = new Size(100, 22);
            txtMinimumWage.TabIndex = 1;
            txtMinimumWage.KeyDown += DetailField_KeyDown;
            // 
            // lblMinimumWage
            // 
            lblMinimumWage.Location = new Point(367, 12);
            lblMinimumWage.Name = "lblMinimumWage";
            lblMinimumWage.Size = new Size(75, 16);
            lblMinimumWage.TabIndex = 2;
            lblMinimumWage.Text = "שכר מינימום";
            // 
            // colID
            // 
            colID.FieldName = "ID";
            colID.Name = "colID";
            // 
            // colValidityDate
            // 
            colValidityDate.Caption = "בתוקף מתאריך";
            colValidityDate.DisplayFormat.FormatString = "dd/MM/yy";
            colValidityDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colValidityDate.FieldName = "ValidityDate";
            colValidityDate.Name = "colValidityDate";
            colValidityDate.Visible = true;
            colValidityDate.VisibleIndex = 0;
            colValidityDate.Width = 120;
            // 
            // colMinimumWage
            // 
            colMinimumWage.Caption = "שכר מינימום";
            colMinimumWage.DisplayFormat.FormatString = "N2";
            colMinimumWage.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colMinimumWage.FieldName = "MinimumWage";
            colMinimumWage.Name = "colMinimumWage";
            colMinimumWage.Visible = true;
            colMinimumWage.VisibleIndex = 1;
            colMinimumWage.Width = 140;
            // 
            // grpList
            // 
            grpList.AppearanceCaption.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            grpList.AppearanceCaption.ForeColor = Color.FromArgb(42, 82, 152);
            grpList.AppearanceCaption.Options.UseFont = true;
            grpList.AppearanceCaption.Options.UseForeColor = true;
            grpList.AppearanceCaption.Options.UseTextOptions = true;
            grpList.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            grpList.Controls.Add(gridControl);
            grpList.Location = new Point(0, 157);
            grpList.Name = "grpList";
            grpList.RightToLeft = RightToLeft.Yes;
            grpList.Size = new Size(714, 358);
            grpList.TabIndex = 8;
            grpList.Text = "רשימת שכר מינימום";
            // 
            // gridControl
            // 
            gridControl.Dock = DockStyle.Top;
            gridControl.Location = new Point(2, 28);
            gridControl.MainView = gridView;
            gridControl.Name = "gridControl";
            gridControl.Size = new Size(710, 330);
            gridControl.TabIndex = 0;
            gridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView });
            gridControl.Click += gridControl_Click;
            // 
            // gridView
            // 
            gridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colID, colValidityDate, colMinimumWage });
            gridView.GridControl = gridControl;
            gridView.Name = "gridView";
            gridView.OptionsBehavior.AutoPopulateColumns = false;
            gridView.OptionsBehavior.Editable = false;
            gridView.OptionsView.ShowGroupPanel = false;
            gridView.FocusedRowChanged += gridView_FocusedRowChanged;
            // 
            // MinimumWageForm
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(719, 522);
            Controls.Add(grpList);
            Controls.Add(grpDetails);
            Controls.Add(ribbonControl);
            IconOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("MinimumWageForm.IconOptions.SvgImage");
            MinimizeBox = false;
            MinimumSize = new Size(520, 390);
            Name = "MinimumWageForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            Text = "ניהול שכר מינימום";
            Load += MinimumWageForm_Load;
            ((System.ComponentModel.ISupportInitialize)ribbonControl).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpDetails).EndInit();
            grpDetails.ResumeLayout(false);
            grpDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtValidityDate.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtMinimumWage.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpList).EndInit();
            grpList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridControl).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPageMain;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgRows;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgScreen;
        private DevExpress.XtraBars.BarButtonItem btnSave;
        private DevExpress.XtraBars.BarButtonItem btnDelete;
        private DevExpress.XtraBars.BarButtonItem btnClose;
        private DevExpress.XtraEditors.GroupControl grpDetails;
        private DevExpress.XtraEditors.LabelControl lblMinimumWage;
        private DevExpress.XtraEditors.TextEdit txtMinimumWage;
        private DevExpress.XtraEditors.LabelControl lblValidityDate;
        private DevExpress.XtraEditors.TextEdit txtValidityDate;
        private DevExpress.XtraGrid.Columns.GridColumn colID;
        private DevExpress.XtraGrid.Columns.GridColumn colValidityDate;
        private DevExpress.XtraGrid.Columns.GridColumn colMinimumWage;
        private DevExpress.XtraEditors.GroupControl grpList;
        private DevExpress.XtraGrid.GridControl gridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView;
    }
}