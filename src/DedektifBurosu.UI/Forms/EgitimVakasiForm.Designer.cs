namespace DedektifBurosu.UI.Forms;

partial class EgitimVakasiForm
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
        lblOzet = new DevExpress.XtraEditors.LabelControl();
        pnlUst = new DevExpress.XtraEditors.PanelControl();
        gridDeneme = new DevExpress.XtraGrid.GridControl();
        viewDeneme = new DevExpress.XtraGrid.Views.Grid.GridView();
        colDedektif = new DevExpress.XtraGrid.Columns.GridColumn();
        colRutbe = new DevExpress.XtraGrid.Columns.GridColumn();
        colEkip = new DevExpress.XtraGrid.Columns.GridColumn();
        colKapanisTarihi = new DevExpress.XtraGrid.Columns.GridColumn();
        colSonuc = new DevExpress.XtraGrid.Columns.GridColumn();
        pnlOrta = new DevExpress.XtraEditors.PanelControl();
        btnOlay = new DevExpress.XtraEditors.SimpleButton();
        btnAc = new DevExpress.XtraEditors.SimpleButton();
        btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
        btnSil = new DevExpress.XtraEditors.SimpleButton();
        btnKapat = new DevExpress.XtraEditors.SimpleButton();
        pnlAlt = new DevExpress.XtraEditors.PanelControl();
        ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridDeneme).BeginInit();
        ((System.ComponentModel.ISupportInitialize)viewDeneme).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlOrta).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).BeginInit();
        pnlUst.SuspendLayout();
        pnlOrta.SuspendLayout();
        pnlAlt.SuspendLayout();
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
        lblBaslik.Size = new Size(300, 52);
        lblBaslik.Text = "Başlık";
        // 
        // lblBilgi
        // 
        lblBilgi.Appearance.ForeColor = Color.FromArgb(84, 94, 110);
        lblBilgi.Appearance.Options.UseForeColor = true;
        lblBilgi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblBilgi.Dock = DockStyle.Top;
        lblBilgi.Padding = new Padding(24, 0, 8, 0);
        lblBilgi.Name = "lblBilgi";
        lblBilgi.Size = new Size(300, 24);
        lblBilgi.Text = "Bilgi";
        // 
        // lblOzet
        // 
        lblOzet.Appearance.Font = new Font("Segoe UI Semibold", 11F);
        lblOzet.Appearance.Options.UseFont = true;
        lblOzet.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblOzet.Dock = DockStyle.Top;
        lblOzet.Padding = new Padding(24, 8, 8, 0);
        lblOzet.Name = "lblOzet";
        lblOzet.Size = new Size(300, 36);
        lblOzet.Text = "Özet";
        // 
        // pnlUst
        // 
        pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlUst.Controls.Add(lblOzet);
        pnlUst.Controls.Add(lblBilgi);
        pnlUst.Controls.Add(lblBaslik);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Name = "pnlUst";
        pnlUst.Size = new Size(760, 122);
        // 
        // gridDeneme
        // 
        gridDeneme.Dock = DockStyle.Fill;
        gridDeneme.MainView = viewDeneme;
        gridDeneme.Name = "gridDeneme";
        gridDeneme.Size = new Size(716, 360);
        gridDeneme.TabIndex = 0;
        gridDeneme.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewDeneme });
        // 
        // viewDeneme
        // 
        viewDeneme.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colDedektif, colRutbe, colEkip, colKapanisTarihi, colSonuc });
        viewDeneme.GridControl = gridDeneme;
        viewDeneme.Name = "viewDeneme";
        viewDeneme.OptionsBehavior.Editable = false;
        viewDeneme.OptionsMenu.EnableGroupPanelMenu = false;
        viewDeneme.OptionsSelection.EnableAppearanceFocusedCell = false;
        viewDeneme.OptionsView.ShowGroupPanel = false;
        viewDeneme.OptionsView.ShowIndicator = false;
        viewDeneme.RowCellStyle += viewDeneme_RowCellStyle;
        viewDeneme.KeyDown += viewDeneme_KeyDown;
        viewDeneme.DoubleClick += viewDeneme_DoubleClick;
        // 
        // colDedektif
        // 
        colDedektif.Caption = "Dedektif";
        colDedektif.FieldName = "Dedektif";
        colDedektif.Name = "colDedektif";
        colDedektif.Visible = true;
        colDedektif.VisibleIndex = 0;
        colDedektif.Width = 180;
        // 
        // colRutbe
        // 
        colRutbe.Caption = "Rütbe";
        colRutbe.FieldName = "Rutbe";
        colRutbe.Name = "colRutbe";
        colRutbe.Visible = true;
        colRutbe.VisibleIndex = 1;
        colRutbe.Width = 140;
        // 
        // colEkip
        // 
        colEkip.Caption = "Ekip";
        colEkip.FieldName = "Ekip";
        colEkip.Name = "colEkip";
        colEkip.Visible = true;
        colEkip.VisibleIndex = 2;
        colEkip.Width = 110;
        // 
        // colKapanisTarihi
        // 
        colKapanisTarihi.Caption = "Çözdüğü tarih";
        colKapanisTarihi.DisplayFormat.FormatString = "dd.MM.yyyy";
        colKapanisTarihi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colKapanisTarihi.FieldName = "KapanisTarihi";
        colKapanisTarihi.Name = "colKapanisTarihi";
        colKapanisTarihi.Visible = true;
        colKapanisTarihi.VisibleIndex = 3;
        colKapanisTarihi.Width = 120;
        // 
        // colSonuc
        // 
        colSonuc.Caption = "Sonuç";
        colSonuc.FieldName = "Sonuc";
        colSonuc.Name = "colSonuc";
        colSonuc.Visible = true;
        colSonuc.VisibleIndex = 4;
        colSonuc.Width = 100;
        // 
        // pnlOrta
        // 
        pnlOrta.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlOrta.Controls.Add(gridDeneme);
        pnlOrta.Dock = DockStyle.Fill;
        pnlOrta.Name = "pnlOrta";
        pnlOrta.Padding = new Padding(22, 4, 22, 4);
        pnlOrta.Size = new Size(760, 376);
        // 
        // btnOlay
        // 
        btnOlay.Location = new Point(22, 13);
        btnOlay.Name = "btnOlay";
        btnOlay.Size = new Size(150, 36);
        btnOlay.TabIndex = 2;
        btnOlay.Text = "Olay Anlatımı";
        btnOlay.Click += btnOlay_Click;
        // 
        // btnDuzenle
        // 
        btnDuzenle.Location = new Point(182, 13);
        btnDuzenle.Name = "btnDuzenle";
        btnDuzenle.Size = new Size(100, 36);
        btnDuzenle.TabIndex = 4;
        btnDuzenle.Text = "Düzenle";
        btnDuzenle.Click += btnDuzenle_Click;
        // 
        // btnSil
        // 
        btnSil.Location = new Point(292, 13);
        btnSil.Name = "btnSil";
        btnSil.Size = new Size(100, 36);
        btnSil.TabIndex = 5;
        btnSil.Text = "Sil";
        btnSil.Click += btnSil_Click;
        // 
        // btnAc
        // 
        btnAc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAc.Location = new Point(478, 13);
        btnAc.Name = "btnAc";
        btnAc.Size = new Size(140, 36);
        btnAc.TabIndex = 1;
        btnAc.Text = "Dosyasını Aç";
        btnAc.Click += btnAc_Click;
        // 
        // btnKapat
        // 
        btnKapat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnKapat.DialogResult = DialogResult.OK;
        btnKapat.Location = new Point(628, 13);
        btnKapat.Name = "btnKapat";
        btnKapat.Size = new Size(110, 36);
        btnKapat.TabIndex = 3;
        btnKapat.Text = "Kapat";
        // 
        // pnlAlt
        // 
        pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlAlt.Controls.Add(btnOlay);
        pnlAlt.Controls.Add(btnDuzenle);
        pnlAlt.Controls.Add(btnSil);
        pnlAlt.Controls.Add(btnAc);
        pnlAlt.Controls.Add(btnKapat);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(760, 62);
        // 
        // EgitimVakasiForm
        // 
        AutoScaleDimensions = new SizeF(7F, 16F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(760, 560);
        Controls.Add(pnlOrta);
        Controls.Add(pnlAlt);
        Controls.Add(pnlUst);
        Name = "EgitimVakasiForm";
        CancelButton = btnKapat;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(620, 420);
        Text = "Eğitim Vakası";
        ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridDeneme).EndInit();
        ((System.ComponentModel.ISupportInitialize)viewDeneme).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlOrta).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).EndInit();
        pnlUst.ResumeLayout(false);
        pnlOrta.ResumeLayout(false);
        pnlAlt.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblBaslik;
    private DevExpress.XtraEditors.LabelControl lblBilgi;
    private DevExpress.XtraEditors.LabelControl lblOzet;
    private DevExpress.XtraEditors.PanelControl pnlUst;
    private DevExpress.XtraGrid.GridControl gridDeneme;
    private DevExpress.XtraGrid.Views.Grid.GridView viewDeneme;
    private DevExpress.XtraGrid.Columns.GridColumn colDedektif;
    private DevExpress.XtraGrid.Columns.GridColumn colRutbe;
    private DevExpress.XtraGrid.Columns.GridColumn colEkip;
    private DevExpress.XtraGrid.Columns.GridColumn colKapanisTarihi;
    private DevExpress.XtraGrid.Columns.GridColumn colSonuc;
    private DevExpress.XtraEditors.PanelControl pnlOrta;
    private DevExpress.XtraEditors.SimpleButton btnOlay;
    private DevExpress.XtraEditors.SimpleButton btnAc;
    private DevExpress.XtraEditors.SimpleButton btnDuzenle;
    private DevExpress.XtraEditors.SimpleButton btnSil;
    private DevExpress.XtraEditors.SimpleButton btnKapat;
    private DevExpress.XtraEditors.PanelControl pnlAlt;
}
