using System.Text.RegularExpressions;
using Themis.Core.Davalar;

namespace Themis.YapayZeka;

/// <summary>
/// Metin buluta gitmeden önce kayıtlı müvekkil ve avukat adlarını, telefonları, e-postaları ve
/// 11 haneli kimlik numaralarını takma adlarla değiştirir; cevap gelince adları geri koyar.
/// Serbest metne yazılmış üçüncü kişi adlarını tanımaz.
/// </summary>
public partial class Maskeleyici
{
    private readonly List<(string Gercek, string Takma)> _eslesmeler;

    public Maskeleyici(IEnumerable<Dava> davalar)
    {
        var liste = davalar.ToList();
        var muvekkiller = liste.Select(d => d.Muvekkil?.AdSoyad).OfType<string>().Distinct().Select((ad, i) => (ad, $"[MUVEKKIL-{i + 1}]"));
        var avukatlar = liste.Select(d => d.Avukat?.AdSoyad).OfType<string>().Distinct().Select((ad, i) => (ad, $"[AVUKAT-{i + 1}]"));
        // Uzun adlar önce değişir ki kısa ad uzun adın içini bozmasın.
        _eslesmeler = muvekkiller.Concat(avukatlar).OrderByDescending(e => e.ad.Length).ToList();
    }

    public string Maskele(string metin)
    {
        foreach (var (gercek, takma) in _eslesmeler)
            metin = metin.Replace(gercek, takma, StringComparison.CurrentCultureIgnoreCase);
        metin = Eposta().Replace(metin, "[EPOSTA]");
        metin = Telefon().Replace(metin, "[TELEFON]");
        return KimlikNo().Replace(metin, "[KIMLIK-NO]");
    }

    public string GeriKoy(string metin)
    {
        foreach (var (gercek, takma) in _eslesmeler) metin = metin.Replace(takma, gercek);
        return metin;
    }

    [GeneratedRegex(@"[\w.+-]+@[\w-]+(\.[\w-]+)+")] private static partial Regex Eposta();
    [GeneratedRegex(@"(?<!\d)(\+90\s?|0)5\d{2}[\s-]?\d{3}[\s-]?\d{2}[\s-]?\d{2}(?!\d)")] private static partial Regex Telefon();
    [GeneratedRegex(@"(?<!\d)[1-9]\d{10}(?!\d)")] private static partial Regex KimlikNo();
}
