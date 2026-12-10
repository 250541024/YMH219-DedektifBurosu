namespace DedektifBurosu.UI.Forms;

partial class KayitFormu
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
        pnlAlt = new DevExpress.XtraEditors.PanelControl();
        lblHata = new DevExpress.XtraEditors.LabelControl();
        btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        btnIptal = new DevExpress.XtraEditors.SimpleButton();
        hataSaglayici = new DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(components);
        ((System.ComponentModel.ISupportInitialize)pnlAlt).BeginInit();
        ((System.ComponentModel.ISupportInitialize)hataSaglayici).BeginInit();
        pnlAlt.SuspendLayout();
        SuspendLayout();
        // 
        // pnlAlt
        // 
        pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlAlt.Controls.Add(lblHata);
        pnlAlt.Controls.Add(btnKaydet);
        pnlAlt.Controls.Add(btnIptal);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Location = new Point(0, 240);
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(480, 100);
        pnlAlt.TabIndex = 100;
        // 
        // lblHata
        // 
        lblHata.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblHata.Appearance.ForeColor = Color.Firebrick;
        lblHata.Appearance.Options.UseForeColor = true;
        lblHata.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblHata.Location = new Point(24, 6);
        lblHata.Name = "lblHata";
        lblHata.Size = new Size(432, 20);
        lblHata.TabIndex = 0;
        // 
        // btnKaydet
        // 
        btnKaydet.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnKaydet.Location = new Point(236, 42);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(106, 38);
        btnKaydet.TabIndex = 1;
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        // 
        // btnIptal
        // 
        btnIptal.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnIptal.DialogResult = DialogResult.Cancel;
        btnIptal.Location = new Point(350, 42);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(106, 38);
        btnIptal.TabIndex = 2;
        btnIptal.Text = "İptal";
        // 
        // hataSaglayici
        // 
        hataSaglayici.ContainerControl = this;
        // 
        // KayitFormu
        // 
        AcceptButton = btnKaydet;
        AutoScaleDimensions = new SizeF(7F, 16F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnIptal;
        ClientSize = new Size(480, 340);
        Controls.Add(pnlAlt);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "KayitFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Kayıt";
        ((System.ComponentModel.ISupportInitialize)pnlAlt).EndInit();
        ((System.ComponentModel.ISupportInitialize)hataSaglayici).EndInit();
        pnlAlt.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.PanelControl pnlAlt;
    private DevExpress.XtraEditors.LabelControl lblHata;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
    private DevExpress.XtraEditors.SimpleButton btnIptal;
    private DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider hataSaglayici;
}
