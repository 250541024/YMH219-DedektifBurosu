namespace DedektifBurosu.UI.Forms;

partial class EkipForm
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
        lblKidemli = new DevExpress.XtraEditors.LabelControl();
        cmbKidemli = new DevExpress.XtraEditors.LookUpEdit();
        lblDedektif1 = new DevExpress.XtraEditors.LabelControl();
        cmbDedektif1 = new DevExpress.XtraEditors.LookUpEdit();
        lblDedektif2 = new DevExpress.XtraEditors.LabelControl();
        cmbDedektif2 = new DevExpress.XtraEditors.LookUpEdit();
        lblStajyer = new DevExpress.XtraEditors.LabelControl();
        cmbStajyer = new DevExpress.XtraEditors.LookUpEdit();
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cmbKidemli.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cmbDedektif1.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cmbDedektif2.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cmbStajyer.Properties).BeginInit();
        SuspendLayout();
        // 
        // lblAd
        // 
        lblAd.Location = new Point(24, 32);
        lblAd.Name = "lblAd";
        lblAd.Size = new Size(90, 16);
        lblAd.TabIndex = 50;
        lblAd.Text = "Ekip adı";
        // 
        // txtAd
        // 
        txtAd.Location = new Point(150, 24);
        txtAd.Name = "txtAd";
        txtAd.Properties.MaxLength = 50;
        txtAd.Size = new Size(290, 34);
        txtAd.TabIndex = 0;
        // 
        // lblKidemli
        // 
        lblKidemli.Location = new Point(24, 82);
        lblKidemli.Name = "lblKidemli";
        lblKidemli.Size = new Size(90, 16);
        lblKidemli.TabIndex = 51;
        lblKidemli.Text = "Kıdemli dedektif";
        // 
        // cmbKidemli
        // 
        cmbKidemli.Location = new Point(150, 74);
        cmbKidemli.Name = "cmbKidemli";
        cmbKidemli.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbKidemli.Size = new Size(290, 34);
        cmbKidemli.TabIndex = 1;
        // 
        // lblDedektif1
        // 
        lblDedektif1.Location = new Point(24, 132);
        lblDedektif1.Name = "lblDedektif1";
        lblDedektif1.Size = new Size(90, 16);
        lblDedektif1.TabIndex = 52;
        lblDedektif1.Text = "1. dedektif";
        // 
        // cmbDedektif1
        // 
        cmbDedektif1.Location = new Point(150, 124);
        cmbDedektif1.Name = "cmbDedektif1";
        cmbDedektif1.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbDedektif1.Size = new Size(290, 34);
        cmbDedektif1.TabIndex = 2;
        // 
        // lblDedektif2
        // 
        lblDedektif2.Location = new Point(24, 182);
        lblDedektif2.Name = "lblDedektif2";
        lblDedektif2.Size = new Size(90, 16);
        lblDedektif2.TabIndex = 53;
        lblDedektif2.Text = "2. dedektif";
        // 
        // cmbDedektif2
        // 
        cmbDedektif2.Location = new Point(150, 174);
        cmbDedektif2.Name = "cmbDedektif2";
        cmbDedektif2.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbDedektif2.Size = new Size(290, 34);
        cmbDedektif2.TabIndex = 3;
        // 
        // lblStajyer
        // 
        lblStajyer.Location = new Point(24, 232);
        lblStajyer.Name = "lblStajyer";
        lblStajyer.Size = new Size(90, 16);
        lblStajyer.TabIndex = 54;
        lblStajyer.Text = "Stajyer";
        // 
        // cmbStajyer
        // 
        cmbStajyer.Location = new Point(150, 224);
        cmbStajyer.Name = "cmbStajyer";
        cmbStajyer.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbStajyer.Size = new Size(290, 34);
        cmbStajyer.TabIndex = 4;
        // 
        // EkipForm
        // 
        AutoScaleDimensions = new SizeF(7F, 16F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(480, 374);
        Controls.Add(lblAd);
        Controls.Add(txtAd);
        Controls.Add(lblKidemli);
        Controls.Add(cmbKidemli);
        Controls.Add(lblDedektif1);
        Controls.Add(cmbDedektif1);
        Controls.Add(lblDedektif2);
        Controls.Add(cmbDedektif2);
        Controls.Add(lblStajyer);
        Controls.Add(cmbStajyer);
        Name = "EkipForm";
        Text = "Ekip";
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)cmbKidemli.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)cmbDedektif1.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)cmbDedektif2.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)cmbStajyer.Properties).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblAd;
    private DevExpress.XtraEditors.TextEdit txtAd;
    private DevExpress.XtraEditors.LabelControl lblKidemli;
    private DevExpress.XtraEditors.LookUpEdit cmbKidemli;
    private DevExpress.XtraEditors.LabelControl lblDedektif1;
    private DevExpress.XtraEditors.LookUpEdit cmbDedektif1;
    private DevExpress.XtraEditors.LabelControl lblDedektif2;
    private DevExpress.XtraEditors.LookUpEdit cmbDedektif2;
    private DevExpress.XtraEditors.LabelControl lblStajyer;
    private DevExpress.XtraEditors.LookUpEdit cmbStajyer;
}
