using DedektifBurosu.Entities.Exceptions;
using DedektifBurosu.Entities.Kisiler;
using Microsoft.EntityFrameworkCore;

namespace DedektifBurosu.DataAccess.Repositories;

/// <summary>Ekipleri üyeleri ve vakalarıyla birlikte yükler.</summary>
public class EkipRepository : Repository<Ekip>
{
    public EkipRepository(DedektifBurosuDbContext context) : base(context) { }

    private IQueryable<Ekip> Tumuyle() => Set
        .Include(e => e.Uyeler)
        .Include(e => e.Vakalar).ThenInclude(v => v.Dedektif)
        .AsSplitQuery();

    public override Ekip? IdIleGetir(int id) => Tumuyle().FirstOrDefault(e => e.Id == id);

    public override List<Ekip> HepsiniGetir() => Tumuyle().OrderBy(e => e.Ad).ToList();

    /// <summary>Vakası olan ekip silinemez; silinen ekibin üyeleri büroda ekipsiz kalır.</summary>
    public override void Sil(Ekip ekip)
    {
        if (ekip.Vakalar.Any(v => !v.AcikMi))
            throw new GecersizIslemException($"{ekip.Ad} ekibi silinemez: kapanmış vaka dosyalarında kayıtlı.");
        if (ekip.Vakalar.Count > 0)
            throw new GecersizIslemException($"{ekip.Ad} ekibi silinemez: açık vakaları var; önce vakaları başka bir ekibe verin.");

        base.Sil(ekip);
    }
}
