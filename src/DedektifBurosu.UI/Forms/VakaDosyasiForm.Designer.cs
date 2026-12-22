namespace DedektifBurosu.UI.Forms;

partial class VakaDosyasiForm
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
        lblBaslik = new DevExpress.XtraEditors.LabelControl();
        lblBilgi = new DevExpress.XtraEditors.LabelControl();
        btnVakaKapat = new DevExpress.XtraEditors.SimpleButton();
        btnAsistan = new DevExpress.XtraEditors.SimpleButton();
        btnRapor = new DevExpress.XtraEditors.SimpleButton();
        btnBulmaca = new DevExpress.XtraEditors.SimpleButton();
        stkUst = new DevExpress.Utils.Layout.StackPanel();
        pnlUst = new DevExpress.XtraEditors.PanelControl();
        lblSupheliler = new DevExpress.XtraEditors.LabelControl();
        btnIfadeler = new DevExpress.XtraEditors.SimpleButton();
        btnSupheliYeni = new DevExpress.XtraEditors.SimpleButton();
        pnlSuphelilerBaslik = new DevExpress.XtraEditors.PanelControl();
        pnlSupheliler = new DevExpress.XtraEditors.PanelControl();
        gridSupheli = new DevExpress.XtraGrid.GridControl();
        viewSupheli = new DevExpress.XtraGrid.Views.Grid.GridView();
        colSupheliTamAd = new DevExpress.XtraGrid.Columns.GridColumn();
        colSupheliAlibi = new DevExpress.XtraGrid.Columns.GridColumn();
        colSupheliDelilSayisi = new DevExpress.XtraGrid.Columns.GridColumn();
        colSupheliSupheYuzdesi = new DevExpress.XtraGrid.Columns.GridColumn();
        colSupheliCubuk = new DevExpress.XtraGrid.Columns.GridColumn();
        barYuzde = new DevExpress.XtraEditors.Repository.RepositoryItemProgressBar();
        lblDeliller = new DevExpress.XtraEditors.LabelControl();
        btnDelilYeni = new DevExpress.XtraEditors.SimpleButton();
        pnlDelillerBaslik = new DevExpress.XtraEditors.PanelControl();
        pnlDeliller = new DevExpress.XtraEditors.PanelControl();
        gridDelil = new DevExpress.XtraGrid.GridControl();
        viewDelil = new DevExpress.XtraGrid.Views.Grid.GridView();
        colDelilTur = new DevExpress.XtraGrid.Columns.GridColumn();
        colDelilAciklama = new DevExpress.XtraGrid.Columns.GridColumn();
        colDelilSupheli = new DevExpress.XtraGrid.Columns.GridColumn();
        colDelilPuan = new DevExpress.XtraGrid.Columns.GridColumn();
        colDelilDurum = new DevExpress.XtraGrid.Columns.GridColumn();
        splitDosya = new DevExpress.XtraEditors.SplitContainerControl();
        lblDetayBaslik = new DevExpress.XtraEditors.LabelControl();
        txtDetay = new System.Windows.Forms.RichTextBox();
        pnlDetayMetin = new DevExpress.XtraEditors.PanelControl();
        btnSupheliDuzenle = new DevExpress.XtraEditors.SimpleButton();
        btnSupheliSil = new DevExpress.XtraEditors.SimpleButton();
        btnSahte = new DevExpress.XtraEditors.SimpleButton();
        btnDelilDuzenle = new DevExpress.XtraEditors.SimpleButton();
        btnDelilSil = new DevExpress.XtraEditors.SimpleButton();
        pnlSupheliButon = new DevExpress.Utils.Layout.StackPanel();
        pnlDelilButon = new DevExpress.Utils.Layout.StackPanel();
        pnlDetay = new DevExpress.XtraEditors.PanelControl();
        splitAna = new DevExpress.XtraEditors.SplitContainerControl();
        ((System.ComponentModel.ISupportInitialize)stkUst).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlSuphelilerBaslik).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlSupheliler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridSupheli).BeginInit();
        ((System.ComponentModel.ISupportInitialize)viewSupheli).BeginInit();
        ((System.ComponentModel.ISupportInitialize)barYuzde).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlDelillerBaslik).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlDeliller).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridDelil).BeginInit();
        ((System.ComponentModel.ISupportInitialize)viewDelil).BeginInit();
        ((System.ComponentModel.ISupportInitialize)splitDosya).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlDetayMetin).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlSupheliButon).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlDelilButon).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlDetay).BeginInit();
        ((System.ComponentModel.ISupportInitialize)splitAna).BeginInit();
        ((System.ComponentModel.ISupportInitialize)splitDosya.Panel1).BeginInit();
        splitDosya.Panel1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitDosya.Panel2).BeginInit();
        splitDosya.Panel2.SuspendLayout();
        splitDosya.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitAna.Panel1).BeginInit();
        splitAna.Panel1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitAna.Panel2).BeginInit();
        splitAna.Panel2.SuspendLayout();
        splitAna.SuspendLayout();
        stkUst.SuspendLayout();
        pnlUst.SuspendLayout();
        pnlSuphelilerBaslik.SuspendLayout();
        pnlSupheliler.SuspendLayout();
        pnlDelillerBaslik.SuspendLayout();
        pnlDeliller.SuspendLayout();
        pnlDetayMetin.SuspendLayout();
        pnlSupheliButon.SuspendLayout();
        pnlDelilButon.SuspendLayout();
        pnlDetay.SuspendLayout();
        SuspendLayout();
        // 
        // lblBaslik
        // 
        lblBaslik.Appearance.Font = new Font("Segoe UI Semibold", 18F);
        lblBaslik.Appearance.Options.UseFont = true;
        lblBaslik.Appearance.Options.UseTextOptions = true;
        lblBaslik.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
        lblBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Padding = new Padding(22, 6, 8, 0);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(560, 52);
        lblBaslik.Text = "Vaka";
        // 
        // lblBilgi
        // 
        lblBilgi.Appearance.Options.UseTextOptions = true;
        lblBilgi.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
        lblBilgi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblBilgi.Dock = DockStyle.Bottom;
        lblBilgi.Padding = new Padding(24, 0, 8, 10);
        lblBilgi.Name = "lblBilgi";
        lblBilgi.Size = new Size(1140, 34);
        lblBilgi.Text = "Bilgi";
        // 
        // btnVakaKapat
        // 
        btnVakaKapat.Margin = new Padding(4, 3, 4, 3);
        btnVakaKapat.Name = "btnVakaKapat";
        btnVakaKapat.Size = new Size(130, 36);
        btnVakaKapat.Text = "Vakayı Kapat";
        btnVakaKapat.Click += btnVakaKapat_Click;
        // 
        // btnAsistan
        // 
        btnAsistan.Margin = new Padding(4, 3, 4, 3);
        btnAsistan.Name = "btnAsistan";
        btnAsistan.Size = new Size(130, 36);
        btnAsistan.Text = "Vaka Asistanı";
        btnAsistan.Click += btnAsistan_Click;
        // 
        // btnRapor
        // 
        btnRapor.Margin = new Padding(4, 3, 4, 3);
        btnRapor.Name = "btnRapor";
        btnRapor.Size = new Size(130, 36);
        btnRapor.Text = "Rapor";
        btnRapor.Click += btnRapor_Click;
        // 
        // btnBulmaca
        // 
        btnBulmaca.Margin = new Padding(4, 3, 4, 3);
        btnBulmaca.Name = "btnBulmaca";
        btnBulmaca.Size = new Size(130, 36);
        btnBulmaca.Text = "Olay Anlatımı";
        btnBulmaca.Click += btnBulmaca_Click;
        // 
        // stkUst
        // 
        stkUst.Controls.Add(btnVakaKapat);
        stkUst.Controls.Add(btnAsistan);
        stkUst.Controls.Add(btnRapor);
        stkUst.Controls.Add(btnBulmaca);
        stkUst.Dock = DockStyle.Right;
        stkUst.LayoutDirection = DevExpress.Utils.Layout.StackPanelLayoutDirection.RightToLeft;
        stkUst.Name = "stkUst";
        stkUst.Padding = new Padding(0, 0, 18, 0);
        stkUst.Size = new Size(580, 54);
        // 
        // pnlUst
        // 
        pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlUst.Controls.Add(lblBaslik);
        pnlUst.Controls.Add(stkUst);
        pnlUst.Controls.Add(lblBilgi);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Name = "pnlUst";
        pnlUst.Size = new Size(1200, 88);
        // 
        // lblSupheliler
        // 
        lblSupheliler.Appearance.Font = new Font("Segoe UI Semibold", 11F);
        lblSupheliler.Appearance.Options.UseFont = true;
        lblSupheliler.Location = new Point(0, 12);
        lblSupheliler.Name = "lblSupheliler";
        lblSupheliler.Size = new Size(90, 25);
        lblSupheliler.Text = "Şüpheliler";
        // 
        // btnIfadeler
        // 
        btnIfadeler.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnIfadeler.Location = new Point(456, 7);
        btnIfadeler.Name = "btnIfadeler";
        btnIfadeler.Size = new Size(170, 34);
        btnIfadeler.Text = "İfadeler ve Sorgular";
        btnIfadeler.Click += btnIfadeler_Click;
        // 
        // btnSupheliYeni
        // 
        btnSupheliYeni.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSupheliYeni.Location = new Point(634, 7);
        btnSupheliYeni.Name = "btnSupheliYeni";
        btnSupheliYeni.Size = new Size(130, 34);
        btnSupheliYeni.Text = "Yeni Şüpheli";
        btnSupheliYeni.Click += btnSupheliYeni_Click;
        // 
        // pnlSuphelilerBaslik
        // 
        pnlSuphelilerBaslik.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlSuphelilerBaslik.Controls.Add(lblSupheliler);
        pnlSuphelilerBaslik.Controls.Add(btnIfadeler);
        pnlSuphelilerBaslik.Controls.Add(btnSupheliYeni);
        pnlSuphelilerBaslik.Dock = DockStyle.Top;
        pnlSuphelilerBaslik.Name = "pnlSuphelilerBaslik";
        pnlSuphelilerBaslik.Size = new Size(764, 48);
        // 
        // pnlSupheliler
        // 
        pnlSupheliler.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlSupheliler.Controls.Add(gridSupheli);
        pnlSupheliler.Controls.Add(pnlSuphelilerBaslik);
        pnlSupheliler.Dock = DockStyle.Fill;
        pnlSupheliler.Name = "pnlSupheliler";
        pnlSupheliler.Size = new Size(790, 280);
        pnlSupheliler.Padding = new Padding(22, 0, 4, 12);
        // 
        // gridSupheli
        // 
        gridSupheli.Dock = DockStyle.Fill;
        gridSupheli.MainView = viewSupheli;
        gridSupheli.Name = "gridSupheli";
        gridSupheli.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { barYuzde });
        gridSupheli.Size = new Size(790, 240);
        gridSupheli.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewSupheli });
        // 
        // viewSupheli
        // 
        viewSupheli.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colSupheliTamAd, colSupheliAlibi, colSupheliDelilSayisi, colSupheliSupheYuzdesi, colSupheliCubuk });
        viewSupheli.GridControl = gridSupheli;
        viewSupheli.Name = "viewSupheli";
        viewSupheli.OptionsBehavior.Editable = false;
        viewSupheli.OptionsSelection.EnableAppearanceFocusedCell = false;
        viewSupheli.OptionsView.ShowGroupPanel = false;
        viewSupheli.OptionsView.ShowIndicator = false;
        viewSupheli.CustomColumnDisplayText += viewSupheli_CustomColumnDisplayText;
        viewSupheli.RowClick += viewSupheli_RowClick;
        viewSupheli.FocusedRowObjectChanged += viewSupheli_FocusedRowObjectChanged;
        viewSupheli.DoubleClick += viewSupheli_DoubleClick;
        viewSupheli.KeyDown += viewSupheli_KeyDown;
        // 
        // colSupheliTamAd
        // 
        colSupheliTamAd.Caption = "Ad Soyad";
        colSupheliTamAd.FieldName = "TamAd";
        colSupheliTamAd.Name = "colSupheliTamAd";
        colSupheliTamAd.Visible = true;
        colSupheliTamAd.VisibleIndex = 0;
        colSupheliTamAd.Width = 230;
        // 
        // colSupheliAlibi
        // 
        colSupheliAlibi.Caption = "Alibi";
        colSupheliAlibi.FieldName = "Alibi";
        colSupheliAlibi.Name = "colSupheliAlibi";
        colSupheliAlibi.Visible = true;
        colSupheliAlibi.VisibleIndex = 1;
        colSupheliAlibi.Width = 80;
        // 
        // colSupheliDelilSayisi
        // 
        colSupheliDelilSayisi.Caption = "Delil";
        colSupheliDelilSayisi.FieldName = "DelilSayisi";
        colSupheliDelilSayisi.Name = "colSupheliDelilSayisi";
        colSupheliDelilSayisi.Visible = true;
        colSupheliDelilSayisi.VisibleIndex = 2;
        colSupheliDelilSayisi.Width = 70;
        // 
        // colSupheliSupheYuzdesi
        // 
        colSupheliSupheYuzdesi.Caption = "Şüphe";
        colSupheliSupheYuzdesi.FieldName = "SupheYuzdesi";
        colSupheliSupheYuzdesi.Name = "colSupheliSupheYuzdesi";
        colSupheliSupheYuzdesi.Visible = true;
        colSupheliSupheYuzdesi.VisibleIndex = 3;
        colSupheliSupheYuzdesi.Width = 80;
        // 
        // colSupheliCubuk
        // 
        colSupheliCubuk.Caption = " ";
        colSupheliCubuk.ColumnEdit = barYuzde;
        colSupheliCubuk.FieldName = "SupheCubugu";
        colSupheliCubuk.Name = "colSupheliCubuk";
        colSupheliCubuk.Visible = true;
        colSupheliCubuk.VisibleIndex = 4;
        colSupheliCubuk.Width = 300;
        // 
        // barYuzde
        // 
        barYuzde.Name = "barYuzde";
        barYuzde.ProgressPadding = new Padding(0, 6, 0, 6);
        // 
        // lblDeliller
        // 
        lblDeliller.Appearance.Font = new Font("Segoe UI Semibold", 11F);
        lblDeliller.Appearance.Options.UseFont = true;
        lblDeliller.Location = new Point(0, 12);
        lblDeliller.Name = "lblDeliller";
        lblDeliller.Size = new Size(90, 25);
        lblDeliller.Text = "Deliller";
        // 
        // btnDelilYeni
        // 
        btnDelilYeni.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDelilYeni.Location = new Point(634, 7);
        btnDelilYeni.Name = "btnDelilYeni";
        btnDelilYeni.Size = new Size(130, 34);
        btnDelilYeni.Text = "Yeni Delil";
        btnDelilYeni.Click += btnDelilYeni_Click;
        // 
        // pnlDelillerBaslik
        // 
        pnlDelillerBaslik.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlDelillerBaslik.Controls.Add(lblDeliller);
        pnlDelillerBaslik.Controls.Add(btnDelilYeni);
        pnlDelillerBaslik.Dock = DockStyle.Top;
        pnlDelillerBaslik.Name = "pnlDelillerBaslik";
        pnlDelillerBaslik.Size = new Size(764, 48);
        // 
        // pnlDeliller
        // 
        pnlDeliller.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlDeliller.Controls.Add(gridDelil);
        pnlDeliller.Controls.Add(pnlDelillerBaslik);
        pnlDeliller.Dock = DockStyle.Fill;
        pnlDeliller.Name = "pnlDeliller";
        pnlDeliller.Size = new Size(790, 360);
        pnlDeliller.Padding = new Padding(22, 0, 4, 12);
        // 
        // gridDelil
        // 
        gridDelil.Dock = DockStyle.Fill;
        gridDelil.MainView = viewDelil;
        gridDelil.Name = "gridDelil";
        gridDelil.Size = new Size(790, 240);
        gridDelil.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewDelil });
        // 
        // viewDelil
        // 
        viewDelil.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colDelilTur, colDelilAciklama, colDelilSupheli, colDelilPuan, colDelilDurum });
        viewDelil.GridControl = gridDelil;
        viewDelil.Name = "viewDelil";
        viewDelil.OptionsBehavior.Editable = false;
        viewDelil.OptionsSelection.EnableAppearanceFocusedCell = false;
        viewDelil.OptionsView.ShowGroupPanel = false;
        viewDelil.OptionsView.ShowIndicator = false;
        viewDelil.RowStyle += viewDelil_RowStyle;
        viewDelil.RowClick += viewDelil_RowClick;
        viewDelil.FocusedRowObjectChanged += viewDelil_FocusedRowObjectChanged;
        viewDelil.DoubleClick += viewDelil_DoubleClick;
        viewDelil.KeyDown += viewDelil_KeyDown;
        // 
        // colDelilTur
        // 
        colDelilTur.Caption = "Tür";
        colDelilTur.FieldName = "Tur";
        colDelilTur.Name = "colDelilTur";
        colDelilTur.Visible = true;
        colDelilTur.VisibleIndex = 0;
        colDelilTur.Width = 115;
        // 
        // colDelilAciklama
        // 
        colDelilAciklama.Caption = "Açıklama";
        colDelilAciklama.FieldName = "Aciklama";
        colDelilAciklama.Name = "colDelilAciklama";
        colDelilAciklama.Visible = true;
        colDelilAciklama.VisibleIndex = 1;
        colDelilAciklama.Width = 320;
        // 
        // colDelilSupheli
        // 
        colDelilSupheli.Caption = "İlgili şüpheli";
        colDelilSupheli.FieldName = "Supheli";
        colDelilSupheli.Name = "colDelilSupheli";
        colDelilSupheli.Visible = true;
        colDelilSupheli.VisibleIndex = 2;
        colDelilSupheli.Width = 140;
        // 
        // colDelilPuan
        // 
        colDelilPuan.Caption = "Puan";
        colDelilPuan.DisplayFormat.FormatString = "0";
        colDelilPuan.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        colDelilPuan.FieldName = "Puan";
        colDelilPuan.Name = "colDelilPuan";
        colDelilPuan.Visible = true;
        colDelilPuan.VisibleIndex = 3;
        colDelilPuan.Width = 60;
        // 
        // colDelilDurum
        // 
        colDelilDurum.Caption = "Durum";
        colDelilDurum.FieldName = "Durum";
        colDelilDurum.Name = "colDelilDurum";
        colDelilDurum.Visible = true;
        colDelilDurum.VisibleIndex = 4;
        colDelilDurum.Width = 80;
        // 
        // splitDosya
        // 
        splitDosya.Dock = DockStyle.Fill;
        splitDosya.Horizontal = false;
        splitDosya.Name = "splitDosya";
        splitDosya.Panel1.Controls.Add(pnlSupheliler);
        splitDosya.Panel2.Controls.Add(pnlDeliller);
        splitDosya.Size = new Size(790, 672);
        splitDosya.SplitterPosition = 250;
        // 
        // lblDetayBaslik
        // 
        lblDetayBaslik.Appearance.Font = new Font("Segoe UI Semibold", 13F);
        lblDetayBaslik.Appearance.Options.UseFont = true;
        lblDetayBaslik.Appearance.Options.UseTextOptions = true;
        lblDetayBaslik.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
        lblDetayBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblDetayBaslik.Dock = DockStyle.Top;
        lblDetayBaslik.Padding = new Padding(20, 12, 12, 6);
        lblDetayBaslik.Name = "lblDetayBaslik";
        lblDetayBaslik.Size = new Size(380, 50);
        lblDetayBaslik.Text = "Ayrıntı";
        // 
        // txtDetay
        // 
        txtDetay.BorderStyle = System.Windows.Forms.BorderStyle.None;
        txtDetay.DetectUrls = false;
        txtDetay.Dock = DockStyle.Fill;
        txtDetay.Font = new Font("Segoe UI", 10.5F);
        txtDetay.Name = "txtDetay";
        txtDetay.ReadOnly = true;
        txtDetay.ScrollBars = RichTextBoxScrollBars.Vertical;
        txtDetay.Size = new Size(350, 530);
        txtDetay.TabStop = false;
        // 
        // pnlDetayMetin
        // 
        pnlDetayMetin.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlDetayMetin.Controls.Add(txtDetay);
        pnlDetayMetin.Dock = DockStyle.Fill;
        pnlDetayMetin.Name = "pnlDetayMetin";
        pnlDetayMetin.Size = new Size(380, 560);
        pnlDetayMetin.Padding = new Padding(20, 4, 6, 8);
        // 
        // btnSupheliDuzenle
        // 
        btnSupheliDuzenle.Margin = new Padding(4, 3, 4, 3);
        btnSupheliDuzenle.Name = "btnSupheliDuzenle";
        btnSupheliDuzenle.Size = new Size(95, 36);
        btnSupheliDuzenle.Text = "Düzenle";
        btnSupheliDuzenle.Click += btnSupheliDuzenle_Click;
        // 
        // btnSupheliSil
        // 
        btnSupheliSil.Margin = new Padding(4, 3, 4, 3);
        btnSupheliSil.Name = "btnSupheliSil";
        btnSupheliSil.Size = new Size(70, 36);
        btnSupheliSil.Text = "Sil";
        btnSupheliSil.Click += btnSupheliSil_Click;
        // 
        // btnSahte
        // 
        btnSahte.Margin = new Padding(4, 3, 4, 3);
        btnSahte.Name = "btnSahte";
        btnSahte.Size = new Size(130, 36);
        btnSahte.Text = "Sahte İşaretle";
        btnSahte.Click += btnSahte_Click;
        // 
        // btnDelilDuzenle
        // 
        btnDelilDuzenle.Margin = new Padding(4, 3, 4, 3);
        btnDelilDuzenle.Name = "btnDelilDuzenle";
        btnDelilDuzenle.Size = new Size(95, 36);
        btnDelilDuzenle.Text = "Düzenle";
        btnDelilDuzenle.Click += btnDelilDuzenle_Click;
        // 
        // btnDelilSil
        // 
        btnDelilSil.Margin = new Padding(4, 3, 4, 3);
        btnDelilSil.Name = "btnDelilSil";
        btnDelilSil.Size = new Size(70, 36);
        btnDelilSil.Text = "Sil";
        btnDelilSil.Click += btnDelilSil_Click;
        // 
        // pnlSupheliButon
        // 
        pnlSupheliButon.Controls.Add(btnSupheliDuzenle);
        pnlSupheliButon.Controls.Add(btnSupheliSil);
        pnlSupheliButon.Dock = DockStyle.Bottom;
        pnlSupheliButon.Name = "pnlSupheliButon";
        pnlSupheliButon.Padding = new Padding(16, 0, 0, 0);
        pnlSupheliButon.Size = new Size(380, 56);
        // 
        // pnlDelilButon
        // 
        pnlDelilButon.Controls.Add(btnSahte);
        pnlDelilButon.Controls.Add(btnDelilDuzenle);
        pnlDelilButon.Controls.Add(btnDelilSil);
        pnlDelilButon.Dock = DockStyle.Bottom;
        pnlDelilButon.Name = "pnlDelilButon";
        pnlDelilButon.Padding = new Padding(16, 0, 0, 0);
        pnlDelilButon.Size = new Size(380, 56);
        // 
        // pnlDetay
        // 
        pnlDetay.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlDetay.Controls.Add(pnlDetayMetin);
        pnlDetay.Controls.Add(lblDetayBaslik);
        pnlDetay.Controls.Add(pnlSupheliButon);
        pnlDetay.Controls.Add(pnlDelilButon);
        pnlDetay.Dock = DockStyle.Fill;
        pnlDetay.Name = "pnlDetay";
        pnlDetay.Size = new Size(380, 672);
        // 
        // splitAna
        // 
        splitAna.Dock = DockStyle.Fill;
        splitAna.FixedPanel = DevExpress.XtraEditors.SplitFixedPanel.Panel2;
        splitAna.Name = "splitAna";
        splitAna.Panel1.Controls.Add(splitDosya);
        splitAna.Panel2.Controls.Add(pnlDetay);
        splitAna.Size = new Size(1200, 672);
        splitAna.SplitterPosition = 390;
        // 
        // VakaDosyasiForm
        // 
        AutoScaleDimensions = new SizeF(7F, 16F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1140, 700);
        Controls.Add(splitAna);
        Controls.Add(pnlUst);
        Name = "VakaDosyasiForm";
        MinimumSize = new Size(980, 600);
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Vaka Dosyası";
        ((System.ComponentModel.ISupportInitialize)stkUst).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlSuphelilerBaslik).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlSupheliler).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridSupheli).EndInit();
        ((System.ComponentModel.ISupportInitialize)viewSupheli).EndInit();
        ((System.ComponentModel.ISupportInitialize)barYuzde).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlDelillerBaslik).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlDeliller).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridDelil).EndInit();
        ((System.ComponentModel.ISupportInitialize)viewDelil).EndInit();
        ((System.ComponentModel.ISupportInitialize)splitDosya).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlDetayMetin).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlSupheliButon).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlDelilButon).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlDetay).EndInit();
        ((System.ComponentModel.ISupportInitialize)splitAna).EndInit();
        ((System.ComponentModel.ISupportInitialize)splitDosya.Panel1).EndInit();
        splitDosya.Panel1.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitDosya.Panel2).EndInit();
        splitDosya.Panel2.ResumeLayout(false);
        splitDosya.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitAna.Panel1).EndInit();
        splitAna.Panel1.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitAna.Panel2).EndInit();
        splitAna.Panel2.ResumeLayout(false);
        splitAna.ResumeLayout(false);
        stkUst.ResumeLayout(false);
        pnlUst.ResumeLayout(false);
        pnlSuphelilerBaslik.ResumeLayout(false);
        pnlSupheliler.ResumeLayout(false);
        pnlDelillerBaslik.ResumeLayout(false);
        pnlDeliller.ResumeLayout(false);
        pnlDetayMetin.ResumeLayout(false);
        pnlSupheliButon.ResumeLayout(false);
        pnlDelilButon.ResumeLayout(false);
        pnlDetay.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblBaslik;
    private DevExpress.XtraEditors.LabelControl lblBilgi;
    private DevExpress.XtraEditors.SimpleButton btnVakaKapat;
    private DevExpress.XtraEditors.SimpleButton btnAsistan;
    private DevExpress.XtraEditors.SimpleButton btnRapor;
    private DevExpress.XtraEditors.SimpleButton btnBulmaca;
    private DevExpress.Utils.Layout.StackPanel stkUst;
    private DevExpress.XtraEditors.PanelControl pnlUst;
    private DevExpress.XtraEditors.LabelControl lblSupheliler;
    private DevExpress.XtraEditors.SimpleButton btnIfadeler;
    private DevExpress.XtraEditors.SimpleButton btnSupheliYeni;
    private DevExpress.XtraEditors.PanelControl pnlSuphelilerBaslik;
    private DevExpress.XtraEditors.PanelControl pnlSupheliler;
    private DevExpress.XtraGrid.GridControl gridSupheli;
    private DevExpress.XtraGrid.Views.Grid.GridView viewSupheli;
    private DevExpress.XtraGrid.Columns.GridColumn colSupheliTamAd;
    private DevExpress.XtraGrid.Columns.GridColumn colSupheliAlibi;
    private DevExpress.XtraGrid.Columns.GridColumn colSupheliDelilSayisi;
    private DevExpress.XtraGrid.Columns.GridColumn colSupheliSupheYuzdesi;
    private DevExpress.XtraGrid.Columns.GridColumn colSupheliCubuk;
    private DevExpress.XtraEditors.Repository.RepositoryItemProgressBar barYuzde;
    private DevExpress.XtraEditors.LabelControl lblDeliller;
    private DevExpress.XtraEditors.SimpleButton btnDelilYeni;
    private DevExpress.XtraEditors.PanelControl pnlDelillerBaslik;
    private DevExpress.XtraEditors.PanelControl pnlDeliller;
    private DevExpress.XtraGrid.GridControl gridDelil;
    private DevExpress.XtraGrid.Views.Grid.GridView viewDelil;
    private DevExpress.XtraGrid.Columns.GridColumn colDelilTur;
    private DevExpress.XtraGrid.Columns.GridColumn colDelilAciklama;
    private DevExpress.XtraGrid.Columns.GridColumn colDelilSupheli;
    private DevExpress.XtraGrid.Columns.GridColumn colDelilPuan;
    private DevExpress.XtraGrid.Columns.GridColumn colDelilDurum;
    private DevExpress.XtraEditors.SplitContainerControl splitDosya;
    private DevExpress.XtraEditors.LabelControl lblDetayBaslik;
    private System.Windows.Forms.RichTextBox txtDetay;
    private DevExpress.XtraEditors.PanelControl pnlDetayMetin;
    private DevExpress.XtraEditors.SimpleButton btnSupheliDuzenle;
    private DevExpress.XtraEditors.SimpleButton btnSupheliSil;
    private DevExpress.XtraEditors.SimpleButton btnSahte;
    private DevExpress.XtraEditors.SimpleButton btnDelilDuzenle;
    private DevExpress.XtraEditors.SimpleButton btnDelilSil;
    private DevExpress.Utils.Layout.StackPanel pnlSupheliButon;
    private DevExpress.Utils.Layout.StackPanel pnlDelilButon;
    private DevExpress.XtraEditors.PanelControl pnlDetay;
    private DevExpress.XtraEditors.SplitContainerControl splitAna;
}
