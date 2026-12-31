using System.Globalization;
using Anthropic;
using DevExpress.Blazor.Localization;
using Microsoft.EntityFrameworkCore;
using Themis.Core.Arayuzler;
using Themis.Core.Servisler;
using Themis.Data;
using Themis.Web.Components;
using Themis.Web.Yardimcilar;
using Themis.YapayZeka;

var kultur = CultureInfo.GetCultureInfo("tr-TR");
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = kultur;

// Kurulu sürüm: adres sabittir. Uygulama zaten açıksa ikinci kez başlatmak yerine tarayıcı açılır.
var kurulu = KuruluSurum.Mi;
if (kurulu && KuruluSurum.ZatenCalisiyor())
{
    KuruluSurum.TarayiciyiAc();
    return;
}

var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = args, ContentRootPath = kurulu ? AppContext.BaseDirectory : null });
if (kurulu) builder.WebHost.UseUrls(KuruluSurum.Adres);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddDevExpressBlazor();
builder.Services.AddSingleton<IDxLocalizationService, TurkceCeviri>();

// Veri erişimi
var veriKlasoru = kurulu ? KuruluSurum.VeriKlasoru : Path.Combine(builder.Environment.ContentRootPath, "veri");
Directory.CreateDirectory(veriKlasoru);
builder.Services.AddDbContextFactory<ThemisDbContext>(o => o.UseSqlite($"Data Source={Path.Combine(veriKlasoru, "themis.db")}"));
builder.Services.AddSingleton(typeof(IDepo<>), typeof(EfDepo<>));
builder.Services.AddSingleton<IDavaDeposu, EfDavaDeposu>();

// İş mantığı
builder.Services.AddSingleton<DavaServisi>();
builder.Services.AddSingleton<DurusmaServisi>();
builder.Services.AddSingleton<PanoServisi>();
builder.Services.AddSingleton(typeof(KisiServisi<>));

// Yapay zeka: varsayılan yerel. "YapayZeka:Saglayici" = "Claude" yapılırsa bulut kullanılır, yerel yedekte kalır.
builder.Services.AddSingleton<IDavaSiniflandirici, MlDavaSiniflandirici>();
builder.Services.AddSingleton<IAsistan>(sp =>
{
    var yerel = new YerelAsistan();
    if (builder.Configuration["YapayZeka:Saglayici"] != "Claude") return yerel;
    var log = sp.GetRequiredService<ILogger<YedekliAsistan>>();
    return new YedekliAsistan(new ClaudeAsistan(new AnthropicClient()), yerel, h => log.LogWarning(h, "Bulut asistanı hata verdi"));
});

var app = builder.Build();

using (var db = app.Services.GetRequiredService<IDbContextFactory<ThemisDbContext>>().CreateDbContext())
{
    db.Database.EnsureCreated();
    OrnekVeri.Yukle(db, DateTime.Today);
}

if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/Error", createScopeForErrors: true);
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new(kultur), SupportedCultures = [kultur], SupportedUICultures = [kultur], RequestCultureProviders = [],
});
app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
if (kurulu) app.Lifetime.ApplicationStarted.Register(KuruluSurum.TarayiciyiAc);
app.Run();
