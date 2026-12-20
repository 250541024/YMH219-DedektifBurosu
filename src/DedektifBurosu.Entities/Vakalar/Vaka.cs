using System.Text;
using DedektifBurosu.Entities.Deliller;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Exceptions;
using DedektifBurosu.Entities.Interfaces;
using DedektifBurosu.Entities.Kisiler;

namespace DedektifBurosu.Entities.Vakalar;

/// <summary>
/// Büronun soruşturduğu vaka. Şüpheli ve delil listelerini kendisi yönetir (kompozisyon):
/// listeler dışarıya salt okunur verilir, ekleme ve çıkarma yalnızca bu sınıfın
/// metotlarıyla yapılır. Kapanmış vakada hiçbir değişikliğe izin verilmez.
/// </summary>
public class Vaka : IVarlik, IRaporlanabilir
{
    private string _baslik = string.Empty;
    private VakaTuru _tur;
    private DateTime _acilisTarihi;
    private readonly List<Supheli> _supheliler = new();
    private readonly List<Delil> _deliller = new();

    public int Id { get; private set; }

    public string Baslik
    {
        get => _baslik;
        set
        {
            AcikOlmali("başlık değişikliği");
            _baslik = Dogrula.BosOlamaz(value, "Vaka başlığı", 150);
        }
    }

    public VakaTuru Tur
    {
        get => _tur;
        set
        {
            AcikOlmali("tür değişikliği");
            _tur = value;
        }
    }

    /// <summary>Vakanın açıldığı tarih; ileri bir tarih olamaz.</summary>
    public DateTime AcilisTarihi
    {
        get => _acilisTarihi;
        set
        {
            AcikOlmali("tarih değişikliği");
            if (value.Date > DateTime.Today)
                throw new GecersizVeriException("Açılış tarihi", "Açılış tarihi ileri bir tarih olamaz.");
            _acilisTarihi = value;
        }
    }

    /// <summary>Durum yalnızca Kapat() ile değişir; dışarıdan atanamaz.</summary>
    public VakaDurumu Durum { get; private set; } = VakaDurumu.Acik;

    /// <summary>Büro vakasını soruşturan ekip; eğitim vakasında boştur.</summary>
    public int? EkipId { get; private set; }
    public Ekip? Ekip { get; private set; }

    /// <summary>Vakadan sorumlu dedektif: büro vakasında ekibin kıdemlisi, eğitim vakasında vakayı çözen kişi.</summary>
    public int? DedektifId { get; private set; }
    public Dedektif? Dedektif { get; private set; }

    public int? SucluSupheliId { get; private set; }
    public Supheli? SucluSupheli { get; private set; }

    public DateTime? KapanisTarihi { get; private set; }
    public string? KapanisNotu { get; private set; }

    public IReadOnlyCollection<Supheli> Supheliler => _supheliler;
    public IReadOnlyCollection<Delil> Deliller => _deliller;

    public bool AcikMi => Durum == VakaDurumu.Acik;

    private string? _olayAnlatimi;

    /// <summary>Olayın düz yazıyla anlatımı. Dosyadan yüklenen vakalarda dolu, elle açılanlarda boştur.</summary>
    public string? OlayAnlatimi
    {
        get => _olayAnlatimi;
        set
        {
            AcikOlmali("olay anlatımı değişikliği");
            _olayAnlatimi = string.IsNullOrWhiteSpace(value) ? null : Dogrula.BosOlamaz(value, "Olay anlatımı", 5000);
        }
    }

    /// <summary>
    /// Eğitim vakasıysa gizli çözüm; gerçek vakada boştur. Gerçek vakanın cevabını kimse bilmez,
    /// suçluya dedektif karar verir.
    /// </summary>
    public BulmacaBilgisi? Bulmaca { get; private set; }

    /// <summary>Çözümü önceden bilinen eğitim vakası mı?</summary>
    public bool BulmacaMi => Bulmaca is not null;

    /// <summary>Kapanmış eğitim vakasında dedektifin doğru suçluyu seçip seçmediği; diğer durumlarda boş.</summary>
    public bool? BulmacaDogruCozulduMu => BulmacaMi && !AcikMi ? Bulmaca!.DogruMu(SucluSupheliId) : null;

    /// <summary>Kapanmış bir eğitim vakasında çözüm gösterilebilir; açıkken gizli kalır.</summary>
    public bool CozumGorunurMu => BulmacaMi && !AcikMi;

    protected Vaka() { }

    public Vaka(string baslik, VakaTuru tur, DateTime acilisTarihi)
    {
        Baslik = baslik;
        Tur = tur;
        AcilisTarihi = acilisTarihi;
    }

    // ---------- Ekip ve sorumlu dedektif ----------

    /// <summary>Büro vakasını bir ekibe verir; sorumlu dedektif ekibin kıdemlisi olur.</summary>
    public void EkipAta(Ekip ekip)
    {
        ArgumentNullException.ThrowIfNull(ekip);
        AcikOlmali("ekip ataması");
        if (BulmacaMi)
            throw new GecersizIslemException("Eğitim vakası ekibe değil, onu çözecek dedektife verilir.");
        if (ekip.Kidemli is null)
            throw new GecersizIslemException($"{ekip.Ad} ekibinde kıdemli dedektif yok; vaka verilemez.");

        Ekip?.VakaBirak(this);
        Ekip = ekip;
        EkipId = ekip.Id;
        ekip.VakaAl(this);
        SorumluyuBelirle(ekip.Kidemli);
    }

    /// <summary>Eğitim vakasını çözecek dedektifi belirler; rütbe şartı yoktur.</summary>
    public void DedektifAta(Dedektif dedektif)
    {
        ArgumentNullException.ThrowIfNull(dedektif);
        AcikOlmali("dedektif ataması");
        if (!BulmacaMi)
            throw new GecersizIslemException("Büro vakası tek bir dedektife değil, bir ekibe verilir.");

        SorumluyuBelirle(dedektif);
    }

    private void SorumluyuBelirle(Dedektif dedektif)
    {
        Dedektif?.VakaBirak(this);
        Dedektif = dedektif;
        DedektifId = dedektif.Id;
        dedektif.VakaAta(this);
    }

    // ---------- Eğitim vakası ----------

    /// <summary>
    /// Vakayı çözümü bilinen bir eğitim vakasına çevirir. Gerçek suçlu vakanın kayıtlı bir şüphelisi olmalıdır.
    /// Bundan sonra şüpheli ve delil listesi değiştirilemez; oyuncu yalnızca delilleri
    /// sahte işaretleyebilir.
    /// </summary>
    public void BulmacaYap(BulmacaBilgisi bulmaca, Supheli gercekSuclu)
    {
        ArgumentNullException.ThrowIfNull(bulmaca);
        ArgumentNullException.ThrowIfNull(gercekSuclu);
        AcikOlmali("eğitim vakası oluşturma");
        if (BulmacaMi)
            throw new GecersizIslemException("Bu vaka zaten bir eğitim vakası.");
        if (!_supheliler.Contains(gercekSuclu))
            throw new GecersizIslemException($"{gercekSuclu.TamAd} bu vakanın şüphelisi değil.");
        if (gercekSuclu.Id == 0)
            throw new GecersizIslemException("Gerçek suçlu, şüpheliler kaydedildikten sonra atanabilir.");

        bulmaca.GercekSucluyuAta(gercekSuclu.Id);
        Bulmaca = bulmaca;
    }

    // ---------- Şüpheliler ----------

    public void SupheliEkle(Supheli supheli)
    {
        ArgumentNullException.ThrowIfNull(supheli);
        AcikOlmali("şüpheli ekleme");
        BulmacaDegistirilemez("şüpheli ekleme");

        if (_supheliler.Contains(supheli))
            throw new GecersizIslemException($"{supheli.TamAd} zaten bu vakanın şüphelisi.");

        _supheliler.Add(supheli);
        supheli.VakayaBagla(this);
    }

    /// <summary>Şüpheliyi çıkarır; ona bağlı deliller vakada kalır ama kimseyle ilişkili olmaz.</summary>
    public void SupheliCikar(Supheli supheli)
    {
        AcikOlmali("şüpheli çıkarma");
        BulmacaDegistirilemez("şüpheli çıkarma");
        if (!_supheliler.Remove(supheli))
            throw new GecersizIslemException($"{supheli.TamAd} bu vakanın şüphelisi değil.");

        foreach (var delil in supheli.Deliller.ToList())
            delil.SupheliyeBagla(null);
    }

    // ---------- Deliller ----------

    /// <summary>Vakaya delil ekler ve isteğe bağlı olarak bir şüpheliyle ilişkilendirir.</summary>
    public void DelilEkle(Delil delil, Supheli? ilgiliSupheli = null)
    {
        ArgumentNullException.ThrowIfNull(delil);
        AcikOlmali("delil ekleme");
        BulmacaDegistirilemez("delil ekleme");
        SupheliBuVakadanOlmali(ilgiliSupheli);

        if (_deliller.Contains(delil))
            throw new GecersizIslemException("Bu delil zaten vakaya eklenmiş.");

        _deliller.Add(delil);
        delil.VakayaBagla(this);
        delil.SupheliyeBagla(ilgiliSupheli);
    }

    public void DelilCikar(Delil delil)
    {
        AcikOlmali("delil çıkarma");
        BulmacaDegistirilemez("delil çıkarma");
        if (!_deliller.Remove(delil))
            throw new GecersizIslemException("Bu delil bu vakaya ait değil.");

        delil.SupheliyeBagla(null);
    }

    /// <summary>Delilin hangi şüpheliyle ilişkili olduğunu değiştirir.</summary>
    public void DelilIliskilendir(Delil delil, Supheli? supheli)
    {
        AcikOlmali("delil ilişkilendirme");
        BulmacaDegistirilemez("delil ilişkilendirme");
        DelilBuVakadanOlmali(delil);
        SupheliBuVakadanOlmali(supheli);
        delil.SupheliyeBagla(supheli);
    }

    /// <summary>"Sahte delil" butonu: işaretlenen delilin güvenilirliği 0'a düşer.</summary>
    public void DelilSahteIsaretle(Delil delil, bool sahte = true)
    {
        AcikOlmali("delil işaretleme");
        DelilBuVakadanOlmali(delil);
        delil.SahteligiAyarla(sahte);
    }

    // ---------- Kapatma ----------

    /// <summary>
    /// Dedektif suçluyu seçerek vakayı kapatır. Vaka kapandıktan sonra değiştirilemez
    /// ve atanmış dedektifin kapattığı vaka sayısı bir artar.
    /// </summary>
    /// <param name="kapanisTarihi">Boş bırakılırsa şu an; geçmişte kapanmış bir vaka kaydedilirken verilir.</param>
    public void Kapat(Supheli suclu, string? not = null, DateTime? kapanisTarihi = null)
    {
        ArgumentNullException.ThrowIfNull(suclu);
        AcikOlmali("kapatma");
        SupheliBuVakadanOlmali(suclu);

        if (Dedektif is null)
            throw new GecersizIslemException("Kimseye verilmemiş bir vaka kapatılamaz.");

        // Not, vaka değiştirilmeden önce doğrulanır; hata olursa vaka açık kalır.
        string? kapanisNotu = string.IsNullOrWhiteSpace(not) ? null : Dogrula.BosOlamaz(not, "Kapanış notu", 500);
        DateTime tarih = kapanisTarihi ?? DateTime.Now;
        if (tarih > DateTime.Now)
            throw new GecersizVeriException("Kapanış tarihi", "Kapanış tarihi ileri bir tarih olamaz.");
        if (tarih.Date < AcilisTarihi.Date)
            throw new GecersizVeriException("Kapanış tarihi", "Vaka açılmadan kapatılamaz.");

        SucluSupheli = suclu;
        SucluSupheliId = suclu.Id;
        KapanisNotu = kapanisNotu;
        KapanisTarihi = tarih;
        Durum = VakaDurumu.Kapali;
        // Eğitim vakası pratik amaçlıdır; dedektifin kapattığı gerçek vakalara sayılmaz.
        if (!BulmacaMi)
            Dedektif.VakaKapatildi();
    }

    // ---------- Rapor (IRaporlanabilir) ----------

    public string RaporBasligi => AcikMi ? $"Vaka Ara Raporu — {Baslik}" : $"Vaka Kapanış Raporu — {Baslik}";

    public string RaporOlustur()
    {
        var sb = new StringBuilder();
        sb.AppendLine(RaporBasligi);
        sb.AppendLine(new string('=', RaporBasligi.Length));
        sb.AppendLine($"Tür          : {Tur.GorunenAd()}");
        sb.AppendLine($"Açılış       : {AcilisTarihi:dd.MM.yyyy}");
        if (Ekip is not null)
            sb.AppendLine($"Ekip         : {Ekip.Ad}");
        sb.AppendLine($"Dedektif     : {Dedektif?.TamAd ?? "Atanmadı"}");
        sb.AppendLine($"Durum        : {(AcikMi ? "AÇIK" : "ÇÖZÜLDÜ")}");
        if (!AcikMi)
        {
            sb.AppendLine($"Kapanış      : {KapanisTarihi:dd.MM.yyyy HH:mm}");
            sb.AppendLine($"Suçlu        : {SucluSupheli?.TamAd}");
            if (KapanisNotu is not null)
                sb.AppendLine($"Not          : {KapanisNotu}");
        }

        sb.AppendLine();
        sb.AppendLine("ŞÜPHELİLER");
        foreach (var s in _supheliler.OrderByDescending(s => s.SupheYuzdesi))
            sb.AppendLine($"  - {s.TamAd,-25} %{s.SupheYuzdesi,5:0.0}  {(s.AlibiVarMi ? "(alibi var)" : "")}");

        sb.AppendLine();
        sb.AppendLine("DELİLLER");
        foreach (var d in _deliller)
        {
            string kime = d.Supheli?.TamAd ?? "ilişkisiz";
            string sahte = d.SahteMi ? " [SAHTE]" : "";
            sb.AppendLine($"  - {d.Ozetle()} → {kime}, puan {d.EtkinGuvenilirlik:0}{sahte}");
        }

        sb.AppendLine();
        sb.AppendLine("Not: Şüphe yüzdeleri basit bir puanlama modeliyle hesaplanmıştır, adli bir model değildir.");
        return sb.ToString();
    }

    public override string ToString() => $"{Baslik} ({(AcikMi ? "Açık" : "Kapalı")})";

    // ---------- Yardımcılar ----------

    private void AcikOlmali(string islem)
    {
        if (!AcikMi)
            throw new KapaliVakaException(Baslik, islem);
    }

    /// <summary>Eğitim vakasının şüphelileri ve delilleri çözümün parçasıdır; değiştirilemez.</summary>
    public void BulmacaDegistirilemez(string islem)
    {
        if (BulmacaMi)
            throw new GecersizIslemException($"Eğitim vakasında {islem} yapılamaz; vaka olduğu gibi çözülmelidir.");
    }

    private void SupheliBuVakadanOlmali(Supheli? supheli)
    {
        if (supheli is not null && !_supheliler.Contains(supheli))
            throw new GecersizIslemException($"{supheli.TamAd} bu vakanın şüphelisi değil.");
    }

    private void DelilBuVakadanOlmali(Delil delil)
    {
        ArgumentNullException.ThrowIfNull(delil);
        if (!_deliller.Contains(delil))
            throw new GecersizIslemException("Bu delil bu vakaya ait değil.");
    }
}
