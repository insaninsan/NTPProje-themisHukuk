using Themis.Core.Hatalar;

namespace Themis.Core.Varliklar;

/// <summary>Veritabanında saklanan bütün sınıfların atası.</summary>
public abstract class Varlik
{
    public int Id { get; set; }

    /// <summary>Boş metinleri reddeder, dolu metinlerin kenar boşluklarını temizler.</summary>
    protected static string Zorunlu(string? deger, string alanAdi) =>
        string.IsNullOrWhiteSpace(deger)
            ? throw new DogrulamaHatasi($"{alanAdi} boş bırakılamaz.")
            : deger.Trim();

    protected static decimal NegatifOlamaz(decimal deger, string alanAdi) =>
        deger < 0 ? throw new DogrulamaHatasi($"{alanAdi} negatif olamaz.") : deger;
}
