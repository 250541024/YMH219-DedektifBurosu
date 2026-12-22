namespace DedektifBurosu.UI.Forms;

partial class SupheliForm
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
        lblAd = new DevExpress.XtraEditors.LabelControl();
        txtAd = new DevExpress.XtraEditors.TextEdit();
        lblSoyad = new DevExpress.XtraEditors.LabelControl();
        txtSoyad = new DevExpress.XtraEditors.TextEdit();
        lblYas = new DevExpress.XtraEditors.LabelControl();
        spnYas = new DevExpress.XtraEditors.SpinEdit();
        lblMotivasyon = new DevExpress.XtraEditors.LabelControl();
        txtMotivasyon = new DevExpress.XtraEditors.TextEdit();
        lblAlibi = new DevExpress.XtraEditors.LabelControl();
        chkAlibi = new DevExpress.XtraEditors.CheckEdit();
        lblIfade = new DevExpress.XtraEditors.LabelControl();
        txtIfade = new DevExpress.XtraEditors.MemoEdit();
        lblSorgu = new DevExpress.XtraEditors.LabelControl();
        txtSorgu = new DevExpress.XtraEditors.MemoEdit();
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)spnYas.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtMotivasyon.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chkAlibi.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtIfade.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtSorgu.Properties).BeginInit();
        SuspendLayout();
        // 
        // lblAd
        // 
        lblAd.Location = new Point(24, 32);
        lblAd.Name = "lblAd";
        lblAd.Size = new Size(90, 16);
        lblAd.TabIndex = 50;
        lblAd.Text = "Ad";
        // 
        // txtAd
        // 
        txtAd.Location = new Point(150, 24);
        txtAd.Name = "txtAd";
        txtAd.Properties.MaxLength = 50;
        txtAd.Size = new Size(290, 34);
        txtAd.TabIndex = 0;
        // 
        // lblSoyad
        // 
        lblSoyad.Location = new Point(24, 82);
        lblSoyad.Name = "lblSoyad";
        lblSoyad.Size = new Size(90, 16);
        lblSoyad.TabIndex = 51;
        lblSoyad.Text = "Soyad";
        // 
        // txtSoyad
        // 
        txtSoyad.Location = new Point(150, 74);
        txtSoyad.Name = "txtSoyad";
        txtSoyad.Properties.MaxLength = 50;
        txtSoyad.Size = new Size(290, 34);
        txtSoyad.TabIndex = 1;
        // 
        // lblYas
        // 
        lblYas.Location = new Point(24, 132);
        lblYas.Name = "lblYas";
        lblYas.Size = new Size(90, 16);
        lblYas.TabIndex = 52;
        lblYas.Text = "Yaş";
        // 
        // spnYas
        // 
        spnYas.Location = new Point(150, 124);
        spnYas.Name = "spnYas";
        spnYas.EditValue = new decimal(new int[] { 30, 0, 0, 0 });
        spnYas.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        spnYas.Properties.IsFloatValue = false;
        spnYas.Properties.MaskSettings.Set("mask", "N00");
        spnYas.Properties.MaxValue = new decimal(new int[] { 150, 0, 0, 0 });
        spnYas.Size = new Size(290, 34);
        spnYas.TabIndex = 2;
        // 
        // lblMotivasyon
        // 
        lblMotivasyon.Location = new Point(24, 182);
        lblMotivasyon.Name = "lblMotivasyon";
        lblMotivasyon.Size = new Size(90, 16);
        lblMotivasyon.TabIndex = 53;
        lblMotivasyon.Text = "Motivasyon";
        // 
        // txtMotivasyon
        // 
        txtMotivasyon.Location = new Point(150, 174);
        txtMotivasyon.Name = "txtMotivasyon";
        txtMotivasyon.Properties.MaxLength = 250;
        txtMotivasyon.Size = new Size(290, 34);
        txtMotivasyon.TabIndex = 3;
        // 
        // lblAlibi
        // 
        lblAlibi.Location = new Point(24, 232);
        lblAlibi.Name = "lblAlibi";
        lblAlibi.Size = new Size(90, 16);
        lblAlibi.TabIndex = 54;
        lblAlibi.Text = "Alibi";
        // 
        // chkAlibi
        // 
        chkAlibi.Location = new Point(150, 224);
        chkAlibi.Name = "chkAlibi";
        chkAlibi.Properties.Caption = "Doğrulanmış alibisi var";
        chkAlibi.Size = new Size(290, 34);
        chkAlibi.TabIndex = 4;
        // 
        // lblIfade
        // 
        lblIfade.Location = new Point(24, 282);
        lblIfade.Name = "lblIfade";
        lblIfade.Size = new Size(90, 16);
        lblIfade.TabIndex = 55;
        lblIfade.Text = "İfade";
        // 
        // txtIfade
        // 
        txtIfade.Location = new Point(150, 274);
        txtIfade.Name = "txtIfade";
        txtIfade.Properties.MaxLength = 2000;
        txtIfade.Size = new Size(290, 90);
        txtIfade.TabIndex = 5;
        // 
        // lblSorgu
        // 
        lblSorgu.Location = new Point(24, 388);
        lblSorgu.Name = "lblSorgu";
        lblSorgu.Size = new Size(90, 16);
        lblSorgu.TabIndex = 56;
        lblSorgu.Text = "Sorgu tutanağı";
        // 
        // txtSorgu
        // 
        txtSorgu.Location = new Point(150, 380);
        txtSorgu.Name = "txtSorgu";
        txtSorgu.Properties.MaxLength = 4000;
        txtSorgu.Size = new Size(290, 120);
        txtSorgu.TabIndex = 6;
        // 
        // SupheliForm
        // 
        AutoScaleDimensions = new SizeF(7F, 16F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(480, 616);
        Controls.Add(lblAd);
        Controls.Add(txtAd);
        Controls.Add(lblSoyad);
        Controls.Add(txtSoyad);
        Controls.Add(lblYas);
        Controls.Add(spnYas);
        Controls.Add(lblMotivasyon);
        Controls.Add(txtMotivasyon);
        Controls.Add(lblAlibi);
        Controls.Add(chkAlibi);
        Controls.Add(lblIfade);
        Controls.Add(txtIfade);
        Controls.Add(lblSorgu);
        Controls.Add(txtSorgu);
        Name = "SupheliForm";
        Text = "Şüpheli";
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)spnYas.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtMotivasyon.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)chkAlibi.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtIfade.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtSorgu.Properties).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblAd;
    private DevExpress.XtraEditors.TextEdit txtAd;
    private DevExpress.XtraEditors.LabelControl lblSoyad;
    private DevExpress.XtraEditors.TextEdit txtSoyad;
    private DevExpress.XtraEditors.LabelControl lblYas;
    private DevExpress.XtraEditors.SpinEdit spnYas;
    private DevExpress.XtraEditors.LabelControl lblMotivasyon;
    private DevExpress.XtraEditors.TextEdit txtMotivasyon;
    private DevExpress.XtraEditors.LabelControl lblAlibi;
    private DevExpress.XtraEditors.CheckEdit chkAlibi;
    private DevExpress.XtraEditors.LabelControl lblIfade;
    private DevExpress.XtraEditors.MemoEdit txtIfade;
    private DevExpress.XtraEditors.LabelControl lblSorgu;
    private DevExpress.XtraEditors.MemoEdit txtSorgu;
}
