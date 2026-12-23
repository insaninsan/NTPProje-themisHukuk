using Themis.Core.Arayuzler;
using Themis.Core.Davalar;
using Themis.Core.Hatalar;
using Themis.Core.Varliklar;

namespace Themis.Core.Servisler;

public class DavaServisi(IDavaDeposu davalar)
{
    public Task<List<Dava>> ListeleAsync() => davalar.ListeleAsync();
    public Task<Dava?> BulAsync(int id) => davalar.BulAsync(id);
    public Task SilAsync(int id) => davalar.SilAsync(id);

    public async Task KaydetAsync(Dava dava)
    {
        if (dava.MuvekkilId == 0) throw new DogrulamaHatasi("Müvekkil seçmelisiniz.");
        if (dava.AvukatId == 0) throw new DogrulamaHatasi("Avukat seçmelisiniz.");

        var digerleri = (await davalar.ListeleAsync()).Where(d => d.Id != dava.Id).ToList();
        if (digerleri.Any(d => d.DosyaNo.Equals(dava.DosyaNo, StringComparison.OrdinalIgnoreCase)))
            throw new IsKuraliHatasi($"{dava.DosyaNo} numaralı bir dosya zaten var.");

        // Avukat değişiyorsa, davanın gelecek duruşmaları yeni avukatın takvimiyle çakışmamalı.
        foreach (var durusma in dava.Durusmalar.Where(d => d.Baslangic >= DateTime.Now))
            DurusmaServisi.CakismaKontrolu(durusma, dava.AvukatId, digerleri);

        if (dava.Id != 0)
        {
            await davalar.GuncelleAsync(dava);
            return;
        }

        // Yeni davada, türün gerektirdiği her belge için otomatik görev açılır.
        foreach (var belge in dava.GerekliBelgeler)
            dava.Gorevler.Add(new Gorev { Baslik = $"{belge} temin et", SonTarih = DateTime.Today.AddDays(7) });

        await davalar.EkleAsync(dava);
    }
}
