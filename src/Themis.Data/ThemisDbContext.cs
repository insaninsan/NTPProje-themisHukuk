using Microsoft.EntityFrameworkCore;
using Themis.Core.Davalar;
using Themis.Core.Varliklar;

namespace Themis.Data;

public class ThemisDbContext(DbContextOptions<ThemisDbContext> secenekler) : DbContext(secenekler)
{
    public DbSet<Muvekkil> Muvekkiller => Set<Muvekkil>();
    public DbSet<Avukat> Avukatlar => Set<Avukat>();
    public DbSet<Dava> Davalar => Set<Dava>();
    public DbSet<Durusma> Durusmalar => Set<Durusma>();
    public DbSet<Gorev> Gorevler => Set<Gorev>();
    public DbSet<DavaNotu> Notlar => Set<DavaNotu>();
    public DbSet<FinansHareketi> FinansHareketleri => Set<FinansHareketi>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Muvekkil>().Ignore(m => m.EkBilgi);
        model.Entity<Avukat>().Ignore(a => a.EkBilgi);

        // Kalıtım tek tabloda tutulur (TPH); "DavaTuru" sütunu satırın hangi alt sınıf olduğunu söyler.
        model.Entity<Dava>(dava =>
        {
            dava.HasDiscriminator<string>("DavaTuru")
                .HasValue<CezaDavasi>("Ceza").HasValue<IsDavasi>("Is")
                .HasValue<AileDavasi>("Aile").HasValue<IcraDosyasi>("Icra");
            dava.HasIndex(d => d.DosyaNo).IsUnique();
            dava.Property(d => d.Durum).HasConversion<string>();

            // Davası olan müvekkil veya avukat silinemez.
            dava.HasOne(d => d.Muvekkil).WithMany(m => m.Davalar).HasForeignKey(d => d.MuvekkilId).OnDelete(DeleteBehavior.Restrict);
            dava.HasOne(d => d.Avukat).WithMany(a => a.Davalar).HasForeignKey(d => d.AvukatId).OnDelete(DeleteBehavior.Restrict);

            // Dava silinince ona bağlı kayıtlar da silinir.
            dava.HasMany(d => d.Durusmalar).WithOne(k => k.Dava).HasForeignKey(k => k.DavaId).OnDelete(DeleteBehavior.Cascade);
            dava.HasMany(d => d.Gorevler).WithOne(k => k.Dava).HasForeignKey(k => k.DavaId).OnDelete(DeleteBehavior.Cascade);
            dava.HasMany(d => d.Notlar).WithOne(k => k.Dava).HasForeignKey(k => k.DavaId).OnDelete(DeleteBehavior.Cascade);
            dava.HasMany(d => d.Hareketler).WithOne(k => k.Dava).HasForeignKey(k => k.DavaId).OnDelete(DeleteBehavior.Cascade);
        });
        model.Entity<CezaDavasi>();
        model.Entity<IsDavasi>();
        model.Entity<AileDavasi>();
        model.Entity<IcraDosyasi>();

        model.Entity<FinansHareketi>().HasDiscriminator<string>("HareketTuru")
            .HasValue<Masraf>("Masraf").HasValue<Tahsilat>("Tahsilat");
        model.Entity<Durusma>().HasIndex(d => d.Baslangic);
    }
}
