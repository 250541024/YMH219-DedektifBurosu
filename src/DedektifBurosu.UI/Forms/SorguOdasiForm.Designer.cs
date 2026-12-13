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
        memoSohbet = new DevExpress.XtraEditors.MemoEdit();
        pnlAlt = new DevExpress.XtraEditors.PanelControl();
        cboHazirSoru = new DevExpress.XtraEditors.ComboBoxEdit();
        txtSoru = new DevExpress.XtraEditors.TextEdit();
        btnSor = new DevExpress.XtraEditors.SimpleButton();
        pnlBekle = new DevExpress.XtraEditors.PanelControl();
        prgBekle = new DevExpress.XtraEditors.MarqueeProgressBarControl();
        lblBekle = new DevExpress.XtraEditors.LabelControl();
        ((System.ComponentModel.ISupportInitialize)memoSohbet.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cboHazirSoru.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtSoru.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlBekle).BeginInit();
        ((System.ComponentModel.ISupportInitialize)prgBekle.Properties).BeginInit();
        pnlAlt.SuspendLayout();
        pnlBekle.SuspendLayout();
        SuspendLayout();
        // 
        // lblBaslik
        // 
        lblBaslik.Appearance.Font = new Font("Courier New", 16F, FontStyle.Bold);
        lblBaslik.Appearance.Options.UseFont = true;
        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Location = new Point(0, 0);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Padding = new Padding(16, 12, 16, 4);
        lblBaslik.Size = new Size(900, 46);
        lblBaslik.TabIndex = 0;
        lblBaslik.Text = "Sorgu Odası";
        // 
        // lblBilgi
        // 
        lblBilgi.Appearance.ForeColor = Color.Gray;
        lblBilgi.Appearance.Options.UseForeColor = true;
        lblBilgi.Dock = DockStyle.Top;
        lblBilgi.Location = new Point(0, 46);
        lblBilgi.Name = "lblBilgi";
        lblBilgi.Padding = new Padding(18, 2, 16, 10);
        lblBilgi.Size = new Size(900, 28);
        lblBilgi.TabIndex = 1;
        lblBilgi.Text = "Bu bir canlandırmadır: yanıtları Google Gemini, dosyadaki bilgilere dayanarak şüphelinin yerine üretir. Gerçek ifade değildir, kaydedilmez.";
        // 
        // memoSohbet
        // 
        memoSohbet.Dock = DockStyle.Fill;
        memoSohbet.Location = new Point(0, 74);
        memoSohbet.Name = "memoSohbet";
        memoSohbet.Padding = new Padding(8);
        memoSohbet.Properties.Appearance.Font = new Font("Segoe UI", 10F);
        memoSohbet.Properties.Appearance.Options.UseFont = true;
        memoSohbet.Properties.ReadOnly = true;
        memoSohbet.Properties.ScrollBars = ScrollBars.Vertical;
        memoSohbet.Size = new Size(900, 436);
        memoSohbet.TabIndex = 2;
        // 
        // pnlAlt
        // 
        pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlAlt.Controls.Add(pnlBekle);
        pnlAlt.Controls.Add(btnSor);
        pnlAlt.Controls.Add(txtSoru);
        pnlAlt.Controls.Add(cboHazirSoru);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Location = new Point(0, 510);
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(900, 140);
        pnlAlt.TabIndex = 3;
        // 
        // cboHazirSoru
        // 
        cboHazirSoru.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cboHazirSoru.Location = new Point(16, 12);
        cboHazirSoru.Name = "cboHazirSoru";
        cboHazirSoru.Properties.NullValuePrompt = "Asistanın hazırladığı sorulardan birini seçin…";
        cboHazirSoru.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        cboHazirSoru.Size = new Size(868, 34);
        cboHazirSoru.TabIndex = 0;
        cboHazirSoru.SelectedIndexChanged += cboHazirSoru_SelectedIndexChanged;
        // 
        // txtSoru
        // 
        txtSoru.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSoru.Location = new Point(16, 54);
        txtSoru.Name = "txtSoru";
        txtSoru.Properties.MaxLength = 500;
        txtSoru.Properties.NullValuePrompt = "Şüpheliye bir soru yazın…";
        txtSoru.Size = new Size(758, 34);
        txtSoru.TabIndex = 1;
        // 
        // btnSor
        // 
        btnSor.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSor.Location = new Point(784, 53);
        btnSor.Name = "btnSor";
        btnSor.Size = new Size(100, 36);
        btnSor.TabIndex = 2;
        btnSor.Text = "Sor";
        btnSor.Click += btnSor_Click;
        // 
        // pnlBekle
        // 
        pnlBekle.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlBekle.Controls.Add(prgBekle);
        pnlBekle.Controls.Add(lblBekle);
        pnlBekle.Location = new Point(16, 98);
        pnlBekle.Name = "pnlBekle";
        pnlBekle.Size = new Size(500, 34);
        pnlBekle.TabIndex = 3;
        pnlBekle.Visible = false;
        // 
        // prgBekle
        // 
        prgBekle.Location = new Point(0, 8);
        prgBekle.Name = "prgBekle";
        prgBekle.Size = new Size(160, 18);
        prgBekle.TabIndex = 0;
        // 
        // lblBekle
        // 
        lblBekle.Location = new Point(172, 9);
        lblBekle.Name = "lblBekle";
        lblBekle.Size = new Size(200, 16);
        lblBekle.TabIndex = 1;
        lblBekle.Text = "Şüpheli düşünüyor…";
        // 
        // SorguOdasiForm
        // 
        AutoScaleDimensions = new SizeF(7F, 16F);
        AutoScaleMode = AutoScaleMode.Font;
        AcceptButton = btnSor;
        ClientSize = new Size(900, 650);
        Controls.Add(memoSohbet);
        Controls.Add(pnlAlt);
        Controls.Add(lblBilgi);
        Controls.Add(lblBaslik);
        MinimizeBox = false;
        Name = "SorguOdasiForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Sorgu Odası";
        ((System.ComponentModel.ISupportInitialize)memoSohbet.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).EndInit();
        ((System.ComponentModel.ISupportInitialize)cboHazirSoru.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtSoru.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlBekle).EndInit();
        ((System.ComponentModel.ISupportInitialize)prgBekle.Properties).EndInit();
        pnlAlt.ResumeLayout(false);
        pnlBekle.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblBaslik;
    private DevExpress.XtraEditors.LabelControl lblBilgi;
    private DevExpress.XtraEditors.MemoEdit memoSohbet;
    private DevExpress.XtraEditors.PanelControl pnlAlt;
    private DevExpress.XtraEditors.ComboBoxEdit cboHazirSoru;
    private DevExpress.XtraEditors.TextEdit txtSoru;
    private DevExpress.XtraEditors.SimpleButton btnSor;
    private DevExpress.XtraEditors.PanelControl pnlBekle;
    private DevExpress.XtraEditors.MarqueeProgressBarControl prgBekle;
    private DevExpress.XtraEditors.LabelControl lblBekle;
}
