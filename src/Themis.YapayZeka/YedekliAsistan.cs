using Themis.Core.Arayuzler;
using Themis.Core.Davalar;

namespace Themis.YapayZeka;

/// <summary>
/// Birincil asistan hata verirse yedeğe geçer (Decorator deseni). İnternet kesilse de
/// uygulama cevap vermeye devam eder ve kullanıcıya kaynağın değiştiğini söyler.
/// </summary>
public class YedekliAsistan(IAsistan birincil, IAsistan yedek, Action<Exception>? hataBildir = null) : IAsistan
{
    public string Ad => birincil.Ad;

    public Task<AsistanCevabi> OzetleAsync(Dava dava, CancellationToken iptal = default) =>
        DeneAsync(a => a.OzetleAsync(dava, iptal), iptal);

    public Task<AsistanCevabi> CevaplaAsync(string soru, IReadOnlyList<Dava> davalar, CancellationToken iptal = default) =>
        DeneAsync(a => a.CevaplaAsync(soru, davalar, iptal), iptal);

    private async Task<AsistanCevabi> DeneAsync(Func<IAsistan, Task<AsistanCevabi>> islem, CancellationToken iptal)
    {
        try
        {
            return await islem(birincil);
        }
        catch (Exception hata) when (!iptal.IsCancellationRequested)
        {
            hataBildir?.Invoke(hata);
            var cevap = await islem(yedek);
            return cevap with { Uyari = $"{birincil.Ad} şu an kullanılamıyor, cevabı {yedek.Ad.ToLowerInvariant()} verdi." };
        }
    }
}
