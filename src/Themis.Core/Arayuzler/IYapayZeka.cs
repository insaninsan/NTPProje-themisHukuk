using Themis.Core.Davalar;

namespace Themis.Core.Arayuzler;

public record TurTahmini(DavaTuru Tur, float Guven);

/// <summary>Olay metninden dava türünü tahmin eder.</summary>
public interface IDavaSiniflandirici
{
    /// <summary>En olası türden başlayarak sıralı tahminler.</summary>
    IReadOnlyList<TurTahmini> TahminEt(string olayMetni);
}

public record AsistanCevabi(string Metin, string Kaynak, string? Uyari = null);

/// <summary>Dava özetleyen ve soru cevaplayan asistan. Yerel ve bulut sürümleri vardır.</summary>
public interface IAsistan
{
    string Ad { get; }
    Task<AsistanCevabi> OzetleAsync(Dava dava, CancellationToken iptal = default);
    Task<AsistanCevabi> CevaplaAsync(string soru, IReadOnlyList<Dava> davalar, CancellationToken iptal = default);
}
