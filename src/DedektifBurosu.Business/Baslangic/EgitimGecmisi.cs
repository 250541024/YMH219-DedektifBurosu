using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Kisiler;

namespace DedektifBurosu.Business.Baslangic;

/// <summary>
/// Demo büronun eğitim geçmişi: eğitim vakası dosyaları, farklı günlerde farklı dedektiflere
/// verilip çözülmüş olarak yüklenir. Her deneme ayrı bir vakadır ve tek bir dedektif tarafından
/// çözülür. Her stajyer birkaç eğitim vakası çözmüştür; diğer dedektiflerden bazıları da bakmıştır.
/// </summary>
public static class EgitimGecmisi
{
    private const int StajyerBasinaVaka = 4;

    public static void Yukle(BuroYonetimi buro, string klasor)
    {
        if (!Directory.Exists(klasor))
            return;
        var dosyalar = Directory.GetFiles(klasor, "*.json").OrderBy(f => f).Select(File.ReadAllText).ToList();
        if (dosyalar.Count == 0)
            return;

        var dedektifler = buro.Dedektifler.HepsiniGetir();
        List<Dedektif> Rutbede(Rutbe rutbe) => dedektifler.Where(d => d.Rutbe == rutbe).OrderBy(d => d.Ad).ToList();
        int sira = 0;

        // Stajyerler: her biri farklı dosyalardan birkaçını çözer; yaklaşık üçte biri yanlış sonuçlanır.
        var stajyerler = Rutbede(Rutbe.Stajyer);
        for (int i = 0; i < stajyerler.Count; i++)
            for (int k = 0; k < Math.Min(StajyerBasinaVaka, dosyalar.Count); k++)
                Coz(buro, stajyerler[i], dosyalar[(i * 2 + k) % dosyalar.Count], dogru: (i + k) % 3 != 2, sira++);

        // Diğer dedektifler birer eğitim vakasına bakmıştır; deneyimli oldukları için çoğu doğru çözer.
        var digerleri = Rutbede(Rutbe.Dedektif).Concat(Rutbede(Rutbe.KidemliDedektif).Take(2)).ToList();
        for (int j = 0; j < digerleri.Count; j++)
            Coz(buro, digerleri[j], dosyalar[(j * 4 + 1) % dosyalar.Count], dogru: j % 4 != 3, sira++);
    }

    /// <summary>Dosyayı dedektife verir ve kararıyla kapatır. Yanlış kararda en çok delille suçlanan masum seçilir.</summary>
    private static void Coz(BuroYonetimi buro, Dedektif dedektif, string json, bool dogru, int sira)
    {
        int vakaId = buro.Vakalar.VakaYukle(json, dedektif.Id);
        var vaka = buro.Vakalar.Getir(vakaId);
        int gercekSuclu = vaka.Bulmaca!.GercekSucluId;
        int secilen = dogru ? gercekSuclu
            : vaka.Supheliler.Where(s => s.Id != gercekSuclu).OrderByDescending(s => s.Deliller.Count).First().Id;

        // Vaka, son delil bulunduktan sonra kapanır; kapanış açılıştan önce ve bugünden sonra olamaz.
        DateTime sonDelil = vaka.Deliller.Max(d => d.BulunmaTarihi);
        DateTime tarih = sonDelil.Date.AddDays(1 + sira * 7 % 13).AddHours(9 + sira % 9);
        if (tarih > DateTime.Now)
            tarih = DateTime.Now.AddHours(-(sira + 1));
        if (tarih < vaka.AcilisTarihi)
            tarih = vaka.AcilisTarihi;

        buro.Vakalar.Kapat(vakaId, secilen, kapanisTarihi: tarih);
    }
}
