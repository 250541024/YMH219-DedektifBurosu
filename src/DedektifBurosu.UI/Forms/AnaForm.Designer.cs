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
        elmEkipler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        elmDedektifler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        menu = new DevExpress.XtraBars.Navigation.AccordionControl();
        lblMarka = new DevExpress.XtraEditors.LabelControl();
        tglKaranlik = new DevExpress.XtraEditors.ToggleSwitch();
        pnlMenu = new DevExpress.XtraEditors.PanelControl();
        lblSayfa = new DevExpress.XtraEditors.LabelControl();
        lblOzet = new DevExpress.XtraEditors.LabelControl();
        btnVakaYeni = new DevExpress.XtraEditors.SimpleButton();
        btnBulmacaYukle = new DevExpress.XtraEditors.SimpleButton();
        btnExcel = new DevExpress.XtraEditors.SimpleButton();
        btnEkipYeni = new DevExpress.XtraEditors.SimpleButton();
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
        colVakaEkip = new DevExpress.XtraGrid.Columns.GridColumn();
        colVakaDedektif = new DevExpress.XtraGrid.Columns.GridColumn();
        colVakaSupheliSayisi = new DevExpress.XtraGrid.Columns.GridColumn();
        colVakaDelilSayisi = new DevExpress.XtraGrid.Columns.GridColumn();
        colVakaDurum = new DevExpress.XtraGrid.Columns.GridColumn();
        colVakaCozen = new DevExpress.XtraGrid.Columns.GridColumn();
        colVakaBasarili = new DevExpress.XtraGrid.Columns.GridColumn();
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
        colDedektifEkip = new DevExpress.XtraGrid.Columns.GridColumn();
        colDedektifAcikVaka = new DevExpress.XtraGrid.Columns.GridColumn();
        colDedektifKapattigiVaka = new DevExpress.XtraGrid.Columns.GridColumn();
        colDedektifEgitimVaka = new DevExpress.XtraGrid.Columns.GridColumn();
        colDedektifDogru = new DevExpress.XtraGrid.Columns.GridColumn();
        colDedektifYanlis = new DevExpress.XtraGrid.Columns.GridColumn();
        pnlDedektifler = new DevExpress.XtraEditors.PanelControl();
        araEkip = new DevExpress.XtraEditors.SearchControl();
        btnEkipIslem = new DevExpress.XtraEditors.DropDownButton();
        stkEkip = new DevExpress.Utils.Layout.StackPanel();
        pnlEkipArac = new DevExpress.XtraEditors.PanelControl();
        gridEkip = new DevExpress.XtraGrid.GridControl();
        viewEkip = new DevExpress.XtraGrid.Views.Grid.GridView();
        colEkipAd = new DevExpress.XtraGrid.Columns.GridColumn();
        colEkipKidemli = new DevExpress.XtraGrid.Columns.GridColumn();
        colEkipDedektifler = new DevExpress.XtraGrid.Columns.GridColumn();
        colEkipStajyer = new DevExpress.XtraGrid.Columns.GridColumn();
        colEkipKadro = new DevExpress.XtraGrid.Columns.GridColumn();
        colEkipAcikVaka = new DevExpress.XtraGrid.Columns.GridColumn();
        colEkipCozdugu = new DevExpress.XtraGrid.Columns.GridColumn();
        pnlEkipler = new DevExpress.XtraEditors.PanelControl();
        btnVakaDuzenle = new DevExpress.XtraBars.BarButtonItem();
        btnVakaKapat = new DevExpress.XtraBars.BarButtonItem();
        btnVakaRapor = new DevExpress.XtraBars.BarButtonItem();
        btnVakaSil = new DevExpress.XtraBars.BarButtonItem();
        btnDedektifDuzenle = new DevExpress.XtraBars.BarButtonItem();
        btnDedektifSil = new DevExpress.XtraBars.BarButtonItem();
        btnEkipDuzenle = new DevExpress.XtraBars.BarButtonItem();
        btnEkipSil = new DevExpress.XtraBars.BarButtonItem();
        popupVaka = new DevExpress.XtraBars.PopupMenu(components);
        popupEkip = new DevExpress.XtraBars.PopupMenu(components);
        popupDedektif = new DevExpress.XtraBars.PopupMenu(components);
        barManager = new DevExpress.XtraBars.BarManager(components);
        ((System.ComponentModel.ISupportInitialize)menu).BeginInit();
        ((System.ComponentModel.ISupportInitialize)tglKaranlik.Properties).BeginInit();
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
        ((System.ComponentModel.ISupportInitialize)araEkip.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)stkEkip).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlEkipArac).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridEkip).BeginInit();
        ((System.ComponentModel.ISupportInitialize)viewEkip).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlEkipler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)popupVaka).BeginInit();
        ((System.ComponentModel.ISupportInitialize)popupEkip).BeginInit();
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
        stkEkip.SuspendLayout();
        pnlEkipArac.SuspendLayout();
        pnlEkipler.SuspendLayout();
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
        // elmEkipler
        // 
        elmEkipler.Name = "elmEkipler";
        elmEkipler.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
        elmEkipler.Text = "Ekipler";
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
        menu.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] { elmBuro, elmEgitim, elmEkipler, elmDedektifler });
        menu.Location = new Point(0, 84);
        menu.Name = "menu";
        menu.ScrollBarMode = DevExpress.XtraBars.Navigation.ScrollBarMode.Hidden;
        menu.Size = new Size(240, 660);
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
        // tglKaranlik
        // 
        tglKaranlik.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        tglKaranlik.Location = new Point(15, 756);
        tglKaranlik.Name = "tglKaranlik";
        tglKaranlik.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        tglKaranlik.Properties.OffText = "Karanlık mod";
        tglKaranlik.Properties.OnText = "Karanlık mod";
        tglKaranlik.Size = new Size(190, 28);
        // 
        // pnlMenu
        // 
        pnlMenu.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlMenu.Controls.Add(menu);
        pnlMenu.Controls.Add(tglKaranlik);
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
        // btnEkipYeni
        // 
        btnEkipYeni.Margin = new Padding(4, 3, 4, 3);
        btnEkipYeni.Name = "btnEkipYeni";
        btnEkipYeni.Size = new Size(130, 36);
        btnEkipYeni.Text = "Yeni Ekip";
        btnEkipYeni.Click += btnEkipYeni_Click;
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
        stkAna.Controls.Add(btnEkipYeni);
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
        araVaka.Properties.NullValuePrompt = "Vaka, tür, ekip veya durum ara";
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
        viewVaka.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colVakaBaslik, colVakaTur, colVakaAcilisTarihi, colVakaEkip, colVakaDedektif, colVakaSupheliSayisi, colVakaDelilSayisi, colVakaCozen, colVakaBasarili, colVakaDurum });
        viewVaka.GridControl = gridVaka;
        viewVaka.Name = "viewVaka";
        viewVaka.OptionsBehavior.Editable = false;
        viewVaka.OptionsFind.FindFilterColumns = "Baslik;Tur;Ekip;Dedektif;Durum";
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
        colVakaBaslik.Width = 280;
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
        // colVakaEkip
        // 
        colVakaEkip.Caption = "Ekip";
        colVakaEkip.FieldName = "Ekip";
        colVakaEkip.Name = "colVakaEkip";
        colVakaEkip.Visible = true;
        colVakaEkip.VisibleIndex = 3;
        colVakaEkip.Width = 90;
        // 
        // colVakaDedektif
        // 
        colVakaDedektif.Caption = "Sorumlu";
        colVakaDedektif.FieldName = "Dedektif";
        colVakaDedektif.Name = "colVakaDedektif";
        colVakaDedektif.Visible = true;
        colVakaDedektif.VisibleIndex = 4;
        colVakaDedektif.Width = 130;
        // 
        // colVakaSupheliSayisi
        // 
        colVakaSupheliSayisi.Caption = "Şüpheli";
        colVakaSupheliSayisi.FieldName = "SupheliSayisi";
        colVakaSupheliSayisi.Name = "colVakaSupheliSayisi";
        colVakaSupheliSayisi.Visible = true;
        colVakaSupheliSayisi.VisibleIndex = 5;
        colVakaSupheliSayisi.Width = 70;
        // 
        // colVakaDelilSayisi
        // 
        colVakaDelilSayisi.Caption = "Delil";
        colVakaDelilSayisi.FieldName = "DelilSayisi";
        colVakaDelilSayisi.Name = "colVakaDelilSayisi";
        colVakaDelilSayisi.Visible = true;
        colVakaDelilSayisi.VisibleIndex = 6;
        colVakaDelilSayisi.Width = 60;
        // 
        // colVakaDurum
        // 
        colVakaDurum.Caption = "Durum";
        colVakaDurum.FieldName = "Durum";
        colVakaDurum.Name = "colVakaDurum";
        colVakaDurum.Visible = true;
        colVakaDurum.VisibleIndex = 7;
        colVakaDurum.Width = 90;
        // 
        // colVakaCozen
        // 
        colVakaCozen.Caption = "Çözen";
        colVakaCozen.FieldName = "CozenSayisi";
        colVakaCozen.Name = "colVakaCozen";
        colVakaCozen.Width = 70;
        // 
        // colVakaBasarili
        // 
        colVakaBasarili.Caption = "Başarılı";
        colVakaBasarili.FieldName = "BasariliSayisi";
        colVakaBasarili.Name = "colVakaBasarili";
        colVakaBasarili.Width = 70;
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
        araDedektif.Properties.NullValuePrompt = "Dedektif, rütbe veya ekip ara";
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
        viewDedektif.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colDedektifTamAd, colDedektifRutbe, colDedektifEkip, colDedektifAcikVaka, colDedektifKapattigiVaka, colDedektifEgitimVaka, colDedektifDogru, colDedektifYanlis });
        viewDedektif.GridControl = gridDedektif;
        viewDedektif.Name = "viewDedektif";
        viewDedektif.OptionsBehavior.Editable = false;
        viewDedektif.OptionsFind.FindFilterColumns = "TamAd;Rutbe;Ekip";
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
        colDedektifTamAd.Width = 160;
        // 
        // colDedektifRutbe
        // 
        colDedektifRutbe.Caption = "Rütbe";
        colDedektifRutbe.FieldName = "Rutbe";
        colDedektifRutbe.Name = "colDedektifRutbe";
        colDedektifRutbe.Visible = true;
        colDedektifRutbe.VisibleIndex = 1;
        colDedektifRutbe.Width = 140;
        // 
        // colDedektifEkip
        // 
        colDedektifEkip.Caption = "Ekip";
        colDedektifEkip.FieldName = "Ekip";
        colDedektifEkip.Name = "colDedektifEkip";
        colDedektifEkip.Visible = true;
        colDedektifEkip.VisibleIndex = 2;
        colDedektifEkip.Width = 90;
        // 
        // colDedektifAcikVaka
        // 
        colDedektifAcikVaka.Caption = "Açık vaka";
        colDedektifAcikVaka.FieldName = "AcikVaka";
        colDedektifAcikVaka.Name = "colDedektifAcikVaka";
        colDedektifAcikVaka.Visible = true;
        colDedektifAcikVaka.VisibleIndex = 3;
        colDedektifAcikVaka.Width = 100;
        // 
        // colDedektifKapattigiVaka
        // 
        colDedektifKapattigiVaka.Caption = "Kapattığı vaka";
        colDedektifKapattigiVaka.FieldName = "KapattigiVaka";
        colDedektifKapattigiVaka.Name = "colDedektifKapattigiVaka";
        colDedektifKapattigiVaka.Visible = true;
        colDedektifKapattigiVaka.VisibleIndex = 4;
        colDedektifKapattigiVaka.Width = 110;
        // 
        // colDedektifEgitimVaka
        // 
        colDedektifEgitimVaka.Caption = "Eğitim vakası";
        colDedektifEgitimVaka.FieldName = "EgitimVaka";
        colDedektifEgitimVaka.Name = "colDedektifEgitimVaka";
        colDedektifEgitimVaka.Visible = true;
        colDedektifEgitimVaka.VisibleIndex = 5;
        colDedektifEgitimVaka.Width = 110;
        // 
        // colDedektifDogru
        // 
        colDedektifDogru.Caption = "Doğru çözüm";
        colDedektifDogru.FieldName = "DogruCozdugu";
        colDedektifDogru.Name = "colDedektifDogru";
        colDedektifDogru.Visible = true;
        colDedektifDogru.VisibleIndex = 6;
        colDedektifDogru.Width = 115;
        // 
        // colDedektifYanlis
        // 
        colDedektifYanlis.Caption = "Yanlış çözüm";
        colDedektifYanlis.FieldName = "YanlisCozdugu";
        colDedektifYanlis.Name = "colDedektifYanlis";
        colDedektifYanlis.Visible = true;
        colDedektifYanlis.VisibleIndex = 7;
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
        // araEkip
        // 
        araEkip.Client = gridEkip;
        araEkip.Location = new Point(0, 9);
        araEkip.Name = "araEkip";
        araEkip.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Repository.ClearButton(), new DevExpress.XtraEditors.Repository.SearchButton() });
        araEkip.Properties.Client = gridEkip;
        araEkip.Properties.NullValuePrompt = "Ekip veya üye ara";
        araEkip.Size = new Size(250, 34);
        // 
        // btnEkipIslem
        // 
        btnEkipIslem.Margin = new Padding(4, 3, 0, 3);
        btnEkipIslem.Name = "btnEkipIslem";
        btnEkipIslem.Size = new Size(120, 36);
        btnEkipIslem.Text = "İşlemler";
        btnEkipIslem.DropDownArrowStyle = DevExpress.XtraEditors.DropDownArrowStyle.Show;
        btnEkipIslem.DropDownControl = popupEkip;
        // 
        // stkEkip
        // 
        stkEkip.Controls.Add(btnEkipIslem);
        stkEkip.Dock = DockStyle.Right;
        stkEkip.LayoutDirection = DevExpress.Utils.Layout.StackPanelLayoutDirection.RightToLeft;
        stkEkip.Name = "stkEkip";
        stkEkip.Padding = new Padding(0, 0, 0, 0);
        stkEkip.Size = new Size(300, 52);
        // 
        // pnlEkipArac
        // 
        pnlEkipArac.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlEkipArac.Controls.Add(araEkip);
        pnlEkipArac.Controls.Add(stkEkip);
        pnlEkipArac.Dock = DockStyle.Top;
        pnlEkipArac.Name = "pnlEkipArac";
        pnlEkipArac.Size = new Size(980, 52);
        // 
        // gridEkip
        // 
        gridEkip.Dock = DockStyle.Fill;
        gridEkip.MainView = viewEkip;
        gridEkip.Name = "gridEkip";
        gridEkip.Size = new Size(980, 656);
        gridEkip.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewEkip });
        // 
        // viewEkip
        // 
        viewEkip.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colEkipAd, colEkipKidemli, colEkipDedektifler, colEkipStajyer, colEkipKadro, colEkipAcikVaka, colEkipCozdugu });
        viewEkip.GridControl = gridEkip;
        viewEkip.Name = "viewEkip";
        viewEkip.OptionsBehavior.Editable = false;
        viewEkip.OptionsFind.FindFilterColumns = "Ad;Kidemli;Dedektifler;Stajyer";
        viewEkip.OptionsFind.ParserKind = DevExpress.Data.Filtering.FindPanelParserKind.And;
        viewEkip.OptionsMenu.EnableGroupPanelMenu = false;
        viewEkip.OptionsSelection.EnableAppearanceFocusedCell = false;
        viewEkip.OptionsView.ShowGroupPanel = false;
        viewEkip.OptionsView.ShowIndicator = false;
        viewEkip.PopupMenuShowing += viewEkip_PopupMenuShowing;
        viewEkip.KeyDown += viewEkip_KeyDown;
        viewEkip.DoubleClick += viewEkip_DoubleClick;
        // 
        // colEkipAd
        // 
        colEkipAd.Caption = "Ekip";
        colEkipAd.FieldName = "Ad";
        colEkipAd.Name = "colEkipAd";
        colEkipAd.Visible = true;
        colEkipAd.VisibleIndex = 0;
        colEkipAd.Width = 90;
        // 
        // colEkipKidemli
        // 
        colEkipKidemli.Caption = "Kıdemli dedektif";
        colEkipKidemli.FieldName = "Kidemli";
        colEkipKidemli.Name = "colEkipKidemli";
        colEkipKidemli.Visible = true;
        colEkipKidemli.VisibleIndex = 1;
        colEkipKidemli.Width = 130;
        // 
        // colEkipDedektifler
        // 
        colEkipDedektifler.Caption = "Dedektifler";
        colEkipDedektifler.FieldName = "Dedektifler";
        colEkipDedektifler.Name = "colEkipDedektifler";
        colEkipDedektifler.Visible = true;
        colEkipDedektifler.VisibleIndex = 2;
        colEkipDedektifler.Width = 185;
        // 
        // colEkipStajyer
        // 
        colEkipStajyer.Caption = "Stajyer";
        colEkipStajyer.FieldName = "Stajyer";
        colEkipStajyer.Name = "colEkipStajyer";
        colEkipStajyer.Visible = true;
        colEkipStajyer.VisibleIndex = 3;
        colEkipStajyer.Width = 120;
        // 
        // colEkipKadro
        // 
        colEkipKadro.Caption = "Kadro";
        colEkipKadro.FieldName = "Kadro";
        colEkipKadro.Name = "colEkipKadro";
        colEkipKadro.Visible = true;
        colEkipKadro.VisibleIndex = 4;
        colEkipKadro.Width = 185;
        // 
        // colEkipAcikVaka
        // 
        colEkipAcikVaka.Caption = "Açık vaka";
        colEkipAcikVaka.FieldName = "AcikVaka";
        colEkipAcikVaka.Name = "colEkipAcikVaka";
        colEkipAcikVaka.Visible = true;
        colEkipAcikVaka.VisibleIndex = 5;
        colEkipAcikVaka.Width = 80;
        // 
        // colEkipCozdugu
        // 
        colEkipCozdugu.Caption = "Çözdüğü vaka";
        colEkipCozdugu.FieldName = "CozduguVaka";
        colEkipCozdugu.Name = "colEkipCozdugu";
        colEkipCozdugu.Visible = true;
        colEkipCozdugu.VisibleIndex = 6;
        colEkipCozdugu.Width = 105;
        // 
        // pnlEkipler
        // 
        pnlEkipler.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlEkipler.Controls.Add(gridEkip);
        pnlEkipler.Controls.Add(pnlEkipArac);
        pnlEkipler.Dock = DockStyle.Fill;
        pnlEkipler.Name = "pnlEkipler";
        pnlEkipler.Size = new Size(980, 708);
        pnlEkipler.Padding = new Padding(22, 0, 22, 18);
        pnlEkipler.Visible = false;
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
        // btnEkipDuzenle
        // 
        btnEkipDuzenle.Caption = "Düzenle";
        btnEkipDuzenle.Id = 6;
        btnEkipDuzenle.Name = "btnEkipDuzenle";
        btnEkipDuzenle.ItemClick += btnEkipDuzenle_ItemClick;
        // 
        // btnEkipSil
        // 
        btnEkipSil.Caption = "Sil";
        btnEkipSil.Id = 7;
        btnEkipSil.Name = "btnEkipSil";
        btnEkipSil.ItemClick += btnEkipSil_ItemClick;
        // 
        // popupVaka
        // 
        popupVaka.BeforePopup += popupVaka_BeforePopup;
        popupVaka.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] { new DevExpress.XtraBars.LinkPersistInfo(btnVakaDuzenle), new DevExpress.XtraBars.LinkPersistInfo(btnVakaKapat), new DevExpress.XtraBars.LinkPersistInfo(btnVakaRapor, true), new DevExpress.XtraBars.LinkPersistInfo(btnVakaSil, true) });
        popupVaka.Manager = barManager;
        popupVaka.Name = "popupVaka";
        // 
        // popupEkip
        // 
        popupEkip.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] { new DevExpress.XtraBars.LinkPersistInfo(btnEkipDuzenle), new DevExpress.XtraBars.LinkPersistInfo(btnEkipSil, true) });
        popupEkip.Manager = barManager;
        popupEkip.Name = "popupEkip";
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
        barManager.Items.AddRange(new DevExpress.XtraBars.BarItem[] { btnVakaDuzenle, btnVakaKapat, btnVakaRapor, btnVakaSil, btnDedektifDuzenle, btnDedektifSil, btnEkipDuzenle, btnEkipSil });
        barManager.MaxItemId = 8;
        // 
        // AnaForm
        // 
        AutoScaleDimensions = new SizeF(7F, 16F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1120, 690);
        Controls.Add(pnlVakalar);
        Controls.Add(pnlEkipler);
        Controls.Add(pnlDedektifler);
        Controls.Add(pnlBaslik);
        Controls.Add(pnlMenu);
        Name = "AnaForm";
        MinimumSize = new Size(1060, 560);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Dedektif Bürosu Vaka Otomasyonu";
        ((System.ComponentModel.ISupportInitialize)menu).EndInit();
        ((System.ComponentModel.ISupportInitialize)tglKaranlik.Properties).EndInit();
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
        ((System.ComponentModel.ISupportInitialize)araEkip.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)stkEkip).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlEkipArac).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridEkip).EndInit();
        ((System.ComponentModel.ISupportInitialize)viewEkip).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlEkipler).EndInit();
        ((System.ComponentModel.ISupportInitialize)popupVaka).EndInit();
        ((System.ComponentModel.ISupportInitialize)popupEkip).EndInit();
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
        stkEkip.ResumeLayout(false);
        pnlEkipArac.ResumeLayout(false);
        pnlEkipler.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraBars.Navigation.AccordionControlElement elmBuro;
    private DevExpress.XtraBars.Navigation.AccordionControlElement elmEgitim;
    private DevExpress.XtraBars.Navigation.AccordionControlElement elmEkipler;
    private DevExpress.XtraBars.Navigation.AccordionControlElement elmDedektifler;
    private DevExpress.XtraBars.Navigation.AccordionControl menu;
    private DevExpress.XtraEditors.LabelControl lblMarka;
    private DevExpress.XtraEditors.ToggleSwitch tglKaranlik;
    private DevExpress.XtraEditors.PanelControl pnlMenu;
    private DevExpress.XtraEditors.LabelControl lblSayfa;
    private DevExpress.XtraEditors.LabelControl lblOzet;
    private DevExpress.XtraEditors.SimpleButton btnVakaYeni;
    private DevExpress.XtraEditors.SimpleButton btnBulmacaYukle;
    private DevExpress.XtraEditors.SimpleButton btnExcel;
    private DevExpress.XtraEditors.SimpleButton btnEkipYeni;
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
    private DevExpress.XtraGrid.Columns.GridColumn colVakaEkip;
    private DevExpress.XtraGrid.Columns.GridColumn colVakaDedektif;
    private DevExpress.XtraGrid.Columns.GridColumn colVakaSupheliSayisi;
    private DevExpress.XtraGrid.Columns.GridColumn colVakaDelilSayisi;
    private DevExpress.XtraGrid.Columns.GridColumn colVakaDurum;
    private DevExpress.XtraGrid.Columns.GridColumn colVakaCozen;
    private DevExpress.XtraGrid.Columns.GridColumn colVakaBasarili;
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
    private DevExpress.XtraGrid.Columns.GridColumn colDedektifEkip;
    private DevExpress.XtraGrid.Columns.GridColumn colDedektifAcikVaka;
    private DevExpress.XtraGrid.Columns.GridColumn colDedektifKapattigiVaka;
    private DevExpress.XtraGrid.Columns.GridColumn colDedektifEgitimVaka;
    private DevExpress.XtraGrid.Columns.GridColumn colDedektifDogru;
    private DevExpress.XtraGrid.Columns.GridColumn colDedektifYanlis;
    private DevExpress.XtraEditors.PanelControl pnlDedektifler;
    private DevExpress.XtraEditors.SearchControl araEkip;
    private DevExpress.XtraEditors.DropDownButton btnEkipIslem;
    private DevExpress.Utils.Layout.StackPanel stkEkip;
    private DevExpress.XtraEditors.PanelControl pnlEkipArac;
    private DevExpress.XtraGrid.GridControl gridEkip;
    private DevExpress.XtraGrid.Views.Grid.GridView viewEkip;
    private DevExpress.XtraGrid.Columns.GridColumn colEkipAd;
    private DevExpress.XtraGrid.Columns.GridColumn colEkipKidemli;
    private DevExpress.XtraGrid.Columns.GridColumn colEkipDedektifler;
    private DevExpress.XtraGrid.Columns.GridColumn colEkipStajyer;
    private DevExpress.XtraGrid.Columns.GridColumn colEkipKadro;
    private DevExpress.XtraGrid.Columns.GridColumn colEkipAcikVaka;
    private DevExpress.XtraGrid.Columns.GridColumn colEkipCozdugu;
    private DevExpress.XtraEditors.PanelControl pnlEkipler;
    private DevExpress.XtraBars.BarButtonItem btnVakaDuzenle;
    private DevExpress.XtraBars.BarButtonItem btnVakaKapat;
    private DevExpress.XtraBars.BarButtonItem btnVakaRapor;
    private DevExpress.XtraBars.BarButtonItem btnVakaSil;
    private DevExpress.XtraBars.BarButtonItem btnDedektifDuzenle;
    private DevExpress.XtraBars.BarButtonItem btnDedektifSil;
    private DevExpress.XtraBars.BarButtonItem btnEkipDuzenle;
    private DevExpress.XtraBars.BarButtonItem btnEkipSil;
    private DevExpress.XtraBars.PopupMenu popupVaka;
    private DevExpress.XtraBars.PopupMenu popupEkip;
    private DevExpress.XtraBars.PopupMenu popupDedektif;
    private DevExpress.XtraBars.BarManager barManager;
}
