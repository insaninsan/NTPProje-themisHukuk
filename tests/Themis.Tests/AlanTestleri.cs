using Themis.Core.Davalar;
using Themis.Core.Hatalar;
using Themis.Core.Servisler;
using Themis.Core.Varliklar;

namespace Themis.Tests;

public class AlanTestleri
{
    private static readonly DateTime Simdi = new(2026, 3, 10, 9, 0, 0);

    [Theory]
    [InlineData(DavaTuru.Ceza, typeof(CezaDavasi))]
    [InlineData(DavaTuru.Is, typeof(IsDavasi))]
    [InlineData(DavaTuru.Aile, typeof(AileDavasi))]
    [InlineData(DavaTuru.Icra, typeof(IcraDosyasi))]
    public void Fabrika_dogru_alt_sinifi_uretir(DavaTuru tur, Type beklenen)
    {
        var dava = DavaFabrikasi.Olustur(tur);
        Assert.IsType(beklenen, dava);
        Assert.Equal(tur, dava.Tur);
    }

    [Fact]
    public void Gecersiz_degerler_reddedilir()
    {
        Assert.Throws<DogrulamaHatasi>(() => new CezaDavasi { Baslik = "  " });
        Assert.Throws<DogrulamaHatasi>(() => new CezaDavasi { DavaDegeri = -1 });
        Assert.Throws<DogrulamaHatasi>(() => new Muvekkil { Eposta = "gecersiz" });
        Assert.Throws<DogrulamaHatasi>(() => new Muvekkil { Telefon = "123" });
        Assert.Throws<DogrulamaHatasi>(() => new Masraf { Tutar = 0 });
        Assert.Throws<DogrulamaHatasi>(() => new IsDavasi { IseGiris = Simdi, IstenCikis = Simdi.AddDays(-1) });
    }

    [Fact]
    public void Kalan_borc_masrafi_ekler_tahsilati_duser()
    {
        var dava = new CezaDavasi { VekaletUcreti = 1000, Hareketler = [new Masraf { Tutar = 200 }, new Tahsilat { Tutar = 500 }] };
        Assert.Equal(700, dava.KalanBorc);
    }

    [Fact]
    public void Icra_alacagi_basit_faizle_buyur()
    {
        var icra = new IcraDosyasi { DavaDegeri = 1000, YillikFaizYuzde = 50, AcilisTarihi = Simdi.AddDays(-365) };
        Assert.Equal(1500, icra.GuncelAlacak(Simdi));
    }

    [Fact]
    public void Arka_arkaya_durusmalar_cakismaz_ust_uste_binenler_cakisir()
    {
        var ilk = new Durusma { Baslangic = Simdi, SureDakika = 30 };
        Assert.False(ilk.CakisiyorMu(new Durusma { Baslangic = Simdi.AddMinutes(30) }));
        Assert.True(ilk.CakisiyorMu(new Durusma { Baslangic = Simdi.AddMinutes(29) }));
    }

    [Fact]
    public void Tutuklu_ve_yarin_durusmasi_olan_dava_one_gecer()
    {
        var acil = new CezaDavasi { TutukluMu = true, Durusmalar = [new() { Baslangic = Simdi.AddDays(1) }], Gorevler = [new() { SonTarih = Simdi.AddDays(-1) }] };
        var sakin = new IsDavasi { ArabuluculukTamam = false };
        var sira = PanoServisi.Siralama([sakin, acil], Simdi).ToList();
        Assert.Same(acil, sira[0].Dava);
        Assert.Equal(41 + 30 + 20, sira[0].Puan);
        Assert.Contains(sira[0].Nedenler, n => n.Aciklama == "Duruşma yarın");
    }

    [Fact]
    public void Kapanmis_davanin_onceligi_yoktur() =>
        Assert.Equal(0, new CezaDavasi { TutukluMu = true, Durum = DavaDurumu.Kapandi }.OncelikPuani(Simdi));
}
