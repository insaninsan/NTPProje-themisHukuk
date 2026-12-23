using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.ML;
using Microsoft.ML.Data;
using Themis.Core.Arayuzler;
using Themis.Core.Davalar;

namespace Themis.YapayZeka;

/// <summary>
/// Olay metninden dava türünü tahmin eden ML.NET modeli. Model, projeye gömülü örnek
/// cümlelerle ilk kullanımda eğitilir; internet ve API anahtarı gerektirmez.
/// </summary>
public class MlDavaSiniflandirici : IDavaSiniflandirici
{
    public class Ornek
    {
        public string Tur { get; set; } = "";
        public string Metin { get; set; } = "";
    }

    private class Sonuc
    {
        [ColumnName("Score")] public float[] Skorlar { get; set; } = [];
    }

    private readonly MLContext _ml = new(seed: 7);
    private readonly Lazy<(PredictionEngine<Ornek, Sonuc> Motor, DavaTuru[] Turler)> _model;
    private readonly object _kilit = new();

    public MlDavaSiniflandirici() => _model = new(Egit);

    public IReadOnlyList<TurTahmini> TahminEt(string olayMetni)
    {
        if (string.IsNullOrWhiteSpace(olayMetni)) return [];

        // PredictionEngine aynı anda birden çok istek için güvenli değildir.
        lock (_kilit)
        {
            var (motor, turler) = _model.Value;
            var skorlar = motor.Predict(new Ornek { Metin = Sadelestir(olayMetni) }).Skorlar;
            return turler.Zip(skorlar, (t, s) => new TurTahmini(t, s)).OrderByDescending(t => t.Guven).ToList();
        }
    }

    /// <summary>5 katlı çapraz doğrulama ile modelin görmediği cümlelerdeki başarısı.</summary>
    public double DogrulukOlc()
    {
        var veri = _ml.Data.LoadFromEnumerable(OrnekleriOku());
        return _ml.MulticlassClassification.CrossValidate(veri, IslemHatti(), numberOfFolds: 5)
            .Average(k => k.Metrics.MicroAccuracy);
    }

    private IEstimator<ITransformer> IslemHatti() =>
        _ml.Transforms.Conversion.MapValueToKey("Label", nameof(Ornek.Tur))
            .Append(_ml.Transforms.Text.FeaturizeText("Features", nameof(Ornek.Metin)))
            .AppendCacheCheckpoint(_ml)
            .Append(_ml.MulticlassClassification.Trainers.SdcaMaximumEntropy());

    private (PredictionEngine<Ornek, Sonuc>, DavaTuru[]) Egit()
    {
        var model = IslemHatti().Fit(_ml.Data.LoadFromEnumerable(OrnekleriOku()));
        var motor = _ml.Model.CreatePredictionEngine<Ornek, Sonuc>(model);

        // Skor dizisinin hangi sırada olduğunu modelin kendisinden öğreniyoruz.
        VBuffer<ReadOnlyMemory<char>> adlar = default;
        motor.OutputSchema["Score"].GetSlotNames(ref adlar);
        return (motor, adlar.DenseValues().Select(a => Enum.Parse<DavaTuru>(a.ToString())).ToArray());
    }

    /// <summary>
    /// Türkçe ekler aynı kelimeyi çok farklı gösterir (tazminat, tazminatımı, tazminatın).
    /// Kelimelerin ilk 5 harfini almak, küçük veri setinde bunları birleştirir.
    /// </summary>
    private static string Sadelestir(string metin) => string.Join(' ',
        Regex.Matches(metin.ToLower(CultureInfo.GetCultureInfo("tr-TR")), @"\p{L}+")
            .Select(m => m.Value).Where(k => k.Length > 2).Select(k => k.Length > 5 ? k[..5] : k));

    private static List<Ornek> OrnekleriOku()
    {
        using var akis = Assembly.GetExecutingAssembly().GetManifestResourceStream("egitim-verisi.tsv")!;
        using var okuyucu = new StreamReader(akis);
        return okuyucu.ReadToEnd()
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(satir => satir.Split('\t'))
            .Select(p => new Ornek { Tur = p[0], Metin = Sadelestir(p[1]) })
            .ToList();
    }
}
