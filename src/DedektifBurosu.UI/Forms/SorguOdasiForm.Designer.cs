namespace DedektifBurosu.UI.Forms;

partial class SorguOdasiForm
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
        pnlUst = new DevExpress.XtraEditors.PanelControl();
        sohbet = new DedektifBurosu.UI.Kontroller.SohbetGorunumu();
        cboHazirSoru = new DevExpress.XtraEditors.ComboBoxEdit();
        txtSoru = new DevExpress.XtraEditors.TextEdit();
        btnSor = new DevExpress.XtraEditors.SimpleButton();
        pnlAlt = new DevExpress.XtraEditors.PanelControl();
        ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cboHazirSoru.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtSoru.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).BeginInit();
        pnlUst.SuspendLayout();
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
        lblBaslik.Text = "Sorgu Odası";
        // 
        // lblBilgi
        // 
        lblBilgi.Appearance.ForeColor = Color.FromArgb(84, 94, 110);
        lblBilgi.Appearance.Options.UseForeColor = true;
        lblBilgi.Appearance.Options.UseTextOptions = true;
        lblBilgi.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
        lblBilgi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblBilgi.Dock = DockStyle.Bottom;
        lblBilgi.Padding = new Padding(24, 0, 8, 10);
        lblBilgi.Name = "lblBilgi";
        lblBilgi.Size = new Size(860, 34);
        lblBilgi.Text = "Bu bir canlandırmadır: yanıtları Google Gemini, dosyadaki bilgilerle üretir. Gerçek ifade değildir, kaydedilmez.";
        // 
        // pnlUst
        // 
        pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlUst.Controls.Add(lblBaslik);
        pnlUst.Controls.Add(lblBilgi);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Name = "pnlUst";
        pnlUst.Size = new Size(860, 88);
        // 
        // sohbet
        // 
        sohbet.Dock = DockStyle.Fill;
        sohbet.Name = "sohbet";
        sohbet.Size = new Size(860, 480);
        sohbet.TabStop = false;
        // 
        // cboHazirSoru
        // 
        cboHazirSoru.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cboHazirSoru.Location = new Point(22, 14);
        cboHazirSoru.Name = "cboHazirSoru";
        cboHazirSoru.Properties.NullValuePrompt = "Asistanın hazırladığı sorulardan birini seçin…";
        cboHazirSoru.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        cboHazirSoru.Size = new Size(816, 34);
        cboHazirSoru.TabIndex = 0;
        cboHazirSoru.SelectedIndexChanged += cboHazirSoru_SelectedIndexChanged;
        // 
        // txtSoru
        // 
        txtSoru.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSoru.Location = new Point(22, 58);
        txtSoru.Name = "txtSoru";
        txtSoru.Properties.MaxLength = 500;
        txtSoru.Properties.NullValuePrompt = "Şüpheliye bir soru yazın…";
        txtSoru.Size = new Size(706, 34);
        txtSoru.TabIndex = 1;
        // 
        // btnSor
        // 
        btnSor.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSor.Location = new Point(738, 57);
        btnSor.Name = "btnSor";
        btnSor.Size = new Size(100, 36);
        btnSor.TabIndex = 2;
        btnSor.Text = "Sor";
        btnSor.Click += btnSor_Click;
        // 
        // pnlAlt
        // 
        pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlAlt.Controls.Add(cboHazirSoru);
        pnlAlt.Controls.Add(txtSoru);
        pnlAlt.Controls.Add(btnSor);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(860, 108);
        // 
        // SorguOdasiForm
        // 
        AutoScaleDimensions = new SizeF(7F, 16F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(860, 660);
        Controls.Add(sohbet);
        Controls.Add(pnlAlt);
        Controls.Add(pnlUst);
        Name = "SorguOdasiForm";
        AcceptButton = btnSor;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(640, 480);
        Text = "Sorgu Odası";
        ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
        ((System.ComponentModel.ISupportInitialize)cboHazirSoru.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtSoru.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).EndInit();
        pnlUst.ResumeLayout(false);
        pnlAlt.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblBaslik;
    private DevExpress.XtraEditors.LabelControl lblBilgi;
    private DevExpress.XtraEditors.PanelControl pnlUst;
    private DedektifBurosu.UI.Kontroller.SohbetGorunumu sohbet;
    private DevExpress.XtraEditors.ComboBoxEdit cboHazirSoru;
    private DevExpress.XtraEditors.TextEdit txtSoru;
    private DevExpress.XtraEditors.SimpleButton btnSor;
    private DevExpress.XtraEditors.PanelControl pnlAlt;
}
