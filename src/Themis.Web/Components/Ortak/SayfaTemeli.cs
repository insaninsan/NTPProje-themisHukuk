using DevExpress.Blazor;
using Microsoft.AspNetCore.Components;
using Themis.Core.Hatalar;

namespace Themis.Web.Components.Ortak;

/// <summary>
/// Sayfaların ortak atası: işlemleri tek yerden çalıştırır, beklenen hataları kullanıcıya
/// anlaşılır mesajla gösterir, beklenmeyenleri günlüğe yazar.
/// </summary>
public abstract class SayfaTemeli : ComponentBase
{
    [Inject] protected IToastNotificationService Bildirim { get; set; } = default!;
    [Inject] protected ILogger<SayfaTemeli> Log { get; set; } = default!;

    protected async Task<bool> DeneAsync(Func<Task> islem, string? basariMesaji = null)
    {
        try
        {
            await islem();
            if (basariMesaji is not null) Goster(basariMesaji, ToastRenderStyle.Success);
            return true;
        }
        catch (ThemisHatasi hata)
        {
            Goster(hata.Message, ToastRenderStyle.Danger);
        }
        catch (Exception hata)
        {
            Log.LogError(hata, "İşlem tamamlanamadı");
            Goster("İşlem tamamlanamadı. Tekrar deneyin; sürerse uygulama günlüğüne bakın.", ToastRenderStyle.Danger);
        }
        return false;
    }

    private void Goster(string mesaj, ToastRenderStyle stil) =>
        Bildirim.ShowToast(new ToastOptions { ProviderName = "Genel", Text = mesaj, RenderStyle = stil, DisplayTime = TimeSpan.FromSeconds(5) });
}
