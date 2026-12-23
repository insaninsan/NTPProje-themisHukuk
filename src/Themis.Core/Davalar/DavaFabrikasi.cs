namespace Themis.Core.Davalar;

/// <summary>Seçilen türe göre doğru alt sınıfı üretir (Factory deseni).</summary>
public static class DavaFabrikasi
{
    private static readonly Dictionary<DavaTuru, Func<Dava>> Ureticiler = new()
    {
        [DavaTuru.Ceza] = () => new CezaDavasi(),
        [DavaTuru.Is] = () => new IsDavasi(),
        [DavaTuru.Aile] = () => new AileDavasi(),
        [DavaTuru.Icra] = () => new IcraDosyasi(),
    };

    public static IReadOnlyDictionary<DavaTuru, string> TurAdlari { get; } =
        Ureticiler.ToDictionary(u => u.Key, u => u.Value().TurAdi);

    public static Dava Olustur(DavaTuru tur) => Ureticiler[tur]();
}
