using DedektifBurosu.Business.IceAktarma;
using DedektifBurosu.Business.Hesaplama;
using DedektifBurosu.DataAccess;
using DedektifBurosu.DataAccess.Repositories;
using DedektifBurosu.Entities.Deliller;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Exceptions;
using DedektifBurosu.Entities.Kisiler;
using DedektifBurosu.Entities.Vakalar;

namespace DedektifBurosu.Business.Servisler;

/// <summary>
/// Vaka, şüpheli ve delil işlemleri. Arayüz yalnızca kayıt numaralarıyla çalışır;
/// kurallar Vaka sınıfında denetlenir, şüphe yüzdeleri motorla hesaplanır.
/// </summary>
public class VakaServisi : ServisTabani
{
    private readonly ISupheMotoru _motor;

    public VakaServisi(Func<DedektifBurosuDbContext> baglamOlustur, ISupheMotoru motor) : base(baglamOlustur)
    {
        _motor = motor;
    }

    // ---------- Listeleme ----------

    public List<Vaka> HepsiniGetir() => Calistir(db => Hesaplanmis(new VakaRepository(db).HepsiniGetir()));

    /// <summary>Aynı eğitim vakasının dedektiflere verilmiş bütün kopyaları (çözüm denemeleri).</summary>
    public List<Vaka> EgitimDenemeleri(string baslik) =>
        HepsiniGetir().Where(v => v.BulmacaMi && v.Baslik == baslik).ToList();

    public List<Vaka> DurumaGoreGetir(VakaDurumu durum) =>
        Calistir(db => Hesaplanmis(new VakaRepository(db).DurumaGoreGetir(durum)));

    /// <summary>Vakayı şüphelileri, delilleri ve güncel şüphe yüzdeleriyle getirir.</summary>
    public Vaka Getir(int id) => Calistir(db =>
    {
        var vaka = Bul(new VakaRepository(db), id);
        _motor.Hesapla(vaka);
        return vaka;
    });

    // ---------- Vaka ----------

    /// <summary>Yeni bir büro vakası açar; vakadan ekibin kıdemli dedektifi sorumlu olur.</summary>
    public Vaka Ac(string baslik, VakaTuru tur, DateTime acilisTarihi, int ekipId) => Calistir(db =>
    {
        var repo = new VakaRepository(db);
        var vaka = new Vaka(baslik, tur, acilisTarihi);
        vaka.EkipAta(EkipBul(db, ekipId));
        repo.Ekle(vaka);
        repo.Kaydet();
        return vaka;
    });

    /// <param name="atananId">Büro vakasında ekibin, eğitim vakasında dedektifin numarası.</param>
    public void Guncelle(int id, string baslik, VakaTuru tur, DateTime acilisTarihi, int atananId) =>
        Degistir(id, (db, vaka) =>
        {
            if (!vaka.AcikMi)
                throw new KapaliVakaException(vaka.Baslik, "güncelleme");

            vaka.Baslik = baslik;
            vaka.Tur = tur;
            vaka.AcilisTarihi = acilisTarihi;
            if (atananId != (vaka.BulmacaMi ? vaka.DedektifId : vaka.EkipId))
                Ata(db, vaka, atananId);
        });

    /// <summary>Vakayı şüphelileri ve delilleriyle birlikte siler.</summary>
    public void Sil(int id) => Calistir(db =>
    {
        var repo = new VakaRepository(db);
        repo.Sil(Bul(repo, id));
        repo.Kaydet();
    });

    /// <summary>Suçluyu seçerek vakayı kapatır; dedektifin kapattığı vaka sayısı artar.</summary>
    public void Kapat(int vakaId, int sucluSupheliId, string? not = null, DateTime? kapanisTarihi = null) =>
        Degistir(vakaId, (_, vaka) => vaka.Kapat(SupheliBul(vaka, sucluSupheliId), not, kapanisTarihi));

    // ---------- Dosyadan vaka yükleme ----------

    /// <summary>
    /// JSON bulmaca dosyasından yeni bir bulmaca vakası oluşturur ve numarasını döndürür.
    /// Gerçek suçlu, şüpheliler numara aldıktan sonra atanabildiği için iki adımda
    /// kaydedilir; ikisi tek işlemdir, hata olursa hiçbir şey kaydedilmez.
    /// </summary>
    /// <param name="atananId">Dosyada çözüm varsa (eğitim vakası) dedektifin, yoksa ekibin numarası.</param>
    public int VakaYukle(string json, int atananId) => Calistir(db =>
    {
        var dosya = VakaDosyasi.Oku(json);
        var (vaka, gercekSuclu, bulmaca) = dosya.Olustur();

        using var islem = db.Database.BeginTransaction();
        var repo = new VakaRepository(db);
        repo.Ekle(vaka);
        repo.Kaydet();
        // Dosyada çözüm varsa eğitim vakası olur; gerçek suçlu, şüpheliler numara aldıktan sonra atanır.
        if (bulmaca is not null && gercekSuclu is not null)
            vaka.BulmacaYap(bulmaca, gercekSuclu);
        Ata(db, vaka, atananId);
        repo.Kaydet();
        islem.Commit();
        return vaka.Id;
    });

    // ---------- Şüpheliler ----------

    public void SupheliEkle(int vakaId, Supheli supheli) =>
        Degistir(vakaId, (_, vaka) => vaka.SupheliEkle(supheli));

    public void SupheliGuncelle(int vakaId, int supheliId, string ad, string soyad, int yas,
                                string motivasyon, bool alibiVarMi, string? ifade, string? sorguTutanagi) =>
        Degistir(vakaId, (_, vaka) =>
        {
            if (!vaka.AcikMi)
                throw new KapaliVakaException(vaka.Baslik, "şüpheli güncelleme");
            vaka.BulmacaDegistirilemez("şüpheli güncelleme");

            var supheli = SupheliBul(vaka, supheliId);
            supheli.Ad = ad;
            supheli.Soyad = soyad;
            supheli.Yas = yas;
            supheli.Motivasyon = motivasyon;
            supheli.AlibiVarMi = alibiVarMi;
            supheli.Ifade = ifade;
            supheli.SorguTutanagi = sorguTutanagi;
        });

    /// <summary>Şüpheliyi siler; ona bağlı deliller vakada ilişkisiz olarak kalır.</summary>
    public void SupheliSil(int vakaId, int supheliId) =>
        Degistir(vakaId, (_, vaka) => vaka.SupheliCikar(SupheliBul(vaka, supheliId)));

    // ---------- Deliller ----------

    public void DelilEkle(int vakaId, Delil delil, int? supheliId) =>
        Degistir(vakaId, (_, vaka) => vaka.DelilEkle(delil, SupheliBulVeyaNull(vaka, supheliId)));

    /// <summary>
    /// Delili günceller. Her delil türünün alanları farklı olduğu için yapılacak
    /// değişiklik bir metot olarak verilir.
    /// </summary>
    public void DelilGuncelle(int vakaId, int delilId, int? supheliId, Action<Delil> degisiklik) =>
        Degistir(vakaId, (_, vaka) =>
        {
            var delil = DelilBul(vaka, delilId);
            vaka.DelilIliskilendir(delil, SupheliBulVeyaNull(vaka, supheliId));
            degisiklik(delil);
        });

    public void DelilSil(int vakaId, int delilId) =>
        Degistir(vakaId, (_, vaka) => vaka.DelilCikar(DelilBul(vaka, delilId)));

    /// <summary>Delili sahte işaretler (veya işareti kaldırır) ve güncel yüzdeli vakayı döndürür.</summary>
    public Vaka DelilSahteIsaretle(int vakaId, int delilId, bool sahte) =>
        Degistir(vakaId, (_, vaka) => vaka.DelilSahteIsaretle(DelilBul(vaka, delilId), sahte));

    // ---------- Yardımcılar ----------

    /// <summary>Ortak akış: vakayı yükle, değişikliği uygula, kaydet, yüzdeleri yeniden hesapla.</summary>
    private Vaka Degistir(int vakaId, Action<DedektifBurosuDbContext, Vaka> degisiklik) => Calistir(db =>
    {
        var repo = new VakaRepository(db);
        var vaka = Bul(repo, vakaId);
        degisiklik(db, vaka);
        repo.Kaydet();
        _motor.Hesapla(vaka);
        return vaka;
    });

    private List<Vaka> Hesaplanmis(List<Vaka> vakalar)
    {
        vakalar.ForEach(v => _motor.Hesapla(v));
        return vakalar;
    }

    private static Vaka Bul(VakaRepository repo, int id) =>
        repo.IdIleGetir(id) ?? throw new KayitBulunamadiException("Vaka", id);

    /// <summary>Büro vakasını ekibe, eğitim vakasını dedektife verir.</summary>
    private static void Ata(DedektifBurosuDbContext db, Vaka vaka, int atananId)
    {
        if (vaka.BulmacaMi)
            vaka.DedektifAta(DedektifBul(db, atananId));
        else
            vaka.EkipAta(EkipBul(db, atananId));
    }

    private static Ekip EkipBul(DedektifBurosuDbContext db, int id) =>
        new EkipRepository(db).IdIleGetir(id) ?? throw new KayitBulunamadiException("Ekip", id);

    private static Dedektif DedektifBul(DedektifBurosuDbContext db, int id) =>
        new DedektifRepository(db).IdIleGetir(id) ?? throw new KayitBulunamadiException("Dedektif", id);

    private static Supheli SupheliBul(Vaka vaka, int id) =>
        vaka.Supheliler.FirstOrDefault(s => s.Id == id) ?? throw new KayitBulunamadiException("Şüpheli", id);

    private static Supheli? SupheliBulVeyaNull(Vaka vaka, int? id) =>
        id is null ? null : SupheliBul(vaka, id.Value);

    private static Delil DelilBul(Vaka vaka, int id) =>
        vaka.Deliller.FirstOrDefault(d => d.Id == id) ?? throw new KayitBulunamadiException("Delil", id);
}
