using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Exceptions;
using DedektifBurosu.Entities.Kisiler;
using Microsoft.EntityFrameworkCore;

namespace DedektifBurosu.DataAccess.Repositories;

/// <summary>Dedektifleri ekibi ve vakalarıyla birlikte yükler (açık vaka sayısı ve rapor için).</summary>
public class DedektifRepository : Repository<Dedektif>
{
    public DedektifRepository(DedektifBurosuDbContext context) : base(context) { }

    public override Dedektif? IdIleGetir(int id) =>
        Set.Include(d => d.Ekip).Include(d => d.Vakalar).FirstOrDefault(d => d.Id == id);

    public override List<Dedektif> HepsiniGetir() =>
        Set.Include(d => d.Ekip).Include(d => d.Vakalar).OrderBy(d => d.Ad).ThenBy(d => d.Soyad).ToList();

    /// <summary>
    /// Vakası olan dedektif silinemez. Açık vakalar devredilebilir;
    /// kapalı vakalar değiştirilemediği için onları çözen dedektifin kaydı korunur.
    /// </summary>
    public override void Sil(Dedektif dedektif)
    {
        var vakalari = Context.Vakalar.Where(v => v.DedektifId == dedektif.Id);

        if (vakalari.Any(v => v.Durum == VakaDurumu.Kapali))
            throw new GecersizIslemException(
                $"{dedektif.TamAd} silinemez: kapanmış vaka dosyalarında sorumlu dedektif olarak kayıtlı.");

        if (vakalari.Any())
            throw new GecersizIslemException(
                $"{dedektif.TamAd} adlı dedektife atanmış açık vakalar var; önce vakaları devredin.");

        base.Sil(dedektif);
    }
}
