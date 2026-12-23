using Themis.Core.Davalar;

namespace Themis.Web.Yardimcilar;

/// <summary>
/// Dava penceresindeki alanları tutar. Kurallar burada tekrarlanmaz: Uygula() değerleri
/// Dava nesnesine yazarken doğrulamayı sınıfın kendisi yapar.
/// </summary>
public class DavaFormu
{
    public DavaTuru Tur { get; set; } = DavaTuru.Is;
    public string DosyaNo { get; set; } = "";
    public string Baslik { get; set; } = "";
    public string Mahkeme { get; set; } = "";
    public string Aciklama { get; set; } = "";
    public DateTime AcilisTarihi { get; set; } = DateTime.Today;
    public DavaDurumu Durum { get; set; } = DavaDurumu.Hazirlik;
    public decimal DavaDegeri { get; set; }
    public decimal VekaletUcreti { get; set; }
    public int? MuvekkilId { get; set; }
    public int? AvukatId { get; set; }

    // Türe özel alanlar
    public bool TutukluMu { get; set; }
    public DateTime? IseGiris { get; set; }
    public DateTime? IstenCikis { get; set; }
    public bool ArabuluculukTamam { get; set; }
    public bool AnlasmaliMi { get; set; }
    public int CocukSayisi { get; set; }
    public decimal YillikFaizYuzde { get; set; }
    public bool ItirazVar { get; set; }

    public static DavaFormu Olustur(Dava d)
    {
        var form = new DavaFormu
        {
            Tur = d.Tur, DosyaNo = d.DosyaNo, Baslik = d.Baslik, Mahkeme = d.Mahkeme, Aciklama = d.Aciklama,
            AcilisTarihi = d.AcilisTarihi, Durum = d.Durum, DavaDegeri = d.DavaDegeri, VekaletUcreti = d.VekaletUcreti,
            MuvekkilId = d.MuvekkilId, AvukatId = d.AvukatId,
        };
        switch (d)
        {
            case CezaDavasi c: form.TutukluMu = c.TutukluMu; break;
            case IsDavasi i: (form.IseGiris, form.IstenCikis, form.ArabuluculukTamam) = (i.IseGiris, i.IstenCikis, i.ArabuluculukTamam); break;
            case AileDavasi a: (form.AnlasmaliMi, form.CocukSayisi) = (a.AnlasmaliMi, a.CocukSayisi); break;
            case IcraDosyasi ic: (form.YillikFaizYuzde, form.ItirazVar) = (ic.YillikFaizYuzde, ic.ItirazVar); break;
        }
        return form;
    }

    public void Uygula(Dava d)
    {
        d.DosyaNo = DosyaNo;
        d.Baslik = Baslik;
        d.Mahkeme = Mahkeme;
        d.Aciklama = Aciklama?.Trim() ?? "";
        d.AcilisTarihi = AcilisTarihi;
        d.Durum = Durum;
        d.DavaDegeri = DavaDegeri;
        d.VekaletUcreti = VekaletUcreti;
        d.MuvekkilId = MuvekkilId ?? 0;
        d.AvukatId = AvukatId ?? 0;
        switch (d)
        {
            case CezaDavasi c: c.TutukluMu = TutukluMu; break;
            case IsDavasi i: i.IstenCikis = null; i.IseGiris = IseGiris; i.IstenCikis = IstenCikis; i.ArabuluculukTamam = ArabuluculukTamam; break;
            case AileDavasi a: a.AnlasmaliMi = AnlasmaliMi; a.CocukSayisi = CocukSayisi; break;
            case IcraDosyasi ic: ic.YillikFaizYuzde = YillikFaizYuzde; ic.ItirazVar = ItirazVar; break;
        }
    }
}
