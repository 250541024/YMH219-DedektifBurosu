using System.IO;

namespace DedektifBurosu.UI.Yardimcilar;

/// <summary>Karanlık mod seçimini kullanıcının klasöründe saklar; program sonraki açılışta aynı modla başlar.</summary>
public static class TemaTercihi
{
    private static readonly string Dosya = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YMH219-DedektifBurosu", "tema.txt");

    public static bool KaranlikMi() => File.Exists(Dosya) && File.ReadAllText(Dosya).Trim() == "karanlik";

    public static void Kaydet(bool karanlik)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Dosya)!);
        File.WriteAllText(Dosya, karanlik ? "karanlik" : "acik");
    }
}
