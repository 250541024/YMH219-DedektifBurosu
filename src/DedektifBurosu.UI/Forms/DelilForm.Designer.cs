namespace DedektifBurosu.UI.Forms;

partial class DelilForm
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
        lblTur = new DevExpress.XtraEditors.LabelControl();
        cmbTur = new DevExpress.XtraEditors.LookUpEdit();
        lblAciklama = new DevExpress.XtraEditors.LabelControl();
        txtAciklama = new DevExpress.XtraEditors.TextEdit();
        lblBulunma = new DevExpress.XtraEditors.LabelControl();
        dateBulunma = new DevExpress.XtraEditors.DateEdit();
        lblSupheli = new DevExpress.XtraEditors.LabelControl();
        cmbSupheli = new DevExpress.XtraEditors.LookUpEdit();
        pnlAlanlar = new DevExpress.XtraEditors.PanelControl();
        ((System.ComponentModel.ISupportInitialize)cmbTur.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtAciklama.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dateBulunma.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dateBulunma.Properties.CalendarTimeProperties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cmbSupheli.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlAlanlar).BeginInit();
        SuspendLayout();
        // 
        // lblTur
        // 
        lblTur.Location = new Point(24, 32);
        lblTur.Name = "lblTur";
        lblTur.Size = new Size(90, 16);
        lblTur.TabIndex = 50;
        lblTur.Text = "Delil türü";
        // 
        // cmbTur
        // 
        cmbTur.Location = new Point(150, 24);
        cmbTur.Name = "cmbTur";
        cmbTur.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbTur.Size = new Size(290, 34);
        cmbTur.TabIndex = 0;
        cmbTur.EditValueChanged += cmbTur_EditValueChanged;
        // 
        // lblAciklama
        // 
        lblAciklama.Location = new Point(24, 82);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.Size = new Size(90, 16);
        lblAciklama.TabIndex = 51;
        lblAciklama.Text = "Açıklama";
        // 
        // txtAciklama
        // 
        txtAciklama.Location = new Point(150, 74);
        txtAciklama.Name = "txtAciklama";
        txtAciklama.Properties.MaxLength = 500;
        txtAciklama.Size = new Size(290, 34);
        txtAciklama.TabIndex = 1;
        // 
        // lblBulunma
        // 
        lblBulunma.Location = new Point(24, 132);
        lblBulunma.Name = "lblBulunma";
        lblBulunma.Size = new Size(90, 16);
        lblBulunma.TabIndex = 52;
        lblBulunma.Text = "Bulunma tarihi";
        // 
        // dateBulunma
        // 
        dateBulunma.Location = new Point(150, 124);
        dateBulunma.Name = "dateBulunma";
        dateBulunma.EditValue = null;
        dateBulunma.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
        dateBulunma.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dateBulunma.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dateBulunma.Size = new Size(290, 34);
        dateBulunma.TabIndex = 2;
        // 
        // lblSupheli
        // 
        lblSupheli.Location = new Point(24, 182);
        lblSupheli.Name = "lblSupheli";
        lblSupheli.Size = new Size(90, 16);
        lblSupheli.TabIndex = 53;
        lblSupheli.Text = "İlgili şüpheli";
        // 
        // cmbSupheli
        // 
        cmbSupheli.Location = new Point(150, 174);
        cmbSupheli.Name = "cmbSupheli";
        cmbSupheli.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbSupheli.Size = new Size(290, 34);
        cmbSupheli.TabIndex = 3;
        // 
        // pnlAlanlar
        // 
        pnlAlanlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlAlanlar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlAlanlar.Location = new Point(0, 224);
        pnlAlanlar.Name = "pnlAlanlar";
        pnlAlanlar.Size = new Size(480, 50);
        pnlAlanlar.TabIndex = 4;
        // 
        // DelilForm
        // 
        AutoScaleDimensions = new SizeF(7F, 16F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(480, 374);
        Controls.Add(lblTur);
        Controls.Add(cmbTur);
        Controls.Add(lblAciklama);
        Controls.Add(txtAciklama);
        Controls.Add(lblBulunma);
        Controls.Add(dateBulunma);
        Controls.Add(lblSupheli);
        Controls.Add(cmbSupheli);
        Controls.Add(pnlAlanlar);
        Name = "DelilForm";
        Text = "Delil";
        ((System.ComponentModel.ISupportInitialize)cmbTur.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtAciklama.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dateBulunma.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dateBulunma.Properties.CalendarTimeProperties).EndInit();
        ((System.ComponentModel.ISupportInitialize)cmbSupheli.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlAlanlar).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblTur;
    private DevExpress.XtraEditors.LookUpEdit cmbTur;
    private DevExpress.XtraEditors.LabelControl lblAciklama;
    private DevExpress.XtraEditors.TextEdit txtAciklama;
    private DevExpress.XtraEditors.LabelControl lblBulunma;
    private DevExpress.XtraEditors.DateEdit dateBulunma;
    private DevExpress.XtraEditors.LabelControl lblSupheli;
    private DevExpress.XtraEditors.LookUpEdit cmbSupheli;
    private DevExpress.XtraEditors.PanelControl pnlAlanlar;
}
