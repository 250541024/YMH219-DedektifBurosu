namespace DedektifBurosu.Business;

/// <summary>Büronun anlık sayıları. Açık ve çözülen sayıları yalnızca büro (gerçek) vakalarını sayar.</summary>
public record BuroOzeti(int AcikVaka, int CozulenVaka, int EgitimVaka, int Dedektif, int Ekip);
