namespace DedektifBurosu.UI.Forms;

partial class OkumaForm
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
        pnlUst = new DevExpress.XtraEditors.PanelControl();
        chkMetin = new DevExpress.XtraEditors.CheckButton();
        chkIfadeler = new DevExpress.XtraEditors.CheckButton();
        pnlBolum = new DevExpress.XtraEditors.PanelControl();
        txtMetin = new System.Windows.Forms.RichTextBox();
        pnlMetin = new DevExpress.XtraEditors.PanelControl();
        btnKapat = new DevExpress.XtraEditors.SimpleButton();
        pnlAlt = new DevExpress.XtraEditors.PanelControl();
        ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlBolum).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlMetin).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).BeginInit();
        pnlUst.SuspendLayout();
        pnlBolum.SuspendLayout();
        pnlMetin.SuspendLayout();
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
        // pnlUst
        // 
        pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlUst.Controls.Add(lblBaslik);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Name = "pnlUst";
        pnlUst.Size = new Size(720, 62);
        // 
        // chkMetin
        // 
        chkMetin.Checked = true;
        chkMetin.GroupIndex = 1;
        chkMetin.Location = new Point(22, 2);
        chkMetin.Name = "chkMetin";
        chkMetin.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
        chkMetin.Size = new Size(130, 36);
        chkMetin.Text = "Olay Anlatımı";
        // 
        // chkIfadeler
        // 
        chkIfadeler.GroupIndex = 1;
        chkIfadeler.Location = new Point(158, 2);
        chkIfadeler.Name = "chkIfadeler";
        chkIfadeler.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
        chkIfadeler.Size = new Size(170, 36);
        chkIfadeler.Text = "İfadeler ve Sorgular";
        // 
        // pnlBolum
        // 
        pnlBolum.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlBolum.Controls.Add(chkMetin);
        pnlBolum.Controls.Add(chkIfadeler);
        pnlBolum.Dock = DockStyle.Top;
        pnlBolum.Name = "pnlBolum";
        pnlBolum.Size = new Size(720, 48);
        pnlBolum.Visible = false;
        // 
        // txtMetin
        // 
        txtMetin.BorderStyle = System.Windows.Forms.BorderStyle.None;
        txtMetin.DetectUrls = false;
        txtMetin.Dock = DockStyle.Fill;
        txtMetin.Font = new Font("Segoe UI", 11F);
        txtMetin.Name = "txtMetin";
        txtMetin.ReadOnly = true;
        txtMetin.ScrollBars = RichTextBoxScrollBars.Vertical;
        txtMetin.Size = new Size(670, 480);
        txtMetin.TabIndex = 1;
        // 
        // pnlMetin
        // 
        pnlMetin.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlMetin.Controls.Add(txtMetin);
        pnlMetin.Dock = DockStyle.Fill;
        pnlMetin.Name = "pnlMetin";
        pnlMetin.Size = new Size(720, 520);
        pnlMetin.Padding = new Padding(24, 18, 10, 14);
        // 
        // btnKapat
        // 
        btnKapat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnKapat.DialogResult = DialogResult.OK;
        btnKapat.Location = new Point(588, 13);
        btnKapat.Name = "btnKapat";
        btnKapat.Size = new Size(110, 36);
        btnKapat.TabIndex = 0;
        btnKapat.Text = "Kapat";
        // 
        // pnlAlt
        // 
        pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlAlt.Controls.Add(btnKapat);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(720, 62);
        // 
        // OkumaForm
        // 
        AutoScaleDimensions = new SizeF(7F, 16F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(720, 640);
        Controls.Add(pnlMetin);
        Controls.Add(pnlAlt);
        Controls.Add(pnlBolum);
        Controls.Add(pnlUst);
        Name = "OkumaForm";
        AcceptButton = btnKapat;
        CancelButton = btnKapat;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(520, 400);
        Text = "Okuma";
        ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlBolum).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlMetin).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).EndInit();
        pnlUst.ResumeLayout(false);
        pnlBolum.ResumeLayout(false);
        pnlMetin.ResumeLayout(false);
        pnlAlt.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblBaslik;
    private DevExpress.XtraEditors.PanelControl pnlUst;
    private DevExpress.XtraEditors.CheckButton chkMetin;
    private DevExpress.XtraEditors.CheckButton chkIfadeler;
    private DevExpress.XtraEditors.PanelControl pnlBolum;
    private System.Windows.Forms.RichTextBox txtMetin;
    private DevExpress.XtraEditors.PanelControl pnlMetin;
    private DevExpress.XtraEditors.SimpleButton btnKapat;
    private DevExpress.XtraEditors.PanelControl pnlAlt;
}
