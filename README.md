# Dedektif Bürosu Vaka Otomasyonu

Nesne Tabanlı Programlama (YMH219) dersi dönem projesi.

Büro yöneticisi vaka açar, vakaya şüpheli ve delil ekler. Her delil türü kendi
güvenilirlik puanını hesaplar ve sistem bu puanlardan her şüpheli için bir **şüphe
yüzdesi** çıkarır. Vaka kapatılınca kapanış raporu üretilir.

> Şüphe yüzdesi gerçek bir adli model değildir; ders kapsamında hazırlanmış basit
> bir puanlama modelidir.

## Öğrenci

| | |
|---|---|
| Ad Soyad | Berkay Tatar |
| Numara | 250541024 |

Proje raporu: [docs/rapor/DedektifBurosu-Rapor.pdf](docs/rapor/DedektifBurosu-Rapor.pdf)

## Kullanılan Teknolojiler

- Visual Studio 2026, C#, .NET 10 (Windows Forms)
- DevExpress WinForms 26.1 (AccordionControl, GridControl, LookUpEdit, DateEdit, XtraReports)
- SQLite + Entity Framework Core 10 (code-first, migration)
- Yapay zeka: Google Gemini API ile "Vaka Asistanı" (`HttpClient`, `System.Text.Json`)

## Mimari

Proje dört katmandan oluşur:

```
DedektifBurosu.slnx
└── src/
    ├── DedektifBurosu.Entities     → varlık sınıfları, enum'lar, arayüzler
    ├── DedektifBurosu.DataAccess   → veritabanı erişimi (EF Core)
    ├── DedektifBurosu.Business     → iş kuralları ve şüphe hesaplama motoru
    └── DedektifBurosu.UI           → DevExpress WinForms arayüzü
```

Bağımlılık yönü: `UI → Business → DataAccess → Entities`

### Sınıf Yapısı ve OOP Kavramları

```
Kisi (abstract)                 Delil (abstract)
├── Supheli                     ├── Parmakizi      → netlik yüzdesi
└── Dedektif : IRaporlanabilir  ├── Belge          → orijinal mi, imzalı mı
                                ├── TanikIfadesi   → şüpheliyle ilişki, görüş mesafesi, lehte/aleyhte
Vaka : IRaporlanabilir          └── KameraKaydi    → görüntü kalitesi
 ├── List<Supheli>
 └── List<Delil>

Ekip
 ├── List<Dedektif>              → 1 kıdemli, 2 dedektif, 1 stajyer
 └── List<Vaka>
```

| Kavram | Nerede |
|---|---|
| Soyutlama | `Kisi` ve `Delil` soyut sınıflar; doğrudan nesneleri oluşturulamaz |
| Kalıtım | `Supheli`/`Dedektif` → `Kisi`, dört delil türü → `Delil`, kayıt formları → `KayitFormu`, raporlar → `BuroRaporu` |
| Çok biçimlilik | Her delil `GuvenilirlikHesapla()` metodunu kendi kuralıyla uygular; delil formunun alanları `DelilAlanlariTabani` alt sınıflarından gelir |
| Arayüz | `IYapayZekaServisi` (asistan hangi modeli kullandığını bilmez), `IRaporlanabilir` (Vaka ve Dedektif), `IVarlik` (generic repository kısıtı) |
| Kapsülleme | Şüphe yüzdesi 0–100 dışına çıkamaz, kapalı vakaya delil eklenemez, ekibin kadrosu yalnızca `Ekip` sınıfının kurallarıyla değişir, listeler salt okunur |
| Koleksiyon ve generic | `List<T>`, `Dictionary<Supheli, double>` (şüphe tablosu), `Repository<T>` |
| İstisna | `BuroException` → `KapaliVakaException`, `GecersizVeriException`, `GecersizIslemException`, `KayitBulunamadiException` |

**Ekipler:** Büro vakalarını ekipler soruşturur. Bir ekipte en fazla 1 kıdemli dedektif,
2 dedektif ve 1 stajyer bulunur. Vakadan ekibin kıdemlisi sorumludur; kıdemli değişirse açık
vakalar yenisine devredilir, kapanmış vakalar çözen dedektifte kalır. Eğitim vakaları ekibe
değil, rütbesi ne olursa olsun tek bir dedektife verilir.

**Şüphe puanlaması:** Şüphelinin skoru, ona bağlı delillerin güvenilirlik toplamıdır.
Alibisi varsa skor yarıya iner, sahte işaretlenen delil 0 puan alır. Şüphe yüzdesi,
şüphelinin skorunun tüm şüphelilerin toplam skoruna oranıdır.

| Delil | Puan |
|---|---|
| Kamera kaydı | Yüksek kalite 95, orta 65, düşük 30 |
| Parmak izi | Netlik yüzdesi kadar |
| Belge | 30; orijinalse +40, imzalıysa +30 |
| Tanık ifadesi | En fazla 20; ilişki ve mesafeye göre azalır, şüphelinin lehine konuşan tanık 0 |

Tanık ifadesi beyandır, bu yüzden somut delilden hafiftir. Aleyhte konuşan tanık sayısı arttıkça
puanları toplanır: iki tanık bulanık bir kamera kaydını geçer, üç tanık orta kaliteye yaklaşır.

### İş Katmanı

- **`BuroYonetimi`:** Arayüzün iş katmanına tek giriş noktası; veritabanını hazırlar ve
  servisleri sunar.
- **`VakaServisi`, `DedektifServisi`, `EkipServisi`:** Kayıt işlemleri. Her işlem kendi veritabanı
  bağlamıyla çalışır; yarıda hata oluşursa eksik kayıt yazılmaz.
- **`SupheMotoru`:** Şüphe yüzdelerini hesaplar. Delil türlerini bilmez, her delilin kendi
  hesapladığı puanı kullanır.
- **Hata yönetimi:** Kural hataları (`BuroException`) kullanıcıya uyarı olarak, diğer
  hatalar beklenmeyen hata olarak gösterilir.

### Arayüz

- **Ana ekran:** Soldaki menüden Büro Vakaları, Eğitim Vakaları, Ekipler ve
  Dedektifler sayfalarına geçilir. Vakalar açık veya çözülen olarak süzülebilir. Vaka dosyası **Dosyayı Aç**, çift
  tıklama veya Enter ile açılır; düzenleme, rapor ve silme **İşlemler** menüsünde ve sağ
  tıktadır. Silmeden önce onay istenir.
- **Arama:** Vaka listesinin üstündeki kutuya yazdıkça liste vaka adı, tür, ekip, dedektif
  ve duruma göre süzülür.
- **Ekipler:** Ekiplerin kadrosu, eksikleri, açık ve çözdüğü vakalar listelenir. Ekip formunda
  her kadro yeri için ayrı bir kutu vardır; kutularda yalnızca o rütbedeki boşta dedektifler çıkar.
- **Karanlık mod:** Sol menünün altındaki anahtarla açılıp kapanır; seçim sonraki açılışta
  hatırlanır. Raporlar kâğıda basıldığı için her iki modda da açık renklidir.
- **Kısayollar:** Ctrl+N yeni kayıt, Ctrl+F arama; listelerde Enter açar, F2 düzenler, Delete
  siler. Vaka dosyasında Esc pencereyi kapatır.
- **Geri:** Vaka dosyası, eğitim vakası, Vaka Asistanı ve rapor pencerelerinin sol üstündeki
  **← Geri** butonu bir önceki ekrana döner.
- **Excel'e Aktar:** Listede o an görünen vakaları (arama ve filtreler dahil) `.xlsx` dosyasına
  yazar.
- **Vaka dosyası:** Şüpheliler şüphe yüzdesi çubuklarıyla, deliller puanlarıyla listelenir.
  Seçilen satırın ayrıntısı ve o satırla ilgili butonlar sağdaki bölümde görünür. Bir delil
  sahte işaretlenince yüzdeler hemen yeniden hesaplanır. Kapanmış vakanın dosyası yalnızca
  okunabilir.
- **İfadeler ve Sorgular:** **Olay Anlatımı** penceresinin üstündeki bu bölüm şüphelilerin
  ifadelerini, sorgu tutanaklarını (soru-yanıt) ve tanık ifadelerini gösterir. Şüphelinin ifadesi ve
  tutanağı raporda da yer alır; şüpheli formundan yazılıp düzeltilir. Bunlar beyandır: delil
  sayılmaz ve şüphe yüzdesini etkilemez.
- **Vaka kapatma:** Dedektif suçluyu seçer (şüpheliler yüzdeye göre sıralıdır, kimse önceden
  seçili gelmez) ve isteğe bağlı not yazar. Kapanan vaka "Çözüldü" olur ve bir daha değiştirilemez.
- **Rapor:** Vaka raporu XtraReports ile hazırlanır; önizleme penceresinden (`RaporForm`)
  yazdırılabilir veya PDF olarak kaydedilebilir. Kapalı vakada kapanış raporu ve "ÇÖZÜLDÜ" damgası, açık vakada
  ara rapor üretilir.
- **Dedektif raporu:** Seçili dedektifin açık ve kapattığı büro vakaları ile eğitim
  vakalarındaki başarısını gösterir. İki rapor da `BuroRaporu` temel sınıfından türer ve
  başlığını `IRaporlanabilir` nesnesinden alır.
- **Delil formu:** Alt bölümü seçilen türe göre değişir (ör. parmak izinde netlik, tanıkta
  ilişki, görüş mesafesi ve lehte konuşup konuşmadığı).
- **`KayitFormu`:** Ekleme ve düzenleme formlarının temel sınıfı. Geçersiz alanı işaretler
  ve nedenini yazar; alt formlar yalnızca kendi `Kaydet()` metodunu tanımlar.

## Yapay Zeka: Vaka Asistanı

Vaka dosyasındaki **Vaka Asistanı** butonu, vakanın şüphelilerini, delillerini ve tanık
ifadelerini Google Gemini modeline gönderir. Asistan vakayı özetler, ifadeler ve deliller
arasındaki çelişkileri gösterir ve dedektife sonraki adımları önerir. Dedektif ayrıca serbest
soru sorabilir; önceki sorular hatırlandığı için devam soruları da anlaşılır.
Şüphelilerin ifadeleri ve sorgu tutanakları da asistanın okuduğu dosyanın parçasıdır.

- Sohbet kendi bileşenimizle (`SohbetGorunumu`) gösterilir: sorular sağda, yanıtlar solda
  balon olarak sıralanır; balona sağ tıklayınca metin kopyalanabilir.
- Asistan yalnızca dosyadaki bilgilere dayanacak ve kimseyi kesin olarak suçlamayacak
  şekilde yönlendirilir; karar her zaman dedektife aittir.
- İstek sürerken ekran donmaz (`async`/`await`); form kapatılırsa istek iptal edilir.
- Anahtar yoksa, geçersizse veya kullanım sınırı dolduysa kullanıcıya Türkçe bir uyarı
  gösterilir, program çalışmaya devam eder.

### API Anahtarının Ayarlanması

API anahtarı koda ve repoya yazılmaz; bilgisayarın ortam değişkeninden okunur.

1. aistudio.google.com adresinden ücretsiz bir Gemini API anahtarı alın (kişisel Google
   hesabı önerilir; bazı kurum hesaplarında ücretsiz kullanım kapalıdır).
2. PowerShell'de anahtarı kaydedin:
   ```powershell
   [Environment]::SetEnvironmentVariable("GEMINI_API_KEY", "ANAHTARINIZ", "User")
   ```
3. Varsayılan model `gemini-flash-lite-latest`'tir; istenirse `GEMINI_MODEL` ortam
   değişkeniyle değiştirilebilir.

## Dosyadan Vaka Yükleme

Ana ekrandaki **Vaka Yükle** butonu, dışarıdan gelen bir vaka dosyasını (JSON) programa
aktarır: olay anlatımı, şüpheliler, deliller ve tanık ifadeleri tek seferde girilir. Vakayı
hangi dedektifin çözeceği yükleme sırasında sorulur. Örnek dosyalar `vaka-dosyalari/gercek/` ve `vaka-dosyalari/egitim/`
klasörlerindedir. Ana ekranda **Büro Vakaları** ve **Eğitim Vakaları** ayrı listelenir; eğitim
vakaları büronun açık/çözülen sayılarına ve dedektiflerin kapattığı vaka sayısına katılmaz.

**Gerçek vaka** (`gercek/cinaralti-eczanesi.json`): Dosyada çözüm yoktur; suçlunun kim olduğunu
kimse bilmez. Vaka normal bir vaka gibi açılır ve düzenlenebilir. Puanlama modeli şüphe
yüzdelerini hesaplar; Vaka Asistanı dosyayı inceleyip her şüpheliye kendi tahmin yüzdesini
ve gerekçesini verir. Bunlar tahmindir; suçluyu
seçip vakayı kapatmak dedektife aittir.

**Eğitim vakası** (`egitim/` klasöründeki dokuz örnek: zehirlenme ve otel cinayeti, kundaklama,
zırhlı araç soygunu, şantaj, kaybolan gazeteci, müze hırsızlığı, sahte fatura ve tiyatro sabotajı): Dosyada `cozum` bölümü (gerçek suçlu ve
açıklaması) da varsa vaka, dedektiflerin pratik yapması için bir eğitim vakası olur.

- Vaka açıkken şüphe yüzdeleri ve delil puanları gizlenir; şüpheli ve delil listesi
  değiştirilemez. Dedektif yalnızca yanıltıcı bulduğu delilleri sahte işaretleyebilir.
- Eğitim vakası sabit bir senaryodur. Her şüphelinin önceden alınmış ifadesi **Olay Anlatımı** penceresindeki **İfadeler ve Sorgular** bölümünde okunur.
- Bir delil seçilince açıklamasının ve tanık ifadesinin tamamı sağda okunur. Ara rapor, olay
  anlatımı ve tanık ifadeleriyle birlikte yazdırılabilir.
- Vaka Asistanı gizli çözümü bilmez. **Tahmin Et** butonuyla dosyayı kendisi inceler, her
  şüpheliye bir suçluluk yüzdesi verir ve nedenini açıklar.
- Dedektif **Suçluyu Seç** ile kararını verince sonuç (doğru/yanlış) ve adım adım çözüm açıklanır.
- Aynı eğitim vakasını birden çok dedektif, farklı zamanlarda ve her biri tek başına çözebilir;
  her yükleme o dedektife ait ayrı bir kopyadır.
  Eğitim Vakaları listesinde her vaka tek satırdır (kaç dedektifin çözdüğü ve kaçının başarılı
  olduğu yazar); vaka açılınca çözen dedektifler, çözdükleri tarih ve sonuçları listelenir.
  Bu pencereden bir dedektifin dosyası açılır, henüz çözülmemiş deneme başka bir dedektife
  verilir ya da tek bir deneme silinir. Listeden silinen eğitim vakası bütün denemeleriyle gider.

## Veritabanı

SQLite veritabanı Entity Framework Core ile kod üzerinden (code-first) oluşturulur.
Dosya repoda değil, `%LOCALAPPDATA%\YMH219-DedektifBurosu\dedektif-burosu.db` konumunda
tutulur. Uygulama ilk açıldığında tablolar migration ile kurulur ve veritabanı boşsa
hazır demo veri yüklenir: beş ekip, her ekibin üzerinde çalıştığı açık bir büro vakası, iki
çözülmüş büro vakası ve eğitim geçmişi (her stajyer birkaç eğitim vakası çözmüş, diğer
dedektiflerin çoğu da birer tane; kimi doğru, kimi yanlış).

```mermaid
erDiagram
    Ekipler |o--o{ Dedektifler : "üyesidir"
    Ekipler |o--o{ Vakalar : "soruşturur"
    Dedektifler |o--o{ Vakalar : "sorumludur"
    Vakalar ||--o{ Supheliler : "içerir"
    Vakalar ||--o{ Deliller : "içerir"
    Supheliler |o--o{ Deliller : "ilişkilendirilir"
    Supheliler |o--o| Vakalar : "suçlu olarak seçilir"

    Ekipler {
        int Id PK
        string Ad
    }
    Dedektifler {
        int Id PK
        int EkipId FK
        string Ad
        string Soyad
        int Yas
        string Rutbe
        int KapattigiVakaSayisi
    }
    Vakalar {
        int Id PK
        string Baslik
        string Tur
        datetime AcilisTarihi
        string Durum
        int EkipId FK
        int DedektifId FK
        int SucluSupheliId FK
        datetime KapanisTarihi
        string KapanisNotu
        string OlayAnlatimi
        int BulmacaGercekSucluId
        string BulmacaCozumAciklamasi
        string BulmacaCozumYolu
    }
    Supheliler {
        int Id PK
        int VakaId FK
        string Ad
        string Soyad
        int Yas
        string Motivasyon
        bool AlibiVarMi
        string Ifade
        string SorguTutanagi
    }
    Deliller {
        int Id PK
        int VakaId FK
        int SupheliId FK
        string DelilTuru
        string Aciklama
        datetime BulunmaTarihi
        bool SahteMi
    }
```

- **TPH (Table-Per-Hierarchy):** Dört delil türü tek `Deliller` tablosunda saklanır.
  `DelilTuru` sütunu satırın hangi sınıfa ait olduğunu belirtir; türe özel sütunlar
  (`NetlikYuzdesi`, `OrijinalMi`, `Iliski`, `LehineMi`, `Kalite` …) diğer türlerde boş kalır.
- **Kisi** soyut sınıfının tablosu yoktur; `Supheliler` ve `Dedektifler` ortak
  sütunları (Ad, Soyad, Yas) kendi tablolarında taşır.
- **Silme kuralları:** Vaka silinince şüphelileri ve delilleri de silinir; şüpheli
  silinince delilleri vakada kalır; açık veya kapalı vakası olan dedektif veya ekip
  silinemez; silinen ekibin üyeleri ekipsiz kalır.
- **Erişim:** Generic `Repository<T>` (ekle / listele / güncelle / sil) ve vakayı
  ilişkileriyle birlikte yükleyen `VakaRepository`, `DedektifRepository`, `EkipRepository`.

## Kurulum ve Çalıştırma

Programı yalnızca kullanmak için [DedektifBurosu-Setup.exe](https://github.com/250541024/YMH219-DedektifBurosu/releases/latest/download/DedektifBurosu-Setup.exe)
dosyasını indirip çalıştırın (64 bit Windows 10/11). Kurulum adımları raporun 5. bölümündedir.

Kaynak koddan çalıştırmak için:

1. **DevExpress 26.1** kurulu olmalıdır (30 günlük deneme sürümü yeterlidir:
   devexpress.com/products/try). Kurulum, DevExpress NuGet paketlerini yerel
   kaynak olarak bilgisayara ekler.
2. Depoyu klonlayın:
   ```
   git clone https://github.com/250541024/YMH219-DedektifBurosu.git
   ```
3. `DedektifBurosu.slnx` dosyasını Visual Studio 2026 ile açın.
4. Başlangıç projesi olarak `DedektifBurosu.UI` seçili olmalıdır; **F5** ile çalıştırın.
5. Vaka Asistanı için Gemini API anahtarını ayarlayın (yukarıdaki bölüm).

**Kurulum dosyası:** `kurulum/DedektifBurosu.iss`, Inno Setup 6 ile `DedektifBurosu-Setup.exe` dosyasını
üretir; komutlar dosyanın başındadır. Kurulan program için .NET veya DevExpress kurmak gerekmez.

## Proje Durumu

Proje 9–22 Aralık 2026 arasında aşamalı olarak geliştirilmiştir.

- [x] Çözüm iskeleti ve katmanlar
- [x] Varlık sınıfları (OOP yapısı)
- [x] Veritabanı (SQLite + EF Core)
- [x] İş katmanı ve şüphe hesaplama motoru
- [x] Ana panel, dedektif ve vaka ekranları
- [x] Vaka dosyası, şüpheli ve delil ekranları
- [x] Vaka kapatma ekranı
- [x] Kapanış raporu (PDF)
- [x] Yapay zeka destekli Vaka Asistanı
- [x] Arama, Excel'e aktarma ve dedektif raporu
