using DedektifBurosu.Entities.Exceptions;
using DedektifBurosu.Entities.Kisiler;
using Microsoft.EntityFrameworkCore;

namespace DedektifBurosu.DataAccess.Repositories;

/// <summary>Dedektifleri vakalarıyla birlikte yükler (açık vaka sayısı ve rapor için).</summary>
public class DedektifRepository : Repository<Dedektif>
{
    public DedektifRepository(DedektifBurosuDbContext context) : base(context) { }

    public override Dedektif? IdIleGetir(int id) =>
        Set.Include(d => d.Vakalar).FirstOrDefault(d => d.Id == id);

    public override List<Dedektif> HepsiniGetir() =>
        Set.Include(d => d.Vakalar).OrderBy(d => d.Ad).ThenBy(d => d.Soyad).ToList();

    /// <summary>Üzerine vaka atanmış dedektif silinemez; önce vakaları başka dedektife atanmalıdır.</summary>
    public override void Sil(Dedektif dedektif)
    {
        bool vakasiVar = Context.Vakalar.Any(v => v.DedektifId == dedektif.Id);
        if (vakasiVar)
            throw new GecersizIslemException(
                $"{dedektif.TamAd} adlı dedektife atanmış vakalar var; önce vakaları başka bir dedektife atayın.");

        base.Sil(dedektif);
    }
}
