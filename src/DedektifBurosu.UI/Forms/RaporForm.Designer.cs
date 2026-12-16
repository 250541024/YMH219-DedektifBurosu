namespace DedektifBurosu.UI.Forms;

partial class RaporForm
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
        btnPdf = new DevExpress.XtraEditors.SimpleButton();
        btnYazdir = new DevExpress.XtraEditors.SimpleButton();
        btnYakinlastir = new DevExpress.XtraEditors.SimpleButton();
        btnUzaklastir = new DevExpress.XtraEditors.SimpleButton();
        stkUst = new DevExpress.Utils.Layout.StackPanel();
        pnlUst = new DevExpress.XtraEditors.PanelControl();
        viewerRapor = new DevExpress.XtraPrinting.Preview.DocumentViewer();
        ((System.ComponentModel.ISupportInitialize)stkUst).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
        stkUst.SuspendLayout();
        pnlUst.SuspendLayout();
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
        lblBaslik.Text = "Rapor";
        // 
        // btnPdf
        // 
        btnPdf.Margin = new Padding(4, 3, 4, 3);
        btnPdf.Name = "btnPdf";
        btnPdf.Size = new Size(120, 36);
        btnPdf.Text = "PDF Kaydet";
        btnPdf.Click += btnPdf_Click;
        // 
        // btnYazdir
        // 
        btnYazdir.Margin = new Padding(4, 3, 4, 3);
        btnYazdir.Name = "btnYazdir";
        btnYazdir.Size = new Size(100, 36);
        btnYazdir.Text = "Yazdır";
        btnYazdir.Click += btnYazdir_Click;
        // 
        // btnYakinlastir
        // 
        btnYakinlastir.Margin = new Padding(4, 3, 4, 3);
        btnYakinlastir.Name = "btnYakinlastir";
        btnYakinlastir.Size = new Size(110, 36);
        btnYakinlastir.Text = "Yakınlaştır";
        btnYakinlastir.Click += btnYakinlastir_Click;
        // 
        // btnUzaklastir
        // 
        btnUzaklastir.Margin = new Padding(4, 3, 4, 3);
        btnUzaklastir.Name = "btnUzaklastir";
        btnUzaklastir.Size = new Size(110, 36);
        btnUzaklastir.Text = "Uzaklaştır";
        btnUzaklastir.Click += btnUzaklastir_Click;
        // 
        // stkUst
        // 
        stkUst.Controls.Add(btnPdf);
        stkUst.Controls.Add(btnYazdir);
        stkUst.Controls.Add(btnYakinlastir);
        stkUst.Controls.Add(btnUzaklastir);
        stkUst.Dock = DockStyle.Right;
        stkUst.LayoutDirection = DevExpress.Utils.Layout.StackPanelLayoutDirection.RightToLeft;
        stkUst.Name = "stkUst";
        stkUst.Padding = new Padding(0, 0, 18, 0);
        stkUst.Size = new Size(500, 54);
        // 
        // pnlUst
        // 
        pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlUst.Controls.Add(lblBaslik);
        pnlUst.Controls.Add(stkUst);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Name = "pnlUst";
        pnlUst.Size = new Size(1000, 62);
        // 
        // viewerRapor
        // 
        viewerRapor.Dock = DockStyle.Fill;
        viewerRapor.IsMetric = true;
        viewerRapor.Name = "viewerRapor";
        viewerRapor.Size = new Size(1000, 640);
        // 
        // RaporForm
        // 
        AutoScaleDimensions = new SizeF(7F, 16F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 710);
        Controls.Add(viewerRapor);
        Controls.Add(pnlUst);
        Name = "RaporForm";
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(820, 480);
        Text = "Rapor";
        ((System.ComponentModel.ISupportInitialize)stkUst).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
        stkUst.ResumeLayout(false);
        pnlUst.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblBaslik;
    private DevExpress.XtraEditors.SimpleButton btnPdf;
    private DevExpress.XtraEditors.SimpleButton btnYazdir;
    private DevExpress.XtraEditors.SimpleButton btnYakinlastir;
    private DevExpress.XtraEditors.SimpleButton btnUzaklastir;
    private DevExpress.Utils.Layout.StackPanel stkUst;
    private DevExpress.XtraEditors.PanelControl pnlUst;
    private DevExpress.XtraPrinting.Preview.DocumentViewer viewerRapor;
}
