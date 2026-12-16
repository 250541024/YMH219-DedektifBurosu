namespace DedektifBurosu.UI.Forms;

partial class VakaKapatForm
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
        lblSuclu = new DevExpress.XtraEditors.LabelControl();
        cmbSuclu = new DevExpress.XtraEditors.LookUpEdit();
        lblNot = new DevExpress.XtraEditors.LabelControl();
        memoNot = new DevExpress.XtraEditors.MemoEdit();
        lblUyari = new DevExpress.XtraEditors.LabelControl();
        ((System.ComponentModel.ISupportInitialize)cmbSuclu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)memoNot.Properties).BeginInit();
        SuspendLayout();
        // 
        // lblSuclu
        // 
        lblSuclu.Location = new Point(24, 32);
        lblSuclu.Name = "lblSuclu";
        lblSuclu.Size = new Size(90, 16);
        lblSuclu.TabIndex = 50;
        lblSuclu.Text = "Suçlu";
        // 
        // cmbSuclu
        // 
        cmbSuclu.Location = new Point(150, 24);
        cmbSuclu.Name = "cmbSuclu";
        cmbSuclu.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbSuclu.Properties.NullText = "Suçluyu seçin";
        cmbSuclu.Size = new Size(290, 34);
        cmbSuclu.TabIndex = 0;
        // 
        // lblNot
        // 
        lblNot.Location = new Point(24, 82);
        lblNot.Name = "lblNot";
        lblNot.Size = new Size(90, 16);
        lblNot.TabIndex = 51;
        lblNot.Text = "Kapanış notu";
        // 
        // memoNot
        // 
        memoNot.Location = new Point(150, 74);
        memoNot.Name = "memoNot";
        memoNot.Properties.MaxLength = 500;
        memoNot.Size = new Size(290, 100);
        memoNot.TabIndex = 1;
        // 
        // lblUyari
        // 
        lblUyari.Appearance.ForeColor = Color.FromArgb(84, 94, 110);
        lblUyari.Appearance.Options.UseForeColor = true;
        lblUyari.Appearance.Options.UseTextOptions = true;
        lblUyari.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        lblUyari.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        lblUyari.Location = new Point(24, 192);
        lblUyari.Name = "lblUyari";
        lblUyari.Size = new Size(416, 32);
        lblUyari.TabIndex = 52;
        lblUyari.Text = "Kapatılan vaka \"Çözüldü\" olarak işaretlenir ve bir daha değiştirilemez.";
        // 
        // VakaKapatForm
        // 
        AutoScaleDimensions = new SizeF(7F, 16F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(480, 330);
        Controls.Add(lblSuclu);
        Controls.Add(cmbSuclu);
        Controls.Add(lblNot);
        Controls.Add(memoNot);
        Controls.Add(lblUyari);
        Name = "VakaKapatForm";
        Text = "Vakayı Kapat";
        ((System.ComponentModel.ISupportInitialize)cmbSuclu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)memoNot.Properties).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblSuclu;
    private DevExpress.XtraEditors.LookUpEdit cmbSuclu;
    private DevExpress.XtraEditors.LabelControl lblNot;
    private DevExpress.XtraEditors.MemoEdit memoNot;
    private DevExpress.XtraEditors.LabelControl lblUyari;
}
