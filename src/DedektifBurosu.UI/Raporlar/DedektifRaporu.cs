using System.ComponentModel;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Kisiler;

namespace DedektifBurosu.UI.Raporlar;

/// <summary>
/// Dedektifin performans raporu: yürüttüğü ve kapattığı büro vakaları ile eğitim
/// vakalarındaki başarısı. Eğitim vakaları büro sayılarına katılmaz.
/// </summary>
[DesignerCategory("Code")]
public class DedektifRaporu : BuroRaporu
{
    public DedektifRaporu(Dedektif dedektif) : base(dedektif, "DEDEKTİF BÜROSU — PERSONEL DOSYASI")
    {
        var buro = dedektif.Vakalar.Where(v => !v.BulmacaMi).OrderByDescending(v => v.AcilisTarihi).ToList();
        var egitim = dedektif.Vakalar.Where(v => v.BulmacaMi).OrderByDescending(v => v.AcilisTarihi).ToList();

        Yaz($"Rütbe          : {dedektif.Rutbe.GorunenAd()}");
        Yaz($"Yaş            : {dedektif.Yas}");
        Yaz($"Açık vaka      : {buro.Count(v => v.AcikMi)}");
        Yaz($"Kapattığı vaka : {dedektif.KapattigiVakaSayisi}");

        Bosluk(16);
        Yaz("BÜRO VAKALARI", 11, bold: true);
        Tablo(new[] { "Vaka", "Tür", "Açılış", "Kapanış", "Durum" }, new float[] { 307, 130, 100, 100, 90 },
            buro.Select(v => new[]
            {
                v.Baslik, v.Tur.GorunenAd(), $"{v.AcilisTarihi:dd.MM.yyyy}", $"{v.KapanisTarihi:dd.MM.yyyy}", v.Durum.GorunenAd()
            }));

        // Kapatılan vaka sonradan silinse de dedektifin sayacı düşmez; aradaki fark açıklanır.
        int silinen = dedektif.KapattigiVakaSayisi - buro.Count(v => !v.AcikMi);
        if (silinen > 0)
            Yaz($"Not: Kapattığı {silinen} vakanın kaydı silindiği için listede yer almıyor.", 7.5f);

        int dogru = egitim.Count(v => v.BulmacaDogruCozulduMu == true);
        int biten = egitim.Count(v => !v.AcikMi);
        Bosluk(16);
        Yaz("EĞİTİM VAKALARI", 11, bold: true);
        Yaz(biten == 0 ? "Henüz sonuçlanan eğitim vakası yok."
                       : $"Sonuçlanan {biten} eğitim vakasının {dogru} tanesini doğru çözdü (%{100.0 * dogru / biten:0}).");
        Tablo(new[] { "Vaka", "Açılış", "Kapanış", "Sonuç" }, new float[] { 437, 100, 100, 90 },
            egitim.Select(v => new[]
            {
                v.Baslik, $"{v.AcilisTarihi:dd.MM.yyyy}", $"{v.KapanisTarihi:dd.MM.yyyy}",
                v.BulmacaDogruCozulduMu switch { true => "Doğru", false => "Yanlış", null => "Açık" }
            }));
    }
}
