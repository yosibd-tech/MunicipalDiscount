using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System.Drawing;
using System.Windows.Forms;

namespace MunicipalDiscount
{
    partial class AdminForm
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
            btnRefresh = new DevExpress.XtraBars.BarButtonItem();
            btnExcel = new DevExpress.XtraBars.BarButtonItem();
            btnMail = new DevExpress.XtraBars.BarButtonItem();
            btnClose = new DevExpress.XtraBars.BarButtonItem();
            ribbonPageMain = new DevExpress.XtraBars.Ribbon.RibbonPage();
            rpgChecks = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            rpgReport = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            rpgScreen = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            panelTop = new PanelControl();
            lblSummary = new LabelControl();
            spinYear = new SpinEdit();
            lblYear = new LabelControl();
            gridChecks = new GridControl();
            viewChecks = new GridView();
            colSelect = new DevExpress.XtraGrid.Columns.GridColumn();
            riCheck = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            riMemo = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
            colGroup = new DevExpress.XtraGrid.Columns.GridColumn();
            colCheck = new DevExpress.XtraGrid.Columns.GridColumn();
            colStatus = new DevExpress.XtraGrid.Columns.GridColumn();
            colCheckedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            colDetail = new DevExpress.XtraGrid.Columns.GridColumn();
            colAction = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)ribbonControl).BeginInit();
            ((System.ComponentModel.ISupportInitialize)panelTop).BeginInit();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)spinYear.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridChecks).BeginInit();
            ((System.ComponentModel.ISupportInitialize)viewChecks).BeginInit();
            ((System.ComponentModel.ISupportInitialize)riCheck).BeginInit();
            ((System.ComponentModel.ISupportInitialize)riMemo).BeginInit();
            SuspendLayout();
            // 
            // ribbonControl
            // 
            ribbonControl.AllowMinimizeRibbon = false;
            ribbonControl.ExpandCollapseItem.Id = 0;
            ribbonControl.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbonControl.ExpandCollapseItem, btnRefresh, btnExcel, btnMail, btnClose });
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
            ribbonControl.Size = new Size(940, 122);
            ribbonControl.Toolbar.ShowCustomizeItem = false;
            ribbonControl.ToolbarLocation = DevExpress.XtraBars.Ribbon.RibbonQuickAccessToolbarLocation.Hidden;
            // 
            // btnRefresh
            // 
            btnRefresh.Caption = "בדוק שוב";
            btnRefresh.Id = 1;
            btnRefresh.Name = "btnRefresh";
            toolTipTitleItem1.Text = "בדוק שוב";
            toolTipItem1.Text = "הרצת כל הבדיקות מחדש לשנה שבתיבה.";
            superToolTip1.Items.Add(toolTipTitleItem1);
            superToolTip1.Items.Add(toolTipItem1);
            btnRefresh.SuperTip = superToolTip1;
            btnRefresh.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnRefresh.ItemClick += btnRefresh_Click;
            // 
            // btnExcel
            // 
            btnExcel.Caption = "ייצוא לאקסל";
            btnExcel.Id = 2;
            btnExcel.Name = "btnExcel";
            toolTipTitleItem2.Text = "ייצוא לאקסל";
            toolTipItem2.Text = "ייצוא תוצאות הבדיקה לחוברת אקסל.";
            superToolTip2.Items.Add(toolTipTitleItem2);
            superToolTip2.Items.Add(toolTipItem2);
            btnExcel.SuperTip = superToolTip2;
            btnExcel.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnExcel.ItemClick += btnExcel_Click;
            // 
            // btnMail
            // 
            btnMail.Caption = "שלח דוח למנהלים";
            btnMail.Id = 3;
            btnMail.Name = "btnMail";
            toolTipTitleItem3.Text = "שלח דוח למנהלים";
            toolTipItem3.Text = "שליחת הבדיקות שסומנו בעמודה ״כלול״ בדואר למנהלים.";
            superToolTip3.Items.Add(toolTipTitleItem3);
            superToolTip3.Items.Add(toolTipItem3);
            btnMail.SuperTip = superToolTip3;
            btnMail.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnMail.ItemClick += btnMail_Click;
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
            ribbonPageMain.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { rpgChecks, rpgReport, rpgScreen });
            ribbonPageMain.Name = "ribbonPageMain";
            ribbonPageMain.Text = "פעולות";
            // 
            // rpgChecks
            // 
            rpgChecks.AllowTextClipping = false;
            rpgChecks.CaptionButtonVisible = DevExpress.Utils.DefaultBoolean.False;
            rpgChecks.ItemLinks.Add(btnRefresh);
            rpgChecks.Name = "rpgChecks";
            // 
            // rpgReport
            // 
            rpgReport.AllowTextClipping = false;
            rpgReport.CaptionButtonVisible = DevExpress.Utils.DefaultBoolean.False;
            rpgReport.ItemLinks.Add(btnExcel);
            rpgReport.ItemLinks.Add(btnMail, true);
            rpgReport.Name = "rpgReport";
            rpgReport.Text = "דוחות מפורטים";
            // 
            // rpgScreen
            // 
            rpgScreen.AllowTextClipping = false;
            rpgScreen.CaptionButtonVisible = DevExpress.Utils.DefaultBoolean.False;
            rpgScreen.ItemLinks.Add(btnClose);
            rpgScreen.Name = "rpgScreen";
            // 
            // panelTop
            // 
            panelTop.Controls.Add(lblSummary);
            panelTop.Controls.Add(spinYear);
            panelTop.Controls.Add(lblYear);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 122);
            panelTop.Name = "panelTop";
            panelTop.RightToLeft = RightToLeft.Yes;
            panelTop.Size = new Size(940, 56);
            panelTop.TabIndex = 0;
            // 
            // lblSummary
            // 
            lblSummary.Appearance.Font = new Font("Tahoma", 9.75F, FontStyle.Bold);
            lblSummary.Appearance.Options.UseFont = true;
            lblSummary.Location = new Point(14, 21);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(0, 19);
            lblSummary.TabIndex = 3;
            // 
            // spinYear
            // 
            spinYear.Anchor = AnchorStyles.Top;
            spinYear.EditValue = new decimal(new int[] { 2026, 0, 0, 0 });
            spinYear.Location = new Point(760, 17);
            spinYear.Name = "spinYear";
            spinYear.Properties.Appearance.Options.UseTextOptions = true;
            spinYear.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            spinYear.Properties.IsFloatValue = false;
            spinYear.Properties.Mask.EditMask = "0000";
            spinYear.Properties.MaxValue = new decimal(new int[] { 2100, 0, 0, 0 });
            spinYear.Properties.MinValue = new decimal(new int[] { 2000, 0, 0, 0 });
            spinYear.Size = new Size(90, 22);
            spinYear.TabIndex = 1;
            spinYear.ToolTip = "שנה משתנה בהתאם ליבוא אחרון שנעשה";
            // 
            // lblYear
            // 
            lblYear.Anchor = AnchorStyles.Top;
            lblYear.Location = new Point(860, 20);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(30, 16);
            lblYear.TabIndex = 0;
            lblYear.Text = "שנה:";
            // 
            // gridChecks
            // 
            gridChecks.Dock = DockStyle.Fill;
            gridChecks.Location = new Point(0, 178);
            gridChecks.MainView = viewChecks;
            gridChecks.Name = "gridChecks";
            gridChecks.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { riCheck, riMemo });
            gridChecks.RightToLeft = RightToLeft.Yes;
            gridChecks.Size = new Size(940, 480);
            gridChecks.TabIndex = 1;
            gridChecks.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewChecks });
            // 
            // viewChecks
            // 
            viewChecks.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colSelect, colGroup, colCheck, colStatus, colCheckedAt, colDetail, colAction });
            viewChecks.GridControl = gridChecks;
            viewChecks.Name = "viewChecks";
            viewChecks.OptionsView.RowAutoHeight = true;
            viewChecks.OptionsView.ShowGroupPanel = false;
            viewChecks.RowCellStyle += viewChecks_RowCellStyle;
            // 
            // colSelect
            // 
            colSelect.Caption = "כלול";
            colSelect.ColumnEdit = riCheck;
            colSelect.FieldName = "Selected";
            colSelect.Name = "colSelect";
            colSelect.Visible = true;
            colSelect.VisibleIndex = 0;
            colSelect.Width = 45;
            // 
            // riCheck
            // 
            riCheck.AutoHeight = false;
            riCheck.Name = "riCheck";
            // 
            // riMemo
            // 
            riMemo.Name = "riMemo";
            riMemo.ReadOnly = true;
            // 
            // colGroup
            // 
            colGroup.AppearanceCell.Options.UseTextOptions = true;
            colGroup.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            colGroup.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            colGroup.Caption = "נושא";
            colGroup.ColumnEdit = riMemo;
            colGroup.FieldName = "Group";
            colGroup.Name = "colGroup";
            colGroup.OptionsColumn.AllowEdit = false;
            colGroup.Visible = true;
            colGroup.VisibleIndex = 1;
            colGroup.Width = 90;
            // 
            // colCheck
            // 
            colCheck.AppearanceCell.Options.UseTextOptions = true;
            colCheck.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            colCheck.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            colCheck.Caption = "בדיקה";
            colCheck.ColumnEdit = riMemo;
            colCheck.FieldName = "Name";
            colCheck.Name = "colCheck";
            colCheck.OptionsColumn.AllowEdit = false;
            colCheck.Visible = true;
            colCheck.VisibleIndex = 2;
            colCheck.Width = 210;
            // 
            // colStatus
            // 
            colStatus.AppearanceCell.Options.UseTextOptions = true;
            colStatus.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colStatus.Caption = "מצב";
            colStatus.FieldName = "StatusText";
            colStatus.Name = "colStatus";
            colStatus.OptionsColumn.AllowEdit = false;
            colStatus.Visible = true;
            colStatus.VisibleIndex = 3;
            colStatus.Width = 70;
            // 
            // colCheckedAt
            // 
            colCheckedAt.AppearanceCell.Options.UseTextOptions = true;
            colCheckedAt.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colCheckedAt.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            colCheckedAt.Caption = "נבדק ב";
            colCheckedAt.DisplayFormat.FormatString = "dd/MM/yyyy HH:mm";
            colCheckedAt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colCheckedAt.FieldName = "CheckedAt";
            colCheckedAt.Name = "colCheckedAt";
            colCheckedAt.OptionsColumn.AllowEdit = false;
            colCheckedAt.Visible = true;
            colCheckedAt.VisibleIndex = 4;
            colCheckedAt.Width = 110;
            // 
            // colDetail
            // 
            colDetail.AppearanceCell.Options.UseTextOptions = true;
            colDetail.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            colDetail.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            colDetail.Caption = "פרטים";
            colDetail.ColumnEdit = riMemo;
            colDetail.FieldName = "Detail";
            colDetail.Name = "colDetail";
            colDetail.OptionsColumn.AllowEdit = false;
            colDetail.Visible = true;
            colDetail.VisibleIndex = 5;
            colDetail.Width = 290;
            // 
            // colAction
            // 
            colAction.AppearanceCell.Options.UseTextOptions = true;
            colAction.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            colAction.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            colAction.Caption = "מה לעשות";
            colAction.ColumnEdit = riMemo;
            colAction.FieldName = "Action";
            colAction.Name = "colAction";
            colAction.OptionsColumn.AllowEdit = false;
            colAction.Visible = true;
            colAction.VisibleIndex = 6;
            colAction.Width = 280;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(940, 658);
            Controls.Add(gridChecks);
            Controls.Add(panelTop);
            Controls.Add(ribbonControl);
            Name = "AdminForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            Text = "ניהול מערכת — בדיקת תקינות";
            Load += AdminForm_Load;
            ((System.ComponentModel.ISupportInitialize)ribbonControl).EndInit();
            ((System.ComponentModel.ISupportInitialize)panelTop).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)spinYear.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridChecks).EndInit();
            ((System.ComponentModel.ISupportInitialize)viewChecks).EndInit();
            ((System.ComponentModel.ISupportInitialize)riCheck).EndInit();
            ((System.ComponentModel.ISupportInitialize)riMemo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPageMain;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgChecks;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgReport;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgScreen;
        private DevExpress.XtraBars.BarButtonItem btnRefresh;
        private DevExpress.XtraBars.BarButtonItem btnExcel;
        private DevExpress.XtraBars.BarButtonItem btnMail;
        private DevExpress.XtraBars.BarButtonItem btnClose;
        private DevExpress.XtraEditors.PanelControl panelTop;
        private DevExpress.XtraEditors.LabelControl lblSummary;
        private DevExpress.XtraEditors.LabelControl lblYear;
        private DevExpress.XtraEditors.SpinEdit spinYear;
        private DevExpress.XtraGrid.GridControl gridChecks;
        private DevExpress.XtraGrid.Views.Grid.GridView viewChecks;
        private DevExpress.XtraGrid.Columns.GridColumn colGroup;
        private DevExpress.XtraGrid.Columns.GridColumn colCheck;
        private DevExpress.XtraGrid.Columns.GridColumn colStatus;
        private DevExpress.XtraGrid.Columns.GridColumn colCheckedAt;
        private DevExpress.XtraGrid.Columns.GridColumn colDetail;
        private DevExpress.XtraGrid.Columns.GridColumn colAction;
        private DevExpress.XtraGrid.Columns.GridColumn colSelect;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit riCheck;
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit riMemo;
    }
}
