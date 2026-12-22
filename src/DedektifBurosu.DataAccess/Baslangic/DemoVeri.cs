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
        var kartal = EkipKur("Kartal",
            new Dedektif("Serdar", "Kocaman", 49, Rutbe.KidemliDedektif),
            new Dedektif("Burcu", "Erdoğan", 32, Rutbe.Dedektif),
            new Dedektif("Emre", "Yavuz", 29, Rutbe.Dedektif),
            new Dedektif("İlayda", "Sarı", 23, Rutbe.Stajyer));
        var anahtar = EkipKur("Anahtar",
            new Dedektif("Nesrin", "Altun", 45, Rutbe.KidemliDedektif),
            new Dedektif("Barış", "Polat", 37, Rutbe.Dedektif),
            new Dedektif("Gamze", "Kurt", 33, Rutbe.Dedektif),
            new Dedektif("Arda", "Özkan", 22, Rutbe.Stajyer));
        db.Ekipler.AddRange(atlas, pusula, mercek, kartal, anahtar);

        // ---------- 1) Kayıp Tablo Vakası (açık, sunumun ana vakası) ----------
        var tablo = new Vaka("Kayıp Tablo Vakası", VakaTuru.Hirsizlik, bugun.AddDays(-4));
        tablo.EkipAta(atlas);
        tablo.OlayAnlatimi =
            "Şehir Sanat Müzesi'nin en değerli eseri olan \"Boğazda Sabah\" tablosu, müze sabah açılırken yerinde " +
            "bulunamadı. Tablo çerçevesinden dikkatle çıkarılmış, boş çerçeve duvarda bırakılmıştı. Kapılarda zorlama " +
            "izi yoktu, alarm da gece boyunca çalmamıştı.\n\n" +
            "Müze müdürü Kemal Aras, müzenin borçlarıyla uğraşıyor; tablonun sigorta bedeli hırsızlıktan bir ay önce " +
            "artırılmış. Gece bekçisi Hasan Demir'in maaşında haciz var; o gece binada görevli tek kişi oydu. " +
            "Restoratör Elif Yıldız ise geçen ay tablonun bakımını yaptı ve onun birebir kopyasını yapabilecek " +
            "tek kişi olarak biliniyor.\n\n" +
            "Çerçevede bir parmak izi bulundu, ancak izin o geceden mi kaldığı, daha önce mi oluştuğu yoksa birini " +
            "suçlamak için mi bırakıldığı belli değil. Ekip, delillerin hangisine güvenilebileceğine karar vermeli.";

        var mudur = new Supheli("Kemal", "Aras", 56,
            "Müzenin borçları var; tablonun sigorta bedeli çok yüksek.", alibiVarMi: false)
        {
            Ifade = "Sigorta bedelini değerleme raporuna göre yükselttik, bunda gizli bir şey yok. Müzenin borcu " +
                    "olduğu doğru, ama ben bu müzeye yirmi yılımı verdim. O gece evdeydim, haberi sabah aldım.",
            SorguTutanagi = Sorgu(
                ("Sigorta bedeli neden hırsızlıktan bir ay önce artırıldı?",
                 "Değerleme raporu öyle gerektirdi. Zamanlamanın kötü göründüğünün farkındayım, ama raporu ben yazmadım."),
                ("Poliçenin elimizdeki kopyası imzasız. İmzalı aslı nerede?",
                 "Sigorta şirketinde olmalı. Bizim arşivde yok, bende de yalnızca bu kopya var."),
                ("O gece evde olduğunuzu doğrulayacak biri var mı?",
                 "Hayır, yalnızdım. Telefonum açıktı ama arayan olmadı."))
        };
        var bekci = new Supheli("Hasan", "Demir", 48,
            "Maaşına haciz gelmiş, paraya ihtiyacı var.", alibiVarMi: true)
        {
            Ifade = "Bütün gece kulübedeydim, kamera da bunu gösterir. Hastaydım, o yüzden salonları dolaşmaya " +
                    "çıkmadım; bu benim hatam. Ama ne bir ses duydum ne de tabloya elimi sürdüm.",
            SorguTutanagi = Sorgu(
                ("Gece turuna neden çıkmadınız?",
                 "Ateşim vardı, ayakta duramıyordum. Yerime bakacak kimse de yoktu, söylemeye çekindim."),
                ("Maaşınızdaki haciz ne zamandır sürüyor?",
                 "Altı aydır. Bir arkadaşıma kefil olmuştum, o ödemeyince borç bana kaldı."),
                ("Kulübenin kaydı bulanık. Görüntüdekinin siz olduğunuzdan nasıl emin olacağız?",
                 "Başka kim olacak? O gece binada benden başka görevli yoktu."))
        };
        var restorator = new Supheli("Elif", "Yıldız", 35,
            "Tablonun birebir kopyasını yapabilecek tek kişi.", alibiVarMi: false)
        {
            Ifade = "Geçen ay tablonun bakımını ben yaptım, çerçevesini söküp taktım; izim oradan kalmış olabilir. " +
                    "O gece evdeydim, yalnızdım. Burak Tunç'la hep aynı işlere teklif veririz, beni hiç sevmez.",
            SorguTutanagi = Sorgu(
                ("Parmak iziniz çerçevenin iç kenarında. Oraya nasıl geldi?",
                 "Bakım sırasında çerçeveyi söküp taktım. İç kenarına dokunmadan o iş yapılmaz."),
                ("Burak Tunç sizi gece ikiye doğru müzenin arka sokağında gördüğünü söylüyor.",
                 "Yanılıyor ya da yalan söylüyor, evdeydim. O karanlıkta kimi seçebilmiş?"),
                ("Tablonun bir kopyasını hiç yaptınız mı?",
                 "Yıllar önce, öğrenciyken bir deneme yapmıştım. Şimdi nerede olduğunu bile bilmiyorum."))
        };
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
        var muhasebeci = new Vaka("Kayıp Muhasebeci", VakaTuru.KayipKisi, bugun.AddDays(-6));
        muhasebeci.EkipAta(pusula);
        muhasebeci.OlayAnlatimi =
            "Yener İnşaat'ın 46 yaşındaki muhasebecisi Tuncay Yener, akşam şirketten çıktıktan sonra " +
            "bir daha görülmedi. Telefonu aynı gece saat 23.40'ta Haydarpaşa civarında kapandı; arabası iki gün " +
            "sonra Kadıköy'de bir sokakta, kapıları kilitlenmemiş halde bulundu.\n\n" +
            "Kaybolmadan bir hafta önce Tuncay, şirketin hesaplarında 2,3 milyon liralık açık bulduğunu yakın " +
            "çevresine söylemiş ve \"bunu ortağa soracağım\" demişti. Şirketin diğer ortağı Serkan Öz, o akşam " +
            "Tuncay'la otoparkta konuştuğunu kabul ediyor ama konunun iş olmadığını söylüyor.\n\n" +
            "Tuncay'ın eşi Derya Koç ile boşanma davası sürüyor. Derya, kocasının adına yapılmış bir hayat " +
            "sigortasının lehdarı. Ayrıca Tuncay'ın kumar yüzünden Bora Sezer adlı bir tefeciye ciddi bir borcu " +
            "olduğu ortaya çıktı; ikisinin kaybolduğu gece bir kafede tartıştığı görülmüş.\n\n" +
            "Tuncay'dan hâlâ haber yok. Ekip, kimin onun ortadan kaybolmasından çıkarı olduğunu bulmalı.";

        var ortak = new Supheli("Serkan", "Öz", 44,
            "Şirket hesaplarındaki açığın ortaya çıkmasından korkuyor.", alibiVarMi: false)
        {
            Ifade = "Tuncay'la otoparkta beş dakika konuştum, hafta sonu yapacağımız bir maç için. Hesaplarda açık " +
                    "falan yok, olsa benim haberim olurdu. Ondan sonra eve gittim, yalnız yaşıyorum.",
            SorguTutanagi = Sorgu(
                ("Otopark kaydında Tuncay'la konuşuyorsunuz. Konu neydi?",
                 "Hafta sonu maç vardı, onu konuştuk. Beş dakika sürmedi."),
                ("Çekmecesinden 2,3 milyon liralık açığı gösteren imzalı bir not çıktı.",
                 "O notu ilk kez sizden duyuyorum. Bir hesap hatası olmalı; bana böyle bir şey söylemedi."),
                ("Eve gittiğinizi kim doğrulayabilir?",
                 "Kimse. Yalnız yaşıyorum dedim ya."))
        };
        var esi = new Supheli("Derya", "Koç", 39,
            "Boşanma davası sürüyor; kocasının hayat sigortasının lehdarı.", alibiVarMi: true)
        {
            Ifade = "O akşam kız kardeşimdeydim, sabaha kadar oradaydım. Evet tartışıyorduk ama onun kaybolmasını " +
                    "hiç istemezdim. Sigortayı yıllar önce o yaptırdı, ben unutmuştum bile.",
            SorguTutanagi = Sorgu(
                ("Komşunuz o akşam evinizden bağırış sesleri duymuş.",
                 "Ben evde değildim, kız kardeşimdeydim. Tuncay eve uğradıysa kiminle tartıştığını bilmiyorum."),
                ("Hayat sigortasından para alacak kişi sizsiniz.",
                 "Poliçeyi yıllar önce Tuncay yaptırdı. Siz sormasanız aklıma bile gelmezdi."),
                ("Tuncay'ı en son ne zaman gördünüz?",
                 "O sabah, evden çıkarken. Pek konuşmadık."))
        };
        var tefeci = new Supheli("Bora", "Sezer", 41,
            "Tuncay'dan 400 bin lira kumar borcu alacağı var ve süresi dolmuştu.", alibiVarMi: false)
        {
            Ifade = "Parasını istedim, o kadar. Kafede sesimizi yükselttik, sonra o çıktı gitti. Beni ilgilendiren " +
                    "alacağım; kaybolan biri borç ödemez, ona bir şey olmasını ben niye isteyeyim?",
            SorguTutanagi = Sorgu(
                ("Garson, Tuncay'ı tehdit ettiğinizi söylüyor.",
                 "Alacağımı istedim, üç gün süre verdim. Buna tehdit denmez."),
                ("Arabasının kapısındaki parmak izi için ne diyeceksiniz?",
                 "Bir ara arabasına yaslanıp konuşmuşuzdur. Ne zaman olduğunu hatırlamıyorum."),
                ("Tuncay kafeden çıkınca ne yaptınız?",
                 "Bir çay daha içip kalktım. Peşinden gitmedim."))
        };
        muhasebeci.SupheliEkle(ortak);
        muhasebeci.SupheliEkle(esi);
        muhasebeci.SupheliEkle(tefeci);

        muhasebeci.DelilEkle(new KameraKaydi(
            "Otopark kaydı; muhasebeci son kez ortağıyla konuşurken görülüyor.", bugun.AddDays(-6),
            GoruntuKalitesi.Yuksek, "Şirket otoparkı"), ortak);
        muhasebeci.DelilEkle(new Belge(
            "Tuncay'ın çekmecesinde bulunan, hesaplardaki 2,3 milyon liralık açığı gösteren imzalı not.", bugun.AddDays(-5),
            orijinalMi: true, imzaliMi: true), ortak);
        muhasebeci.DelilEkle(new TanikIfadesi(
            "Komşunun ifadesi.", bugun.AddDays(-5),
            tanikAdi: "Nermin Ak",
            ifade: "O akşam Tuncay Bey'lerin evinden bağırış sesleri geldi, sonra bir araba hızla uzaklaştı. " +
                   "Arabayı balkondan gördüm ama plakasını seçemedim.",
            iliski: TanikIliskisi.Tanimiyor, gorusMesafesiMetre: 20), esi);
        muhasebeci.DelilEkle(new Belge(
            "Tuncay adına yapılmış hayat sigortası poliçesinin fotokopisi; lehdar Derya Koç.", bugun.AddDays(-4),
            orijinalMi: false, imzaliMi: false), esi);
        muhasebeci.DelilEkle(new Parmakizi(
            "Tuncay'ın arabasının sürücü kapısında bulunan, kısmen silinmiş iz.", bugun.AddDays(-4), netlikYuzdesi: 55), tefeci);
        muhasebeci.DelilEkle(new TanikIfadesi(
            "Kafe garsonunun ifadesi.", bugun.AddDays(-3),
            tanikAdi: "Emre Taş",
            ifade: "Saat on bir civarı iki adam köşedeki masada kavga etti. İri olan, \"Üç güne kadar " +
                   "getirmezsen görürsün\" dedi. Zayıf olan, yani kaybolan bey, hesabı ödemeden çıktı gitti.",
            iliski: TanikIliskisi.Tanimiyor, gorusMesafesiMetre: 8), tefeci);
        db.Vakalar.Add(muhasebeci);

        // ---------- 3) Sahte Fatura Dolandırıcılığı (kapanacak) ----------
        var fatura = new Vaka("Sahte Fatura Dolandırıcılığı", VakaTuru.Dolandiricilik, bugun.AddDays(-20));
        fatura.EkipAta(anahtar);
        fatura.OlayAnlatimi =
            "Marmara Lojistik'in yıllık denetiminde, son sekiz ayda Er Danışmanlık adlı bir tedarikçiye toplam " +
            "1,8 milyon liralık ödeme yapıldığı görüldü. Faturalarda depo bakımı ve yazılım desteği yazıyor, ancak " +
            "şirkette bu işlerin yapıldığına dair hiçbir kayıt yok.\n\n" +
            "Er Danışmanlık'ın sahibi Volkan Er, şirketin eski çalışanı. Faturaların hepsini satın alma uzmanı " +
            "Gizem Uçar onaylamış; Gizem, Volkan Er'in kendisine müdürün haberi olduğunu söylediğini anlatıyor. Finans müdürü " +
            "Halil Duman ise ödemelerin kendi bilgisi dışında yapıldığını iddia ediyor. Denetimden bir gün önce " +
            "arşiv odasındaki bazı klasörlerin yerinin değiştiği de fark edildi.\n\n" +
            "Ekip; faturaları kimin hazırladığını, ödemelerin nereye gittiğini ve onay zincirinde kimin " +
            "göz yumduğunu ortaya çıkarmalı.";

        var tedarikci = new Supheli("Volkan", "Er", 51,
            "Şirkete var olmayan hizmetler için fatura kesmiş.", alibiVarMi: false)
        {
            Ifade = "Ben hizmeti verdim, faturasını kestim. Şirketin kayıtları eksikse bu benim suçum değil. " +
                    "Gizem Hanım her işi onayladı, sorun olsa o fark ederdi.",
            SorguTutanagi = Sorgu(
                ("Depo bakımını ve yazılım desteğini kim yaptı?",
                 "Taşeron çalıştırdım. İsimlerini şu an hatırlamıyorum."),
                ("Ödemeler geldiği gün kişisel hesabınıza aktarılmış.",
                 "Şirket benim, para da benim. Bunda ne var?"),
                ("Gizem Uçar'ın masasındaki hazır onay listesini siz mi getirdiniz?",
                 "İşi kolaylaştırmak için getirdim. Her tedarikçi yapar bunu."))
        };
        var satinAlma = new Supheli("Gizem", "Uçar", 29,
            "Faturaları onaylayan kişi.", alibiVarMi: false)
        {
            Ifade = "Onayları sistemde ben verdim, ama Volkan Bey her seferinde müdürün haberi olduğunu söyledi. " +
                    "Yeni başlamıştım, sorgulayamadım. Tek kuruş almadım.",
            SorguTutanagi = Sorgu(
                ("Müdürün haberi olup olmadığını neden ona sormadınız?",
                 "Yeni başlamıştım. Volkan Bey şirketin eski çalışanıydı, sözüne güvendim."),
                ("Volkan Er'le sık sık öğle yemeğine çıkıyormuşsunuz.",
                 "Evet, çıkardık. İyi davranıyordu, arkadaşım sandım."),
                ("Onayladığınız işlerin yapıldığını kontrol ettiniz mi?",
                 "Hayır. Depoya inip bakmadım, buna çok pişmanım."))
        };
        var finans = new Supheli("Halil", "Duman", 53,
            "Ödemeleri onaylayan son kişi; denetimden önce arşive girdiği konuşuluyor.", alibiVarMi: false)
        {
            Ifade = "Ödemeler benim önüme gelmeden yapılmış. Arşive o gün başka bir dosya için girdim, " +
                    "klasörlere dokunmadım.",
            SorguTutanagi = Sorgu(
                ("Arşiv kamerası denetimden önceki akşam odaya girdiğinizi gösteriyor.",
                 "Girdim. Başka bir dosyaya bakıyordum, denetimle ilgisi yoktu."),
                ("1,8 milyon liralık ödeme nasıl gözünüzden kaçtı?",
                 "Sekiz aya yayılmış. Bana toplu özet geliyordu, faturalar tek tek önüme gelmiyordu."),
                ("Bazı klasörlerin yeri değişmiş.",
                 "Ben dokunmadım. Benden sonra giren olduysa onu bilemem."))
        };
        fatura.SupheliEkle(tedarikci);
        fatura.SupheliEkle(satinAlma);
        fatura.SupheliEkle(finans);
        fatura.DelilEkle(new Belge(
            "Tedarikçi imzalı orijinal faturalar.", bugun.AddDays(-18), orijinalMi: true, imzaliMi: true), tedarikci);
        fatura.DelilEkle(new Belge(
            "Banka kayıtları; Er Danışmanlık'a giden paranın aynı gün Volkan Er'in kişisel hesabına aktarıldığı görülüyor.",
            bugun.AddDays(-16), orijinalMi: true, imzaliMi: false), tedarikci);
        fatura.DelilEkle(new Belge(
            "Onay e-postalarının çıktısı.", bugun.AddDays(-15), orijinalMi: false, imzaliMi: false), satinAlma);
        fatura.DelilEkle(new TanikIfadesi(
            "Muhasebe çalışanının ifadesi.", bugun.AddDays(-14),
            tanikAdi: "Aslı Yurt",
            ifade: "Gizem'le Volkan Bey öğle yemeklerine sık sık birlikte çıkarlardı. Bir keresinde Gizem'in " +
                   "masasında onun getirdiği hazır onay listesini gördüm.",
            iliski: TanikIliskisi.Arkadas, gorusMesafesiMetre: 5), satinAlma);
        fatura.DelilEkle(new KameraKaydi(
            "Arşiv odası kaydı; denetimden önceki akşam finans müdürü odaya giriyor.", bugun.AddDays(-13),
            GoruntuKalitesi.Dusuk, "Arşiv odası"), finans);
        db.Vakalar.Add(fatura);

        // ---------- 4) Bebek Yalısında Cinayet (açık) ----------
        var cinayet = new Vaka("Bebek Yalısında Cinayet", VakaTuru.Cinayet, bugun.AddDays(-3));
        cinayet.EkipAta(mercek);
        cinayet.OlayAnlatimi =
            "Emekli koleksiyoncu Nevzat Erdem (68), sabah saatlerinde Bebek'teki yalısının çalışma odasında ölü " +
            "bulundu. Otopsiye göre ölüm, gece 23.00 ile 00.30 arasında başa alınan sert bir darbeyle " +
            "gerçekleşti. Cinayet aleti, odadaki bronz at heykeli; heykel halının üzerinde, silinmeye " +
            "çalışılmış halde bulundu. Kasa açık değildi, odadan bir şey alınmamıştı.\n\n" +
            "Nevzat Bey'in tek varisi yeğeni Kaan Erdem; Kaan'ın ağır borçları var ve o akşam yalıya geldiği " +
            "biliniyor. Kişisel asistan Melis Karaca, cinayetten iki hafta önce hazırlanan ve servetin yarısını " +
            "ona bırakan yeni bir vasiyet taslağından haberdar olabilir; taslak henüz imzalanmamıştı.\n\n" +
            "İş ortağı Rıza Tunalı ile Nevzat Bey arasında ortak oldukları müzayede şirketi yüzünden dava " +
            "açılmak üzereydi; Rıza o gece bir restoranda olduğunu söylüyor. Kâhya Sibel Öztürk ise işten " +
            "çıkarılacağını öğrenmişti ve cinayet akşamı patronuyla tartıştığı duyulmuş.\n\n" +
            "Bahçe kapısındaki kameranın saati daha önce de yanlış göstermişti; kayıtlar dikkatle incelenmeli.";

        var yegen = new Supheli("Kaan", "Erdem", 34,
            "Tek varis; kumar ve kredi kartı borçları yüzünden icralık.", alibiVarMi: false)
        {
            Ifade = "Amcamı o akşam ziyaret ettim, borç istemek için, saklamıyorum. Ama saat on gibi çıktım, " +
                    "o sağdı. Heykelde izim varsa normal, o odaya yüz kere girdim.",
            SorguTutanagi = Sorgu(
                ("Bahçe kapısı kamerası sizi 23.10'da yalıya girerken gösteriyor.",
                 "O saatte çoktan çıkmıştım. O kameranın saati bozuk, evdeki herkes bilir."),
                ("Heykeldeki iz silinmeye çalışılmış.",
                 "Heykeli defalarca elime aldım. Silmeye çalışan ben olsam izimi bırakır mıydım?"),
                ("Amcanız istediğiniz borcu verdi mi?",
                 "\"Düşüneceğim\" dedi. Ben de üstelemedim, çıktım."))
        };
        var asistan = new Supheli("Melis", "Karaca", 29,
            "Yeni vasiyet taslağı imzalanırsa servetin yarısı ona kalacaktı.", alibiVarMi: false)
        {
            Ifade = "Vasiyetten haberim yoktu, Nevzat Bey'in bana bunu söylemesi için bir sebep yoktu. O gece " +
                    "evdeydim, yalnızdım. İskeleye hiç gitmedim.",
            SorguTutanagi = Sorgu(
                ("Yeni vasiyet taslağında servetin yarısı size bırakılıyor.",
                 "Bunu siz söyleyene kadar bilmiyordum. Çok şaşırdım."),
                ("Bir balıkçı gece yarısına doğru iskelede, elinde dosya olan bir kadın görmüş.",
                 "Ben değildim. O gece evden çıkmadım, ama bunu kanıtlayamam."),
                ("Çalışma odasına kimler girebiliyordu?",
                 "İşim gereği ben girerdim, Sibel Hanım da girerdi. Evraklarını ise kendisi kaldırırdı."))
        };
        var ortagi = new Supheli("Rıza", "Tunalı", 58,
            "Müzayede şirketi yüzünden Nevzat Bey'le dava aşamasına gelmişlerdi.", alibiVarMi: true)
        {
            Ifade = "Davamız vardı, evet, ama ben işimi mahkemede hallederim. O gece Etiler'de bir restoranda " +
                    "on kişiyle yemekteydim, hesap fişi de bende.",
            SorguTutanagi = Sorgu(
                ("Avukatın ihtarnamesi elinize geçince ne yaptınız?",
                 "Kızdım, ama avukatıma verdim. Cevabını o yazacaktı."),
                ("O gece restorandan hiç ayrıldınız mı?",
                 "Hayır. Gece yarısını geçene kadar on kişiyle aynı masadaydım."),
                ("Nevzat Bey'in ölümü bu anlaşmazlığı nasıl etkiler?",
                 "İşimi kolaylaştırmaz. Şimdi de varisiyle uğraşacağım."))
        };
        var kahya = new Supheli("Sibel", "Öztürk", 47,
            "On iki yıllık işinden çıkarılacağını öğrenmişti.", alibiVarMi: false)
        {
            Ifade = "Tartıştık çünkü on iki yılın sonunda kapı önüne konuyordum. Ama ben saat dokuzda odama " +
                    "çekildim, sabah onu ben buldum. Ellerim titriyordu, polisi ben aradım.",
            SorguTutanagi = Sorgu(
                ("\"Bunu size ödeteceğim\" dediniz mi?",
                 "Dedim. Tazminatımı kastettim, hakkımı mahkemede arayacaktım."),
                ("Gece bir ses duydunuz mu?",
                 "Hayır. Odam alt katta, arka tarafta. Yorgundum, erkenden uyudum."),
                ("Sabah odaya girince nelere dokundunuz?",
                 "Omzuna dokundum, sonra telefona koştum. Başka hiçbir şeye elimi sürmedim."))
        };
        cinayet.SupheliEkle(yegen);
        cinayet.SupheliEkle(asistan);
        cinayet.SupheliEkle(ortagi);
        cinayet.SupheliEkle(kahya);

        cinayet.DelilEkle(new Parmakizi(
            "Bronz heykelin kaidesinde bulunan, silinmeye çalışılmış iz.", bugun.AddDays(-3), netlikYuzdesi: 60), yegen);
        cinayet.DelilEkle(new KameraKaydi(
            "Bahçe kapısı kaydı; yeğen saat 23.10'da yalıya giriyor görünüyor. Kameranın saatinin bir saat " +
            "ileri olduğu biliniyor.", bugun.AddDays(-3), GoruntuKalitesi.Orta, "Yalının bahçe kapısı"), yegen);
        cinayet.DelilEkle(new TanikIfadesi(
            "Balıkçının ifadesi.", bugun.AddDays(-2),
            tanikAdi: "Recep Usta",
            ifade: "Gece yarısına doğru yalının iskelesinden bir kadın aceleyle sahile yürüdü. Uzun boylu, " +
                   "saçları topluydu, elinde bir dosya vardı. Uzaktı, yüzünü göremedim.",
            iliski: TanikIliskisi.Tanimiyor, gorusMesafesiMetre: 50), asistan);
        cinayet.DelilEkle(new Belge(
            "Çalışma odasındaki yeni vasiyet taslağı; servetin yarısı Melis Karaca'ya bırakılıyor, imzasız.",
            bugun.AddDays(-3), orijinalMi: true, imzaliMi: false), asistan);
        cinayet.DelilEkle(new Belge(
            "Nevzat Bey'in avukatından Rıza Tunalı'ya gönderilen ortaklık feshi ihtarnamesi.", bugun.AddDays(-2),
            orijinalMi: true, imzaliMi: true), ortagi);
        cinayet.DelilEkle(new TanikIfadesi(
            "Bahçıvanın ifadesi.", bugun.AddDays(-2),
            tanikAdi: "Hüseyin Kara",
            ifade: "Akşam sekiz gibi Sibel Hanım'la Nevzat Bey'in mutfakta bağırıştığını duydum. Sibel Hanım " +
                   "\"Bunu size ödeteceğim\" dedi, sonra kapıyı çarpıp çıktı.",
            iliski: TanikIliskisi.Arkadas, gorusMesafesiMetre: 10), kahya);
        db.Vakalar.Add(cinayet);

        // ---------- 5) Nişantaşı Kuyumcu Soygunu (kapanacak) ----------
        var soygun = new Vaka("Nişantaşı Kuyumcu Soygunu", VakaTuru.Hirsizlik, bugun.AddDays(-30));
        soygun.EkipAta(kartal);
        soygun.OlayAnlatimi =
            "Nişantaşı'ndaki Sezgin Kuyumculuk'un kasası gece yarısından sonra açılarak yaklaşık 3 kilo altın ve 40 pırlanta " +
            "yüzük çalındı. Kapı ve vitrin zorlanmamıştı; kasa kendi şifresiyle açılmıştı. Dükkânın güvenlik " +
            "kameraları gece 01.12'de kapanmış, alarm ise hiç çalmamıştı.\n\n" +
            "Kasanın şifresini dükkân sahibi Tarık Sezgin, eşi Nalan Sezgin ve tezgâhtar Ozan Kılıç biliyor. " +
            "Kamera ve alarm sistemini iki ay önce kuran güvenlik teknisyeni Gökhan Ural ise sisteme uzaktan " +
            "erişebiliyor. Ozan'ın yüklü bir borcu olduğu, Nalan Hanım'ın ise soygundan kısa süre önce mücevher " +
            "sigortasını artırdığı öğrenildi.\n\n" +
            "Ekip; şifreyi kimin kullandığını, kameraların nasıl kapandığını ve altınların nereye gittiğini bulmalı.";

        var tezgahtar = new Supheli("Ozan", "Kılıç", 24,
            "Kumar yüzünden 250 bin lira borcu var; kasanın şifresini biliyor.", alibiVarMi: true)
        {
            Ifade = "Borcum var, doğru, ama o gece arkadaşımın düğünündeydim, yüz kişi gördü. Akşam dükkânın " +
                    "önünden geçtim, telefonumu almak için uğradım, hepsi bu.",
            SorguTutanagi = Sorgu(
                ("Mahalle bekçisi saat ona doğru kepengi yokladığınızı görmüş.",
                 "Telefonumu içeride unutmuştum, açık mı diye baktım. Kapalıydı, düğüne döndüm."),
                ("250 bin lira borcu nasıl ödeyecektiniz?",
                 "Maaşımdan, taksit taksit. Tarık Bey'den avans da isteyecektim."),
                ("Kasanın şifresini kimseye söylediniz mi?",
                 "Hayır. Ama Gökhan sistemi kurarken yanımızdaydı, tuşlara basarken görmüş olabilir."))
        };
        var teknisyen = new Supheli("Gökhan", "Ural", 38,
            "Kamera ve alarm sistemini kuran kişi; sisteme uzaktan erişebiliyor.", alibiVarMi: false)
        {
            Ifade = "Sistemi ben kurdum, o yüzden kasada izim olması normal. Kameralar sık sık bağlantı " +
                    "kaybeder, o gece de öyle olmuş olmalı. Ben evde uyuyordum.",
            SorguTutanagi = Sorgu(
                ("Aracınız gece 01.05'te dükkânın önünde görünüyor.",
                 "Yanlış görmüşsünüzdür, ben evde uyuyordum. O araçtan İstanbul'da çok var."),
                ("Kameralar sizin kullanıcı hesabınızla kapatılmış.",
                 "Şifremi biri öğrenmiş olabilir. Bu işlerde olur böyle şeyler."),
                ("Kasadaki iziniz taze. Dükkâna en son ne zaman gittiniz?",
                 "İki ay önce, kurulumda. Belki bir kez daha uğramışımdır, hatırlamıyorum."))
        };
        var sahibininEsi = new Supheli("Nalan", "Sezgin", 52,
            "Soygundan bir ay önce mücevher sigortasının bedelini iki katına çıkardı.", alibiVarMi: true)
        {
            Ifade = "Sigortayı fiyatlar arttığı için yükselttik, bunu eşim de biliyordu. O gece evdeydik, " +
                    "telefonla haber verdiklerinde ikimiz de uyuyorduk.",
            SorguTutanagi = Sorgu(
                ("Sigorta bedelini neden iki katına çıkardınız?",
                 "Altın fiyatı arttı. Eski bedel zararımızı karşılamazdı."),
                ("Kasanın şifresini en son ne zaman kullandınız?",
                 "Aylar oldu. Dükkâna pek uğramam, kasayı eşim açar."),
                ("O gece evden çıkan oldu mu?",
                 "Hayır, ikimiz de evdeydik. Haberi telefonla aldık."))
        };
        soygun.SupheliEkle(tezgahtar);
        soygun.SupheliEkle(teknisyen);
        soygun.SupheliEkle(sahibininEsi);
        soygun.DelilEkle(new KameraKaydi(
            "Karşıdaki eczanenin kamerası; teknisyenin aracı 01.05'te dükkânın önünde duruyor.", bugun.AddDays(-29),
            GoruntuKalitesi.Yuksek, "Karşıdaki eczane"), teknisyen);
        soygun.DelilEkle(new Parmakizi(
            "Kasanın tuş takımında bulunan taze iz.", bugun.AddDays(-29), netlikYuzdesi: 80), teknisyen);
        soygun.DelilEkle(new Belge(
            "Güvenlik sisteminin erişim kaydı; kameralar teknisyenin kullanıcı hesabıyla kapatılmış.", bugun.AddDays(-28),
            orijinalMi: true, imzaliMi: false), teknisyen);
        soygun.DelilEkle(new TanikIfadesi(
            "Mahalle bekçisinin ifadesi.", bugun.AddDays(-28),
            tanikAdi: "Kadir Öz",
            ifade: "Saat ona doğru tezgâhtar çocuk dükkânın önündeydi, kepengi yokladı, sonra gitti.",
            iliski: TanikIliskisi.Tanimiyor, gorusMesafesiMetre: 30), tezgahtar);
        soygun.DelilEkle(new Belge(
            "Ozan Kılıç'ın imzaladığı borç senedi.", bugun.AddDays(-27), orijinalMi: true, imzaliMi: true), tezgahtar);
        soygun.DelilEkle(new Belge(
            "Sigorta bedelinin artırıldığını gösteren poliçe fotokopisi.", bugun.AddDays(-27),
            orijinalMi: false, imzaliMi: false), sahibininEsi);
        db.Vakalar.Add(soygun);

        // ---------- 6) Beykoz'da Kaçırılan İş İnsanı (açık) ----------
        var kacirma = new Vaka("Beykoz'da Kaçırılan İş İnsanı", VakaTuru.KayipKisi, bugun.AddDays(-5));
        kacirma.EkipAta(kartal);
        kacirma.OlayAnlatimi =
            "Lojistik şirketi sahibi Haldun Akyol (58), sabah 07.18'de Beykoz'daki evinin önünde " +
            "aracına binerken beyaz bir minibüse zorla bindirildi. Minibüsün plakasının sahte olduğu anlaşıldı. " +
            "Aynı akşam aileye gönderilen mesajda 10 milyon lira fidye istendi ve Haldun Bey'in kalp ilacını " +
            "düzenli almazsa \"fazla dayanamayacağı\" yazıldı. Bu ilacı aile ve evdeki çalışanlar dışında kimse bilmiyor.\n\n" +
            "Haldun Bey'i her sabah şoförü Taner Bilgin götürürdü; ancak Taner o sabah yıllardır ilk kez izin " +
            "almıştı. Oğlu Alp Akyol'un şirket hisselerini satmak istediği ve babasıyla bu yüzden kavgalı olduğu " +
            "biliniyor. Eski ortağı Fehmi Durmaz ise Haldun Bey'e açtığı tazminat davasını geçen ay kaybetti.\n\n" +
            "Haldun Bey'den hâlâ haber yok. Ekip, kaçıranların içeriden bilgi alıp almadığını bulmalı.";
        var sofor = new Supheli("Taner", "Bilgin", 41,
            "O sabah ilk kez izin aldı; kuzeninin galerisi var.", alibiVarMi: false)
        {
            Ifade = "Annem hastaydı, o yüzden izin aldım. Telefonumun şarjı bitmişti, sabah hastanedeydim. " +
                    "Haldun Bey'e on yıldır hizmet ediyorum, ona kötülük edecek son kişi benim.",
            SorguTutanagi = Sorgu(
                ("Minibüs, kuzeninizin galerisinden kiralanmış.",
                 "Bunu sizden öğreniyorum. Kuzenim her gün araç kiralar, bana tek tek anlatmaz."),
                ("Telefonunuz 06.30 ile 09.00 arasında kapalıydı.",
                 "Şarjı bitmişti. Hastanede priz bulunca açtım."),
                ("Annenizin hastanede kaydı var mı?",
                 "Sıra beklerken kendine geldi, kayıt açtırmadan çıktık."))
        };
        var ogul = new Supheli("Alp", "Akyol", 30,
            "Kumar borçları var; babası hisselerini satmasına izin vermiyor.", alibiVarMi: true)
        {
            Ifade = "Babamla kavgalıydık ama o benim babam. O sabah Ankara'daydım, toplantıdaydım. " +
                    "Fidyeyi ödemek için elimden geleni yapıyorum.",
            SorguTutanagi = Sorgu(
                ("Fidye mesajında babanızın kalp ilacı geçiyor. Bunu kimler biliyordu?",
                 "Ailemiz ve evde çalışanlar. Dışarıdan birinin bilmesi mümkün değil."),
                ("Hakkınızda icra takibi var.",
                 "Borcum var, saklamıyorum. Ama kendi babamı kaçırtacak biri değilim."),
                ("Ankara'da olduğunuzu kim doğrular?",
                 "Toplantıdaki herkes. Sabah boyunca onlarla birlikteydim."))
        };
        var eskiOrtak = new Supheli("Fehmi", "Durmaz", 60,
            "Haldun Bey'e açtığı tazminat davasını kaybetti; mahkeme çıkışında onu tehdit etti.", alibiVarMi: false)
        {
            Ifade = "Kızgındım, mahkemede bağırdım, doğru. Ama ben adam kaçıracak biri değilim. O sabah " +
                    "evdeydim, yalnız yaşıyorum.",
            SorguTutanagi = Sorgu(
                ("\"Bunun hesabını sana başka türlü sorarım\" derken ne kastettiniz?",
                 "Kararı üst mahkemeye taşıyacaktım. O anın siniriyle ağzımdan öyle çıktı."),
                ("O sabah evde olduğunuzu gören var mı?",
                 "Hayır. Yalnız yaşıyorum, sabahları da geç kalkarım."),
                ("Haldun Bey'in sabah kaçta evden çıktığını biliyor muydunuz?",
                 "Ortakken bilirdim. Ayrıldığımızdan beri mahkeme dışında görüşmedik."))
        };
        kacirma.SupheliEkle(sofor);
        kacirma.SupheliEkle(ogul);
        kacirma.SupheliEkle(eskiOrtak);
        kacirma.DelilEkle(new KameraKaydi(
            "Komşu villanın kamerası; sahte plakalı minibüs 07.18'de evin önünde duruyor, iki kişi Haldun Bey'i araca itiyor.",
            bugun.AddDays(-5), GoruntuKalitesi.Yuksek, "Komşu villa girişi"), null);
        kacirma.DelilEkle(new Belge(
            "Kiralama sözleşmesi; minibüs olaydan iki gün önce Taner Bilgin'in kuzeninin galerisinden kiralanmış.",
            bugun.AddDays(-4), orijinalMi: true, imzaliMi: true), sofor);
        kacirma.DelilEkle(new Belge(
            "Operatör kaydı; şoförün telefonu 06.30 ile 09.00 arasında kapalı.", bugun.AddDays(-4),
            orijinalMi: true, imzaliMi: false), sofor);
        kacirma.DelilEkle(new Belge(
            "Fidye mesajının çıktısı; Haldun Bey'in kalp ilacından söz ediliyor.", bugun.AddDays(-5),
            orijinalMi: false, imzaliMi: false), ogul);
        kacirma.DelilEkle(new Belge(
            "Alp Akyol hakkında başlatılmış icra takibi.", bugun.AddDays(-3), orijinalMi: true, imzaliMi: true), ogul);
        kacirma.DelilEkle(new TanikIfadesi(
            "Adliye görevlisinin ifadesi.", bugun.AddDays(-3),
            tanikAdi: "Sevim Oral",
            ifade: "Duruşmadan çıkarken Fehmi Bey, Haldun Bey'in yakasına yapıştı ve \"Bunun hesabını " +
                   "sana başka türlü sorarım\" dedi. Araya girip ayırdık.",
            iliski: TanikIliskisi.Tanimiyor, gorusMesafesiMetre: 3), eskiOrtak);
        db.Vakalar.Add(kacirma);

        // ---------- 7) Ataşehir Şubesinde Zimmet (açık) ----------
        var zimmet = new Vaka("Ataşehir Şubesinde Zimmet", VakaTuru.Dolandiricilik, bugun.AddDays(-8));
        zimmet.EkipAta(anahtar);
        zimmet.OlayAnlatimi =
            "Kuzey Bankası Ataşehir Şubesi'nde, emekli müşterilerin hesaplarından on dört ay boyunca küçük " +
            "tutarlarla toplam 4,2 milyon lira çekildiği ortaya çıktı. Para, şubede açılmış üç sahte hesaba " +
            "aktarılıp oradan nakit olarak alınmış. Durumu, hesabında açık gören 81 yaşındaki bir müşterinin " +
            "kızı fark etti.\n\n" +
            "İşlemlerin çoğu gişe yetkilisi Merve Duru'nun kullanıcı adıyla yapılmış. Merve, şifresini işler " +
            "yoğunken operasyon yetkilisi Serhat Oral'la paylaştığını söylüyor. Şube müdürü Hakan Sevinç " +
            "işlemleri onaylayan son kişi; bilgi işlem sorumlusu Cansu Bilen ise sistem kayıtlarına erişebiliyor.\n\n" +
            "Ekip, parayı kimin çektiğini ve izleri kimin örttüğünü bulmalı.";
        var gise = new Supheli("Merve", "Duru", 27,
            "İşlemlerin çoğu onun kullanıcı adıyla yapılmış.", alibiVarMi: false)
        {
            Ifade = "Şifremi Serhat'la paylaştım, büyük hataydı. Ama ben tek kuruş almadım. İşlemlerin bir " +
                    "kısmı ben izindeyken yapılmış, bunu kayıtlarda görebilirsiniz.",
            SorguTutanagi = Sorgu(
                ("Çekimlerin 212'si sizin kullanıcı adınızla yapılmış.",
                 "Kullanıcı adı benim, ama o işlemlerin hepsini ben yapmadım."),
                ("Şifrenizi Serhat Oral'dan başka bilen var mıydı?",
                 "Benim söylediğim kimse yok. Ama bir kâğıda yazmıştım, masamda gören olmuş olabilir."),
                ("İzinden dönünce olağandışı bir şey fark ettiniz mi?",
                 "Bilgisayarım açık bırakılmıştı. Serhat'a sordum, \"Acil bir iş vardı\" dedi."))
        };
        var operasyon = new Supheli("Serhat", "Oral", 35,
            "Merve'nin şifresini biliyor; son bir yılda pahalı bir araba aldı.", alibiVarMi: false)
        {
            Ifade = "Merve'nin şifresini bir iki kez kullandım, o kadar. Arabayı babamın mirasıyla aldım. " +
                    "Hesapları açan ben değilim.",
            SorguTutanagi = Sorgu(
                ("Merve izindeyken onun bilgisayarında çalışırken görülüyorsunuz.",
                 "Bekleyen bir müşteri vardı, işini bitirdim. Bir iki kereyi geçmez."),
                ("2,1 milyon liralık aracı peşin almışsınız.",
                 "Babamdan miras kaldı dedim. Elimde bunu gösteren bir belge yok."),
                ("Üç sahte hesabı kim açmış olabilir?",
                 "Bilmiyorum. Şubede hesap açabilen tek kişi ben değilim."))
        };
        var subeMuduru = new Supheli("Hakan", "Sevinç", 48,
            "İşlemleri onaylayan son kişi; şube hedeflerini tutturmak için baskı altında.", alibiVarMi: false)
        {
            Ifade = "Günde yüzlerce işlem onaylıyorum, küçük tutarlara tek tek bakmak mümkün değil. " +
                    "Benim imzam her işlemde var ama bu benim yaptığım anlamına gelmez.",
            SorguTutanagi = Sorgu(
                ("Müşterinin kızına neden kimseye söylememesini istediniz?",
                 "Panik çıkmasın istedim. Önce şubede araştırıp sonra bildirecektim."),
                ("Neden iki hafta beklediniz?",
                 "Kayıtların incelenmesini bekliyordum. Geç kaldığımı kabul ediyorum."),
                ("On dört ay boyunca hiçbir şey dikkatinizi çekmedi mi?",
                 "Tutarlar küçüktü. Onay ekranında yüzlerce satırın arasında kayboluyor."))
        };
        var bilgiIslem = new Supheli("Cansu", "Bilen", 31,
            "Sistem kayıtlarına erişebiliyor; bazı kayıtların silindiği görüldü.", alibiVarMi: false)
        {
            Ifade = "Kayıtlar otomatik temizlikte silinmiş olabilir, bunu raporladım. Benim müşteri " +
                    "hesaplarına erişimim yok.",
            SorguTutanagi = Sorgu(
                ("Sahte hesapların açılış kayıtları yönetici hesabıyla silinmiş.",
                 "Otomatik temizlik de o hesapla çalışır. Elle silindiği kesin mi?"),
                ("Temizlik neden yalnızca bu üç hesabın kaydını silmiş?",
                 "Buna cevabım yok. Bana da tuhaf geldi."),
                ("Silinen kayıtları kime bildirdiniz?",
                 "Müdür beye yazdım. Bir yanıt almadım."))
        };
        zimmet.SupheliEkle(gise);
        zimmet.SupheliEkle(operasyon);
        zimmet.SupheliEkle(subeMuduru);
        zimmet.SupheliEkle(bilgiIslem);
        zimmet.DelilEkle(new Belge(
            "İşlem kayıtları; çekimlerin 212'si Merve Duru'nun kullanıcı adıyla yapılmış.", bugun.AddDays(-7),
            orijinalMi: true, imzaliMi: false), gise);
        zimmet.DelilEkle(new Belge(
            "İzin çizelgesi; çekimlerin 38'i Merve Duru izindeyken yapılmış.", bugun.AddDays(-6),
            orijinalMi: true, imzaliMi: true), null);
        zimmet.DelilEkle(new Belge(
            "Araç satış sözleşmesi; Serhat Oral 2,1 milyon liralık aracı peşin ödemiş.", bugun.AddDays(-6),
            orijinalMi: false, imzaliMi: true), operasyon);
        zimmet.DelilEkle(new KameraKaydi(
            "Gişe kamerası; Serhat Oral, Merve'nin izinli olduğu bir günde onun bilgisayarında çalışıyor.",
            bugun.AddDays(-5), GoruntuKalitesi.Orta, "Şube gişe alanı"), operasyon);
        zimmet.DelilEkle(new Belge(
            "Sistem raporu; üç sahte hesabın açılış kayıtları bilgi işlemin yönetici hesabıyla silinmiş.",
            bugun.AddDays(-4), orijinalMi: true, imzaliMi: true), bilgiIslem);
        zimmet.DelilEkle(new TanikIfadesi(
            "Emekli müşterinin kızının ifadesi.", bugun.AddDays(-7),
            tanikAdi: "Figen Aral",
            ifade: "Annemin hesabındaki eksikliği sorduğumda müdür bey \"Sistem hatası, düzeltiriz\" dedi ve " +
                   "kimseye söylememizi istedi. İki hafta bekletti.",
            iliski: TanikIliskisi.Tanimiyor, gorusMesafesiMetre: 1), subeMuduru);
        db.Vakalar.Add(zimmet);

        // Şüpheliler veritabanına yazılmadan suçlu seçilemez (Vaka ↔ Şüpheli döngüsü).
        db.SaveChanges();

        fatura.Kapat(tedarikci, "Faturaların sahte olduğu banka kayıtlarıyla doğrulandı.", bugun.AddDays(-12).AddHours(16));
        soygun.Kapat(teknisyen, "Çalınan altınların bir kısmı teknisyenin kiraladığı depoda bulundu.", bugun.AddDays(-22).AddHours(11));
        db.SaveChanges();
    }

    /// <summary>Soru ve yanıtları tutanak metnine çevirir.</summary>
    private static string Sorgu(params (string Soru, string Yanit)[] konusma) =>
        string.Join("\n\n", konusma.Select(k => $"Soru: {k.Soru}\nYanıt: {k.Yanit}"));

    private static Ekip EkipKur(string ad, params Dedektif[] kadro)
    {
        var ekip = new Ekip(ad);
        ekip.KadroyuBelirle(kadro);
        return ekip;
    }
}
