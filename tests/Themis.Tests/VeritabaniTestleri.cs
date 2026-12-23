using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Themis.Core.Davalar;
using Themis.Core.Hatalar;
using Themis.Core.Servisler;
using Themis.Core.Varliklar;
using Themis.Data;

namespace Themis.Tests;

/// <summary>Gerçek SQLite motoruyla, bellekte geçici veritabanı üzerinde çalışır.</summary>
public sealed class VeritabaniTestleri : IDisposable
{
    private sealed class Fabrika(DbContextOptions<ThemisDbContext> o) : IDbContextFactory<ThemisDbContext>
    {
        public ThemisDbContext CreateDbContext() => new(o);
    }

    private readonly SqliteConnection _baglanti = new("Data Source=:memory:");
    private readonly Fabrika _fabrika;
    private readonly EfDavaDeposu _davalar;
    private readonly DavaServisi _servis;
    private readonly DurusmaServisi _durusmalar;

    public VeritabaniTestleri()
    {
        _baglanti.Open();
        _fabrika = new(new DbContextOptionsBuilder<ThemisDbContext>().UseSqlite(_baglanti).Options);
        using var db = _fabrika.CreateDbContext();
        db.Database.EnsureCreated();
        OrnekVeri.Yukle(db, DateTime.Today);
        _davalar = new(_fabrika);
        _servis = new(_davalar);
        _durusmalar = new(new EfDepo<Durusma>(_fabrika), _davalar);
    }

    public void Dispose() => _baglanti.Dispose();

    private static IsDavasi YeniDava(string no = "2026/999 E.") => new()
    { DosyaNo = no, Baslik = "Deneme", Mahkeme = "1. İş Mahkemesi", MuvekkilId = 1, AvukatId = 1 };

    [Fact]
    public async Task Alt_siniflar_turunu_koruyarak_okunur()
    {
        var liste = await _servis.ListeleAsync();
        Assert.Equal(9, liste.Count);
        Assert.Equal(4, liste.Select(d => d.GetType()).Distinct().Count());
        Assert.All(liste, d => Assert.NotNull(d.Muvekkil));
    }

    [Fact]
    public async Task Ekle_guncelle_sil_calisir()
    {
        var dava = YeniDava();
        await _servis.KaydetAsync(dava);
        var kayitli = (await _servis.BulAsync(dava.Id))!;
        Assert.Equal(kayitli.GerekliBelgeler.Count, kayitli.Gorevler.Count); // belgeler göreve dönüştü

        kayitli.Baslik = "Yeni başlık";
        await _servis.KaydetAsync(kayitli);
        Assert.Equal("Yeni başlık", (await _servis.BulAsync(dava.Id))!.Baslik);

        await _servis.SilAsync(dava.Id);
        Assert.Null(await _servis.BulAsync(dava.Id));
        using var db = _fabrika.CreateDbContext();
        Assert.False(db.Gorevler.Any(g => g.DavaId == dava.Id)); // bağlı kayıtlar da gitti
    }

    [Fact]
    public async Task Avukat_degisikligi_kaydedilir()
    {
        var dava = (await _servis.ListeleAsync()).First(d => d.Durusmalar.Count == 0);
        dava.AvukatId = dava.AvukatId == 1 ? 2 : 1;
        await _servis.KaydetAsync(dava);
        Assert.Equal(dava.AvukatId, (await _servis.BulAsync(dava.Id))!.AvukatId);
    }

    [Fact]
    public async Task Ayni_dosya_no_iki_kez_kullanilamaz()
    {
        await _servis.KaydetAsync(YeniDava());
        await Assert.ThrowsAsync<IsKuraliHatasi>(() => _servis.KaydetAsync(YeniDava()));
    }

    [Fact]
    public async Task Ayni_avukata_cakisan_durusma_verilemez()
    {
        var mevcut = (await _servis.ListeleAsync()).SelectMany(d => d.Durusmalar).First(d => d.Baslangic > DateTime.Now);
        var cakisan = new Durusma { DavaId = mevcut.DavaId, Baslangic = mevcut.Baslangic.AddMinutes(10), Salon = "Salon 9" };
        await Assert.ThrowsAsync<DurusmaCakismasiHatasi>(() => _durusmalar.KaydetAsync(cakisan));

        cakisan.Baslangic = mevcut.Bitis;
        await _durusmalar.KaydetAsync(cakisan);
        Assert.NotEqual(0, cakisan.Id);
    }

    [Fact]
    public async Task Davasi_olan_muvekkil_silinemez()
    {
        var servis = new KisiServisi<Muvekkil>(new EfDepo<Muvekkil>(_fabrika), _davalar);
        var bagli = (await _servis.ListeleAsync())[0].Muvekkil!;
        await Assert.ThrowsAsync<IsKuraliHatasi>(() => servis.SilAsync(bagli));
    }
}
