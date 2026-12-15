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
        ribbonControl = new DevExpress.XtraBars.Ribbon.RibbonControl();
        barStaticDurum = new DevExpress.XtraBars.BarStaticItem();
        btnVakaDosya = new DevExpress.XtraBars.BarButtonItem();
        btnVakaYeni = new DevExpress.XtraBars.BarButtonItem();
        btnVakaDuzenle = new DevExpress.XtraBars.BarButtonItem();
        btnVakaSil = new DevExpress.XtraBars.BarButtonItem();
        btnVakaKapat = new DevExpress.XtraBars.BarButtonItem();
        btnVakaRapor = new DevExpress.XtraBars.BarButtonItem();
        btnBulmacaYukle = new DevExpress.XtraBars.BarButtonItem();
        btnDedektifYeni = new DevExpress.XtraBars.BarButtonItem();
        btnDedektifDuzenle = new DevExpress.XtraBars.BarButtonItem();
        btnDedektifSil = new DevExpress.XtraBars.BarButtonItem();
        btnDedektifRapor = new DevExpress.XtraBars.BarButtonItem();
        btnExcel = new DevExpress.XtraBars.BarButtonItem();
        chkTumu = new DevExpress.XtraBars.BarCheckItem();
        chkAcik = new DevExpress.XtraBars.BarCheckItem();
        chkCozulen = new DevExpress.XtraBars.BarCheckItem();
        chkBuro = new DevExpress.XtraBars.BarCheckItem();
        chkEgitim = new DevExpress.XtraBars.BarCheckItem();
        ribbonPageGroupTur = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonPageBuro = new DevExpress.XtraBars.Ribbon.RibbonPage();
        ribbonPageGroupVaka = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonPageGroupGoster = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonPageGroupDedektif = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
        lblHosgeldin = new DevExpress.XtraEditors.LabelControl();
        splitListeler = new DevExpress.XtraEditors.SplitContainerControl();
        grpVakalar = new DevExpress.XtraEditors.GroupControl();
        gridVaka = new DevExpress.XtraGrid.GridControl();
        viewVaka = new DevExpress.XtraGrid.Views.Grid.GridView();
        colVakaBaslik = new DevExpress.XtraGrid.Columns.GridColumn();
        colVakaTur = new DevExpress.XtraGrid.Columns.GridColumn();
        colVakaAcilisTarihi = new DevExpress.XtraGrid.Columns.GridColumn();
        colVakaDedektif = new DevExpress.XtraGrid.Columns.GridColumn();
        colVakaSupheliSayisi = new DevExpress.XtraGrid.Columns.GridColumn();
        colVakaDelilSayisi = new DevExpress.XtraGrid.Columns.GridColumn();
        colVakaDurum = new DevExpress.XtraGrid.Columns.GridColumn();
        grpDedektifler = new DevExpress.XtraEditors.GroupControl();
        gridDedektif = new DevExpress.XtraGrid.GridControl();
        viewDedektif = new DevExpress.XtraGrid.Views.Grid.GridView();
        colDedektifTamAd = new DevExpress.XtraGrid.Columns.GridColumn();
        colDedektifRutbe = new DevExpress.XtraGrid.Columns.GridColumn();
        colDedektifAcikVaka = new DevExpress.XtraGrid.Columns.GridColumn();
        colDedektifKapattigiVaka = new DevExpress.XtraGrid.Columns.GridColumn();
        colDedektifEgitimVaka = new DevExpress.XtraGrid.Columns.GridColumn();
        colDedektifDogru = new DevExpress.XtraGrid.Columns.GridColumn();
        colDedektifYanlis = new DevExpress.XtraGrid.Columns.GridColumn();
        ((System.ComponentModel.ISupportInitialize)ribbonControl).BeginInit();
        ((System.ComponentModel.ISupportInitialize)splitListeler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)splitListeler.Panel1).BeginInit();
        splitListeler.Panel1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitListeler.Panel2).BeginInit();
        splitListeler.Panel2.SuspendLayout();
        splitListeler.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grpVakalar).BeginInit();
        grpVakalar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridVaka).BeginInit();
        ((System.ComponentModel.ISupportInitialize)viewVaka).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grpDedektifler).BeginInit();
        grpDedektifler.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridDedektif).BeginInit();
        ((System.ComponentModel.ISupportInitialize)viewDedektif).BeginInit();
        SuspendLayout();
        // 
        // ribbonControl
        // 
        ribbonControl.EmptyAreaImageOptions.ImagePadding = new Padding(30, 32, 30, 32);
        ribbonControl.ExpandCollapseItem.Id = 0;
        ribbonControl.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbonControl.ExpandCollapseItem, barStaticDurum, btnVakaDosya, btnVakaYeni, btnVakaDuzenle, btnVakaSil, btnDedektifYeni, btnDedektifDuzenle, btnDedektifSil, chkTumu, chkAcik, chkCozulen, btnVakaKapat, btnVakaRapor, btnBulmacaYukle, chkBuro, chkEgitim, btnDedektifRapor, btnExcel });
        ribbonControl.Location = new Point(0, 0);
        ribbonControl.MaxItemId = 19;
        ribbonControl.Name = "ribbonControl";
        ribbonControl.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPageBuro });
        ribbonControl.Size = new Size(1200, 193);
        ribbonControl.StatusBar = ribbonStatusBar;
        // 
        // barStaticDurum
        // 
        barStaticDurum.Caption = "Hazır";
        barStaticDurum.Id = 1;
        barStaticDurum.Name = "barStaticDurum";
        // 
        // btnVakaDosya
        // 
        btnVakaDosya.Caption = "Dosyayı Aç";
        btnVakaDosya.Id = 11;
        btnVakaDosya.Name = "btnVakaDosya";
        btnVakaDosya.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        btnVakaDosya.ItemClick += btnVakaDosya_ItemClick;
        // 
        // btnVakaYeni
        // 
        btnVakaYeni.Caption = "Yeni Vaka";
        btnVakaYeni.Id = 2;
        btnVakaYeni.Name = "btnVakaYeni";
        btnVakaYeni.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        btnVakaYeni.ItemClick += btnVakaYeni_ItemClick;
        // 
        // btnVakaDuzenle
        // 
        btnVakaDuzenle.Caption = "Düzenle";
        btnVakaDuzenle.Id = 3;
        btnVakaDuzenle.Name = "btnVakaDuzenle";
        btnVakaDuzenle.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithText;
        btnVakaDuzenle.ItemClick += btnVakaDuzenle_ItemClick;
        // 
        // btnVakaKapat
        // 
        btnVakaKapat.Caption = "Vakayı Kapat";
        btnVakaKapat.Id = 12;
        btnVakaKapat.Name = "btnVakaKapat";
        btnVakaKapat.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        btnVakaKapat.ItemClick += btnVakaKapat_ItemClick;
        // 
        // btnVakaRapor
        // 
        btnVakaRapor.Caption = "Rapor";
        btnVakaRapor.Id = 13;
        btnVakaRapor.Name = "btnVakaRapor";
        btnVakaRapor.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithText;
        btnVakaRapor.ItemClick += btnVakaRapor_ItemClick;
        // 
        // btnBulmacaYukle
        // 
        btnBulmacaYukle.Caption = "Vaka Yükle";
        btnBulmacaYukle.Id = 14;
        btnBulmacaYukle.Name = "btnBulmacaYukle";
        btnBulmacaYukle.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        btnBulmacaYukle.ItemClick += btnBulmacaYukle_ItemClick;
        // 
        // btnVakaSil
        // 
        btnVakaSil.Caption = "Sil";
        btnVakaSil.Id = 4;
        btnVakaSil.Name = "btnVakaSil";
        btnVakaSil.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithText;
        btnVakaSil.ItemClick += btnVakaSil_ItemClick;
        // 
        // btnDedektifYeni
        // 
        btnDedektifYeni.Caption = "Yeni Dedektif";
        btnDedektifYeni.Id = 5;
        btnDedektifYeni.Name = "btnDedektifYeni";
        btnDedektifYeni.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        btnDedektifYeni.ItemClick += btnDedektifYeni_ItemClick;
        // 
        // btnDedektifDuzenle
        // 
        btnDedektifDuzenle.Caption = "Düzenle";
        btnDedektifDuzenle.Id = 6;
        btnDedektifDuzenle.Name = "btnDedektifDuzenle";
        btnDedektifDuzenle.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithText;
        btnDedektifDuzenle.ItemClick += btnDedektifDuzenle_ItemClick;
        // 
        // btnDedektifSil
        // 
        btnDedektifSil.Caption = "Sil";
        btnDedektifSil.Id = 7;
        btnDedektifSil.Name = "btnDedektifSil";
        btnDedektifSil.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithText;
        btnDedektifSil.ItemClick += btnDedektifSil_ItemClick;
        // 
        // btnDedektifRapor
        // 
        btnDedektifRapor.Caption = "Rapor";
        btnDedektifRapor.Id = 17;
        btnDedektifRapor.Name = "btnDedektifRapor";
        btnDedektifRapor.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithText;
        btnDedektifRapor.ItemClick += btnDedektifRapor_ItemClick;
        // 
        // btnExcel
        // 
        btnExcel.Caption = "Excel'e Aktar";
        btnExcel.Id = 18;
        btnExcel.Name = "btnExcel";
        btnExcel.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithText;
        btnExcel.ItemClick += btnExcel_ItemClick;
        // 
        // chkTumu
        // 
        chkTumu.BindableChecked = true;
        chkTumu.Caption = "Tüm Vakalar";
        chkTumu.CheckBoxVisibility = DevExpress.XtraBars.CheckBoxVisibility.BeforeText;
        chkTumu.Checked = true;
        chkTumu.CheckStyle = DevExpress.XtraBars.BarCheckStyles.Radio;
        chkTumu.GroupIndex = 1;
        chkTumu.Id = 8;
        chkTumu.Name = "chkTumu";
        chkTumu.CheckedChanged += VakaFiltresi_CheckedChanged;
        // 
        // chkAcik
        // 
        chkAcik.Caption = "Açık Vakalar";
        chkAcik.CheckBoxVisibility = DevExpress.XtraBars.CheckBoxVisibility.BeforeText;
        chkAcik.CheckStyle = DevExpress.XtraBars.BarCheckStyles.Radio;
        chkAcik.GroupIndex = 1;
        chkAcik.Id = 9;
        chkAcik.Name = "chkAcik";
        chkAcik.CheckedChanged += VakaFiltresi_CheckedChanged;
        // 
        // chkCozulen
        // 
        chkCozulen.Caption = "Çözülen Vakalar";
        chkCozulen.CheckBoxVisibility = DevExpress.XtraBars.CheckBoxVisibility.BeforeText;
        chkCozulen.CheckStyle = DevExpress.XtraBars.BarCheckStyles.Radio;
        chkCozulen.GroupIndex = 1;
        chkCozulen.Id = 10;
        chkCozulen.Name = "chkCozulen";
        chkCozulen.CheckedChanged += VakaFiltresi_CheckedChanged;
        // 
        // chkBuro
        // 
        chkBuro.BindableChecked = true;
        chkBuro.Caption = "Büro Vakaları";
        chkBuro.CheckBoxVisibility = DevExpress.XtraBars.CheckBoxVisibility.BeforeText;
        chkBuro.Checked = true;
        chkBuro.CheckStyle = DevExpress.XtraBars.BarCheckStyles.Radio;
        chkBuro.GroupIndex = 2;
        chkBuro.Id = 15;
        chkBuro.Name = "chkBuro";
        chkBuro.CheckedChanged += VakaFiltresi_CheckedChanged;
        // 
        // chkEgitim
        // 
        chkEgitim.Caption = "Eğitim Vakaları";
        chkEgitim.CheckBoxVisibility = DevExpress.XtraBars.CheckBoxVisibility.BeforeText;
        chkEgitim.CheckStyle = DevExpress.XtraBars.BarCheckStyles.Radio;
        chkEgitim.GroupIndex = 2;
        chkEgitim.Id = 16;
        chkEgitim.Name = "chkEgitim";
        chkEgitim.CheckedChanged += VakaFiltresi_CheckedChanged;
        // 
        // ribbonPageBuro
        // 
        ribbonPageBuro.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroupVaka, ribbonPageGroupGoster, ribbonPageGroupTur, ribbonPageGroupDedektif });
        ribbonPageBuro.Name = "ribbonPageBuro";
        ribbonPageBuro.Text = "Büro";
        // 
        // ribbonPageGroupVaka
        // 
        ribbonPageGroupVaka.ItemLinks.Add(btnVakaDosya);
        ribbonPageGroupVaka.ItemLinks.Add(btnVakaYeni);
        ribbonPageGroupVaka.ItemLinks.Add(btnVakaDuzenle);
        ribbonPageGroupVaka.ItemLinks.Add(btnVakaSil);
        ribbonPageGroupVaka.ItemLinks.Add(btnVakaKapat, true);
        ribbonPageGroupVaka.ItemLinks.Add(btnVakaRapor);
        ribbonPageGroupVaka.ItemLinks.Add(btnExcel);
        ribbonPageGroupVaka.ItemLinks.Add(btnBulmacaYukle, true);
        ribbonPageGroupVaka.Name = "ribbonPageGroupVaka";
        ribbonPageGroupVaka.Text = "Vakalar";
        // 
        // ribbonPageGroupGoster
        // 
        ribbonPageGroupGoster.ItemLinks.Add(chkTumu);
        ribbonPageGroupGoster.ItemLinks.Add(chkAcik);
        ribbonPageGroupGoster.ItemLinks.Add(chkCozulen);
        ribbonPageGroupGoster.Name = "ribbonPageGroupGoster";
        ribbonPageGroupGoster.Text = "Göster";
        // 
        // ribbonPageGroupTur
        // 
        ribbonPageGroupTur.ItemLinks.Add(chkBuro);
        ribbonPageGroupTur.ItemLinks.Add(chkEgitim);
        ribbonPageGroupTur.Name = "ribbonPageGroupTur";
        ribbonPageGroupTur.Text = "Vaka Türü";
        // 
        // ribbonPageGroupDedektif
        // 
        ribbonPageGroupDedektif.ItemLinks.Add(btnDedektifYeni);
        ribbonPageGroupDedektif.ItemLinks.Add(btnDedektifDuzenle);
        ribbonPageGroupDedektif.ItemLinks.Add(btnDedektifSil);
        ribbonPageGroupDedektif.ItemLinks.Add(btnDedektifRapor);
        ribbonPageGroupDedektif.Name = "ribbonPageGroupDedektif";
        ribbonPageGroupDedektif.Text = "Dedektifler";
        // 
        // ribbonStatusBar
        // 
        ribbonStatusBar.ItemLinks.Add(barStaticDurum);
        ribbonStatusBar.Location = new Point(0, 770);
        ribbonStatusBar.Name = "ribbonStatusBar";
        ribbonStatusBar.Ribbon = ribbonControl;
        ribbonStatusBar.Size = new Size(1200, 30);
        // 
        // lblHosgeldin
        // 
        lblHosgeldin.Appearance.Font = new Font("Courier New", 18F, FontStyle.Bold);
        lblHosgeldin.Appearance.Options.UseFont = true;
        lblHosgeldin.Dock = DockStyle.Top;
        lblHosgeldin.Location = new Point(0, 193);
        lblHosgeldin.Name = "lblHosgeldin";
        lblHosgeldin.Padding = new Padding(24, 17, 24, 17);
        lblHosgeldin.Size = new Size(624, 68);
        lblHosgeldin.TabIndex = 0;
        lblHosgeldin.Text = "DEDEKTİF BÜROSU — VAKA DOSYALARI";
        // 
        // splitListeler
        // 
        splitListeler.Dock = DockStyle.Fill;
        splitListeler.FixedPanel = DevExpress.XtraEditors.SplitFixedPanel.Panel2;
        splitListeler.Location = new Point(0, 261);
        splitListeler.Name = "splitListeler";
        // 
        // splitListeler.Panel1
        // 
        splitListeler.Panel1.Controls.Add(grpVakalar);
        // 
        // splitListeler.Panel2
        // 
        splitListeler.Panel2.Controls.Add(grpDedektifler);
        splitListeler.Size = new Size(1200, 509);
        splitListeler.SplitterPosition = 430;
        splitListeler.TabIndex = 1;
        // 
        // grpVakalar
        // 
        grpVakalar.Controls.Add(gridVaka);
        grpVakalar.Dock = DockStyle.Fill;
        grpVakalar.Location = new Point(0, 0);
        grpVakalar.Name = "grpVakalar";
        grpVakalar.Size = new Size(758, 509);
        grpVakalar.TabIndex = 0;
        grpVakalar.Text = "Vakalar";
        // 
        // gridVaka
        // 
        gridVaka.Dock = DockStyle.Fill;
        gridVaka.Location = new Point(2, 28);
        gridVaka.MainView = viewVaka;
        gridVaka.Name = "gridVaka";
        gridVaka.Size = new Size(754, 479);
        gridVaka.TabIndex = 0;
        gridVaka.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewVaka });
        // 
        // viewVaka
        // 
        viewVaka.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colVakaBaslik, colVakaTur, colVakaAcilisTarihi, colVakaDedektif, colVakaSupheliSayisi, colVakaDelilSayisi, colVakaDurum });
        viewVaka.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
        viewVaka.GridControl = gridVaka;
        viewVaka.Name = "viewVaka";
        viewVaka.OptionsBehavior.Editable = false;
        viewVaka.OptionsFind.AlwaysVisible = true;
        viewVaka.OptionsFind.FindFilterColumns = "Baslik;Tur;Dedektif;Durum";
        viewVaka.OptionsFind.FindNullPrompt = "Vaka, tür, dedektif veya durum ara...";
        viewVaka.OptionsFind.ParserKind = DevExpress.Data.Filtering.FindPanelParserKind.And;
        viewVaka.OptionsFind.ShowCloseButton = false;
        viewVaka.OptionsFind.ShowFindButton = false;
        viewVaka.OptionsMenu.EnableGroupPanelMenu = false;
        viewVaka.OptionsSelection.EnableAppearanceFocusedCell = false;
        viewVaka.OptionsView.ShowGroupPanel = false;
        viewVaka.OptionsView.ShowIndicator = false;
        viewVaka.RowCellStyle += viewVaka_RowCellStyle;
        viewVaka.DoubleClick += viewVaka_DoubleClick;
        // 
        // colVakaBaslik
        // 
        colVakaBaslik.Caption = "Vaka";
        colVakaBaslik.FieldName = "Baslik";
        colVakaBaslik.Name = "colVakaBaslik";
        colVakaBaslik.Visible = true;
        colVakaBaslik.VisibleIndex = 0;
        colVakaBaslik.Width = 210;
        // 
        // colVakaTur
        // 
        colVakaTur.Caption = "Tür";
        colVakaTur.FieldName = "Tur";
        colVakaTur.Name = "colVakaTur";
        colVakaTur.Visible = true;
        colVakaTur.VisibleIndex = 1;
        colVakaTur.Width = 100;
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
        colVakaAcilisTarihi.Width = 85;
        // 
        // colVakaDedektif
        // 
        colVakaDedektif.Caption = "Dedektif";
        colVakaDedektif.FieldName = "Dedektif";
        colVakaDedektif.Name = "colVakaDedektif";
        colVakaDedektif.Visible = true;
        colVakaDedektif.VisibleIndex = 3;
        colVakaDedektif.Width = 120;
        // 
        // colVakaSupheliSayisi
        // 
        colVakaSupheliSayisi.Caption = "Şüpheli";
        colVakaSupheliSayisi.FieldName = "SupheliSayisi";
        colVakaSupheliSayisi.Name = "colVakaSupheliSayisi";
        colVakaSupheliSayisi.Visible = true;
        colVakaSupheliSayisi.VisibleIndex = 4;
        colVakaSupheliSayisi.Width = 65;
        // 
        // colVakaDelilSayisi
        // 
        colVakaDelilSayisi.Caption = "Delil";
        colVakaDelilSayisi.FieldName = "DelilSayisi";
        colVakaDelilSayisi.Name = "colVakaDelilSayisi";
        colVakaDelilSayisi.Visible = true;
        colVakaDelilSayisi.VisibleIndex = 5;
        colVakaDelilSayisi.Width = 55;
        // 
        // colVakaDurum
        // 
        colVakaDurum.Caption = "Durum";
        colVakaDurum.FieldName = "Durum";
        colVakaDurum.Name = "colVakaDurum";
        colVakaDurum.Visible = true;
        colVakaDurum.VisibleIndex = 6;
        // 
        // grpDedektifler
        // 
        grpDedektifler.Controls.Add(gridDedektif);
        grpDedektifler.Dock = DockStyle.Fill;
        grpDedektifler.Location = new Point(0, 0);
        grpDedektifler.Name = "grpDedektifler";
        grpDedektifler.Size = new Size(430, 509);
        grpDedektifler.TabIndex = 0;
        grpDedektifler.Text = "Dedektifler";
        // 
        // gridDedektif
        // 
        gridDedektif.Dock = DockStyle.Fill;
        gridDedektif.Location = new Point(2, 28);
        gridDedektif.MainView = viewDedektif;
        gridDedektif.Name = "gridDedektif";
        gridDedektif.Size = new Size(426, 479);
        gridDedektif.TabIndex = 0;
        gridDedektif.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewDedektif });
        // 
        // viewDedektif
        // 
        viewDedektif.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colDedektifTamAd, colDedektifRutbe, colDedektifAcikVaka, colDedektifKapattigiVaka, colDedektifEgitimVaka, colDedektifDogru, colDedektifYanlis });
        viewDedektif.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
        viewDedektif.GridControl = gridDedektif;
        viewDedektif.Name = "viewDedektif";
        viewDedektif.OptionsBehavior.Editable = false;
        viewDedektif.OptionsMenu.EnableGroupPanelMenu = false;
        viewDedektif.OptionsSelection.EnableAppearanceFocusedCell = false;
        viewDedektif.OptionsView.ShowGroupPanel = false;
        viewDedektif.OptionsView.ShowIndicator = false;
        viewDedektif.DoubleClick += viewDedektif_DoubleClick;
        // 
        // colDedektifTamAd
        // 
        colDedektifTamAd.Caption = "Ad Soyad";
        colDedektifTamAd.FieldName = "TamAd";
        colDedektifTamAd.Name = "colDedektifTamAd";
        colDedektifTamAd.Visible = true;
        colDedektifTamAd.VisibleIndex = 0;
        colDedektifTamAd.Width = 130;
        // 
        // colDedektifRutbe
        // 
        colDedektifRutbe.Caption = "Rütbe";
        colDedektifRutbe.FieldName = "Rutbe";
        colDedektifRutbe.Name = "colDedektifRutbe";
        colDedektifRutbe.Visible = true;
        colDedektifRutbe.VisibleIndex = 1;
        colDedektifRutbe.Width = 125;
        // 
        // colDedektifAcikVaka
        // 
        colDedektifAcikVaka.Caption = "Açık vaka";
        colDedektifAcikVaka.FieldName = "AcikVaka";
        colDedektifAcikVaka.Name = "colDedektifAcikVaka";
        colDedektifAcikVaka.Visible = true;
        colDedektifAcikVaka.VisibleIndex = 2;
        // 
        // colDedektifKapattigiVaka
        // 
        colDedektifKapattigiVaka.Caption = "Kapattığı";
        colDedektifKapattigiVaka.FieldName = "KapattigiVaka";
        colDedektifKapattigiVaka.Name = "colDedektifKapattigiVaka";
        colDedektifKapattigiVaka.Visible = true;
        colDedektifKapattigiVaka.VisibleIndex = 3;
        // 
        // colDedektifEgitimVaka
        // 
        colDedektifEgitimVaka.Caption = "Verilen";
        colDedektifEgitimVaka.FieldName = "EgitimVaka";
        colDedektifEgitimVaka.Name = "colDedektifEgitimVaka";
        // 
        // colDedektifDogru
        // 
        colDedektifDogru.Caption = "Doğru";
        colDedektifDogru.FieldName = "DogruCozdugu";
        colDedektifDogru.Name = "colDedektifDogru";
        // 
        // colDedektifYanlis
        // 
        colDedektifYanlis.Caption = "Yanlış";
        colDedektifYanlis.FieldName = "YanlisCozdugu";
        colDedektifYanlis.Name = "colDedektifYanlis";
        // 
        // AnaForm
        // 
        AutoScaleDimensions = new SizeF(7F, 16F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1200, 800);
        Controls.Add(splitListeler);
        Controls.Add(lblHosgeldin);
        Controls.Add(ribbonControl);
        Controls.Add(ribbonStatusBar);
        Name = "AnaForm";
        Ribbon = ribbonControl;
        StartPosition = FormStartPosition.CenterScreen;
        StatusBar = ribbonStatusBar;
        Text = "Dedektif Bürosu Vaka Otomasyonu";
        ((System.ComponentModel.ISupportInitialize)ribbonControl).EndInit();
        ((System.ComponentModel.ISupportInitialize)splitListeler.Panel1).EndInit();
        splitListeler.Panel1.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitListeler.Panel2).EndInit();
        splitListeler.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitListeler).EndInit();
        splitListeler.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grpVakalar).EndInit();
        grpVakalar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridVaka).EndInit();
        ((System.ComponentModel.ISupportInitialize)viewVaka).EndInit();
        ((System.ComponentModel.ISupportInitialize)grpDedektifler).EndInit();
        grpDedektifler.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridDedektif).EndInit();
        ((System.ComponentModel.ISupportInitialize)viewDedektif).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl;
    private DevExpress.XtraBars.BarStaticItem barStaticDurum;
    private DevExpress.XtraBars.BarButtonItem btnVakaDosya;
    private DevExpress.XtraBars.BarButtonItem btnVakaYeni;
    private DevExpress.XtraBars.BarButtonItem btnVakaDuzenle;
    private DevExpress.XtraBars.BarButtonItem btnVakaSil;
    private DevExpress.XtraBars.BarButtonItem btnVakaKapat;
    private DevExpress.XtraBars.BarButtonItem btnVakaRapor;
    private DevExpress.XtraBars.BarButtonItem btnBulmacaYukle;
    private DevExpress.XtraBars.BarButtonItem btnDedektifYeni;
    private DevExpress.XtraBars.BarButtonItem btnDedektifDuzenle;
    private DevExpress.XtraBars.BarButtonItem btnDedektifSil;
    private DevExpress.XtraBars.BarButtonItem btnDedektifRapor;
    private DevExpress.XtraBars.BarButtonItem btnExcel;
    private DevExpress.XtraBars.BarCheckItem chkTumu;
    private DevExpress.XtraBars.BarCheckItem chkAcik;
    private DevExpress.XtraBars.BarCheckItem chkCozulen;
    private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPageBuro;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupVaka;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupGoster;
    private DevExpress.XtraBars.BarCheckItem chkBuro;
    private DevExpress.XtraBars.BarCheckItem chkEgitim;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupTur;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupDedektif;
    private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
    private DevExpress.XtraEditors.LabelControl lblHosgeldin;
    private DevExpress.XtraEditors.SplitContainerControl splitListeler;
    private DevExpress.XtraEditors.GroupControl grpVakalar;
    private DevExpress.XtraGrid.GridControl gridVaka;
    private DevExpress.XtraGrid.Views.Grid.GridView viewVaka;
    private DevExpress.XtraGrid.Columns.GridColumn colVakaBaslik;
    private DevExpress.XtraGrid.Columns.GridColumn colVakaTur;
    private DevExpress.XtraGrid.Columns.GridColumn colVakaAcilisTarihi;
    private DevExpress.XtraGrid.Columns.GridColumn colVakaDedektif;
    private DevExpress.XtraGrid.Columns.GridColumn colVakaSupheliSayisi;
    private DevExpress.XtraGrid.Columns.GridColumn colVakaDelilSayisi;
    private DevExpress.XtraGrid.Columns.GridColumn colVakaDurum;
    private DevExpress.XtraEditors.GroupControl grpDedektifler;
    private DevExpress.XtraGrid.GridControl gridDedektif;
    private DevExpress.XtraGrid.Views.Grid.GridView viewDedektif;
    private DevExpress.XtraGrid.Columns.GridColumn colDedektifTamAd;
    private DevExpress.XtraGrid.Columns.GridColumn colDedektifRutbe;
    private DevExpress.XtraGrid.Columns.GridColumn colDedektifAcikVaka;
    private DevExpress.XtraGrid.Columns.GridColumn colDedektifKapattigiVaka;
    private DevExpress.XtraGrid.Columns.GridColumn colDedektifEgitimVaka;
    private DevExpress.XtraGrid.Columns.GridColumn colDedektifDogru;
    private DevExpress.XtraGrid.Columns.GridColumn colDedektifYanlis;
}
