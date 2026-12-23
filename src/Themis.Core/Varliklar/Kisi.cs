using Themis.Core.Davalar;
using Themis.Core.Hatalar;

namespace Themis.Core.Varliklar;

/// <summary>Müvekkil ve avukatın ortak özellikleri.</summary>
public abstract class Kisi : Varlik
{
    private string _adSoyad = "";
    private string _telefon = "";
    private string _eposta = "";

    public string AdSoyad
    {
        get => _adSoyad;
        set => _adSoyad = Zorunlu(value, "Ad soyad");
    }

    public string Telefon
    {
        get => _telefon;
        set
        {
            var rakamSayisi = (value ?? "").Count(char.IsDigit);
            if (rakamSayisi is < 10 or > 13)
                throw new DogrulamaHatasi("Telefon numarası 10-13 rakam içermelidir.");
            _telefon = value!.Trim();
        }
    }

    public string Eposta
    {
        get => _eposta;
        set
        {
            var temiz = Zorunlu(value, "E-posta");
            var at = temiz.IndexOf('@');
            if (at <= 0 || temiz.LastIndexOf('.') < at + 2 || temiz.EndsWith('.') || temiz.Contains(' '))
                throw new DogrulamaHatasi("E-posta adresi geçerli değil.");
            _eposta = temiz;
        }
    }

    public List<Dava> Davalar { get; set; } = [];

    /// <summary>Listelerde görünen, türe özel ek bilgi.</summary>
    public abstract string EkBilgi { get; set; }

    public string BasHarfler => string.Concat(
        AdSoyad.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(p => p[0]).Take(2));
}

public class Muvekkil : Kisi
{
    public string Adres { get; set; } = "";
    public override string EkBilgi { get => Adres; set => Adres = value?.Trim() ?? ""; }
}

public class Avukat : Kisi
{
    private string _uzmanlik = "";
    public string Uzmanlik { get => _uzmanlik; set => _uzmanlik = Zorunlu(value, "Uzmanlık"); }
    public override string EkBilgi { get => Uzmanlik; set => Uzmanlik = value; }
}
