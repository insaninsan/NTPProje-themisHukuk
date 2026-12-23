using Themis.Core.Hatalar;
using Themis.Core.Varliklar;

namespace Themis.Core.Davalar;

public enum DavaTuru { Ceza, Is, Aile, Icra }

public enum DavaDurumu { Hazirlik, DevamEdiyor, Karar, Kapandi }

/// <summary>Öncelik puanına katkı yapan tek bir gerekçe.</summary>
public record OncelikNedeni(string Aciklama, int Puan);

/// <summary>
/// Bütün dava türlerinin soyut atası. Ortak davranış burada; masraf hesabı,
/// gerekli belgeler ve türe özel öncelik nedenleri alt sınıflarda tanımlanır.
/// </summary>
public abstract class Dava : Varlik
{
    private string _dosyaNo = "";
    private string _baslik = "";
    private string _mahkeme = "";
    private decimal _davaDegeri;
    private decimal _vekaletUcreti;

    public string DosyaNo { get => _dosyaNo; set => _dosyaNo = Zorunlu(value, "Dosya no"); }
    public string Baslik { get => _baslik; set => _baslik = Zorunlu(value, "Başlık"); }
    public string Mahkeme { get => _mahkeme; set => _mahkeme = Zorunlu(value, "Mahkeme / daire"); }
    public decimal DavaDegeri { get => _davaDegeri; set => _davaDegeri = NegatifOlamaz(value, "Dava değeri"); }
    public decimal VekaletUcreti { get => _vekaletUcreti; set => _vekaletUcreti = NegatifOlamaz(value, "Vekâlet ücreti"); }
    public string Aciklama { get; set; } = "";
    public DateTime AcilisTarihi { get; set; } = DateTime.Today;
    public DavaDurumu Durum { get; set; } = DavaDurumu.Hazirlik;

    public int MuvekkilId { get; set; }
    public Muvekkil? Muvekkil { get; set; }
    public int AvukatId { get; set; }
    public Avukat? Avukat { get; set; }

    public List<Durusma> Durusmalar { get; set; } = [];
    public List<Gorev> Gorevler { get; set; } = [];
    public List<DavaNotu> Notlar { get; set; } = [];
    public List<FinansHareketi> Hareketler { get; set; } = [];

    // --- Alt sınıfların doldurduğu kısım (çok biçimlilik) ---
    public abstract DavaTuru Tur { get; }
    public abstract string TurAdi { get; }
    public abstract IReadOnlyList<string> GerekliBelgeler { get; }

    /// <summary>Büro içi planlama için kaba tahmin. Katsayılar örnektir, resmî harç tarifesi değildir.</summary>
    public abstract decimal TahminiMasraf();

    protected virtual IEnumerable<OncelikNedeni> TureOzelNedenler(DateTime simdi) => [];

    // --- Ortak davranış ---
    public bool AcikMi => Durum != DavaDurumu.Kapandi;

    /// <summary>Müvekkilin büroya kalan borcu: vekâlet ücreti + masraflar - tahsilatlar.</summary>
    public decimal KalanBorc => VekaletUcreti + Hareketler.Sum(h => h.BorcEtkisi);

    public Durusma? SonrakiDurusma(DateTime simdi) =>
        Durusmalar.Where(d => d.Baslangic >= simdi).MinBy(d => d.Baslangic);

    /// <summary>Davanın neden acil olduğunu açıklayan maddeler. Kapanmış davada boştur.</summary>
    public IReadOnlyList<OncelikNedeni> OncelikNedenleri(DateTime simdi)
    {
        if (!AcikMi) return [];
        var nedenler = new List<OncelikNedeni>();

        if (SonrakiDurusma(simdi) is { } durusma)
        {
            var gun = (durusma.Baslangic.Date - simdi.Date).Days;
            if (gun <= 7)
                nedenler.Add(new(gun switch { 0 => "Duruşma bugün", 1 => "Duruşma yarın", _ => $"Duruşmaya {gun} gün" }, 45 - gun * 4));
        }

        var geciken = Gorevler.Count(g => g.GeciktiMi(simdi));
        if (geciken > 0)
            nedenler.Add(new($"{geciken} gecikmiş görev", Math.Min(30, 15 + geciken * 5)));

        var yaklasan = Gorevler.Count(g => !g.Tamamlandi && !g.GeciktiMi(simdi) && (g.SonTarih.Date - simdi.Date).Days <= 3);
        if (yaklasan > 0)
            nedenler.Add(new($"3 gün içinde {yaklasan} görev", 12));

        nedenler.AddRange(TureOzelNedenler(simdi));
        return nedenler.OrderByDescending(n => n.Puan).ToList();
    }

    public int OncelikPuani(DateTime simdi) => Math.Min(100, OncelikNedenleri(simdi).Sum(n => n.Puan));
}
