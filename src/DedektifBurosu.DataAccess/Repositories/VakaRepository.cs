using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Vakalar;
using Microsoft.EntityFrameworkCore;

namespace DedektifBurosu.DataAccess.Repositories;

/// <summary>
/// Vakaya özel sorgular. Vaka; ekibi, dedektifi, şüphelileri ve delilleriyle birlikte
/// yüklenir ki şüphe yüzdesi ve rapor tek seferde hesaplanabilsin.
/// </summary>
public class VakaRepository : Repository<Vaka>
{
    public VakaRepository(DedektifBurosuDbContext context) : base(context) { }

    private IQueryable<Vaka> Tumuyle() => Set
        .Include(v => v.Ekip)
        .Include(v => v.Dedektif)
        .Include(v => v.SucluSupheli)
        .Include(v => v.Supheliler)
        .Include(v => v.Deliller).ThenInclude(d => d.Supheli)
        .AsSplitQuery();

    public override Vaka? IdIleGetir(int id) => Tumuyle().FirstOrDefault(v => v.Id == id);

    public override List<Vaka> HepsiniGetir() => Tumuyle().OrderByDescending(v => v.AcilisTarihi).ToList();

    /// <summary>
    /// Vakayı şüphelileri ve delilleriyle birlikte siler. Kapalı vakada vaka suçluyu,
    /// suçlu da vakayı gösterdiği için önce suçlu bağlantısı boşaltılıp kaydedilir.
    /// </summary>
    public override void Sil(Vaka vaka)
    {
        if (vaka.SucluSupheliId is not null)
        {
            var kayit = Context.Entry(vaka);
            kayit.Reference(v => v.SucluSupheli).CurrentValue = null;
            kayit.Property(v => v.SucluSupheliId).CurrentValue = null;
            Context.SaveChanges();
        }

        base.Sil(vaka);
    }

    public List<Vaka> DurumaGoreGetir(VakaDurumu durum) =>
        Tumuyle().Where(v => v.Durum == durum).OrderByDescending(v => v.AcilisTarihi).ToList();
}
