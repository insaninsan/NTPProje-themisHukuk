using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Themis.Core.Arayuzler;
using Themis.Core.Davalar;
using Themis.Core.Servisler;

namespace Themis.YapayZeka;

/// <summary>
/// İnternetsiz çalışan asistan. Özetleme için metindeki en bilgilendirici cümleleri seçer,
/// sorularda anahtar kelimelerden niyeti bulup cevabı veritabanındaki gerçek kayıtlardan kurar.
/// </summary>
public partial class YerelAsistan(Func<DateTime>? saat = null) : IAsistan
{
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");
    private readonly Func<DateTime> _saat = saat ?? (() => DateTime.Now);

    public string Ad => "Yerel asistan";

    public Task<AsistanCevabi> OzetleAsync(Dava dava, CancellationToken iptal = default)
    {
        var simdi = _saat();
        var metin = new StringBuilder();
        foreach (var cumle in OnemliCumleler(dava, 4)) metin.AppendLine($"• {cumle}");

        if (dava.SonrakiDurusma(simdi) is { } d)
            metin.AppendLine($"• Sıradaki duruşma {d.Baslangic.ToString("d MMMM dddd HH:mm", Tr)}, {d.Salon}.");
        var acikGorev = dava.Gorevler.Where(g => !g.Tamamlandi).MinBy(g => g.SonTarih);
        if (acikGorev is not null)
            metin.AppendLine($"• İlk yapılacak iş: {acikGorev.Baslik} ({acikGorev.SonTarih.ToString("d MMMM", Tr)}).");

        return Cevap(metin.Length > 0 ? metin.ToString().TrimEnd() : "Özetlenecek açıklama veya not yok.");
    }

    public Task<AsistanCevabi> CevaplaAsync(string soru, IReadOnlyList<Dava> davalar, CancellationToken iptal = default)
    {
        var s = soru.ToLower(Tr);
        var simdi = _saat();
        var acik = davalar.Where(d => d.AcikMi).ToList();

        // Soruda bir müvekkilin adı ya da dosya numarası geçiyorsa önce o davalar anlatılır.
        var eslesen = davalar.Where(d =>
            s.Contains(d.DosyaNo.ToLower(Tr)) ||
            (d.Muvekkil is { } m && Kelimeler(m.AdSoyad).Any(ad => ad.Length > 2 && Kelimeler(s).Any(k => k.StartsWith(ad))))).ToList();
        if (eslesen.Count > 0) return Cevap(string.Join("\n\n", eslesen.Select(d => DavaSatiri(d, simdi))));

        if (GecenVar(s, "duruşma", "takvim")) return Cevap(Durusmalar(acik, s, simdi));
        if (GecenVar(s, "borç", "borc", "alacak", "ödeme", "tahsil")) return Cevap(Alacaklar(davalar));
        if (GecenVar(s, "görev", "gecik", "yapılacak")) return Cevap(Gorevler(acik, simdi));
        if (GecenVar(s, "acil", "öncelik", "önemli", "önce", "bugün")) return Cevap(Oncelikler(acik, simdi));
        if (GecenVar(s, "kaç", "dava", "dosya"))
            return Cevap($"{acik.Count} açık dosya var: " + string.Join(", ", acik.GroupBy(d => d.TurAdi).Select(g => $"{g.Count()} {g.Key.ToLower(Tr)}")) + ".");

        return Cevap("Bunu yerel modda cevaplayamıyorum. Duruşmaları, geciken görevleri, alacakları, öncelikli dosyaları ya da bir müvekkilin adını sorabilirsiniz.");
    }

    // --- Özetleme: sık geçen anlamlı kelimeleri çok içeren cümleler daha önemlidir ---
    internal static List<string> OnemliCumleler(Dava dava, int adet)
    {
        var tumMetin = string.Join(" ", new[] { dava.Aciklama }.Concat(dava.Notlar.OrderBy(n => n.Tarih).Select(n => n.Metin)));
        var cumleler = CumleSonu().Split(tumMetin).Select(c => c.Trim()).Where(c => c.Length > 0).ToList();
        if (cumleler.Count <= adet) return cumleler;

        var siklik = cumleler.SelectMany(Kelimeler).Where(k => k.Length > 3).GroupBy(Kok).ToDictionary(g => g.Key, g => g.Count());
        double Puan(string cumle, int sira)
        {
            var kelimeler = Kelimeler(cumle).Where(k => k.Length > 3).ToList();
            if (kelimeler.Count == 0) return 0;
            var ortalama = kelimeler.Sum(k => siklik[Kok(k)]) / Math.Sqrt(kelimeler.Count);
            return ortalama * (1 + 0.5 * sira / cumleler.Count); // yeni notlar biraz daha önemli
        }

        // İlk cümle konuyu tanıttığı için her zaman kalır.
        return cumleler.Select((c, i) => (c, i, puan: i == 0 ? double.MaxValue : Puan(c, i)))
            .OrderByDescending(x => x.puan).Take(adet).OrderBy(x => x.i).Select(x => x.c).ToList();
    }

    // Türkçe eklerin çoğunu yok saymak için kelimenin ilk 5 harfi kök kabul edilir.
    private static string Kok(string kelime) => kelime.Length > 5 ? kelime[..5] : kelime;
    private static IEnumerable<string> Kelimeler(string metin) => Kelime().Matches(metin.ToLower(Tr)).Select(m => m.Value);
    private static bool GecenVar(string metin, params string[] adaylar) => adaylar.Any(metin.Contains);

    // --- Hazır cevaplar ---
    private static string DavaSatiri(Dava d, DateTime simdi)
    {
        var durusma = d.SonrakiDurusma(simdi) is { } s ? $"Sıradaki duruşma {s.Baslangic.ToString("d MMMM HH:mm", Tr)}." : "Planlı duruşma yok.";
        return $"{d.Muvekkil?.AdSoyad}: {d.Baslik} ({d.DosyaNo}, {d.TurAdi})\n{durusma} Kalan borç {d.KalanBorc.ToString("N0", Tr)} TL. {d.Gorevler.Count(g => !g.Tamamlandi)} açık görev var.";
    }

    private static string Durusmalar(List<Dava> davalar, string soru, DateTime simdi)
    {
        var (bitis, aralik) = soru.Contains("bugün") ? (simdi.Date.AddDays(1), "Bugün")
            : soru.Contains("yarın") ? (simdi.Date.AddDays(2), "Yarın") : (simdi.Date.AddDays(7), "Önümüzdeki 7 günde");
        var baslangic = soru.Contains("yarın") ? simdi.Date.AddDays(1) : simdi;
        var liste = davalar.SelectMany(d => d.Durusmalar.Select(du => (d, du)))
            .Where(x => x.du.Baslangic >= baslangic && x.du.Baslangic < bitis).OrderBy(x => x.du.Baslangic).ToList();
        return liste.Count == 0 ? $"{aralik} duruşma yok."
            : $"{aralik} {liste.Count} duruşma var:\n" + string.Join("\n", liste.Select(x =>
                $"• {x.du.Baslangic.ToString("d MMMM ddd HH:mm", Tr)}, {x.d.Baslik} ({x.d.Avukat?.AdSoyad}, {x.du.Salon})"));
    }

    private static string Alacaklar(IEnumerable<Dava> davalar)
    {
        var borclular = davalar.Where(d => d.KalanBorc > 0).GroupBy(d => d.Muvekkil?.AdSoyad)
            .Select(g => (Ad: g.Key, Tutar: g.Sum(d => d.KalanBorc))).OrderByDescending(x => x.Tutar).ToList();
        return borclular.Count == 0 ? "Bekleyen alacak yok."
            : $"Toplam alacak {borclular.Sum(b => b.Tutar).ToString("N0", Tr)} TL:\n" +
              string.Join("\n", borclular.Select(b => $"• {b.Ad}: {b.Tutar.ToString("N0", Tr)} TL"));
    }

    private static string Gorevler(IEnumerable<Dava> davalar, DateTime simdi)
    {
        var geciken = davalar.SelectMany(d => d.Gorevler.Where(g => g.GeciktiMi(simdi)).Select(g => (d, g))).OrderBy(x => x.g.SonTarih).ToList();
        return geciken.Count == 0 ? "Gecikmiş görev yok."
            : $"{geciken.Count} gecikmiş görev var:\n" + string.Join("\n", geciken.Select(x => $"• {x.g.Baslik} ({x.d.Baslik}, son gün {x.g.SonTarih.ToString("d MMMM", Tr)})"));
    }

    private static string Oncelikler(IEnumerable<Dava> davalar, DateTime simdi)
    {
        var liste = PanoServisi.Siralama(davalar, simdi).Take(3).ToList();
        return liste.Count == 0 ? "Acil görünen dosya yok."
            : "Önce şu dosyalara bakın:\n" + string.Join("\n", liste.Select((o, i) => $"{i + 1}. {o.Dava.Baslik}: {string.Join(", ", o.Nedenler.Select(n => n.Aciklama.ToLower(Tr)))}"));
    }

    private Task<AsistanCevabi> Cevap(string metin) => Task.FromResult(new AsistanCevabi(metin, Ad));

    [GeneratedRegex(@"(?<=[.!?])\s+(?=[A-ZÇĞİÖŞÜ0-9])")] private static partial Regex CumleSonu();
    [GeneratedRegex(@"\p{L}+")] private static partial Regex Kelime();
}
