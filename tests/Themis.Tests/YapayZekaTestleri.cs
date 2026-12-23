using Themis.Core.Arayuzler;
using Themis.Core.Davalar;
using Themis.Core.Varliklar;
using Themis.YapayZeka;
using Xunit.Abstractions;

namespace Themis.Tests;

public class YapayZekaTestleri(ITestOutputHelper cikti)
{
    private static readonly DateTime Simdi = new(2026, 3, 10, 9, 0, 0);

    private static readonly Dava Dava = new CezaDavasi
    {
        DosyaNo = "2026/1 E.", Baslik = "Deneme davası", Aciklama = "Müvekkil suçlamayı reddediyor.", VekaletUcreti = 5000,
        Muvekkil = new() { AdSoyad = "Tuna Erdem" }, Avukat = new() { AdSoyad = "Defne Karaca" },
        Durusmalar = [new() { Baslangic = Simdi.AddDays(1), Salon = "Salon 3" }],
    };

    // Bu cümleler eğitim verisinde yoktur.
    [Theory]
    [InlineData("Patronum beni kovdu, kıdem tazminatımı ve mesai ücretimi vermiyor", DavaTuru.Is)]
    [InlineData("Eşimden boşanmak istiyorum, çocuğun velayeti bende kalsın", DavaTuru.Aile)]
    [InlineData("Borçlu elindeki senedi ödemiyor, haciz istiyorum", DavaTuru.Icra)]
    [InlineData("Kardeşim hırsızlık suçlamasıyla tutuklandı, savcılık iddianame yazdı", DavaTuru.Ceza)]
    public void Yeni_cumlelerde_tur_tahmini(string metin, DavaTuru beklenen) =>
        Assert.Equal(beklenen, new MlDavaSiniflandirici().TahminEt(metin)[0].Tur);

    [Fact]
    public void Capraz_dogrulama_rastgele_tahminden_belirgin_iyidir()
    {
        var dogruluk = new MlDavaSiniflandirici().DogrulukOlc();
        cikti.WriteLine($"Çapraz doğrulama doğruluğu: {dogruluk:P1}");
        Assert.True(dogruluk > 0.5, $"Doğruluk {dogruluk:P1}"); // 4 sınıfta rastgele tahmin %25
    }

    [Fact]
    public async Task Yerel_asistan_kayitlardan_cevap_verir()
    {
        var asistan = new YerelAsistan(() => Simdi);
        Assert.Contains("Deneme davası", (await asistan.CevaplaAsync("Yarın duruşma var mı?", [Dava])).Metin);
        Assert.Contains("5.000", (await asistan.CevaplaAsync("Tuna'nın dosyası ne durumda?", [Dava])).Metin);
        Assert.Contains("Salon 3", (await asistan.OzetleAsync(Dava)).Metin);
    }

    [Fact]
    public void Maskeleyici_kisisel_verileri_gizler_ve_adi_geri_koyar()
    {
        var maske = new Maskeleyici([Dava]);
        var gizli = maske.Maskele("Tuna Erdem, 0532 111 22 33, tuna@ornek.com, 12345678901");
        Assert.Equal("[MUVEKKIL-1], [TELEFON], [EPOSTA], [KIMLIK-NO]", gizli);
        Assert.StartsWith("Tuna Erdem", maske.GeriKoy(gizli));
    }

    private class BozukAsistan : IAsistan
    {
        public string Ad => "Bulut";
        public Task<AsistanCevabi> OzetleAsync(Dava d, CancellationToken i) => throw new HttpRequestException();
        public Task<AsistanCevabi> CevaplaAsync(string s, IReadOnlyList<Dava> d, CancellationToken i) => throw new HttpRequestException();
    }

    [Fact]
    public async Task Bulut_hata_verince_yerel_asistan_devralir()
    {
        var cevap = await new YedekliAsistan(new BozukAsistan(), new YerelAsistan(() => Simdi)).OzetleAsync(Dava);
        Assert.Equal("Yerel asistan", cevap.Kaynak);
        Assert.NotNull(cevap.Uyari);
    }
}
