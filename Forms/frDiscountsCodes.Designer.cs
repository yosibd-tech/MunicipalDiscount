using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace MunicipalDiscount
{
    partial class frDiscountsCodes
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraEditors.PanelControl panelRowCount;
        private DevExpress.XtraEditors.LabelControl lblRowCount;
        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPageMain;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgCodes;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgSave;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgDelete;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgRefresh;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgTexts;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgExcel;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgScreen;
        private DevExpress.XtraBars.BarButtonItem btnAdd;
        private DevExpress.XtraBars.BarButtonItem btnSave;
        private DevExpress.XtraBars.BarButtonItem btnRefresh;
        private DevExpress.XtraBars.BarButtonItem btnDelete;
        private DevExpress.XtraBars.BarButtonItem btnClose;
        private System.Windows.Forms.SplitContainer splitCodes;
        private DevExpress.XtraEditors.GroupControl grpCodes;
        private DevExpress.XtraEditors.GroupControl grpRates;
        private DevExpress.XtraGrid.GridControl gridRates;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewRates;
        private DevExpress.XtraGrid.Columns.GridColumn colRateValidityDate;
        private DevExpress.XtraGrid.Columns.GridColumn colRateDiscountPercent;
        private DevExpress.XtraGrid.Columns.GridColumn colRatePreviousPercent;
        private DevExpress.XtraGrid.Columns.GridColumn colRateMaximumDiscount;
        private DevExpress.XtraGrid.Columns.GridColumn colRateMaximumArea;
        private DevExpress.XtraGrid.Columns.GridColumn colRateId;
        private DevExpress.XtraGrid.Columns.GridColumn colRateDiscountCodeId;
        private DevExpress.XtraEditors.Repository.RepositoryItemDateEdit repositoryItemRateDate;
        private DevExpress.XtraBars.BarButtonItem btnExportCodes;
        private DevExpress.XtraBars.BarButtonItem btnImportCodes;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEdit1;
        private DevExpress.XtraEditors.Repository.RepositoryItemComboBox  repositoryItemComboCategories;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frDiscountsCodes));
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
            DevExpress.Utils.SuperToolTip superToolTip5 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem5 = new DevExpress.Utils.ToolTipTitleItem();
            DevExpress.Utils.ToolTipItem toolTipItem5 = new DevExpress.Utils.ToolTipItem();
            DevExpress.Utils.SuperToolTip superToolTip6 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem6 = new DevExpress.Utils.ToolTipTitleItem();
            DevExpress.Utils.ToolTipItem toolTipItem6 = new DevExpress.Utils.ToolTipItem();
            DevExpress.Utils.SuperToolTip superToolTip7 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem7 = new DevExpress.Utils.ToolTipTitleItem();
            DevExpress.Utils.ToolTipItem toolTipItem7 = new DevExpress.Utils.ToolTipItem();
            DevExpress.Utils.SuperToolTip superToolTip8 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem8 = new DevExpress.Utils.ToolTipTitleItem();
            DevExpress.Utils.ToolTipItem toolTipItem8 = new DevExpress.Utils.ToolTipItem();
            DevExpress.Utils.SuperToolTip superToolTip9 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem9 = new DevExpress.Utils.ToolTipTitleItem();
            DevExpress.Utils.ToolTipItem toolTipItem9 = new DevExpress.Utils.ToolTipItem();
            DevExpress.Utils.SuperToolTip superToolTip10 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem10 = new DevExpress.Utils.ToolTipTitleItem();
            DevExpress.Utils.ToolTipItem toolTipItem10 = new DevExpress.Utils.ToolTipItem();
            DevExpress.Utils.SuperToolTip superToolTip11 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem11 = new DevExpress.Utils.ToolTipTitleItem();
            DevExpress.Utils.ToolTipItem toolTipItem11 = new DevExpress.Utils.ToolTipItem();
            DevExpress.Utils.SuperToolTip superToolTip12 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem12 = new DevExpress.Utils.ToolTipTitleItem();
            DevExpress.Utils.ToolTipItem toolTipItem12 = new DevExpress.Utils.ToolTipItem();
            DevExpress.Utils.SuperToolTip superToolTip13 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem13 = new DevExpress.Utils.ToolTipTitleItem();
            DevExpress.Utils.ToolTipItem toolTipItem13 = new DevExpress.Utils.ToolTipItem();
            DevExpress.Utils.SuperToolTip superToolTip14 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipTitleItem toolTipTitleItem14 = new DevExpress.Utils.ToolTipTitleItem();
            DevExpress.Utils.ToolTipItem toolTipItem14 = new DevExpress.Utils.ToolTipItem();
            panelRowCount = new DevExpress.XtraEditors.PanelControl();
            lblRowCount = new DevExpress.XtraEditors.LabelControl();
            ribbonControl = new DevExpress.XtraBars.Ribbon.RibbonControl();
            btnAdd = new DevExpress.XtraBars.BarButtonItem();
            btnSave = new DevExpress.XtraBars.BarButtonItem();
            btnDelete = new DevExpress.XtraBars.BarButtonItem();
            btnRefresh = new DevExpress.XtraBars.BarButtonItem();
            btnDocuments = new DevExpress.XtraBars.BarButtonItem();
            btnRemark = new DevExpress.XtraBars.BarButtonItem();
            btnRules = new DevExpress.XtraBars.BarButtonItem();
            btnConditions = new DevExpress.XtraBars.BarButtonItem();
            btnLawInForce = new DevExpress.XtraBars.BarButtonItem();
            btnManageCategories = new DevExpress.XtraBars.BarButtonItem();
            btnExportExcel = new DevExpress.XtraBars.BarButtonItem();
            btnExportCodes = new DevExpress.XtraBars.BarButtonItem();
            btnImportCodes = new DevExpress.XtraBars.BarButtonItem();
            btnClose = new DevExpress.XtraBars.BarButtonItem();
            ribbonPageMain = new DevExpress.XtraBars.Ribbon.RibbonPage();
            rpgCodes = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            rpgSave = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            rpgDelete = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            rpgRefresh = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            rpgTexts = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            rpgExcel = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            rpgScreen = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            splitCodes = new SplitContainer();
            grpCodes = new DevExpress.XtraEditors.GroupControl();
            gridControl1 = new GridControl();
            gridView1 = new GridView();
            colIsSelected = new DevExpress.XtraGrid.Columns.GridColumn();
            repositoryItemCheckEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            colID = new DevExpress.XtraGrid.Columns.GridColumn();
            colCategories = new DevExpress.XtraGrid.Columns.GridColumn();
            colMunicipalDiscountCode = new DevExpress.XtraGrid.Columns.GridColumn();
            repositoryItemComboMunicipalDiscountCode = new DevExpress.XtraEditors.Repository.RepositoryItemComboBox();
            colDiscountCode = new DevExpress.XtraGrid.Columns.GridColumn();
            repositoryItemComboLegallDiscountCode = new DevExpress.XtraEditors.Repository.RepositoryItemComboBox();
            colGroupCode = new DevExpress.XtraGrid.Columns.GridColumn();
            repositoryItemComboGroupCode = new DevExpress.XtraEditors.Repository.RepositoryItemComboBox();
            colDiscountName = new DevExpress.XtraGrid.Columns.GridColumn();
            colMandatory = new DevExpress.XtraGrid.Columns.GridColumn();
            colDocuments = new DevExpress.XtraGrid.Columns.GridColumn();
            grpRates = new DevExpress.XtraEditors.GroupControl();
            gridRates = new GridControl();
            gridViewRates = new GridView();
            colRateValidityDate = new DevExpress.XtraGrid.Columns.GridColumn();
            repositoryItemRateDate = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
            colRateDiscountPercent = new DevExpress.XtraGrid.Columns.GridColumn();
            colRatePreviousPercent = new DevExpress.XtraGrid.Columns.GridColumn();
            colRateMaximumDiscount = new DevExpress.XtraGrid.Columns.GridColumn();
            colRateMaximumArea = new DevExpress.XtraGrid.Columns.GridColumn();
            colRateId = new DevExpress.XtraGrid.Columns.GridColumn();
            colRateDiscountCodeId = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)panelRowCount).BeginInit();
            panelRowCount.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ribbonControl).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitCodes).BeginInit();
            splitCodes.Panel1.SuspendLayout();
            splitCodes.Panel2.SuspendLayout();
            splitCodes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grpCodes).BeginInit();
            grpCodes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemCheckEdit1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemComboMunicipalDiscountCode).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemComboLegallDiscountCode).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemComboGroupCode).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpRates).BeginInit();
            grpRates.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridRates).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewRates).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemRateDate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemRateDate.CalendarTimeProperties).BeginInit();
            SuspendLayout();
            // 
            // panelRowCount
            // 
            panelRowCount.Controls.Add(lblRowCount);
            panelRowCount.Dock = DockStyle.Bottom;
            panelRowCount.Location = new Point(2, 377);
            panelRowCount.Name = "panelRowCount";
            panelRowCount.Size = new Size(857, 24);
            panelRowCount.TabIndex = 1;
            // 
            // lblRowCount
            // 
            lblRowCount.Location = new Point(10, 4);
            lblRowCount.Name = "lblRowCount";
            lblRowCount.Size = new Size(89, 16);
            lblRowCount.TabIndex = 0;
            lblRowCount.Text = "סה\"כ שורות: 0";
            // 
            // ribbonControl
            // 
            ribbonControl.AllowMinimizeRibbon = false;
            ribbonControl.ExpandCollapseItem.Id = 0;
            ribbonControl.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbonControl.ExpandCollapseItem, btnAdd, btnSave, btnDelete, btnRefresh, btnDocuments, btnRemark, btnRules, btnConditions, btnLawInForce, btnManageCategories, btnExportExcel, btnExportCodes, btnImportCodes, btnClose });
            ribbonControl.Location = new Point(0, 0);
            ribbonControl.MaxItemId = 15;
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
            ribbonControl.Size = new Size(1398, 122);
            ribbonControl.Toolbar.ShowCustomizeItem = false;
            ribbonControl.ToolbarLocation = DevExpress.XtraBars.Ribbon.RibbonQuickAccessToolbarLocation.Hidden;
            // 
            // btnAdd
            // 
            btnAdd.Caption = "הוסף";
            btnAdd.Id = 1;
            btnAdd.Name = "btnAdd";
            toolTipTitleItem1.Text = "הוסף";
            toolTipItem1.Text = "הוספת קוד הנחה חדש. שומרים, ואז פותחים את השורה ומוסיפים את התעריף הראשון עם תאריך תחילת התוקף.";
            superToolTip1.Items.Add(toolTipTitleItem1);
            superToolTip1.Items.Add(toolTipItem1);
            btnAdd.SuperTip = superToolTip1;
            btnAdd.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnAdd.ItemClick += btnAdd_Click;
            // 
            // btnSave
            // 
            btnSave.Caption = "שמור";
            btnSave.Id = 2;
            btnSave.Name = "btnSave";
            toolTipTitleItem2.Text = "שמור";
            toolTipItem2.Text = "שמירת כל השינויים בקודים ובתעריפים.";
            superToolTip2.Items.Add(toolTipTitleItem2);
            superToolTip2.Items.Add(toolTipItem2);
            btnSave.SuperTip = superToolTip2;
            btnSave.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnSave.ItemClick += btnSave_Click;
            // 
            // btnDelete
            // 
            btnDelete.Caption = "מחק שורות שסומנו";
            btnDelete.Id = 3;
            btnDelete.Name = "btnDelete";
            toolTipTitleItem3.Text = "מחק שורות שסומנו";
            toolTipItem3.Text = "מחיקת הקודים שסומנו, יחד עם התעריפים שלהם.";
            superToolTip3.Items.Add(toolTipTitleItem3);
            superToolTip3.Items.Add(toolTipItem3);
            btnDelete.SuperTip = superToolTip3;
            btnDelete.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnDelete.ItemClick += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Caption = "רענן";
            btnRefresh.Id = 4;
            btnRefresh.Name = "btnRefresh";
            toolTipTitleItem4.Text = "רענן";
            toolTipItem4.Text = "טעינת הקודים והתעריפים מחדש מהמאגר.";
            superToolTip4.Items.Add(toolTipTitleItem4);
            superToolTip4.Items.Add(toolTipItem4);
            btnRefresh.SuperTip = superToolTip4;
            btnRefresh.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnRefresh.ItemClick += btnRefresh_Click;
            // 
            // btnDocuments
            // 
            btnDocuments.Caption = "מסמכים נדרשים";
            btnDocuments.Id = 5;
            btnDocuments.Name = "btnDocuments";
            toolTipTitleItem5.Text = "מסמכים נדרשים";
            toolTipItem5.Text = "צפייה ועריכה של המסמכים הנדרשים לקוד המסומן.";
            superToolTip5.Items.Add(toolTipTitleItem5);
            superToolTip5.Items.Add(toolTipItem5);
            btnDocuments.SuperTip = superToolTip5;
            btnDocuments.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnDocuments.ItemClick += btnDocuments_ItemClick;
            // 
            // btnRemark
            // 
            btnRemark.Caption = "הסברים";
            btnRemark.Id = 6;
            btnRemark.Name = "btnRemark";
            toolTipTitleItem6.Text = "הסברים";
            toolTipItem6.Text = "צפייה ועריכה של ההסברים לקוד המסומן.";
            superToolTip6.Items.Add(toolTipTitleItem6);
            superToolTip6.Items.Add(toolTipItem6);
            btnRemark.SuperTip = superToolTip6;
            btnRemark.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnRemark.ItemClick += btnRemark_ItemClick;
            // 
            // btnRules
            // 
            btnRules.Caption = "כללים";
            btnRules.Id = 7;
            btnRules.Name = "btnRules";
            toolTipTitleItem7.Text = "כללים";
            toolTipItem7.Text = "צפייה ועריכה של הכללים של הקוד המסומן.";
            superToolTip7.Items.Add(toolTipTitleItem7);
            superToolTip7.Items.Add(toolTipItem7);
            btnRules.SuperTip = superToolTip7;
            btnRules.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnRules.ItemClick += btnRules_ItemClick;
            // 
            // btnConditions
            // 
            btnConditions.Caption = "תנאים";
            btnConditions.Id = 8;
            btnConditions.Name = "btnConditions";
            toolTipTitleItem8.Text = "תנאים";
            toolTipItem8.Text = "צפייה ועריכה של התנאים של הקוד המסומן.";
            superToolTip8.Items.Add(toolTipTitleItem8);
            superToolTip8.Items.Add(toolTipItem8);
            btnConditions.SuperTip = superToolTip8;
            btnConditions.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnConditions.ItemClick += btnConditions_ItemClick;
            // 
            // btnLawInForce
            // 
            btnLawInForce.Caption = "מקור החוק";
            btnLawInForce.Id = 9;
            btnLawInForce.Name = "btnLawInForce";
            toolTipTitleItem9.Text = "מקור החוק";
            toolTipItem9.Text = "צפייה ועריכה של מקור החוק של הקוד המסומן.";
            superToolTip9.Items.Add(toolTipTitleItem9);
            superToolTip9.Items.Add(toolTipItem9);
            btnLawInForce.SuperTip = superToolTip9;
            btnLawInForce.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnLawInForce.ItemClick += btnLawInForce_ItemClick;
            // 
            // btnManageCategories
            // 
            btnManageCategories.Caption = "ניהול קטגוריות";
            btnManageCategories.Id = 10;
            btnManageCategories.Name = "btnManageCategories";
            toolTipTitleItem10.Text = "ניהול קטגוריות";
            toolTipItem10.Text = "הוספה ומחיקה של קטגוריות ההנחה.";
            superToolTip10.Items.Add(toolTipTitleItem10);
            superToolTip10.Items.Add(toolTipItem10);
            btnManageCategories.SuperTip = superToolTip10;
            btnManageCategories.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnManageCategories.ItemClick += btnManageCategories_ItemClick;
            // 
            // btnExportExcel
            // 
            btnExportExcel.Caption = "יצוא קודים לאקסל";
            btnExportExcel.Id = 11;
            btnExportExcel.Name = "btnExportExcel";
            toolTipTitleItem11.Text = "יצוא קודים לאקסל";
            toolTipItem11.Text = "יצוא קודי ההנחה לחוברת אקסל. יחד עם חוברת התעריפים זו התמונה המלאה – לגיבוי, לתיקון ולקליטה מחדש, או להעברה לעירייה אחרת.";
            superToolTip11.Items.Add(toolTipTitleItem11);
            superToolTip11.Items.Add(toolTipItem11);
            btnExportExcel.SuperTip = superToolTip11;
            btnExportExcel.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnExportExcel.ItemClick += btnExportExcel_ItemClick;
            // 
            // btnExportCodes
            // 
            btnExportCodes.Caption = "יצוא תעריפים לאקסל";
            btnExportCodes.Id = 12;
            btnExportCodes.Name = "btnExportCodes";
            toolTipTitleItem12.Text = "יצוא תעריפים לאקסל";
            toolTipItem12.Text = "יצוא התעריפים של כל הקודים לחוברת אקסל.";
            superToolTip12.Items.Add(toolTipTitleItem12);
            superToolTip12.Items.Add(toolTipItem12);
            btnExportCodes.SuperTip = superToolTip12;
            btnExportCodes.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnExportCodes.ItemClick += btnExportCodesToExcel_ItemClick;
            // 
            // btnImportCodes
            // 
            btnImportCodes.Caption = "קליטת קודים ותעריפים מאקסל";
            btnImportCodes.Id = 13;
            btnImportCodes.Name = "btnImportCodes";
            toolTipTitleItem13.Text = "קליטת קודים ותעריפים מאקסל";
            toolTipItem13.Text = "קליטת שתי החוברות – קודים ותעריפים. הקבצים נבדקים קודם; אם הם תקינים, טבלאות הקודים מתרוקנות ונבנות מחדש מהקבצים.";
            superToolTip13.Items.Add(toolTipTitleItem13);
            superToolTip13.Items.Add(toolTipItem13);
            btnImportCodes.SuperTip = superToolTip13;
            btnImportCodes.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnImportCodes.ItemClick += btnImportCodesFromExcel_ItemClick;
            // 
            // btnClose
            // 
            btnClose.Caption = "סגור";
            btnClose.Id = 14;
            btnClose.Name = "btnClose";
            toolTipTitleItem14.Text = "סגור";
            toolTipItem14.Text = "סגירת המסך.";
            superToolTip14.Items.Add(toolTipTitleItem14);
            superToolTip14.Items.Add(toolTipItem14);
            btnClose.SuperTip = superToolTip14;
            btnClose.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnClose.ItemClick += btnClose_Click;
            // 
            // ribbonPageMain
            // 
            ribbonPageMain.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { rpgCodes, rpgSave, rpgDelete, rpgRefresh, rpgTexts, rpgExcel, rpgScreen });
            ribbonPageMain.Name = "ribbonPageMain";
            ribbonPageMain.Text = "פעולות";
            // 
            // rpgCodes
            // 
            rpgCodes.AllowTextClipping = false;
            rpgCodes.CaptionButtonVisible = DevExpress.Utils.DefaultBoolean.False;
            rpgCodes.ItemLinks.Add(btnAdd);
            rpgCodes.Name = "rpgCodes";
            // 
            // rpgSave
            // 
            rpgSave.AllowTextClipping = false;
            rpgSave.CaptionButtonVisible = DevExpress.Utils.DefaultBoolean.False;
            rpgSave.ItemLinks.Add(btnSave);
            rpgSave.Name = "rpgSave";
            // 
            // rpgDelete
            // 
            rpgDelete.AllowTextClipping = false;
            rpgDelete.CaptionButtonVisible = DevExpress.Utils.DefaultBoolean.False;
            rpgDelete.ItemLinks.Add(btnDelete);
            rpgDelete.Name = "rpgDelete";
            // 
            // rpgRefresh
            // 
            rpgRefresh.AllowTextClipping = false;
            rpgRefresh.CaptionButtonVisible = DevExpress.Utils.DefaultBoolean.False;
            rpgRefresh.ItemLinks.Add(btnRefresh);
            rpgRefresh.Name = "rpgRefresh";
            // 
            // rpgTexts
            // 
            rpgTexts.AllowTextClipping = false;
            rpgTexts.CaptionButtonVisible = DevExpress.Utils.DefaultBoolean.False;
            rpgTexts.ItemLinks.Add(btnDocuments);
            rpgTexts.ItemLinks.Add(btnRemark, true);
            rpgTexts.ItemLinks.Add(btnRules, true);
            rpgTexts.ItemLinks.Add(btnConditions, true);
            rpgTexts.ItemLinks.Add(btnLawInForce, true);
            rpgTexts.ItemLinks.Add(btnManageCategories, true);
            rpgTexts.Name = "rpgTexts";
            rpgTexts.Text = "טקסטים לקוד";
            // 
            // rpgExcel
            // 
            rpgExcel.AllowTextClipping = false;
            rpgExcel.CaptionButtonVisible = DevExpress.Utils.DefaultBoolean.False;
            rpgExcel.ItemLinks.Add(btnExportExcel);
            rpgExcel.ItemLinks.Add(btnExportCodes, true);
            rpgExcel.ItemLinks.Add(btnImportCodes, true);
            rpgExcel.Name = "rpgExcel";
            rpgExcel.Text = "יצוא ויבוא נתונים באמצעות אקסל";
            // 
            // rpgScreen
            // 
            rpgScreen.AllowTextClipping = false;
            rpgScreen.CaptionButtonVisible = DevExpress.Utils.DefaultBoolean.False;
            rpgScreen.ItemLinks.Add(btnClose);
            rpgScreen.Name = "rpgScreen";
            // 
            // splitCodes
            // 
            splitCodes.Dock = DockStyle.Fill;
            splitCodes.Location = new Point(0, 122);
            splitCodes.Name = "splitCodes";
            // 
            // splitCodes.Panel1
            // 
            splitCodes.Panel1.Controls.Add(grpCodes);
            splitCodes.Panel1.RightToLeft = RightToLeft.Yes;
            splitCodes.Panel1MinSize = 320;
            // 
            // splitCodes.Panel2
            // 
            splitCodes.Panel2.Controls.Add(grpRates);
            splitCodes.Panel2.RightToLeft = RightToLeft.Yes;
            splitCodes.Panel2MinSize = 260;
            splitCodes.RightToLeft = RightToLeft.Yes;
            splitCodes.Size = new Size(1398, 403);
            splitCodes.SplitterDistance = 861;
            splitCodes.SplitterWidth = 6;
            splitCodes.TabIndex = 0;
            // 
            // grpCodes
            // 
            grpCodes.Controls.Add(gridControl1);
            grpCodes.Controls.Add(panelRowCount);
            grpCodes.Dock = DockStyle.Fill;
            grpCodes.Location = new Point(0, 0);
            grpCodes.Name = "grpCodes";
            grpCodes.Size = new Size(861, 403);
            grpCodes.TabIndex = 0;
            grpCodes.Text = "קודי הנחה";
            // 
            // gridControl1
            // 
            gridControl1.Dock = DockStyle.Fill;
            gridControl1.Location = new Point(2, 28);
            gridControl1.MainView = gridView1;
            gridControl1.Name = "gridControl1";
            gridControl1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { repositoryItemCheckEdit1, repositoryItemComboGroupCode, repositoryItemComboLegallDiscountCode, repositoryItemComboMunicipalDiscountCode });
            gridControl1.Size = new Size(857, 349);
            gridControl1.TabIndex = 0;
            gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.Appearance.HeaderPanel.Font = new Font("Tahoma", 9F);
            gridView1.Appearance.HeaderPanel.Options.UseFont = true;
            gridView1.Appearance.HeaderPanel.Options.UseTextOptions = true;
            gridView1.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gridView1.Appearance.Row.Options.UseTextOptions = true;
            gridView1.Appearance.Row.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colIsSelected, colID, colCategories, colMunicipalDiscountCode, colDiscountCode, colGroupCode, colDiscountName, colMandatory, colDocuments });
            gridView1.GridControl = gridControl1;
            gridView1.Name = "gridView1";
            gridView1.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.True;
            gridView1.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.Click;
            gridView1.OptionsView.NewItemRowPosition = NewItemRowPosition.Top;
            gridView1.OptionsView.ShowGroupPanel = false;
            gridView1.RowStyle += gridView1_RowStyle;
            gridView1.FocusedRowChanged += gridView1_FocusedRowChanged;
            gridView1.CellValueChanged += gridView1_CellValueChanged;
            // 
            // colIsSelected
            // 
            colIsSelected.Caption = "בחר";
            colIsSelected.ColumnEdit = repositoryItemCheckEdit1;
            colIsSelected.FieldName = "IsSelected";
            colIsSelected.MinWidth = 25;
            colIsSelected.Name = "colIsSelected";
            colIsSelected.OptionsEditForm.Visible = DevExpress.Utils.DefaultBoolean.False;
            colIsSelected.Visible = true;
            colIsSelected.VisibleIndex = 0;
            colIsSelected.Width = 49;
            // 
            // repositoryItemCheckEdit1
            // 
            repositoryItemCheckEdit1.AutoHeight = false;
            repositoryItemCheckEdit1.Name = "repositoryItemCheckEdit1";
            repositoryItemCheckEdit1.NullStyle = DevExpress.XtraEditors.Controls.StyleIndeterminate.Unchecked;
            // 
            // colID
            // 
            colID.Caption = "ID";
            colID.FieldName = "ID";
            colID.MinWidth = 25;
            colID.Name = "colID";
            colID.OptionsColumn.ReadOnly = true;
            // 
            // colCategories
            // 
            colCategories.Caption = "קטגוריה";
            colCategories.FieldName = "Categories";
            colCategories.MinWidth = 25;
            colCategories.Name = "colCategories";
            colCategories.Visible = true;
            colCategories.VisibleIndex = 1;
            colCategories.Width = 119;
            // 
            // colMunicipalDiscountCode
            // 
            colMunicipalDiscountCode.Caption = "קוד ת.גביה";
            colMunicipalDiscountCode.ColumnEdit = repositoryItemComboMunicipalDiscountCode;
            colMunicipalDiscountCode.FieldName = "MunicipalDiscountCode";
            colMunicipalDiscountCode.MinWidth = 25;
            colMunicipalDiscountCode.Name = "colMunicipalDiscountCode";
            colMunicipalDiscountCode.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.CheckedList;
            colMunicipalDiscountCode.Visible = true;
            colMunicipalDiscountCode.VisibleIndex = 3;
            colMunicipalDiscountCode.Width = 87;
            // 
            // repositoryItemComboMunicipalDiscountCode
            // 
            repositoryItemComboMunicipalDiscountCode.AutoHeight = false;
            repositoryItemComboMunicipalDiscountCode.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            repositoryItemComboMunicipalDiscountCode.Name = "repositoryItemComboMunicipalDiscountCode";
            // 
            // colDiscountCode
            // 
            colDiscountCode.Caption = "קוד הנחה";
            colDiscountCode.ColumnEdit = repositoryItemComboLegallDiscountCode;
            colDiscountCode.FieldName = "LegallDiscountCode";
            colDiscountCode.MinWidth = 25;
            colDiscountCode.Name = "colDiscountCode";
            colDiscountCode.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.CheckedList;
            colDiscountCode.Visible = true;
            colDiscountCode.VisibleIndex = 4;
            colDiscountCode.Width = 72;
            // 
            // repositoryItemComboLegallDiscountCode
            // 
            repositoryItemComboLegallDiscountCode.AutoHeight = false;
            repositoryItemComboLegallDiscountCode.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            repositoryItemComboLegallDiscountCode.Name = "repositoryItemComboLegallDiscountCode";
            // 
            // colGroupCode
            // 
            colGroupCode.Caption = "קוד קבוצה";
            colGroupCode.ColumnEdit = repositoryItemComboGroupCode;
            colGroupCode.FieldName = "GroupCode";
            colGroupCode.MinWidth = 25;
            colGroupCode.Name = "colGroupCode";
            colGroupCode.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.CheckedList;
            colGroupCode.Visible = true;
            colGroupCode.VisibleIndex = 2;
            colGroupCode.Width = 86;
            // 
            // repositoryItemComboGroupCode
            // 
            repositoryItemComboGroupCode.AutoHeight = false;
            repositoryItemComboGroupCode.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            repositoryItemComboGroupCode.Name = "repositoryItemComboGroupCode";
            // 
            // colDiscountName
            // 
            colDiscountName.Caption = "תאור הנחה";
            colDiscountName.FieldName = "DiscountName";
            colDiscountName.MinWidth = 25;
            colDiscountName.Name = "colDiscountName";
            colDiscountName.Visible = true;
            colDiscountName.VisibleIndex = 5;
            colDiscountName.Width = 194;
            // 
            // colMandatory
            // 
            colMandatory.Caption = "חובה/רשות";
            colMandatory.FieldName = "Mandatory";
            colMandatory.MinWidth = 25;
            colMandatory.Name = "colMandatory";
            colMandatory.Visible = true;
            colMandatory.VisibleIndex = 6;
            colMandatory.Width = 77;
            // 
            // colDocuments
            // 
            colDocuments.Caption = "מסמכים נדרשים";
            colDocuments.FieldName = "Documents";
            colDocuments.MinWidth = 25;
            colDocuments.Name = "colDocuments";
            // 
            // grpRates
            // 
            grpRates.Controls.Add(gridRates);
            grpRates.Dock = DockStyle.Fill;
            grpRates.Location = new Point(0, 0);
            grpRates.Name = "grpRates";
            grpRates.Size = new Size(531, 403);
            grpRates.TabIndex = 0;
            grpRates.Text = "גרסאות תעריף";
            // 
            // gridRates
            // 
            gridRates.Dock = DockStyle.Fill;
            gridRates.Location = new Point(2, 28);
            gridRates.MainView = gridViewRates;
            gridRates.Name = "gridRates";
            gridRates.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { repositoryItemRateDate });
            gridRates.Size = new Size(527, 373);
            gridRates.TabIndex = 0;
            gridRates.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewRates });
            // 
            // gridViewRates
            // 
            gridViewRates.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colRateValidityDate, colRateDiscountPercent, colRatePreviousPercent, colRateMaximumDiscount, colRateMaximumArea, colRateId, colRateDiscountCodeId });
            gridViewRates.GridControl = gridRates;
            gridViewRates.Name = "gridViewRates";
            gridViewRates.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True;
            gridViewRates.OptionsNavigation.AutoFocusNewRow = true;
            gridViewRates.OptionsView.NewItemRowPosition = NewItemRowPosition.Bottom;
            gridViewRates.OptionsView.ShowGroupPanel = false;
            gridViewRates.InitNewRow += gridViewRates_InitNewRow;
            gridViewRates.CellValueChanged += gridViewRates_CellValueChanged;
            gridViewRates.RowDeleted += gridViewRates_RowDeleted;
            // 
            // colRateValidityDate
            // 
            colRateValidityDate.Caption = "בתוקף מתאריך";
            colRateValidityDate.ColumnEdit = repositoryItemRateDate;
            colRateValidityDate.FieldName = "ValidityDate";
            colRateValidityDate.Name = "colRateValidityDate";
            colRateValidityDate.Visible = true;
            colRateValidityDate.VisibleIndex = 0;
            colRateValidityDate.Width = 110;
            // 
            // repositoryItemRateDate
            // 
            repositoryItemRateDate.AutoHeight = false;
            repositoryItemRateDate.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            repositoryItemRateDate.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            repositoryItemRateDate.DisplayFormat.FormatString = "dd/MM/yyyy";
            repositoryItemRateDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            repositoryItemRateDate.EditFormat.FormatString = "dd/MM/yyyy";
            repositoryItemRateDate.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            repositoryItemRateDate.Mask.UseMaskAsDisplayFormat = true;
            repositoryItemRateDate.Name = "repositoryItemRateDate";
            // 
            // colRateDiscountPercent
            // 
            colRateDiscountPercent.AppearanceCell.Options.UseTextOptions = true;
            colRateDiscountPercent.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            colRateDiscountPercent.Caption = "אחוז הנחה";
            colRateDiscountPercent.DisplayFormat.FormatString = "P0";
            colRateDiscountPercent.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colRateDiscountPercent.FieldName = "DiscountPercent";
            colRateDiscountPercent.Name = "colRateDiscountPercent";
            colRateDiscountPercent.Visible = true;
            colRateDiscountPercent.VisibleIndex = 1;
            colRateDiscountPercent.Width = 90;
            // 
            // colRatePreviousPercent
            // 
            colRatePreviousPercent.AppearanceCell.Options.UseTextOptions = true;
            colRatePreviousPercent.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            colRatePreviousPercent.Caption = "אחוז הנחה קודם";
            colRatePreviousPercent.DisplayFormat.FormatString = "P0";
            colRatePreviousPercent.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colRatePreviousPercent.FieldName = "PreviousDiscountPercent";
            colRatePreviousPercent.Name = "colRatePreviousPercent";
            colRatePreviousPercent.Visible = true;
            colRatePreviousPercent.VisibleIndex = 2;
            colRatePreviousPercent.Width = 110;
            // 
            // colRateMaximumDiscount
            // 
            colRateMaximumDiscount.AppearanceCell.Options.UseTextOptions = true;
            colRateMaximumDiscount.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            colRateMaximumDiscount.Caption = "מקסימום הנחה";
            colRateMaximumDiscount.DisplayFormat.FormatString = "P0";
            colRateMaximumDiscount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colRateMaximumDiscount.FieldName = "MaximumDiscount";
            colRateMaximumDiscount.Name = "colRateMaximumDiscount";
            colRateMaximumDiscount.Visible = true;
            colRateMaximumDiscount.VisibleIndex = 3;
            colRateMaximumDiscount.Width = 100;
            // 
            // colRateMaximumArea
            // 
            colRateMaximumArea.AppearanceCell.Options.UseTextOptions = true;
            colRateMaximumArea.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            colRateMaximumArea.Caption = "מקסימום שטח";
            colRateMaximumArea.DisplayFormat.FormatString = "N2";
            colRateMaximumArea.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colRateMaximumArea.FieldName = "MaximumArea";
            colRateMaximumArea.Name = "colRateMaximumArea";
            colRateMaximumArea.Visible = true;
            colRateMaximumArea.VisibleIndex = 4;
            colRateMaximumArea.Width = 100;
            // 
            // colRateId
            // 
            colRateId.FieldName = "ID";
            colRateId.Name = "colRateId";
            // 
            // colRateDiscountCodeId
            // 
            colRateDiscountCodeId.FieldName = "DiscountCodeId";
            colRateDiscountCodeId.Name = "colRateDiscountCodeId";
            // 
            // frDiscountsCodes
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1398, 525);
            Controls.Add(splitCodes);
            Controls.Add(ribbonControl);
            IconOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("frDiscountsCodes.IconOptions.SvgImage");
            MinimumSize = new Size(600, 400);
            Name = "frDiscountsCodes";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "קודי הנחות";
            ((System.ComponentModel.ISupportInitialize)panelRowCount).EndInit();
            panelRowCount.ResumeLayout(false);
            panelRowCount.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ribbonControl).EndInit();
            splitCodes.Panel1.ResumeLayout(false);
            splitCodes.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitCodes).EndInit();
            splitCodes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grpCodes).EndInit();
            grpCodes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemCheckEdit1).EndInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemComboMunicipalDiscountCode).EndInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemComboLegallDiscountCode).EndInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemComboGroupCode).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpRates).EndInit();
            grpRates.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridRates).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewRates).EndInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemRateDate.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemRateDate).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.BarButtonItem     btnDocuments;
        private DevExpress.XtraBars.BarButtonItem     btnManageCategories;
        private DevExpress.XtraBars.BarButtonItem     btnRemark;
        private DevExpress.XtraBars.BarButtonItem     btnRules;
        private DevExpress.XtraBars.BarButtonItem     btnConditions;
        private DevExpress.XtraBars.BarButtonItem     btnLawInForce;
        private DevExpress.XtraBars.BarButtonItem     btnExportExcel;
        private DevExpress.XtraEditors.Repository.RepositoryItemComboBox repositoryItemComboGroupCode;
        private DevExpress.XtraEditors.Repository.RepositoryItemComboBox repositoryItemComboLegallDiscountCode;
        private DevExpress.XtraEditors.Repository.RepositoryItemComboBox repositoryItemComboMunicipalDiscountCode;
        private DevExpress.XtraGrid.Columns.GridColumn colIsSelected;
        private DevExpress.XtraGrid.Columns.GridColumn colID;
        private DevExpress.XtraGrid.Columns.GridColumn colCategories;
        private DevExpress.XtraGrid.Columns.GridColumn colMunicipalDiscountCode;
        private DevExpress.XtraGrid.Columns.GridColumn colDiscountCode;
        private DevExpress.XtraGrid.Columns.GridColumn colGroupCode;
        private DevExpress.XtraGrid.Columns.GridColumn colDiscountName;
        private DevExpress.XtraGrid.Columns.GridColumn colMandatory;
        private DevExpress.XtraGrid.Columns.GridColumn colDocuments;
    }
}

