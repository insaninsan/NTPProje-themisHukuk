using Themis.Core.Arayuzler;
using Themis.Core.Davalar;
using Themis.Core.Hatalar;
using Themis.Core.Varliklar;

namespace Themis.Core.Servisler;

public class DurusmaServisi(IDepo<Durusma> durusmalar, IDavaDeposu davalar)
{
    public Task SilAsync(int id) => durusmalar.SilAsync(id);

    public async Task KaydetAsync(Durusma durusma)
    {
        var tumu = await davalar.ListeleAsync();
        var dava = tumu.FirstOrDefault(d => d.Id == durusma.DavaId)
            ?? throw new DogrulamaHatasi("Duruşma için bir dava seçmelisiniz.");
        if (!dava.AcikMi) throw new IsKuraliHatasi("Kapanmış davaya duruşma eklenemez.");

        CakismaKontrolu(durusma, dava.AvukatId, tumu);

        if (durusma.Id == 0) await durusmalar.EkleAsync(durusma);
        else await durusmalar.GuncelleAsync(durusma);
    }

    /// <summary>Avukatın aynı saatte başka duruşması varsa hata fırlatır.</summary>
    public static void CakismaKontrolu(Durusma durusma, int avukatId, IEnumerable<Dava> davalar)
    {
        foreach (var dava in davalar.Where(d => d.AvukatId == avukatId))
        {
            var cakisan = dava.Durusmalar.FirstOrDefault(d => d.Id != durusma.Id && d.CakisiyorMu(durusma));
            if (cakisan is not null)
                throw new DurusmaCakismasiHatasi(
                    $"{dava.Avukat?.AdSoyad ?? "Avukat"} {cakisan.Baslangic:dd.MM.yyyy HH:mm}-{cakisan.Bitis:HH:mm} arasında " +
                    $"“{dava.Baslik}” duruşmasında. Başka bir saat seçin.");
        }
    }
}
