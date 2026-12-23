using Themis.Core.Arayuzler;
using Themis.Core.Hatalar;
using Themis.Core.Varliklar;

namespace Themis.Core.Servisler;

/// <summary>Müvekkil ve avukat için aynı kuralları işleten generic servis.</summary>
public class KisiServisi<T>(IDepo<T> depo, IDavaDeposu davalar) where T : Kisi
{
    public Task<List<T>> ListeleAsync() => depo.ListeleAsync();

    public Task KaydetAsync(T kisi) => kisi.Id == 0 ? depo.EkleAsync(kisi) : depo.GuncelleAsync(kisi);

    public async Task SilAsync(T kisi)
    {
        var sayi = (await davalar.ListeleAsync())
            .Count(d => kisi is Avukat ? d.AvukatId == kisi.Id : d.MuvekkilId == kisi.Id);
        if (sayi > 0)
            throw new IsKuraliHatasi($"{kisi.AdSoyad} {sayi} davaya bağlı olduğu için silinemez.");
        await depo.SilAsync(kisi.Id);
    }
}
