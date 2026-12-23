using DevExpress.Blazor.Localization;

namespace Themis.Web.Yardimcilar;

/// <summary>
/// DevExpress'in Türkçe dil paketi olmadığı için ekranda görünen İngilizce metinleri çevirir.
/// Listede olmayan metin İngilizce kalır.
/// </summary>
public class TurkceCeviri : DxLocalizationService, IDxLocalizationService
{
    private static readonly Dictionary<string, string> Sozluk = new()
    {
        ["Drag a column header here to group by that column"] = "Gruplamak için bir sütun başlığını buraya sürükleyin",
        ["No data to display"] = "Gösterilecek kayıt yok",
        ["Today"] = "Bugün", ["Day"] = "Gün", ["Week"] = "Hafta", ["Work Week"] = "İş haftası", ["Month"] = "Ay",
        ["Day View"] = "Gün", ["Week View"] = "Hafta", ["Work Week View"] = "İş haftası", ["Month View"] = "Ay",
        ["Search"] = "Ara", ["Select All"] = "Tümünü seç", ["(Select All)"] = "(Tümünü seç)", ["Clear"] = "Temizle", ["Clear Filter"] = "Filtreyi temizle",
        ["Apply"] = "Uygula", ["Cancel"] = "Vazgeç", ["OK"] = "Tamam", ["Close"] = "Kapat", ["Save"] = "Kaydet", ["Delete"] = "Sil", ["Edit"] = "Düzenle",
        ["Page"] = "Sayfa", ["of"] = "/", ["All-day"] = "Tüm gün", ["All day"] = "Tüm gün", ["All Day"] = "Tüm gün", ["(Blanks)"] = "(Boş)",
    };

    string? IDxLocalizationService.GetString(string key)
    {
        var metin = base.GetString(key);
        return metin is not null && Sozluk.TryGetValue(metin, out var turkce) ? turkce : metin;
    }
}
