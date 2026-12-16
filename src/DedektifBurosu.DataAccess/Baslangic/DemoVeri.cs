using DedektifBurosu.Entities.Deliller;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Kisiler;
using DedektifBurosu.Entities.Vakalar;

namespace DedektifBurosu.DataAccess.Baslangic;

/// <summary>
/// Veritabanı boşken yüklenen hazır demo verisi. Sunumda veri girmeye gerek kalmaz.
/// "Kayıp Tablo Vakası"ndaki parmak izi sahte işaretlenince restoratörün şüphe
/// yüzdesi yaklaşık %70'ten %22'ye düşer.
/// </summary>
public static class DemoVeri
{
    public static void Yukle(DedektifBurosuDbContext db)
    {
        DateTime bugun = DateTime.Today;

        // ---------- Ekipler: 1 kıdemli, 2 dedektif, 1 stajyer ----------
        var atlas = EkipKur("Atlas",
            new Dedektif("Ayşe", "Kaya", 41, Rutbe.KidemliDedektif),
            new Dedektif("Murat", "Şahin", 33, Rutbe.Dedektif),
            new Dedektif("Ece", "Doğan", 30, Rutbe.Dedektif),
            new Dedektif("Zeynep", "Arslan", 24, Rutbe.Stajyer));
        var pusula = EkipKur("Pusula",
            new Dedektif("Orhan", "Yalçın", 47, Rutbe.KidemliDedektif),
            new Dedektif("Selin", "Aydın", 34, Rutbe.Dedektif),
            new Dedektif("Cem", "Korkmaz", 36, Rutbe.Dedektif),
            new Dedektif("Deniz", "Ateş", 23, Rutbe.Stajyer));
        var mercek = EkipKur("Mercek",
            new Dedektif("Leyla", "Tekin", 44, Rutbe.KidemliDedektif),
            new Dedektif("Tolga", "Bulut", 31, Rutbe.Dedektif),
            new Dedektif("Pınar", "Güneş", 35, Rutbe.Dedektif),
            new Dedektif("Onur", "Çelik", 22, Rutbe.Stajyer));
        db.Ekipler.AddRange(atlas, pusula, mercek);

        // ---------- 1) Kayıp Tablo Vakası (açık, sunumun ana vakası) ----------
        var tablo = new Vaka("Kayıp Tablo Vakası", VakaTuru.Hirsizlik, bugun.AddDays(-4));
        tablo.EkipAta(atlas);

        var mudur = new Supheli("Kemal", "Aras", 56,
            "Müzenin borçları var; tablonun sigorta bedeli çok yüksek.", alibiVarMi: false);
        var bekci = new Supheli("Hasan", "Demir", 48,
            "Maaşına haciz gelmiş, paraya ihtiyacı var.", alibiVarMi: true);
        var restorator = new Supheli("Elif", "Yıldız", 35,
            "Tablonun birebir kopyasını yapabilecek tek kişi.", alibiVarMi: false);
        tablo.SupheliEkle(mudur);
        tablo.SupheliEkle(bekci);
        tablo.SupheliEkle(restorator);

        tablo.DelilEkle(new Parmakizi(
            "Boş kalan çerçevenin iç kenarında bulunan iz.", bugun.AddDays(-4), netlikYuzdesi: 95), restorator);
        tablo.DelilEkle(new TanikIfadesi(
            "Restoratörü gece müze çevresinde gördüğünü söyleyen tanık.", bugun.AddDays(-3),
            tanikAdi: "Burak Tunç",
            ifade: "Gece saat ikiye doğru Elif Hanım'ı müzenin arka sokağında gördüm. " +
                   "Elinde büyük, paketlenmiş bir şey vardı. Hava karanlıktı, yüzünü tam seçemedim.",
            iliski: TanikIliskisi.Rakip, gorusMesafesiMetre: 50), restorator);
        tablo.DelilEkle(new Belge(
            "Tablonun sigorta poliçesi; değer artışı hırsızlıktan bir ay önce yapılmış.", bugun.AddDays(-3),
            orijinalMi: false, imzaliMi: false), mudur);
        tablo.DelilEkle(new KameraKaydi(
            "Bekçi kulübesi kaydı; bekçi gece boyunca kulübede görünüyor.", bugun.AddDays(-4),
            GoruntuKalitesi.Dusuk, "Bekçi kulübesi"), bekci);
        db.Vakalar.Add(tablo);

        // ---------- 2) Kayıp Muhasebeci (açık) ----------
        var muhasebeci = new Vaka("Kayıp Muhasebeci", VakaTuru.KayipKisi, bugun.AddDays(-2));
        muhasebeci.EkipAta(pusula);
        var ortak = new Supheli("Serkan", "Öz", 44,
            "Şirket hesaplarındaki açığın ortaya çıkmasından korkuyor.", alibiVarMi: false);
        var esi = new Supheli("Derya", "Koç", 39,
            "Boşanma davası sürüyor.", alibiVarMi: true);
        muhasebeci.SupheliEkle(ortak);
        muhasebeci.SupheliEkle(esi);
        muhasebeci.DelilEkle(new KameraKaydi(
            "Otopark kaydı; muhasebeci son kez ortağıyla konuşurken görülüyor.", bugun.AddDays(-2),
            GoruntuKalitesi.Yuksek, "Şirket otoparkı"), ortak);
        muhasebeci.DelilEkle(new TanikIfadesi(
            "Komşunun ifadesi.", bugun.AddDays(-1),
            tanikAdi: "Nermin Ak",
            ifade: "O akşam evden bağırış sesleri geldi, sonra bir araba hızla uzaklaştı.",
            iliski: TanikIliskisi.Tanimiyor, gorusMesafesiMetre: 20), esi);
        db.Vakalar.Add(muhasebeci);

        // ---------- 3) Sahte Fatura Dolandırıcılığı (kapanacak) ----------
        var fatura = new Vaka("Sahte Fatura Dolandırıcılığı", VakaTuru.Dolandiricilik, bugun.AddDays(-20));
        fatura.EkipAta(atlas);
        var tedarikci = new Supheli("Volkan", "Er", 51,
            "Şirkete var olmayan hizmetler için fatura kesmiş.", alibiVarMi: false);
        var satinAlma = new Supheli("Gizem", "Uçar", 29,
            "Faturaları onaylayan kişi.", alibiVarMi: false);
        fatura.SupheliEkle(tedarikci);
        fatura.SupheliEkle(satinAlma);
        fatura.DelilEkle(new Belge(
            "Tedarikçi imzalı orijinal faturalar.", bugun.AddDays(-18), orijinalMi: true, imzaliMi: true), tedarikci);
        fatura.DelilEkle(new Belge(
            "Onay e-postalarının çıktısı.", bugun.AddDays(-15), orijinalMi: false, imzaliMi: false), satinAlma);
        db.Vakalar.Add(fatura);

        // Şüpheliler veritabanına yazılmadan suçlu seçilemez (Vaka ↔ Şüpheli döngüsü).
        db.SaveChanges();

        fatura.Kapat(tedarikci, "Faturaların sahte olduğu banka kayıtlarıyla doğrulandı.");
        db.SaveChanges();
    }

    private static Ekip EkipKur(string ad, params Dedektif[] kadro)
    {
        var ekip = new Ekip(ad);
        ekip.KadroyuBelirle(kadro);
        return ekip;
    }
}
