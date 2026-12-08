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

## Kullanılan Teknolojiler

- Visual Studio 2026, C#, .NET 10 (Windows Forms)
- DevExpress WinForms 26.1 (Ribbon, GridControl, LayoutControl, XtraReports)
- SQLite + Entity Framework Core *(eklenecek)*
- Yapay zeka: bulut LLM ile "Vaka Asistanı" *(eklenecek)*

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

## Kurulum ve Çalıştırma

1. **DevExpress 26.1** kurulu olmalıdır (30 günlük deneme sürümü yeterlidir:
   devexpress.com/products/try). Kurulum, DevExpress NuGet paketlerini yerel
   kaynak olarak bilgisayara ekler.
2. Depoyu klonlayın:
   ```
   git clone https://github.com/250541024/YMH219-DedektifBurosu.git
   ```
3. `DedektifBurosu.slnx` dosyasını Visual Studio 2026 ile açın.
4. Başlangıç projesi olarak `DedektifBurosu.UI` seçili olmalıdır; **F5** ile çalıştırın.

## Proje Durumu

Proje 9–20 Aralık 2026 arasında aşamalı olarak geliştirilmektedir.

- [x] Çözüm iskeleti ve katmanlar
- [ ] Varlık sınıfları (OOP yapısı)
- [ ] Veritabanı (SQLite + EF Core)
- [ ] İş katmanı ve şüphe hesaplama motoru
- [ ] Arayüz ekranları (CRUD)
- [ ] Kapanış raporu (PDF)
- [ ] Yapay zeka destekli Vaka Asistanı
