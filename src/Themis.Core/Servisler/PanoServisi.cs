using Themis.Core.Arayuzler;
using Themis.Core.Davalar;
using Themis.Core.Varliklar;

namespace Themis.Core.Servisler;

public record OncelikliDava(Dava Dava, int Puan, IReadOnlyList<OncelikNedeni> Nedenler);
public record AylikFinans(string Ay, decimal Tahsilat, decimal Masraf);
public record TurDagilimi(string Tur, int Adet);

public record PanoOzeti(
    int AcikDava, int HaftalikDurusma, int GecikenGorev, decimal ToplamAlacak,
    IReadOnlyList<OncelikliDava> Oncelikliler,
    IReadOnlyList<Durusma> YaklasanDurusmalar,
    IReadOnlyList<AylikFinans> Finans,
    IReadOnlyList<TurDagilimi> Dagilim);

public class PanoServisi(IDavaDeposu depo)
{
    public async Task<PanoOzeti> OzetAsync(DateTime simdi) => Hesapla(await depo.ListeleAsync(), simdi);

    public static PanoOzeti Hesapla(IReadOnlyList<Dava> davalar, DateTime simdi)
    {
        var acik = davalar.Where(d => d.AcikMi).ToList();
        var gelecek = acik.SelectMany(d => d.Durusmalar).Where(d => d.Baslangic >= simdi).OrderBy(d => d.Baslangic).ToList();
        var hareketler = davalar.SelectMany(d => d.Hareketler).ToList();
        var ilkAy = new DateTime(simdi.Year, simdi.Month, 1).AddMonths(-5);

        var finans = Enumerable.Range(0, 6).Select(ilkAy.AddMonths).Select(ay =>
        {
            var buAy = hareketler.Where(h => h.Tarih.Year == ay.Year && h.Tarih.Month == ay.Month).ToList();
            return new AylikFinans(ay.ToString("MMM"), buAy.OfType<Tahsilat>().Sum(h => h.Tutar), buAy.OfType<Masraf>().Sum(h => h.Tutar));
        }).ToList();

        return new PanoOzeti(
            acik.Count,
            gelecek.Count(d => d.Baslangic < simdi.Date.AddDays(7)),
            acik.SelectMany(d => d.Gorevler).Count(g => g.GeciktiMi(simdi)),
            davalar.Where(d => d.KalanBorc > 0).Sum(d => d.KalanBorc),
            Siralama(acik, simdi).Take(5).ToList(),
            gelecek.Take(5).ToList(),
            finans,
            acik.GroupBy(d => d.TurAdi).Select(g => new TurDagilimi(g.Key, g.Count())).OrderByDescending(g => g.Adet).ToList());
    }

    public static IEnumerable<OncelikliDava> Siralama(IEnumerable<Dava> davalar, DateTime simdi) =>
        davalar.Select(d => new OncelikliDava(d, d.OncelikPuani(simdi), d.OncelikNedenleri(simdi)))
               .Where(o => o.Puan > 0)
               .OrderByDescending(o => o.Puan);
}
