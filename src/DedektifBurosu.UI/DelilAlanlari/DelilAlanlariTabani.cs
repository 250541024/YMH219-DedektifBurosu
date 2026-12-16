using System.ComponentModel;
using DedektifBurosu.Entities.Deliller;
using DevExpress.Utils;
using DevExpress.XtraEditors;

namespace DedektifBurosu.UI.DelilAlanlari;

/// <summary>
/// Delil formunun türe göre değişen bölümünün soyut temel sınıfı. Her delil türü kendi
/// kutularını ekler ve kendi nesnesini oluşturur; form türü bilmeden çalışır (çok biçimlilik).
/// </summary>
[DesignerCategory("Code")]
public abstract class DelilAlanlariTabani : XtraUserControl
{
    private const int SatirAraligi = 50;
    private readonly Dictionary<string, BaseEdit> _alanlar = new();

    /// <summary>Doğrulama hatasındaki alan adları ve karşılık gelen kutular.</summary>
    public IReadOnlyDictionary<string, BaseEdit> Alanlar => _alanlar;

    protected DelilAlanlariTabani()
    {
        // Yazı tipine göre ölçekleme, bütün satırlar eklendikten sonra (form ResumeLayout çağırınca) yapılır.
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 16F);
        AutoScaleMode = AutoScaleMode.Font;
        Size = new Size(480, 0);
    }

    /// <summary>Kutulardaki bilgilerle yeni delil nesnesi oluşturur.</summary>
    public abstract Delil Olustur(string aciklama, DateTime bulunmaTarihi);

    /// <summary>Var olan delilin bilgilerini kutulara yazar.</summary>
    public abstract void Yukle(Delil delil);

    /// <summary>Kutulardaki bilgileri var olan delile yazar.</summary>
    public abstract void Uygula(Delil delil);

    /// <summary>Etiketiyle birlikte yeni bir satır ekler; alan adı hata eşlemesinde de kullanılır.</summary>
    protected T SatirEkle<T>(string alanAdi, T kutu, int yukseklik = 34) where T : BaseEdit
    {
        int ust = Height;
        Controls.Add(new LabelControl { Text = alanAdi, Location = new Point(24, ust + 8) });
        kutu.SetBounds(150, ust, 290, yukseklik);
        kutu.TabIndex = _alanlar.Count;
        Controls.Add(kutu);
        _alanlar[alanAdi] = kutu;
        Height = ust + yukseklik + SatirAraligi - 34;
        return kutu;
    }

    /// <param name="gorunum">Sayının birimiyle gösterimi, ör. "0 m".</param>
    protected static SpinEdit SayiKutusu(decimal enFazla, decimal deger, string gorunum)
    {
        var kutu = new SpinEdit();
        kutu.Properties.IsFloatValue = false;
        kutu.Properties.MaskSettings.Set("mask", "N00");
        kutu.Properties.UseMaskAsDisplayFormat = false;
        kutu.Properties.DisplayFormat.FormatType = FormatType.Numeric;
        kutu.Properties.DisplayFormat.FormatString = gorunum;
        kutu.Properties.MaxValue = enFazla;
        kutu.Value = deger;
        return kutu;
    }
}
