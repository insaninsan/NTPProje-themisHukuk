using Microsoft.EntityFrameworkCore;
using Themis.Core.Arayuzler;
using Themis.Core.Davalar;
using Themis.Core.Varliklar;

namespace Themis.Data;

/// <summary>
/// IDepo arayüzünün Entity Framework Core uygulaması. Her işlem kendi kısa ömürlü
/// DbContext'ini açar; böylece ekranlar birbirinin izlediği nesneleri etkilemez.
/// </summary>
public class EfDepo<T>(IDbContextFactory<ThemisDbContext> fabrika) : IDepo<T> where T : Varlik
{
    protected virtual IQueryable<T> Sorgu(ThemisDbContext db) => db.Set<T>().AsNoTracking();

    public async Task<List<T>> ListeleAsync()
    {
        await using var db = await fabrika.CreateDbContextAsync();
        return await Sorgu(db).ToListAsync();
    }

    public async Task<T?> BulAsync(int id)
    {
        await using var db = await fabrika.CreateDbContextAsync();
        return await Sorgu(db).FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task EkleAsync(T varlik)
    {
        await using var db = await fabrika.CreateDbContextAsync();
        // Kimliği olan bağlı nesneler zaten kayıtlıdır; yalnızca yeni olanlar eklenir.
        db.ChangeTracker.TrackGraph(varlik, d => d.Entry.State = d.Entry.IsKeySet ? EntityState.Unchanged : EntityState.Added);
        await db.SaveChangesAsync();
    }

    public async Task GuncelleAsync(T varlik)
    {
        await using var db = await fabrika.CreateDbContextAsync();
        db.Entry(varlik).State = EntityState.Modified;
        await db.SaveChangesAsync();
    }

    public async Task SilAsync(int id)
    {
        await using var db = await fabrika.CreateDbContextAsync();
        if (await db.Set<T>().FindAsync(id) is not { } varlik) return;
        db.Remove(varlik);
        await db.SaveChangesAsync();
    }
}

public class EfDavaDeposu(IDbContextFactory<ThemisDbContext> fabrika) : EfDepo<Dava>(fabrika), IDavaDeposu
{
    protected override IQueryable<Dava> Sorgu(ThemisDbContext db) => db.Davalar
        .AsNoTrackingWithIdentityResolution()
        .AsSplitQuery()
        .Include(d => d.Muvekkil).Include(d => d.Avukat)
        .Include(d => d.Durusmalar).Include(d => d.Gorevler)
        .Include(d => d.Notlar).Include(d => d.Hareketler)
        .OrderByDescending(d => d.AcilisTarihi).ThenBy(d => d.Id);
}
