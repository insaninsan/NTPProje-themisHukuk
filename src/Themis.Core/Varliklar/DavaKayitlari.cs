using Themis.Core.Davalar;
using Themis.Core.Hatalar;

namespace Themis.Core.Varliklar;

/// <summary>Bir davaya bağlı kayıtların (duruşma, görev, not, para hareketi) atası.</summary>
public abstract class DavaKaydi : Varlik
{
    public int DavaId { get; set; }
    public Dava? Dava { get; set; }
}

public class Durusma : DavaKaydi
{
    private int _sureDakika = 45;
    private string _salon = "";

    public DateTime Baslangic { get; set; }

    public int SureDakika
    {
        get => _sureDakika;
        set => _sureDakika = value is >= 5 and <= 480
            ? value
            : throw new DogrulamaHatasi("Duruşma süresi 5 ile 480 dakika arasında olmalıdır.");
    }

    public string Salon { get => _salon; set => _salon = Zorunlu(value, "Salon"); }
    public string Aciklama { get; set; } = "";

    public DateTime Bitis => Baslangic.AddMinutes(SureDakika);

    /// <summary>İki zaman aralığı kesişiyor mu? Biri bittiği anda diğeri başlıyorsa çakışma sayılmaz.</summary>
    public bool CakisiyorMu(Durusma diger) => Baslangic < diger.Bitis && diger.Baslangic < Bitis;
}

public class Gorev : DavaKaydi
{
    private string _baslik = "";
    public string Baslik { get => _baslik; set => _baslik = Zorunlu(value, "Görev başlığı"); }
    public DateTime SonTarih { get; set; }
    public bool Tamamlandi { get; set; }

    public bool GeciktiMi(DateTime simdi) => !Tamamlandi && SonTarih.Date < simdi.Date;
}

public class DavaNotu : DavaKaydi
{
    private string _metin = "";
    public string Metin { get => _metin; set => _metin = Zorunlu(value, "Not"); }
    public DateTime Tarih { get; set; }
}

/// <summary>Para hareketi. Bakiyeye etkisinin yönünü alt sınıf belirler.</summary>
public abstract class FinansHareketi : DavaKaydi
{
    private decimal _tutar;
    private string _aciklama = "";

    public decimal Tutar
    {
        get => _tutar;
        set => _tutar = value > 0 ? value : throw new DogrulamaHatasi("Tutar sıfırdan büyük olmalıdır.");
    }

    public string Aciklama { get => _aciklama; set => _aciklama = Zorunlu(value, "Açıklama"); }
    public DateTime Tarih { get; set; }

    public abstract string TurAdi { get; }

    /// <summary>Müvekkilin büroya borcunu artırıyorsa pozitif, azaltıyorsa negatif.</summary>
    public abstract decimal BorcEtkisi { get; }
}

public class Masraf : FinansHareketi
{
    public override string TurAdi => "Masraf";
    public override decimal BorcEtkisi => Tutar;
}

public class Tahsilat : FinansHareketi
{
    public override string TurAdi => "Tahsilat";
    public override decimal BorcEtkisi => -Tutar;
}
