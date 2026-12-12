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
        memoMetin = new DevExpress.XtraEditors.MemoEdit();
        pnlAlt = new DevExpress.XtraEditors.PanelControl();
        btnKapat = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)memoMetin.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).BeginInit();
        pnlAlt.SuspendLayout();
        SuspendLayout();
        // 
        // lblBaslik
        // 
        lblBaslik.Appearance.Font = new Font("Courier New", 15F, FontStyle.Bold);
        lblBaslik.Appearance.Options.UseFont = true;
        lblBaslik.Appearance.Options.UseForeColor = true;
        lblBaslik.Appearance.Options.UseTextOptions = true;
        lblBaslik.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        lblBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Location = new Point(0, 0);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Padding = new Padding(18, 14, 18, 10);
        lblBaslik.Size = new Size(820, 50);
        lblBaslik.TabIndex = 0;
        lblBaslik.Text = "Başlık";
        // 
        // memoMetin
        // 
        memoMetin.Dock = DockStyle.Fill;
        memoMetin.Location = new Point(0, 50);
        memoMetin.Name = "memoMetin";
        memoMetin.Properties.Appearance.Font = new Font("Segoe UI", 11F);
        memoMetin.Properties.Appearance.Options.UseFont = true;
        memoMetin.Properties.ReadOnly = true;
        memoMetin.Properties.ScrollBars = ScrollBars.Vertical;
        memoMetin.Size = new Size(820, 530);
        memoMetin.TabIndex = 1;
        // 
        // pnlAlt
        // 
        pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlAlt.Controls.Add(btnKapat);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Location = new Point(0, 580);
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(820, 60);
        pnlAlt.TabIndex = 2;
        // 
        // btnKapat
        // 
        btnKapat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnKapat.DialogResult = DialogResult.OK;
        btnKapat.Location = new Point(684, 12);
        btnKapat.Name = "btnKapat";
        btnKapat.Size = new Size(120, 36);
        btnKapat.TabIndex = 0;
        btnKapat.Text = "Kapat";
        // 
        // OkumaForm
        // 
        AutoScaleDimensions = new SizeF(7F, 16F);
        AutoScaleMode = AutoScaleMode.Font;
        AcceptButton = btnKapat;
        CancelButton = btnKapat;
        ClientSize = new Size(820, 640);
        Controls.Add(memoMetin);
        Controls.Add(pnlAlt);
        Controls.Add(lblBaslik);
        MinimizeBox = false;
        Name = "OkumaForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Okuma";
        ((System.ComponentModel.ISupportInitialize)memoMetin.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).EndInit();
        pnlAlt.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblBaslik;
    private DevExpress.XtraEditors.MemoEdit memoMetin;
    private DevExpress.XtraEditors.PanelControl pnlAlt;
    private DevExpress.XtraEditors.SimpleButton btnKapat;
}
