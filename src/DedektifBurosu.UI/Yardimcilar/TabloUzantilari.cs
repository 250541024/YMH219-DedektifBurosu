using System.IO;
using DedektifBurosu.Entities.Exceptions;
using DevExpress.Utils;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;

namespace DedektifBurosu.UI.Yardimcilar;

/// <summary>Listelerin (GridView) ortak işlemleri. Satır sınıflarında Id alanı bulunmalıdır.</summary>
public static class TabloUzantilari
{
    /// <summary>Listeyi yeniden doldurur ve seçili satırı korur.</summary>
    public static void Doldur<T>(this GridView view, List<T> satirlar)
    {
        object? seciliId = view.GetFocusedRowCellValue("Id");
        view.GridControl.DataSource = satirlar;
        // Sayılar sağa yaslıdır; başlıkları da aynı hizada dursun.
        foreach (GridColumn sutun in view.Columns)
            if (sutun.ColumnType == typeof(int) || sutun.ColumnType == typeof(double))
                sutun.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far;
        if (seciliId is int id)
            view.SatiraGit(id);
    }

    public static void SatiraGit(this GridView view, int id)
    {
        for (int i = 0; i < view.DataRowCount; i++)
        {
            if (view.GetRowCellValue(i, "Id") is int satirId && satirId == id)
            {
                view.FocusedRowHandle = i;
                return;
            }
        }
    }

    /// <summary>Seçili satırı döndürür; seçim yoksa kullanıcıya gösterilecek hatayı fırlatır.</summary>
    public static T SeciliSatir<T>(this GridView view, string kayitTuru) where T : class =>
        view.GetFocusedRow() as T ?? throw new GecersizIslemException($"Önce listeden bir {kayitTuru} seçin.");

    /// <summary>Listede görünen satırları ve sütunları Excel dosyasına yazar.</summary>
    public static void ExceleYaz(this GridView view, string dosyaYolu, string sayfaAdi)
    {
        try
        {
            view.ExportToXlsx(dosyaYolu, new XlsxExportOptionsEx { SheetName = sayfaAdi });
        }
        catch (IOException)
        {
            throw new GecersizIslemException(
                "Dosya yazılamadı. Aynı dosya Excel'de açıksa kapatıp yeniden deneyin.");
        }
    }

    /// <summary>Çift tıklamanın sütun başlığına veya boş alana değil, bir satıra yapıldığını denetler.</summary>
    public static bool SatiraTiklandi(this GridView view, EventArgs e) =>
        e is DXMouseEventArgs fare && view.CalcHitInfo(fare.Location).InRow;

    /// <summary>
    /// Liste boşken tablonun ortasına açıklama yazılmasını sağlar. Bağlantı formun kodunda
    /// kurulur; Visual Studio tasarımcısı başka sınıftaki olay metotlarını korumaz.
    /// </summary>
    public static void BosListeYazisiGoster(this GridView view, Func<string> metin) =>
        view.CustomDrawEmptyForeground += (_, e) =>
        {
            if (view.DataRowCount > 0)
                return;
            e.Appearance.ForeColor = Tema.IkincilYazi;
            e.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
            e.Appearance.DrawString(e.Cache, metin(), Rectangle.Inflate(e.Bounds, -12, -12));
            e.Handled = true;
        };
}
