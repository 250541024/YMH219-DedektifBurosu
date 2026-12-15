using DedektifBurosu.Entities.Exceptions;
using DevExpress.XtraEditors;

namespace DedektifBurosu.UI.Yardimcilar;

/// <summary>Hataların kullanıcıya tek bir biçimde gösterilmesini sağlar.</summary>
public static class Mesaj
{
    /// <summary>
    /// İş kuralı hataları (BuroException) uyarı olarak, beklenmeyen hatalar
    /// teknik ayrıntısıyla birlikte hata olarak gösterilir.
    /// </summary>
    public static void HataGoster(Exception hata)
    {
        if (hata is BuroException)
        {
            XtraMessageBox.Show(hata.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // EF Core asıl nedeni iç hatada saklar (ör. "database is locked").
        XtraMessageBox.Show(
            $"Beklenmeyen bir hata oluştu.\n\nAyrıntı: {hata.GetBaseException().Message}",
            "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public static void BilgiGoster(string metin) =>
        XtraMessageBox.Show(metin, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

    /// <summary>Silme gibi geri alınamayan işlemlerden önce onay ister; varsayılan cevap Hayır'dır.</summary>
    public static bool OnayAl(string soru) =>
        XtraMessageBox.Show(soru, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    /// <summary>İşlemi çalıştırır; hata olursa uygulama kapanmaz, kullanıcıya mesaj gösterilir.</summary>
    public static void Calistir(Action islem)
    {
        try
        {
            islem();
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }
    }
}
