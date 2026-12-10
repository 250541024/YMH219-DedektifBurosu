namespace DedektifBurosu.UI.Forms;

partial class VakaForm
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
        txtBaslik = new DevExpress.XtraEditors.TextEdit();
        lblTur = new DevExpress.XtraEditors.LabelControl();
        cmbTur = new DevExpress.XtraEditors.LookUpEdit();
        lblAcilis = new DevExpress.XtraEditors.LabelControl();
        dateAcilis = new DevExpress.XtraEditors.DateEdit();
        lblDedektif = new DevExpress.XtraEditors.LabelControl();
        cmbDedektif = new DevExpress.XtraEditors.LookUpEdit();
        ((System.ComponentModel.ISupportInitialize)txtBaslik.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cmbTur.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dateAcilis.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dateAcilis.Properties.CalendarTimeProperties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cmbDedektif.Properties).BeginInit();
        SuspendLayout();
        // 
        // lblBaslik
        // 
        lblBaslik.Location = new Point(24, 32);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(90, 16);
        lblBaslik.TabIndex = 50;
        lblBaslik.Text = "Vaka başlığı";
        // 
        // txtBaslik
        // 
        txtBaslik.Location = new Point(150, 24);
        txtBaslik.Name = "txtBaslik";
        txtBaslik.Properties.MaxLength = 150;
        txtBaslik.Size = new Size(290, 34);
        txtBaslik.TabIndex = 0;
        // 
        // lblTur
        // 
        lblTur.Location = new Point(24, 82);
        lblTur.Name = "lblTur";
        lblTur.Size = new Size(90, 16);
        lblTur.TabIndex = 51;
        lblTur.Text = "Tür";
        // 
        // cmbTur
        // 
        cmbTur.Location = new Point(150, 74);
        cmbTur.Name = "cmbTur";
        cmbTur.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbTur.Size = new Size(290, 34);
        cmbTur.TabIndex = 1;
        // 
        // lblAcilis
        // 
        lblAcilis.Location = new Point(24, 132);
        lblAcilis.Name = "lblAcilis";
        lblAcilis.Size = new Size(90, 16);
        lblAcilis.TabIndex = 52;
        lblAcilis.Text = "Açılış tarihi";
        // 
        // dateAcilis
        // 
        dateAcilis.Location = new Point(150, 124);
        dateAcilis.Name = "dateAcilis";
        dateAcilis.EditValue = null;
        dateAcilis.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
        dateAcilis.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dateAcilis.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dateAcilis.Size = new Size(290, 34);
        dateAcilis.TabIndex = 2;
        // 
        // lblDedektif
        // 
        lblDedektif.Location = new Point(24, 182);
        lblDedektif.Name = "lblDedektif";
        lblDedektif.Size = new Size(90, 16);
        lblDedektif.TabIndex = 53;
        lblDedektif.Text = "Sorumlu dedektif";
        // 
        // cmbDedektif
        // 
        cmbDedektif.Location = new Point(150, 174);
        cmbDedektif.Name = "cmbDedektif";
        cmbDedektif.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbDedektif.Properties.NullText = "Dedektif seçin";
        cmbDedektif.Size = new Size(290, 34);
        cmbDedektif.TabIndex = 3;
        // 
        // VakaForm
        // 
        AutoScaleDimensions = new SizeF(7F, 16F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(480, 324);
        Controls.Add(lblBaslik);
        Controls.Add(txtBaslik);
        Controls.Add(lblTur);
        Controls.Add(cmbTur);
        Controls.Add(lblAcilis);
        Controls.Add(dateAcilis);
        Controls.Add(lblDedektif);
        Controls.Add(cmbDedektif);
        Name = "VakaForm";
        Text = "Vaka";
        ((System.ComponentModel.ISupportInitialize)txtBaslik.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)cmbTur.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dateAcilis.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dateAcilis.Properties.CalendarTimeProperties).EndInit();
        ((System.ComponentModel.ISupportInitialize)cmbDedektif.Properties).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblBaslik;
    private DevExpress.XtraEditors.TextEdit txtBaslik;
    private DevExpress.XtraEditors.LabelControl lblTur;
    private DevExpress.XtraEditors.LookUpEdit cmbTur;
    private DevExpress.XtraEditors.LabelControl lblAcilis;
    private DevExpress.XtraEditors.DateEdit dateAcilis;
    private DevExpress.XtraEditors.LabelControl lblDedektif;
    private DevExpress.XtraEditors.LookUpEdit cmbDedektif;
}
