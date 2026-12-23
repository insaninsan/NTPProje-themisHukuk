using Themis.Core.Davalar;

namespace Themis.Web.Yardimcilar;

/// <summary>Ekranlarda ortak kullanılan metin biçimleri.</summary>
public static class Bicim
{
    public static string Tl(decimal tutar) => $"{tutar:N0} ₺";

    public static IReadOnlyDictionary<DavaDurumu, string> DurumAdlari { get; } = new Dictionary<DavaDurumu, string>
    {
        [DavaDurumu.Hazirlik] = "Hazırlık",
        [DavaDurumu.DevamEdiyor] = "Devam ediyor",
        [DavaDurumu.Karar] = "Karar aşamasında",
        [DavaDurumu.Kapandi] = "Kapandı",
    };

    public static string GunFarki(DateTime tarih)
    {
        var gun = (tarih.Date - DateTime.Today).Days;
        return gun switch { 0 => "bugün", 1 => "yarın", -1 => "dün", > 0 => $"{gun} gün sonra", _ => $"{-gun} gün önce" };
    }
}
