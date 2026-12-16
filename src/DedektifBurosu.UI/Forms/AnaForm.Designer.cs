namespace DedektifBurosu.UI.Forms;

partial class AnaForm
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        elmBuro = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        elmEgitim = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        elmDedektifler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        menu = new DevExpress.XtraBars.Navigation.AccordionControl();
        lblMarka = new DevExpress.XtraEditors.LabelControl();
        pnlMenu = new DevExpress.XtraEditors.PanelControl();
        lblSayfa = new DevExpress.XtraEditors.LabelControl();
        lblOzet = new DevExpress.XtraEditors.LabelControl();
        btnVakaYeni = new DevExpress.XtraEditors.SimpleButton();
        btnBulmacaYukle = new DevExpress.XtraEditors.SimpleButton();
        btnExcel = new DevExpress.XtraEditors.SimpleButton();
        btnDedektifYeni = new DevExpress.XtraEditors.SimpleButton();
        stkAna = new DevExpress.Utils.Layout.StackPanel();
        pnlBaslik = new DevExpress.XtraEditors.PanelControl();
        araVaka = new DevExpress.XtraEditors.SearchControl();
        chkTumu = new DevExpress.XtraEditors.CheckButton();
        chkAcik = new DevExpress.XtraEditors.CheckButton();
        chkCozulen = new DevExpress.XtraEditors.CheckButton();
        btnVakaDosya = new DevExpress.XtraEditors.SimpleButton();
        btnVakaIslem = new DevExpress.XtraEditors.DropDownButton();
        stkVaka = new DevExpress.Utils.Layout.StackPanel();
        pnlVakaArac = new DevExpress.XtraEditors.PanelControl();
        gridVaka = new DevExpress.XtraGrid.GridControl();
        viewVaka = new DevExpress.XtraGrid.Views.Grid.GridView();
        colVakaBaslik = new DevExpress.XtraGrid.Columns.GridColumn();
        colVakaTur = new DevExpress.XtraGrid.Columns.GridColumn();
        colVakaAcilisTarihi = new DevExpress.XtraGrid.Columns.GridColumn();
        colVakaDedektif = new DevExpress.XtraGrid.Columns.GridColumn();
        colVakaSupheliSayisi = new DevExpress.XtraGrid.Columns.GridColumn();
        colVakaDelilSayisi = new DevExpress.XtraGrid.Columns.GridColumn();
        colVakaDurum = new DevExpress.XtraGrid.Columns.GridColumn();
        pnlVakalar = new DevExpress.XtraEditors.PanelControl();
        araDedektif = new DevExpress.XtraEditors.SearchControl();
        btnDedektifIslem = new DevExpress.XtraEditors.DropDownButton();
        btnDedektifRapor = new DevExpress.XtraEditors.SimpleButton();
        stkDedektif = new DevExpress.Utils.Layout.StackPanel();
        pnlDedektifArac = new DevExpress.XtraEditors.PanelControl();
        gridDedektif = new DevExpress.XtraGrid.GridControl();
        viewDedektif = new DevExpress.XtraGrid.Views.Grid.GridView();
        colDedektifTamAd = new DevExpress.XtraGrid.Columns.GridColumn();
        colDedektifRutbe = new DevExpress.XtraGrid.Columns.GridColumn();
        colDedektifAcikVaka = new DevExpress.XtraGrid.Columns.GridColumn();
        colDedektifKapattigiVaka = new DevExpress.XtraGrid.Columns.GridColumn();
        colDedektifEgitimVaka = new DevExpress.XtraGrid.Columns.GridColumn();
        colDedektifDogru = new DevExpress.XtraGrid.Columns.GridColumn();
        colDedektifYanlis = new DevExpress.XtraGrid.Columns.GridColumn();
        pnlDedektifler = new DevExpress.XtraEditors.PanelControl();
        btnVakaDuzenle = new DevExpress.XtraBars.BarButtonItem();
        btnVakaKapat = new DevExpress.XtraBars.BarButtonItem();
        btnVakaRapor = new DevExpress.XtraBars.BarButtonItem();
        btnVakaSil = new DevExpress.XtraBars.BarButtonItem();
        btnDedektifDuzenle = new DevExpress.XtraBars.BarButtonItem();
        btnDedektifSil = new DevExpress.XtraBars.BarButtonItem();
        popupVaka = new DevExpress.XtraBars.PopupMenu(components);
        popupDedektif = new DevExpress.XtraBars.PopupMenu(components);
        barManager = new DevExpress.XtraBars.BarManager(components);
        ((System.ComponentModel.ISupportInitialize)menu).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlMenu).BeginInit();
        ((System.ComponentModel.ISupportInitialize)stkAna).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlBaslik).BeginInit();
        ((System.ComponentModel.ISupportInitialize)araVaka.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)stkVaka).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlVakaArac).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridVaka).BeginInit();
        ((System.ComponentModel.ISupportInitialize)viewVaka).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlVakalar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)araDedektif.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)stkDedektif).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlDedektifArac).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridDedektif).BeginInit();
        ((System.ComponentModel.ISupportInitialize)viewDedektif).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlDedektifler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)popupVaka).BeginInit();
        ((System.ComponentModel.ISupportInitialize)popupDedektif).BeginInit();
        ((System.ComponentModel.ISupportInitialize)barManager).BeginInit();
        pnlMenu.SuspendLayout();
        stkAna.SuspendLayout();
        pnlBaslik.SuspendLayout();
        stkVaka.SuspendLayout();
        pnlVakaArac.SuspendLayout();
        pnlVakalar.SuspendLayout();
        stkDedektif.SuspendLayout();
        pnlDedektifArac.SuspendLayout();
        pnlDedektifler.SuspendLayout();
        SuspendLayout();
        // 
        // elmBuro
        // 
        elmBuro.Name = "elmBuro";
        elmBuro.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
        elmBuro.Text = "Büro Vakaları";
        // 
        // elmEgitim
        // 
        elmEgitim.Name = "elmEgitim";
        elmEgitim.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
        elmEgitim.Text = "Eğitim Vakaları";
        // 
        // elmDedektifler
        // 
        elmDedektifler.Name = "elmDedektifler";
        elmDedektifler.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
        elmDedektifler.Text = "Dedektifler";
        // 
        // menu
        // 
        menu.AllowItemSelection = true;
        menu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        menu.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] { elmBuro, elmEgitim, elmDedektifler });
        menu.Location = new Point(0, 84);
        menu.Name = "menu";
        menu.ScrollBarMode = DevExpress.XtraBars.Navigation.ScrollBarMode.Hidden;
        menu.Size = new Size(240, 716);
        menu.ViewType = DevExpress.XtraBars.Navigation.AccordionControlViewType.Standard;
        menu.SelectedElementChanged += menu_SelectedElementChanged;
        // 
        // lblMarka
        // 
        lblMarka.Appearance.Font = new Font("Segoe UI Semibold", 13F);
        lblMarka.Appearance.Options.UseFont = true;
        lblMarka.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblMarka.Dock = DockStyle.Top;
        lblMarka.Name = "lblMarka";
        lblMarka.Padding = new Padding(15, 0, 8, 0);
        lblMarka.Size = new Size(220, 84);
        lblMarka.Text = "Dedektif Bürosu";
        // 
        // pnlMenu
        // 
        pnlMenu.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlMenu.Controls.Add(menu);
        pnlMenu.Controls.Add(lblMarka);
        pnlMenu.Dock = DockStyle.Left;
        pnlMenu.Name = "pnlMenu";
        pnlMenu.Size = new Size(220, 800);
        // 
        // lblSayfa
        // 
        lblSayfa.Appearance.Font = new Font("Segoe UI Semibold", 18F);
        lblSayfa.Appearance.Options.UseFont = true;
        lblSayfa.Location = new Point(22, 14);
        lblSayfa.Name = "lblSayfa";
        lblSayfa.Size = new Size(170, 41);
        lblSayfa.Text = "Büro Vakaları";
        // 
        // lblOzet
        // 
        lblOzet.Location = new Point(24, 56);
        lblOzet.Name = "lblOzet";
        lblOzet.Size = new Size(120, 21);
        lblOzet.Text = "Özet";
        // 
        // btnVakaYeni
        // 
        btnVakaYeni.Margin = new Padding(4, 3, 4, 3);
        btnVakaYeni.Name = "btnVakaYeni";
        btnVakaYeni.Size = new Size(130, 36);
        btnVakaYeni.Text = "Yeni Vaka";
        btnVakaYeni.Click += btnVakaYeni_Click;
        // 
        // btnBulmacaYukle
        // 
        btnBulmacaYukle.Margin = new Padding(4, 3, 4, 3);
        btnBulmacaYukle.Name = "btnBulmacaYukle";
        btnBulmacaYukle.Size = new Size(130, 36);
        btnBulmacaYukle.Text = "Vaka Yükle";
        btnBulmacaYukle.Click += btnBulmacaYukle_Click;
        // 
        // btnExcel
        // 
        btnExcel.Margin = new Padding(4, 3, 4, 3);
        btnExcel.Name = "btnExcel";
        btnExcel.Size = new Size(130, 36);
        btnExcel.Text = "Excel'e Aktar";
        btnExcel.Click += btnExcel_Click;
        // 
        // btnDedektifYeni
        // 
        btnDedektifYeni.Margin = new Padding(4, 3, 4, 3);
        btnDedektifYeni.Name = "btnDedektifYeni";
        btnDedektifYeni.Size = new Size(140, 36);
        btnDedektifYeni.Text = "Yeni Dedektif";
        btnDedektifYeni.Click += btnDedektifYeni_Click;
        // 
        // stkAna
        // 
        stkAna.Controls.Add(btnVakaYeni);
        stkAna.Controls.Add(btnBulmacaYukle);
        stkAna.Controls.Add(btnExcel);
        stkAna.Controls.Add(btnDedektifYeni);
        stkAna.Dock = DockStyle.Right;
        stkAna.LayoutDirection = DevExpress.Utils.Layout.StackPanelLayoutDirection.RightToLeft;
        stkAna.Name = "stkAna";
        stkAna.Padding = new Padding(0, 0, 18, 0);
        stkAna.Size = new Size(560, 92);
        // 
        // pnlBaslik
        // 
        pnlBaslik.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlBaslik.Controls.Add(lblSayfa);
        pnlBaslik.Controls.Add(lblOzet);
        pnlBaslik.Controls.Add(stkAna);
        pnlBaslik.Dock = DockStyle.Top;
        pnlBaslik.Name = "pnlBaslik";
        pnlBaslik.Size = new Size(980, 92);
        // 
        // araVaka
        // 
        araVaka.Client = gridVaka;
        araVaka.Location = new Point(0, 9);
        araVaka.Name = "araVaka";
        araVaka.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Repository.ClearButton(), new DevExpress.XtraEditors.Repository.SearchButton() });
        araVaka.Properties.Client = gridVaka;
        araVaka.Properties.NullValuePrompt = "Vaka, tür, dedektif veya durum ara";
        araVaka.Size = new Size(250, 34);
        // 
        // chkTumu
        // 
        chkTumu.Checked = true;
        chkTumu.GroupIndex = 1;
        chkTumu.Location = new Point(266, 8);
        chkTumu.Name = "chkTumu";
        chkTumu.Size = new Size(76, 36);
        chkTumu.Text = "Tümü";
        chkTumu.CheckedChanged += VakaFiltresi_CheckedChanged;
        // 
        // chkAcik
        // 
        chkAcik.GroupIndex = 1;
        chkAcik.Location = new Point(344, 8);
        chkAcik.Name = "chkAcik";
        chkAcik.Size = new Size(76, 36);
        chkAcik.Text = "Açık";
        chkAcik.CheckedChanged += VakaFiltresi_CheckedChanged;
        // 
        // chkCozulen
        // 
        chkCozulen.GroupIndex = 1;
        chkCozulen.Location = new Point(422, 8);
        chkCozulen.Name = "chkCozulen";
        chkCozulen.Size = new Size(90, 36);
        chkCozulen.Text = "Çözülen";
        chkCozulen.CheckedChanged += VakaFiltresi_CheckedChanged;
        // 
        // btnVakaDosya
        // 
        btnVakaDosya.Margin = new Padding(4, 3, 4, 3);
        btnVakaDosya.Name = "btnVakaDosya";
        btnVakaDosya.Size = new Size(120, 36);
        btnVakaDosya.Text = "Dosyayı Aç";
        btnVakaDosya.Click += btnVakaDosya_Click;
        // 
        // btnVakaIslem
        // 
        btnVakaIslem.Margin = new Padding(4, 3, 0, 3);
        btnVakaIslem.Name = "btnVakaIslem";
        btnVakaIslem.Size = new Size(120, 36);
        btnVakaIslem.Text = "İşlemler";
        btnVakaIslem.DropDownArrowStyle = DevExpress.XtraEditors.DropDownArrowStyle.Show;
        btnVakaIslem.DropDownControl = popupVaka;
        // 
        // stkVaka
        // 
        stkVaka.Controls.Add(btnVakaIslem);
        stkVaka.Controls.Add(btnVakaDosya);
        stkVaka.Dock = DockStyle.Right;
        stkVaka.LayoutDirection = DevExpress.Utils.Layout.StackPanelLayoutDirection.RightToLeft;
        stkVaka.Name = "stkVaka";
        stkVaka.Padding = new Padding(0, 0, 0, 0);
        stkVaka.Size = new Size(300, 52);
        // 
        // pnlVakaArac
        // 
        pnlVakaArac.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlVakaArac.Controls.Add(araVaka);
        pnlVakaArac.Controls.Add(chkTumu);
        pnlVakaArac.Controls.Add(chkAcik);
        pnlVakaArac.Controls.Add(chkCozulen);
        pnlVakaArac.Controls.Add(stkVaka);
        pnlVakaArac.Dock = DockStyle.Top;
        pnlVakaArac.Name = "pnlVakaArac";
        pnlVakaArac.Size = new Size(980, 52);
        // 
        // gridVaka
        // 
        gridVaka.Dock = DockStyle.Fill;
        gridVaka.MainView = viewVaka;
        gridVaka.Name = "gridVaka";
        gridVaka.Size = new Size(980, 656);
        gridVaka.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewVaka });
        // 
        // viewVaka
        // 
        viewVaka.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colVakaBaslik, colVakaTur, colVakaAcilisTarihi, colVakaDedektif, colVakaSupheliSayisi, colVakaDelilSayisi, colVakaDurum });
        viewVaka.GridControl = gridVaka;
        viewVaka.Name = "viewVaka";
        viewVaka.OptionsBehavior.Editable = false;
        viewVaka.OptionsFind.FindFilterColumns = "Baslik;Tur;Dedektif;Durum";
        viewVaka.OptionsFind.ParserKind = DevExpress.Data.Filtering.FindPanelParserKind.And;
        viewVaka.OptionsMenu.EnableGroupPanelMenu = false;
        viewVaka.OptionsSelection.EnableAppearanceFocusedCell = false;
        viewVaka.OptionsView.ShowGroupPanel = false;
        viewVaka.OptionsView.ShowIndicator = false;
        viewVaka.RowCellStyle += viewVaka_RowCellStyle;
        viewVaka.PopupMenuShowing += viewVaka_PopupMenuShowing;
        viewVaka.KeyDown += viewVaka_KeyDown;
        viewVaka.DoubleClick += viewVaka_DoubleClick;
        // 
        // colVakaBaslik
        // 
        colVakaBaslik.Caption = "Vaka";
        colVakaBaslik.FieldName = "Baslik";
        colVakaBaslik.Name = "colVakaBaslik";
        colVakaBaslik.Visible = true;
        colVakaBaslik.VisibleIndex = 0;
        colVakaBaslik.Width = 300;
        // 
        // colVakaTur
        // 
        colVakaTur.Caption = "Tür";
        colVakaTur.FieldName = "Tur";
        colVakaTur.Name = "colVakaTur";
        colVakaTur.Visible = true;
        colVakaTur.VisibleIndex = 1;
        colVakaTur.Width = 120;
        // 
        // colVakaAcilisTarihi
        // 
        colVakaAcilisTarihi.Caption = "Açılış";
        colVakaAcilisTarihi.DisplayFormat.FormatString = "dd.MM.yyyy";
        colVakaAcilisTarihi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colVakaAcilisTarihi.FieldName = "AcilisTarihi";
        colVakaAcilisTarihi.Name = "colVakaAcilisTarihi";
        colVakaAcilisTarihi.Visible = true;
        colVakaAcilisTarihi.VisibleIndex = 2;
        colVakaAcilisTarihi.Width = 95;
        // 
        // colVakaDedektif
        // 
        colVakaDedektif.Caption = "Dedektif";
        colVakaDedektif.FieldName = "Dedektif";
        colVakaDedektif.Name = "colVakaDedektif";
        colVakaDedektif.Visible = true;
        colVakaDedektif.VisibleIndex = 3;
        colVakaDedektif.Width = 140;
        // 
        // colVakaSupheliSayisi
        // 
        colVakaSupheliSayisi.Caption = "Şüpheli";
        colVakaSupheliSayisi.FieldName = "SupheliSayisi";
        colVakaSupheliSayisi.Name = "colVakaSupheliSayisi";
        colVakaSupheliSayisi.Visible = true;
        colVakaSupheliSayisi.VisibleIndex = 4;
        colVakaSupheliSayisi.Width = 70;
        // 
        // colVakaDelilSayisi
        // 
        colVakaDelilSayisi.Caption = "Delil";
        colVakaDelilSayisi.FieldName = "DelilSayisi";
        colVakaDelilSayisi.Name = "colVakaDelilSayisi";
        colVakaDelilSayisi.Visible = true;
        colVakaDelilSayisi.VisibleIndex = 5;
        colVakaDelilSayisi.Width = 60;
        // 
        // colVakaDurum
        // 
        colVakaDurum.Caption = "Durum";
        colVakaDurum.FieldName = "Durum";
        colVakaDurum.Name = "colVakaDurum";
        colVakaDurum.Visible = true;
        colVakaDurum.VisibleIndex = 6;
        colVakaDurum.Width = 90;
        // 
        // pnlVakalar
        // 
        pnlVakalar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlVakalar.Controls.Add(gridVaka);
        pnlVakalar.Controls.Add(pnlVakaArac);
        pnlVakalar.Dock = DockStyle.Fill;
        pnlVakalar.Name = "pnlVakalar";
        pnlVakalar.Size = new Size(980, 708);
        pnlVakalar.Padding = new Padding(22, 0, 22, 18);
        // 
        // araDedektif
        // 
        araDedektif.Client = gridDedektif;
        araDedektif.Location = new Point(0, 9);
        araDedektif.Name = "araDedektif";
        araDedektif.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Repository.ClearButton(), new DevExpress.XtraEditors.Repository.SearchButton() });
        araDedektif.Properties.Client = gridDedektif;
        araDedektif.Properties.NullValuePrompt = "Dedektif veya rütbe ara";
        araDedektif.Size = new Size(250, 34);
        // 
        // btnDedektifIslem
        // 
        btnDedektifIslem.Margin = new Padding(4, 3, 0, 3);
        btnDedektifIslem.Name = "btnDedektifIslem";
        btnDedektifIslem.Size = new Size(120, 36);
        btnDedektifIslem.Text = "İşlemler";
        btnDedektifIslem.DropDownArrowStyle = DevExpress.XtraEditors.DropDownArrowStyle.Show;
        btnDedektifIslem.DropDownControl = popupDedektif;
        // 
        // btnDedektifRapor
        // 
        btnDedektifRapor.Margin = new Padding(4, 3, 4, 3);
        btnDedektifRapor.Name = "btnDedektifRapor";
        btnDedektifRapor.Size = new Size(160, 36);
        btnDedektifRapor.Text = "Performans Raporu";
        btnDedektifRapor.Click += btnDedektifRapor_Click;
        // 
        // stkDedektif
        // 
        stkDedektif.Controls.Add(btnDedektifIslem);
        stkDedektif.Controls.Add(btnDedektifRapor);
        stkDedektif.Dock = DockStyle.Right;
        stkDedektif.LayoutDirection = DevExpress.Utils.Layout.StackPanelLayoutDirection.RightToLeft;
        stkDedektif.Name = "stkDedektif";
        stkDedektif.Padding = new Padding(0, 0, 0, 0);
        stkDedektif.Size = new Size(340, 52);
        // 
        // pnlDedektifArac
        // 
        pnlDedektifArac.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlDedektifArac.Controls.Add(araDedektif);
        pnlDedektifArac.Controls.Add(stkDedektif);
        pnlDedektifArac.Dock = DockStyle.Top;
        pnlDedektifArac.Name = "pnlDedektifArac";
        pnlDedektifArac.Size = new Size(980, 52);
        // 
        // gridDedektif
        // 
        gridDedektif.Dock = DockStyle.Fill;
        gridDedektif.MainView = viewDedektif;
        gridDedektif.Name = "gridDedektif";
        gridDedektif.Size = new Size(980, 656);
        gridDedektif.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewDedektif });
        // 
        // viewDedektif
        // 
        viewDedektif.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colDedektifTamAd, colDedektifRutbe, colDedektifAcikVaka, colDedektifKapattigiVaka, colDedektifEgitimVaka, colDedektifDogru, colDedektifYanlis });
        viewDedektif.GridControl = gridDedektif;
        viewDedektif.Name = "viewDedektif";
        viewDedektif.OptionsBehavior.Editable = false;
        viewDedektif.OptionsFind.FindFilterColumns = "TamAd;Rutbe";
        viewDedektif.OptionsFind.ParserKind = DevExpress.Data.Filtering.FindPanelParserKind.And;
        viewDedektif.OptionsMenu.EnableGroupPanelMenu = false;
        viewDedektif.OptionsSelection.EnableAppearanceFocusedCell = false;
        viewDedektif.OptionsView.ShowGroupPanel = false;
        viewDedektif.OptionsView.ShowIndicator = false;
        viewDedektif.PopupMenuShowing += viewDedektif_PopupMenuShowing;
        viewDedektif.KeyDown += viewDedektif_KeyDown;
        viewDedektif.DoubleClick += viewDedektif_DoubleClick;
        // 
        // colDedektifTamAd
        // 
        colDedektifTamAd.Caption = "Ad Soyad";
        colDedektifTamAd.FieldName = "TamAd";
        colDedektifTamAd.Name = "colDedektifTamAd";
        colDedektifTamAd.Visible = true;
        colDedektifTamAd.VisibleIndex = 0;
        colDedektifTamAd.Width = 200;
        // 
        // colDedektifRutbe
        // 
        colDedektifRutbe.Caption = "Rütbe";
        colDedektifRutbe.FieldName = "Rutbe";
        colDedektifRutbe.Name = "colDedektifRutbe";
        colDedektifRutbe.Visible = true;
        colDedektifRutbe.VisibleIndex = 1;
        colDedektifRutbe.Width = 160;
        // 
        // colDedektifAcikVaka
        // 
        colDedektifAcikVaka.Caption = "Açık vaka";
        colDedektifAcikVaka.FieldName = "AcikVaka";
        colDedektifAcikVaka.Name = "colDedektifAcikVaka";
        colDedektifAcikVaka.Visible = true;
        colDedektifAcikVaka.VisibleIndex = 2;
        colDedektifAcikVaka.Width = 100;
        // 
        // colDedektifKapattigiVaka
        // 
        colDedektifKapattigiVaka.Caption = "Kapattığı vaka";
        colDedektifKapattigiVaka.FieldName = "KapattigiVaka";
        colDedektifKapattigiVaka.Name = "colDedektifKapattigiVaka";
        colDedektifKapattigiVaka.Visible = true;
        colDedektifKapattigiVaka.VisibleIndex = 3;
        colDedektifKapattigiVaka.Width = 110;
        // 
        // colDedektifEgitimVaka
        // 
        colDedektifEgitimVaka.Caption = "Eğitim vakası";
        colDedektifEgitimVaka.FieldName = "EgitimVaka";
        colDedektifEgitimVaka.Name = "colDedektifEgitimVaka";
        colDedektifEgitimVaka.Visible = true;
        colDedektifEgitimVaka.VisibleIndex = 4;
        colDedektifEgitimVaka.Width = 110;
        // 
        // colDedektifDogru
        // 
        colDedektifDogru.Caption = "Doğru çözdüğü";
        colDedektifDogru.FieldName = "DogruCozdugu";
        colDedektifDogru.Name = "colDedektifDogru";
        colDedektifDogru.Visible = true;
        colDedektifDogru.VisibleIndex = 5;
        colDedektifDogru.Width = 115;
        // 
        // colDedektifYanlis
        // 
        colDedektifYanlis.Caption = "Yanlış çözdüğü";
        colDedektifYanlis.FieldName = "YanlisCozdugu";
        colDedektifYanlis.Name = "colDedektifYanlis";
        colDedektifYanlis.Visible = true;
        colDedektifYanlis.VisibleIndex = 6;
        colDedektifYanlis.Width = 115;
        // 
        // pnlDedektifler
        // 
        pnlDedektifler.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlDedektifler.Controls.Add(gridDedektif);
        pnlDedektifler.Controls.Add(pnlDedektifArac);
        pnlDedektifler.Dock = DockStyle.Fill;
        pnlDedektifler.Name = "pnlDedektifler";
        pnlDedektifler.Size = new Size(980, 708);
        pnlDedektifler.Padding = new Padding(22, 0, 22, 18);
        pnlDedektifler.Visible = false;
        // 
        // btnVakaDuzenle
        // 
        btnVakaDuzenle.Caption = "Düzenle";
        btnVakaDuzenle.Id = 0;
        btnVakaDuzenle.Name = "btnVakaDuzenle";
        btnVakaDuzenle.ItemClick += btnVakaDuzenle_ItemClick;
        // 
        // btnVakaKapat
        // 
        btnVakaKapat.Caption = "Vakayı Kapat";
        btnVakaKapat.Id = 1;
        btnVakaKapat.Name = "btnVakaKapat";
        btnVakaKapat.ItemClick += btnVakaKapat_ItemClick;
        // 
        // btnVakaRapor
        // 
        btnVakaRapor.Caption = "Rapor";
        btnVakaRapor.Id = 2;
        btnVakaRapor.Name = "btnVakaRapor";
        btnVakaRapor.ItemClick += btnVakaRapor_ItemClick;
        // 
        // btnVakaSil
        // 
        btnVakaSil.Caption = "Sil";
        btnVakaSil.Id = 3;
        btnVakaSil.Name = "btnVakaSil";
        btnVakaSil.ItemClick += btnVakaSil_ItemClick;
        // 
        // btnDedektifDuzenle
        // 
        btnDedektifDuzenle.Caption = "Düzenle";
        btnDedektifDuzenle.Id = 4;
        btnDedektifDuzenle.Name = "btnDedektifDuzenle";
        btnDedektifDuzenle.ItemClick += btnDedektifDuzenle_ItemClick;
        // 
        // btnDedektifSil
        // 
        btnDedektifSil.Caption = "Sil";
        btnDedektifSil.Id = 5;
        btnDedektifSil.Name = "btnDedektifSil";
        btnDedektifSil.ItemClick += btnDedektifSil_ItemClick;
        // 
        // popupVaka
        // 
        popupVaka.BeforePopup += popupVaka_BeforePopup;
        popupVaka.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] { new DevExpress.XtraBars.LinkPersistInfo(btnVakaDuzenle), new DevExpress.XtraBars.LinkPersistInfo(btnVakaKapat), new DevExpress.XtraBars.LinkPersistInfo(btnVakaRapor, true), new DevExpress.XtraBars.LinkPersistInfo(btnVakaSil, true) });
        popupVaka.Manager = barManager;
        popupVaka.Name = "popupVaka";
        // 
        // popupDedektif
        // 
        popupDedektif.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] { new DevExpress.XtraBars.LinkPersistInfo(btnDedektifDuzenle), new DevExpress.XtraBars.LinkPersistInfo(btnDedektifSil, true) });
        popupDedektif.Manager = barManager;
        popupDedektif.Name = "popupDedektif";
        // 
        // barManager
        // 
        barManager.Form = this;
        barManager.Items.AddRange(new DevExpress.XtraBars.BarItem[] { btnVakaDuzenle, btnVakaKapat, btnVakaRapor, btnVakaSil, btnDedektifDuzenle, btnDedektifSil });
        barManager.MaxItemId = 6;
        // 
        // AnaForm
        // 
        AutoScaleDimensions = new SizeF(7F, 16F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1120, 690);
        Controls.Add(pnlVakalar);
        Controls.Add(pnlDedektifler);
        Controls.Add(pnlBaslik);
        Controls.Add(pnlMenu);
        Name = "AnaForm";
        MinimumSize = new Size(1060, 560);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Dedektif Bürosu Vaka Otomasyonu";
        ((System.ComponentModel.ISupportInitialize)menu).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlMenu).EndInit();
        ((System.ComponentModel.ISupportInitialize)stkAna).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlBaslik).EndInit();
        ((System.ComponentModel.ISupportInitialize)araVaka.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)stkVaka).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlVakaArac).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridVaka).EndInit();
        ((System.ComponentModel.ISupportInitialize)viewVaka).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlVakalar).EndInit();
        ((System.ComponentModel.ISupportInitialize)araDedektif.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)stkDedektif).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlDedektifArac).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridDedektif).EndInit();
        ((System.ComponentModel.ISupportInitialize)viewDedektif).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlDedektifler).EndInit();
        ((System.ComponentModel.ISupportInitialize)popupVaka).EndInit();
        ((System.ComponentModel.ISupportInitialize)popupDedektif).EndInit();
        ((System.ComponentModel.ISupportInitialize)barManager).EndInit();
        pnlMenu.ResumeLayout(false);
        stkAna.ResumeLayout(false);
        pnlBaslik.ResumeLayout(false);
        stkVaka.ResumeLayout(false);
        pnlVakaArac.ResumeLayout(false);
        pnlVakalar.ResumeLayout(false);
        stkDedektif.ResumeLayout(false);
        pnlDedektifArac.ResumeLayout(false);
        pnlDedektifler.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraBars.Navigation.AccordionControlElement elmBuro;
    private DevExpress.XtraBars.Navigation.AccordionControlElement elmEgitim;
    private DevExpress.XtraBars.Navigation.AccordionControlElement elmDedektifler;
    private DevExpress.XtraBars.Navigation.AccordionControl menu;
    private DevExpress.XtraEditors.LabelControl lblMarka;
    private DevExpress.XtraEditors.PanelControl pnlMenu;
    private DevExpress.XtraEditors.LabelControl lblSayfa;
    private DevExpress.XtraEditors.LabelControl lblOzet;
    private DevExpress.XtraEditors.SimpleButton btnVakaYeni;
    private DevExpress.XtraEditors.SimpleButton btnBulmacaYukle;
    private DevExpress.XtraEditors.SimpleButton btnExcel;
    private DevExpress.XtraEditors.SimpleButton btnDedektifYeni;
    private DevExpress.Utils.Layout.StackPanel stkAna;
    private DevExpress.XtraEditors.PanelControl pnlBaslik;
    private DevExpress.XtraEditors.SearchControl araVaka;
    private DevExpress.XtraEditors.CheckButton chkTumu;
    private DevExpress.XtraEditors.CheckButton chkAcik;
    private DevExpress.XtraEditors.CheckButton chkCozulen;
    private DevExpress.XtraEditors.SimpleButton btnVakaDosya;
    private DevExpress.XtraEditors.DropDownButton btnVakaIslem;
    private DevExpress.Utils.Layout.StackPanel stkVaka;
    private DevExpress.XtraEditors.PanelControl pnlVakaArac;
    private DevExpress.XtraGrid.GridControl gridVaka;
    private DevExpress.XtraGrid.Views.Grid.GridView viewVaka;
    private DevExpress.XtraGrid.Columns.GridColumn colVakaBaslik;
    private DevExpress.XtraGrid.Columns.GridColumn colVakaTur;
    private DevExpress.XtraGrid.Columns.GridColumn colVakaAcilisTarihi;
    private DevExpress.XtraGrid.Columns.GridColumn colVakaDedektif;
    private DevExpress.XtraGrid.Columns.GridColumn colVakaSupheliSayisi;
    private DevExpress.XtraGrid.Columns.GridColumn colVakaDelilSayisi;
    private DevExpress.XtraGrid.Columns.GridColumn colVakaDurum;
    private DevExpress.XtraEditors.PanelControl pnlVakalar;
    private DevExpress.XtraEditors.SearchControl araDedektif;
    private DevExpress.XtraEditors.DropDownButton btnDedektifIslem;
    private DevExpress.XtraEditors.SimpleButton btnDedektifRapor;
    private DevExpress.Utils.Layout.StackPanel stkDedektif;
    private DevExpress.XtraEditors.PanelControl pnlDedektifArac;
    private DevExpress.XtraGrid.GridControl gridDedektif;
    private DevExpress.XtraGrid.Views.Grid.GridView viewDedektif;
    private DevExpress.XtraGrid.Columns.GridColumn colDedektifTamAd;
    private DevExpress.XtraGrid.Columns.GridColumn colDedektifRutbe;
    private DevExpress.XtraGrid.Columns.GridColumn colDedektifAcikVaka;
    private DevExpress.XtraGrid.Columns.GridColumn colDedektifKapattigiVaka;
    private DevExpress.XtraGrid.Columns.GridColumn colDedektifEgitimVaka;
    private DevExpress.XtraGrid.Columns.GridColumn colDedektifDogru;
    private DevExpress.XtraGrid.Columns.GridColumn colDedektifYanlis;
    private DevExpress.XtraEditors.PanelControl pnlDedektifler;
    private DevExpress.XtraBars.BarButtonItem btnVakaDuzenle;
    private DevExpress.XtraBars.BarButtonItem btnVakaKapat;
    private DevExpress.XtraBars.BarButtonItem btnVakaRapor;
    private DevExpress.XtraBars.BarButtonItem btnVakaSil;
    private DevExpress.XtraBars.BarButtonItem btnDedektifDuzenle;
    private DevExpress.XtraBars.BarButtonItem btnDedektifSil;
    private DevExpress.XtraBars.PopupMenu popupVaka;
    private DevExpress.XtraBars.PopupMenu popupDedektif;
    private DevExpress.XtraBars.BarManager barManager;
}
