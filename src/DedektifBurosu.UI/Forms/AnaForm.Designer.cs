namespace DedektifBurosu.UI.Forms;

partial class AnaForm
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
        ribbonControl = new DevExpress.XtraBars.Ribbon.RibbonControl();
        ribbonPageBuro = new DevExpress.XtraBars.Ribbon.RibbonPage();
        ribbonPageGroupVaka = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
        barStaticDurum = new DevExpress.XtraBars.BarStaticItem();
        lblHosgeldin = new DevExpress.XtraEditors.LabelControl();
        ((System.ComponentModel.ISupportInitialize)ribbonControl).BeginInit();
        SuspendLayout();
        //
        // ribbonControl
        //
        ribbonControl.ExpandCollapseItem.Id = 0;
        ribbonControl.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbonControl.ExpandCollapseItem, barStaticDurum });
        ribbonControl.Location = new Point(0, 0);
        ribbonControl.MaxItemId = 2;
        ribbonControl.Name = "ribbonControl";
        ribbonControl.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPageBuro });
        ribbonControl.Size = new Size(1200, 158);
        ribbonControl.StatusBar = ribbonStatusBar;
        //
        // ribbonPageBuro
        //
        ribbonPageBuro.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroupVaka });
        ribbonPageBuro.Name = "ribbonPageBuro";
        ribbonPageBuro.Text = "Büro";
        //
        // ribbonPageGroupVaka
        //
        ribbonPageGroupVaka.Name = "ribbonPageGroupVaka";
        ribbonPageGroupVaka.Text = "Vakalar";
        //
        // ribbonStatusBar
        //
        ribbonStatusBar.ItemLinks.Add(barStaticDurum);
        ribbonStatusBar.Location = new Point(0, 726);
        ribbonStatusBar.Name = "ribbonStatusBar";
        ribbonStatusBar.Ribbon = ribbonControl;
        ribbonStatusBar.Size = new Size(1200, 24);
        //
        // barStaticDurum
        //
        barStaticDurum.Caption = "Hazır";
        barStaticDurum.Id = 1;
        barStaticDurum.Name = "barStaticDurum";
        //
        // lblHosgeldin
        //
        lblHosgeldin.Appearance.Font = new Font("Courier New", 18F, FontStyle.Bold);
        lblHosgeldin.Appearance.Options.UseFont = true;
        lblHosgeldin.Dock = DockStyle.Top;
        lblHosgeldin.Location = new Point(0, 158);
        lblHosgeldin.Name = "lblHosgeldin";
        lblHosgeldin.Padding = new Padding(24, 16, 24, 16);
        lblHosgeldin.Size = new Size(1200, 59);
        lblHosgeldin.Text = "DEDEKTİF BÜROSU — VAKA DOSYALARI";
        //
        // AnaForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1200, 750);
        Controls.Add(lblHosgeldin);
        Controls.Add(ribbonStatusBar);
        Controls.Add(ribbonControl);
        Name = "AnaForm";
        Ribbon = ribbonControl;
        StartPosition = FormStartPosition.CenterScreen;
        StatusBar = ribbonStatusBar;
        Text = "Dedektif Bürosu Vaka Otomasyonu";
        ((System.ComponentModel.ISupportInitialize)ribbonControl).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl;
    private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPageBuro;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupVaka;
    private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
    private DevExpress.XtraBars.BarStaticItem barStaticDurum;
    private DevExpress.XtraEditors.LabelControl lblHosgeldin;
}
