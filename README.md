# Themis: Hukuk Bürosu Dava Takip Sistemi

**📄 Proje raporu: [PDF olarak aç](rapor/Themis-Proje-Raporu.pdf) · [Word dosyası](rapor/Themis-Proje-Raporu.docx)**

Müvekkil, dava, duruşma, görev ve hesap kayıtlarını tek yerde tutan bir büro uygulaması. Nesne Tabanlı Programlama dersi dönem projesidir. Örnek kayıtların tamamı uydurmadır; uygulama hukuki tavsiye vermez.

![Pano ekranı](docs/ekranlar/pano.jpg)

## Özellikler

- **Öncelik panosu:** Açık davaları 0-100 arası puanlar ve nedenini yazar (ör. "Duruşma yarın", "Müvekkil tutuklu").
- **Dava yönetimi:** Dört dava türü, türe özel alanlar, gerekli belgeler için otomatik görevler, Excel'e ve PDF'e aktarma.
- **Duruşma takvimi:** Duruşma sürüklenerek taşınır. Avukatın başka duruşmasıyla çakışan saat kabul edilmez.
- **Hesap takibi:** Vekâlet ücreti, masraf ve tahsilattan kalan borç hesaplanır.
- **Yapay zeka:** Olay metninden dava türü tahmini, dosya özeti ve soru-cevap asistanı.

## Teknolojiler

C# / .NET 8, Blazor Server, DevExpress Blazor 25.1, Entity Framework Core 8, SQLite, ML.NET, Anthropic C# SDK (isteğe bağlı), xUnit

## Çalıştırma

1. [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) kurun.
2. Proje klasöründe çalıştırın:

   ```bash
   dotnet run --project src/Themis.Web --launch-profile http
   ```

3. Tarayıcıda <http://localhost:5276> adresini açın.

Veritabanı ilk açılışta `src/Themis.Web/veri/themis.db` olarak örnek verilerle oluşur. Sıfırlamak için uygulamayı kapatıp `veri` klasörünü silin.

DevExpress lisans anahtarı yoksa üstte değerlendirme şeridi görünür. Deneme anahtarını [DevExpress](https://www.devexpress.com/products/try/) hesabınızdan indirip derleme uyarısında yazan klasöre koyun. Anahtarı repoya eklemeyin.

### Windows kurulum dosyası

`Themis-Kurulum.exe` 64 bit Windows için hazırlanır ve hedef bilgisayarda .NET gerektirmez. macOS'ta üretmek için:

```bash
brew install makensis
./kurulum/hazirla.sh
```

Dosya `kurulum/cikti` klasöründe oluşur. Kurulu sürümün kayıtları `%LOCALAPPDATA%\Themis\veri` klasöründedir. DevExpress'in deneme sürümü yeniden dağıtıma izin vermediği için kurulum dosyası repoya eklenmez.

### Testler


```bash
dotnet test
```

## Mimari

| Proje | Görevi |
|---|---|
| `Themis.Core` | Sınıflar, iş kuralları, arayüzler. Veritabanını ve ekranı tanımaz. |
| `Themis.Data` | EF Core, depolar, örnek veri |
| `Themis.YapayZeka` | ML.NET modeli, yerel asistan ve Claude asistanı |
| `Themis.Web` | DevExpress ekranları |
| `Themis.Tests` | Birim ve veritabanı testleri |

### OOP kavramları nerede?

| Kavram | Örnek |
|---|---|
| Soyut sınıf, kalıtım | `Varlik` → `Dava` → `CezaDavasi`, `IsDavasi`, `AileDavasi`, `IcraDosyasi` |
| Çok biçimlilik | `TahminiMasraf()`, `GerekliBelgeler`, `TureOzelNedenler()`, `FinansHareketi.BorcEtkisi` |
| Kapsülleme | `Kisi.Eposta`, `Dava.DavaDegeri` gibi doğrulama yapan property'ler |
| Arayüz | `IDepo<T>`, `IAsistan`, `IDavaSiniflandirici` |
| Generic | `EfDepo<T>`, `KisiServisi<T>`, `KisiSayfasi<T>` |
| Koleksiyonlar | `DavaFabrikasi` içindeki `Dictionary<DavaTuru, Func<Dava>>`, davaya bağlı `List<T>`'ler |
| İstisna yönetimi | `ThemisHatasi` ve alt sınıfları, `SayfaTemeli.DeneAsync` |
| Tasarım desenleri | Factory (`DavaFabrikasi`), Repository (`EfDepo<T>`), Decorator (`YedekliAsistan`) |

### Veritabanı

```mermaid
erDiagram
    MUVEKKILLER ||--o{ DAVALAR : acar
    AVUKATLAR ||--o{ DAVALAR : yurutur
    DAVALAR ||--o{ DURUSMALAR : icerir
    DAVALAR ||--o{ GOREVLER : icerir
    DAVALAR ||--o{ NOTLAR : icerir
    DAVALAR ||--o{ FINANSHAREKETLERI : icerir
```

Dava türleri tek tabloda tutulur (TPH); `DavaTuru` sütunu satırın hangi sınıf olduğunu belirtir. Davası olan müvekkil veya avukat silinemez. Dava silinince ona bağlı kayıtlar da silinir.

## Yapay zeka

- **Tür tahmini:** ML.NET modeli 80 örnek cümleyle uygulama içinde eğitilir. 5 katlı çapraz doğrulamada doğruluğu yaklaşık %78'dir. Sonuç yalnızca öneridir, seçimi kullanıcı yapar.
- **Yerel asistan (varsayılan):** Bir dil modeli değildir. Özet için önemli cümleleri seçer, soruları anahtar kelimelerle eşleştirip kayıtlardan cevaplar. İnternet gerektirmez.
- **Claude asistanı (isteğe bağlı):** Serbest sorulara da cevap verir. Hata olursa yerel asistan devralır. Açmak için:

  ```bash
  ant auth login   # or set ANTHROPIC_API_KEY, ant CLI: https://platform.claude.com/docs/en/cli-sdks-libraries/cli/quickstart
  YapayZeka__Saglayici=Claude dotnet run --project src/Themis.Web --launch-profile http
  ```

  Bu modda dava kayıtları Anthropic'e gönderilir ve kullanım ücretlidir. Kayıtlı müvekkil ve avukat adları, telefon, e-posta ve kimlik numaraları önce maskelenir. Serbest metindeki diğer adlar maskelenmez, bu yüzden gerçek dosyalarla kullanmayın.

## Bilinen sınırlar

- Kullanıcı girişi yoktur; tek bilgisayarda yerel kullanım içindir.
- Masraf katsayıları örnektir, resmî harç tarifesi değildir.

## Yapay zeka araçlarının kullanımı

Projenin ilk sürümünün kodu, PDF çıktısı ve kurulum betiği Claude Code adlı yapay zeka aracıyla hazırlanmıştır.
