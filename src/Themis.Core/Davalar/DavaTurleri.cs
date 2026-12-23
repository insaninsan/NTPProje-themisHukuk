using Themis.Core.Hatalar;

namespace Themis.Core.Davalar;

public class CezaDavasi : Dava
{
    public bool TutukluMu { get; set; }

    public override DavaTuru Tur => DavaTuru.Ceza;
    public override string TurAdi => "Ceza Davası";
    public override IReadOnlyList<string> GerekliBelgeler =>
        ["Vekâletname", "İddianame", "İfade tutanakları", "Bilirkişi raporu"];

    // Ceza davasında masraf, dava değerine değil duruşma sayısına bağlı kabul edilir.
    public override decimal TahminiMasraf() => 2_500m + Durusmalar.Count * 750m;

    protected override IEnumerable<OncelikNedeni> TureOzelNedenler(DateTime simdi)
    {
        if (TutukluMu) yield return new("Müvekkil tutuklu", 30);
    }
}

public class IsDavasi : Dava
{
    private DateTime? _iseGiris;
    private DateTime? _istenCikis;

    public DateTime? IseGiris { get => _iseGiris; set => _iseGiris = value; }

    public DateTime? IstenCikis
    {
        get => _istenCikis;
        set => _istenCikis = value < _iseGiris
            ? throw new DogrulamaHatasi("İşten çıkış, işe girişten önce olamaz.")
            : value;
    }

    public bool ArabuluculukTamam { get; set; }

    public double? HizmetYili => (IstenCikis - IseGiris)?.TotalDays / 365.25;

    public override DavaTuru Tur => DavaTuru.Is;
    public override string TurAdi => "İş Davası";
    public override IReadOnlyList<string> GerekliBelgeler =>
        ["Vekâletname", "Arabuluculuk son tutanağı", "Hizmet dökümü", "Ücret bordroları", "Fesih bildirimi"];

    public override decimal TahminiMasraf() => 1_800m + DavaDegeri * 0.02m;

    protected override IEnumerable<OncelikNedeni> TureOzelNedenler(DateTime simdi)
    {
        if (!ArabuluculukTamam) yield return new("Arabuluculuk tamamlanmadı", 18);
    }
}

public class AileDavasi : Dava
{
    public bool AnlasmaliMi { get; set; }
    public int CocukSayisi { get; set; }

    public override DavaTuru Tur => DavaTuru.Aile;
    public override string TurAdi => "Aile Davası";
    public override IReadOnlyList<string> GerekliBelgeler => AnlasmaliMi
        ? ["Vekâletname", "Anlaşma protokolü", "Nüfus kayıt örneği"]
        : ["Vekâletname", "Nüfus kayıt örneği", "Tanık listesi", "Gelir belgeleri"];

    public override decimal TahminiMasraf() => (AnlasmaliMi ? 2_000m : 4_500m) + CocukSayisi * 600m;

    protected override IEnumerable<OncelikNedeni> TureOzelNedenler(DateTime simdi)
    {
        if (CocukSayisi > 0 && !AnlasmaliMi) yield return new("Velayet uyuşmazlığı", 14);
    }
}

public class IcraDosyasi : Dava
{
    private decimal _yillikFaizYuzde;

    public decimal YillikFaizYuzde
    {
        get => _yillikFaizYuzde;
        set => _yillikFaizYuzde = value is >= 0 and <= 200
            ? value
            : throw new DogrulamaHatasi("Yıllık faiz oranı 0 ile 200 arasında olmalıdır.");
    }

    public bool ItirazVar { get; set; }

    /// <summary>Açılıştan bugüne basit faizle büyüyen alacak.</summary>
    public decimal GuncelAlacak(DateTime simdi)
    {
        var gun = Math.Max(0, (simdi.Date - AcilisTarihi.Date).Days);
        return Math.Round(DavaDegeri * (1 + YillikFaizYuzde / 100 * gun / 365), 2);
    }

    public override DavaTuru Tur => DavaTuru.Icra;
    public override string TurAdi => "İcra Dosyası";
    public override IReadOnlyList<string> GerekliBelgeler =>
        ["Vekâletname", "Takip talebi", "Ödeme emri", "Alacak belgesi (fatura / senet)"];

    public override decimal TahminiMasraf() => 900m + DavaDegeri * 0.01m;

    protected override IEnumerable<OncelikNedeni> TureOzelNedenler(DateTime simdi)
    {
        if (ItirazVar) yield return new("Borçlu itiraz etti", 20);
    }
}
