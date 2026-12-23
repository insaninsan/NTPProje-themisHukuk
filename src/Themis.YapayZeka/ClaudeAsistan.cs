using System.Text;
using Anthropic;
using Anthropic.Models.Beta.Messages;
using Themis.Core.Arayuzler;
using Themis.Core.Davalar;

namespace Themis.YapayZeka;

/// <summary>Claude API kullanan bulut asistanı. Kimlik bilgisi ortamdan okunur, koda yazılmaz.</summary>
public class ClaudeAsistan(AnthropicClient istemci) : IAsistan
{
    private const string Yonerge =
        """
        Bir hukuk bürosunun dosya takip asistanısın. Yalnızca verilen kayıtlara dayan; kayıtta olmayan
        bilgiyi uydurma, yoksa olmadığını söyle. Hukuki görüş ya da kazanma tahmini verme.
        Köşeli parantezli takma adları (örneğin [MUVEKKIL-1]) aynen koru.
        Türkçe, kısa ve düz metin yaz; madde gerekiyorsa satır başında • kullan.
        """;

    public string Ad => "Claude";

    public Task<AsistanCevabi> OzetleAsync(Dava dava, CancellationToken iptal = default) =>
        SorAsync("Bu dosyayı, duruşmaya girecek avukat için en fazla 5 maddede özetle.", [dava], iptal);

    public Task<AsistanCevabi> CevaplaAsync(string soru, IReadOnlyList<Dava> davalar, CancellationToken iptal = default) =>
        SorAsync(soru, davalar, iptal);

    private async Task<AsistanCevabi> SorAsync(string istek, IReadOnlyList<Dava> davalar, CancellationToken iptal)
    {
        var maske = new Maskeleyici(davalar);
        var icerik = maske.Maskele($"Bugün: {DateTime.Now:yyyy-MM-dd HH:mm}\n\n<kayitlar>\n{Dokum(davalar)}</kayitlar>\n\nİstek: {istek}");

        var yanit = await istemci.Beta.Messages.Create(new MessageCreateParams
        {
            Model = "claude-opus-5-6",
            MaxTokens = 16000,
            System = Yonerge,
            OutputConfig = new BetaOutputConfig { Effort = Effort.Low },
            // İstek güvenlik nedeniyle reddedilirse API uygun başka bir modelle yeniden dener.
            Betas = ["server-side-fallback-2026-07-01"],
            Fallbacks = new Default(),
            Messages = [new BetaUserMessageParam { Content = icerik }],
        }, iptal);

        var metin = string.Concat(yanit.Content.Select(b => b.Value).OfType<BetaTextBlock>().Select(b => b.Text));
        if (string.IsNullOrWhiteSpace(metin)) throw new InvalidOperationException("Claude boş cevap döndürdü.");
        return new AsistanCevabi(maske.GeriKoy(metin.Trim()), Ad);
    }

    private static string Dokum(IEnumerable<Dava> davalar)
    {
        var sb = new StringBuilder();
        foreach (var d in davalar)
        {
            sb.AppendLine($"# {d.DosyaNo} | {d.TurAdi} | {d.Baslik} | durum: {d.Durum}");
            sb.AppendLine($"Müvekkil: {d.Muvekkil?.AdSoyad}; avukat: {d.Avukat?.AdSoyad}; {d.Mahkeme}; kalan borç: {d.KalanBorc} TL");
            sb.AppendLine($"Açıklama: {d.Aciklama}");
            foreach (var x in d.Durusmalar.OrderBy(x => x.Baslangic)) sb.AppendLine($"Duruşma {x.Baslangic:yyyy-MM-dd HH:mm}, {x.Salon}: {x.Aciklama}");
            foreach (var x in d.Gorevler.OrderBy(x => x.SonTarih)) sb.AppendLine($"Görev ({(x.Tamamlandi ? "tamam" : "açık")}, son gün {x.SonTarih:yyyy-MM-dd}): {x.Baslik}");
            foreach (var x in d.Notlar.OrderBy(x => x.Tarih)) sb.AppendLine($"Not {x.Tarih:yyyy-MM-dd}: {x.Metin}");
            sb.AppendLine();
        }
        return sb.ToString();
    }
}
