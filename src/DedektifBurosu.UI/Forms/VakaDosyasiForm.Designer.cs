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
        btnBulmaca = new DevExpress.XtraEditors.SimpleButton();
        btnAsistan = new DevExpress.XtraEditors.SimpleButton();
        btnRapor = new DevExpress.XtraEditors.SimpleButton();
        btnVakaKapat = new DevExpress.XtraEditors.SimpleButton();
        lblBaslik = new DevExpress.XtraEditors.LabelControl();
        lblBilgi = new DevExpress.XtraEditors.LabelControl();
        splitDosya = new DevExpress.XtraEditors.SplitContainerControl();
        grpSupheliler = new DevExpress.XtraEditors.GroupControl();
        pnlSupheliButon = new DevExpress.XtraEditors.PanelControl();
        btnSupheliYeni = new DevExpress.XtraEditors.SimpleButton();
        btnSupheliDuzenle = new DevExpress.XtraEditors.SimpleButton();
        btnSupheliSil = new DevExpress.XtraEditors.SimpleButton();
        btnSorgu = new DevExpress.XtraEditors.SimpleButton();
        gridSupheli = new DevExpress.XtraGrid.GridControl();
        viewSupheli = new DevExpress.XtraGrid.Views.Grid.GridView();
        colSupheliTamAd = new DevExpress.XtraGrid.Columns.GridColumn();
        colSupheliYas = new DevExpress.XtraGrid.Columns.GridColumn();
        colSupheliMotivasyon = new DevExpress.XtraGrid.Columns.GridColumn();
        colSupheliAlibi = new DevExpress.XtraGrid.Columns.GridColumn();
        colSupheliDelilSayisi = new DevExpress.XtraGrid.Columns.GridColumn();
        colSupheliSupheYuzdesi = new DevExpress.XtraGrid.Columns.GridColumn();
        barYuzde = new DevExpress.XtraEditors.Repository.RepositoryItemProgressBar();
        grpDeliller = new DevExpress.XtraEditors.GroupControl();
        pnlDelilButon = new DevExpress.XtraEditors.PanelControl();
        btnDelilYeni = new DevExpress.XtraEditors.SimpleButton();
        btnDelilDuzenle = new DevExpress.XtraEditors.SimpleButton();
        btnDelilSil = new DevExpress.XtraEditors.SimpleButton();
        btnSahte = new DevExpress.XtraEditors.SimpleButton();
        gridDelil = new DevExpress.XtraGrid.GridControl();
        viewDelil = new DevExpress.XtraGrid.Views.Grid.GridView();
        colDelilTur = new DevExpress.XtraGrid.Columns.GridColumn();
        colDelilAciklama = new DevExpress.XtraGrid.Columns.GridColumn();
        colDelilSupheli = new DevExpress.XtraGrid.Columns.GridColumn();
        colDelilBulunmaTarihi = new DevExpress.XtraGrid.Columns.GridColumn();
        colDelilPuan = new DevExpress.XtraGrid.Columns.GridColumn();
        colDelilDurum = new DevExpress.XtraGrid.Columns.GridColumn();
        ((System.ComponentModel.ISupportInitialize)splitDosya).BeginInit();
        ((System.ComponentModel.ISupportInitialize)splitDosya.Panel1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)splitDosya.Panel2).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grpSupheliler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlSupheliButon).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridSupheli).BeginInit();
        ((System.ComponentModel.ISupportInitialize)viewSupheli).BeginInit();
        ((System.ComponentModel.ISupportInitialize)barYuzde).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grpDeliller).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlDelilButon).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridDelil).BeginInit();
        ((System.ComponentModel.ISupportInitialize)viewDelil).BeginInit();
        splitDosya.SuspendLayout();
        splitDosya.Panel1.SuspendLayout();
        splitDosya.Panel2.SuspendLayout();
        grpSupheliler.SuspendLayout();
        pnlSupheliButon.SuspendLayout();
        grpDeliller.SuspendLayout();
        pnlDelilButon.SuspendLayout();
        SuspendLayout();
        // 
        // btnBulmaca
        // 
        btnBulmaca.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnBulmaca.Location = new Point(544, 14);
        btnBulmaca.Name = "btnBulmaca";
        btnBulmaca.Size = new Size(130, 36);
        btnBulmaca.TabIndex = 6;
        btnBulmaca.Text = "Olay Anlatımı";
        btnBulmaca.Visible = false;
        btnBulmaca.Click += btnBulmaca_Click;
        // 
        // btnAsistan
        // 
        btnAsistan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAsistan.Location = new Point(682, 14);
        btnAsistan.Name = "btnAsistan";
        btnAsistan.Size = new Size(130, 36);
        btnAsistan.TabIndex = 5;
        btnAsistan.Text = "Vaka Asistanı";
        btnAsistan.Click += btnAsistan_Click;
        // 
        // btnRapor
        // 
        btnRapor.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRapor.Location = new Point(820, 14);
        btnRapor.Name = "btnRapor";
        btnRapor.Size = new Size(130, 36);
        btnRapor.TabIndex = 3;
        btnRapor.Text = "Rapor";
        btnRapor.Click += btnRapor_Click;
        // 
        // btnVakaKapat
        // 
        btnVakaKapat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnVakaKapat.Location = new Point(958, 14);
        btnVakaKapat.Name = "btnVakaKapat";
        btnVakaKapat.Size = new Size(130, 36);
        btnVakaKapat.TabIndex = 4;
        btnVakaKapat.Text = "Vakayı Kapat";
        btnVakaKapat.Click += btnVakaKapat_Click;
        // 
        // lblBaslik
        // 
        lblBaslik.Appearance.Font = new Font("Courier New", 18F, FontStyle.Bold);
        lblBaslik.Appearance.Options.UseFont = true;
        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Location = new Point(0, 0);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Padding = new Padding(16, 12, 16, 4);
        lblBaslik.Size = new Size(1100, 50);
        lblBaslik.TabIndex = 0;
        lblBaslik.Text = "Vaka";
        // 
        // lblBilgi
        // 
        lblBilgi.Dock = DockStyle.Top;
        lblBilgi.Location = new Point(0, 50);
        lblBilgi.Name = "lblBilgi";
        lblBilgi.Padding = new Padding(18, 4, 16, 14);
        lblBilgi.Size = new Size(1100, 34);
        lblBilgi.TabIndex = 1;
        lblBilgi.Text = "Bilgi";
        // 
        // splitDosya
        // 
        splitDosya.Dock = DockStyle.Fill;
        splitDosya.Horizontal = false;
        splitDosya.Location = new Point(0, 84);
        splitDosya.Name = "splitDosya";
        splitDosya.Panel1.Controls.Add(grpSupheliler);
        splitDosya.Panel2.Controls.Add(grpDeliller);
        splitDosya.Size = new Size(1100, 636);
        splitDosya.SplitterPosition = 290;
        splitDosya.TabIndex = 2;
        // 
        // grpSupheliler
        // 
        grpSupheliler.Controls.Add(gridSupheli);
        grpSupheliler.Controls.Add(pnlSupheliButon);
        grpSupheliler.Dock = DockStyle.Fill;
        grpSupheliler.Location = new Point(0, 0);
        grpSupheliler.Name = "grpSupheliler";
        grpSupheliler.Size = new Size(1100, 290);
        grpSupheliler.TabIndex = 0;
        grpSupheliler.Text = "Şüpheliler";
        // 
        // pnlSupheliButon
        // 
        pnlSupheliButon.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlSupheliButon.Controls.Add(btnSupheliYeni);
        pnlSupheliButon.Controls.Add(btnSupheliDuzenle);
        pnlSupheliButon.Controls.Add(btnSupheliSil);
        pnlSupheliButon.Controls.Add(btnSorgu);
        pnlSupheliButon.Dock = DockStyle.Top;
        pnlSupheliButon.Location = new Point(2, 28);
        pnlSupheliButon.Name = "pnlSupheliButon";
        pnlSupheliButon.Size = new Size(1096, 50);
        pnlSupheliButon.TabIndex = 0;
        // 
        // btnSupheliYeni
        // 
        btnSupheliYeni.Location = new Point(10, 7);
        btnSupheliYeni.Name = "btnSupheliYeni";
        btnSupheliYeni.Size = new Size(130, 36);
        btnSupheliYeni.TabIndex = 0;
        btnSupheliYeni.Text = "Yeni Şüpheli";
        btnSupheliYeni.Click += btnSupheliYeni_Click;
        // 
        // btnSupheliDuzenle
        // 
        btnSupheliDuzenle.Location = new Point(148, 7);
        btnSupheliDuzenle.Name = "btnSupheliDuzenle";
        btnSupheliDuzenle.Size = new Size(130, 36);
        btnSupheliDuzenle.TabIndex = 1;
        btnSupheliDuzenle.Text = "Düzenle";
        btnSupheliDuzenle.Click += btnSupheliDuzenle_Click;
        // 
        // btnSupheliSil
        // 
        btnSupheliSil.Location = new Point(286, 7);
        btnSupheliSil.Name = "btnSupheliSil";
        btnSupheliSil.Size = new Size(130, 36);
        btnSupheliSil.TabIndex = 2;
        btnSupheliSil.Text = "Sil";
        btnSupheliSil.Click += btnSupheliSil_Click;
        // 
        // btnSorgu
        // 
        btnSorgu.Location = new Point(434, 7);
        btnSorgu.Name = "btnSorgu";
        btnSorgu.Size = new Size(150, 36);
        btnSorgu.TabIndex = 3;
        btnSorgu.Text = "Sorgu Soruları";
        btnSorgu.Click += btnSorgu_Click;
        // 
        // gridSupheli
        // 
        gridSupheli.Dock = DockStyle.Fill;
        gridSupheli.Location = new Point(2, 78);
        gridSupheli.MainView = viewSupheli;
        gridSupheli.Name = "gridSupheli";
        gridSupheli.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { barYuzde });
        gridSupheli.Size = new Size(1096, 210);
        gridSupheli.TabIndex = 1;
        gridSupheli.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewSupheli });
        // 
        // viewSupheli
        // 
        viewSupheli.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colSupheliTamAd, colSupheliYas, colSupheliMotivasyon, colSupheliAlibi, colSupheliDelilSayisi, colSupheliSupheYuzdesi });
        viewSupheli.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
        viewSupheli.GridControl = gridSupheli;
        viewSupheli.Name = "viewSupheli";
        viewSupheli.OptionsBehavior.Editable = false;
        viewSupheli.OptionsSelection.EnableAppearanceFocusedCell = false;
        viewSupheli.OptionsView.ShowGroupPanel = false;
        viewSupheli.OptionsView.ShowIndicator = false;
        viewSupheli.CustomColumnDisplayText += viewSupheli_CustomColumnDisplayText;
        viewSupheli.DoubleClick += viewSupheli_DoubleClick;
        // 
        // colSupheliTamAd
        // 
        colSupheliTamAd.Caption = "Ad Soyad";
        colSupheliTamAd.FieldName = "TamAd";
        colSupheliTamAd.Name = "colSupheliTamAd";
        colSupheliTamAd.Visible = true;
        colSupheliTamAd.VisibleIndex = 0;
        colSupheliTamAd.Width = 160;
        // 
        // colSupheliYas
        // 
        colSupheliYas.Caption = "Yaş";
        colSupheliYas.FieldName = "Yas";
        colSupheliYas.Name = "colSupheliYas";
        colSupheliYas.Visible = true;
        colSupheliYas.VisibleIndex = 1;
        colSupheliYas.Width = 50;
        // 
        // colSupheliMotivasyon
        // 
        colSupheliMotivasyon.Caption = "Motivasyon";
        colSupheliMotivasyon.FieldName = "Motivasyon";
        colSupheliMotivasyon.Name = "colSupheliMotivasyon";
        colSupheliMotivasyon.Visible = true;
        colSupheliMotivasyon.VisibleIndex = 2;
        colSupheliMotivasyon.Width = 300;
        // 
        // colSupheliAlibi
        // 
        colSupheliAlibi.Caption = "Alibi";
        colSupheliAlibi.FieldName = "Alibi";
        colSupheliAlibi.Name = "colSupheliAlibi";
        colSupheliAlibi.Visible = true;
        colSupheliAlibi.VisibleIndex = 3;
        colSupheliAlibi.Width = 60;
        // 
        // colSupheliDelilSayisi
        // 
        colSupheliDelilSayisi.Caption = "Delil";
        colSupheliDelilSayisi.FieldName = "DelilSayisi";
        colSupheliDelilSayisi.Name = "colSupheliDelilSayisi";
        colSupheliDelilSayisi.Visible = true;
        colSupheliDelilSayisi.VisibleIndex = 4;
        colSupheliDelilSayisi.Width = 55;
        // 
        // colSupheliSupheYuzdesi
        // 
        colSupheliSupheYuzdesi.Caption = "Şüphe";
        colSupheliSupheYuzdesi.ColumnEdit = barYuzde;
        colSupheliSupheYuzdesi.FieldName = "SupheYuzdesi";
        colSupheliSupheYuzdesi.Name = "colSupheliSupheYuzdesi";
        colSupheliSupheYuzdesi.Visible = true;
        colSupheliSupheYuzdesi.VisibleIndex = 5;
        colSupheliSupheYuzdesi.Width = 260;
        // 
        // barYuzde
        // 
        barYuzde.Name = "barYuzde";
        barYuzde.ShowTitle = true;
        // 
        // grpDeliller
        // 
        grpDeliller.Controls.Add(gridDelil);
        grpDeliller.Controls.Add(pnlDelilButon);
        grpDeliller.Dock = DockStyle.Fill;
        grpDeliller.Location = new Point(0, 0);
        grpDeliller.Name = "grpDeliller";
        grpDeliller.Size = new Size(1100, 336);
        grpDeliller.TabIndex = 0;
        grpDeliller.Text = "Deliller";
        // 
        // pnlDelilButon
        // 
        pnlDelilButon.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlDelilButon.Controls.Add(btnDelilYeni);
        pnlDelilButon.Controls.Add(btnDelilDuzenle);
        pnlDelilButon.Controls.Add(btnDelilSil);
        pnlDelilButon.Controls.Add(btnSahte);
        pnlDelilButon.Dock = DockStyle.Top;
        pnlDelilButon.Location = new Point(2, 28);
        pnlDelilButon.Name = "pnlDelilButon";
        pnlDelilButon.Size = new Size(1096, 50);
        pnlDelilButon.TabIndex = 0;
        // 
        // btnDelilYeni
        // 
        btnDelilYeni.Location = new Point(10, 7);
        btnDelilYeni.Name = "btnDelilYeni";
        btnDelilYeni.Size = new Size(130, 36);
        btnDelilYeni.TabIndex = 0;
        btnDelilYeni.Text = "Yeni Delil";
        btnDelilYeni.Click += btnDelilYeni_Click;
        // 
        // btnDelilDuzenle
        // 
        btnDelilDuzenle.Location = new Point(148, 7);
        btnDelilDuzenle.Name = "btnDelilDuzenle";
        btnDelilDuzenle.Size = new Size(130, 36);
        btnDelilDuzenle.TabIndex = 1;
        btnDelilDuzenle.Text = "Düzenle";
        btnDelilDuzenle.Click += btnDelilDuzenle_Click;
        // 
        // btnDelilSil
        // 
        btnDelilSil.Location = new Point(286, 7);
        btnDelilSil.Name = "btnDelilSil";
        btnDelilSil.Size = new Size(130, 36);
        btnDelilSil.TabIndex = 2;
        btnDelilSil.Text = "Sil";
        btnDelilSil.Click += btnDelilSil_Click;
        // 
        // btnSahte
        // 
        btnSahte.Location = new Point(424, 7);
        btnSahte.Name = "btnSahte";
        btnSahte.Size = new Size(130, 36);
        btnSahte.TabIndex = 3;
        btnSahte.Text = "Sahte İşaretle";
        btnSahte.Click += btnSahte_Click;
        // 
        // gridDelil
        // 
        gridDelil.Dock = DockStyle.Fill;
        gridDelil.Location = new Point(2, 78);
        gridDelil.MainView = viewDelil;
        gridDelil.Name = "gridDelil";
        gridDelil.Size = new Size(1096, 256);
        gridDelil.TabIndex = 1;
        gridDelil.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewDelil });
        // 
        // viewDelil
        // 
        viewDelil.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colDelilTur, colDelilAciklama, colDelilSupheli, colDelilBulunmaTarihi, colDelilPuan, colDelilDurum });
        viewDelil.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
        viewDelil.GridControl = gridDelil;
        viewDelil.Name = "viewDelil";
        viewDelil.OptionsBehavior.Editable = false;
        viewDelil.OptionsSelection.EnableAppearanceFocusedCell = false;
        viewDelil.OptionsView.ShowGroupPanel = false;
        viewDelil.OptionsView.ShowIndicator = false;
        viewDelil.RowStyle += viewDelil_RowStyle;
        viewDelil.FocusedRowObjectChanged += viewDelil_FocusedRowObjectChanged;
        viewDelil.DoubleClick += viewDelil_DoubleClick;
        // 
        // colDelilTur
        // 
        colDelilTur.Caption = "Tür";
        colDelilTur.FieldName = "Tur";
        colDelilTur.Name = "colDelilTur";
        colDelilTur.Visible = true;
        colDelilTur.VisibleIndex = 0;
        colDelilTur.Width = 110;
        // 
        // colDelilAciklama
        // 
        colDelilAciklama.Caption = "Açıklama";
        colDelilAciklama.FieldName = "Aciklama";
        colDelilAciklama.Name = "colDelilAciklama";
        colDelilAciklama.Visible = true;
        colDelilAciklama.VisibleIndex = 1;
        colDelilAciklama.Width = 340;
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
        // colDelilBulunmaTarihi
        // 
        colDelilBulunmaTarihi.Caption = "Bulunma";
        colDelilBulunmaTarihi.DisplayFormat.FormatString = "dd.MM.yyyy";
        colDelilBulunmaTarihi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colDelilBulunmaTarihi.FieldName = "BulunmaTarihi";
        colDelilBulunmaTarihi.Name = "colDelilBulunmaTarihi";
        colDelilBulunmaTarihi.Visible = true;
        colDelilBulunmaTarihi.VisibleIndex = 3;
        colDelilBulunmaTarihi.Width = 90;
        // 
        // colDelilPuan
        // 
        colDelilPuan.Caption = "Puan";
        colDelilPuan.DisplayFormat.FormatString = "0";
        colDelilPuan.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        colDelilPuan.FieldName = "Puan";
        colDelilPuan.Name = "colDelilPuan";
        colDelilPuan.Visible = true;
        colDelilPuan.VisibleIndex = 4;
        colDelilPuan.Width = 55;
        // 
        // colDelilDurum
        // 
        colDelilDurum.Caption = "Durum";
        colDelilDurum.FieldName = "Durum";
        colDelilDurum.Name = "colDelilDurum";
        colDelilDurum.Visible = true;
        colDelilDurum.VisibleIndex = 5;
        colDelilDurum.Width = 75;
        // 
        // VakaDosyasiForm
        // 
        AutoScaleDimensions = new SizeF(7F, 16F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 720);
        Controls.Add(btnBulmaca);
        Controls.Add(btnAsistan);
        Controls.Add(btnVakaKapat);
        Controls.Add(btnRapor);
        Controls.Add(splitDosya);
        Controls.Add(lblBilgi);
        Controls.Add(lblBaslik);
        MinimizeBox = false;
        Name = "VakaDosyasiForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Vaka Dosyası";
        ((System.ComponentModel.ISupportInitialize)splitDosya).EndInit();
        ((System.ComponentModel.ISupportInitialize)splitDosya.Panel1).EndInit();
        ((System.ComponentModel.ISupportInitialize)splitDosya.Panel2).EndInit();
        ((System.ComponentModel.ISupportInitialize)grpSupheliler).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlSupheliButon).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridSupheli).EndInit();
        ((System.ComponentModel.ISupportInitialize)viewSupheli).EndInit();
        ((System.ComponentModel.ISupportInitialize)barYuzde).EndInit();
        ((System.ComponentModel.ISupportInitialize)grpDeliller).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlDelilButon).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridDelil).EndInit();
        ((System.ComponentModel.ISupportInitialize)viewDelil).EndInit();
        splitDosya.ResumeLayout(false);
        splitDosya.Panel1.ResumeLayout(false);
        splitDosya.Panel2.ResumeLayout(false);
        grpSupheliler.ResumeLayout(false);
        pnlSupheliButon.ResumeLayout(false);
        grpDeliller.ResumeLayout(false);
        pnlDelilButon.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.SimpleButton btnBulmaca;
    private DevExpress.XtraEditors.SimpleButton btnAsistan;
    private DevExpress.XtraEditors.SimpleButton btnRapor;
    private DevExpress.XtraEditors.SimpleButton btnVakaKapat;
    private DevExpress.XtraEditors.LabelControl lblBaslik;
    private DevExpress.XtraEditors.LabelControl lblBilgi;
    private DevExpress.XtraEditors.SplitContainerControl splitDosya;
    private DevExpress.XtraEditors.GroupControl grpSupheliler;
    private DevExpress.XtraEditors.PanelControl pnlSupheliButon;
    private DevExpress.XtraEditors.SimpleButton btnSupheliYeni;
    private DevExpress.XtraEditors.SimpleButton btnSupheliDuzenle;
    private DevExpress.XtraEditors.SimpleButton btnSupheliSil;
    private DevExpress.XtraEditors.SimpleButton btnSorgu;
    private DevExpress.XtraGrid.GridControl gridSupheli;
    private DevExpress.XtraGrid.Views.Grid.GridView viewSupheli;
    private DevExpress.XtraGrid.Columns.GridColumn colSupheliTamAd;
    private DevExpress.XtraGrid.Columns.GridColumn colSupheliYas;
    private DevExpress.XtraGrid.Columns.GridColumn colSupheliMotivasyon;
    private DevExpress.XtraGrid.Columns.GridColumn colSupheliAlibi;
    private DevExpress.XtraGrid.Columns.GridColumn colSupheliDelilSayisi;
    private DevExpress.XtraGrid.Columns.GridColumn colSupheliSupheYuzdesi;
    private DevExpress.XtraEditors.Repository.RepositoryItemProgressBar barYuzde;
    private DevExpress.XtraEditors.GroupControl grpDeliller;
    private DevExpress.XtraEditors.PanelControl pnlDelilButon;
    private DevExpress.XtraEditors.SimpleButton btnDelilYeni;
    private DevExpress.XtraEditors.SimpleButton btnDelilDuzenle;
    private DevExpress.XtraEditors.SimpleButton btnDelilSil;
    private DevExpress.XtraEditors.SimpleButton btnSahte;
    private DevExpress.XtraGrid.GridControl gridDelil;
    private DevExpress.XtraGrid.Views.Grid.GridView viewDelil;
    private DevExpress.XtraGrid.Columns.GridColumn colDelilTur;
    private DevExpress.XtraGrid.Columns.GridColumn colDelilAciklama;
    private DevExpress.XtraGrid.Columns.GridColumn colDelilSupheli;
    private DevExpress.XtraGrid.Columns.GridColumn colDelilBulunmaTarihi;
    private DevExpress.XtraGrid.Columns.GridColumn colDelilPuan;
    private DevExpress.XtraGrid.Columns.GridColumn colDelilDurum;
}
