using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;
using DevExpress.XtraPrinting.Preview;

namespace DedektifBurosu.UI.Yardimcilar;

/// <summary>DevExpress bileşenlerinin İngilizce gelen metinlerini Türkçeleştirir.</summary>
public static class TurkceMetinler
{
    public static void Uygula()
    {
        Localizer.Active = new EditorMetinleri();
        GridLocalizer.Active = new TabloMetinleri();
        // DevExpress'in İngilizce yazdırma penceresi yerine Windows'unki açılır.
        PrintDialogRunner.Instance = new SystemPrintDialogRunner();
    }

    /// <summary>Mesaj kutuları ve giriş kontrolleri.</summary>
    private class EditorMetinleri : Localizer
    {
        private static readonly Dictionary<StringId, string> Metinler = new()
        {
            [StringId.XtraMessageBoxOkButtonText] = "Tamam",
            [StringId.XtraMessageBoxCancelButtonText] = "İptal",
            [StringId.XtraMessageBoxYesButtonText] = "Evet",
            [StringId.XtraMessageBoxNoButtonText] = "Hayır",
            [StringId.DateEditToday] = "Bugün",
            [StringId.DateEditClear] = "Temizle",
            [StringId.InvalidValueText] = "Geçersiz değer"
        };

        public override string GetLocalizedString(StringId id) =>
            Metinler.TryGetValue(id, out string? metin) ? metin : base.GetLocalizedString(id);
    }

    /// <summary>Tablo (GridControl) başlık menüsü ve filtreleri.</summary>
    private class TabloMetinleri : GridLocalizer
    {
        private static readonly Dictionary<GridStringId, string> Metinler = new()
        {
            [GridStringId.MenuColumnSortAscending] = "Artan sırala",
            [GridStringId.MenuColumnSortDescending] = "Azalan sırala",
            [GridStringId.MenuColumnClearSorting] = "Sıralamayı kaldır",
            [GridStringId.MenuColumnBestFit] = "Genişliği sığdır",
            [GridStringId.MenuColumnBestFitAllColumns] = "Tüm genişlikleri sığdır",
            [GridStringId.MenuColumnClearFilter] = "Filtreyi temizle",
            [GridStringId.PopupFilterAll] = "(Tümü)",
            [GridStringId.FindControlClearButton] = "Temizle"
        };

        public override string GetLocalizedString(GridStringId id) =>
            Metinler.TryGetValue(id, out string? metin) ? metin : base.GetLocalizedString(id);
    }
}
