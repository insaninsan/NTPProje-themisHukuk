using Themis.Core.Davalar;
using Themis.Core.Varliklar;

namespace Themis.Data;

/// <summary>
/// Demo için tamamen uydurma kayıtlar. Tarihler bugüne göre hesaplanır,
/// böylece pano ve takvim her açılışta dolu görünür.
/// </summary>
public static class OrnekVeri
{
    public static void Yukle(ThemisDbContext db, DateTime bugun)
    {
        if (db.Avukatlar.Any()) return;
        bugun = bugun.Date;
        DateTime Gun(int fark, int saat = 0, int dakika = 0)
        {
            var t = bugun.AddDays(fark);
            // Duruşmalar hafta sonuna ve yılbaşına denk gelmesin.
            if (saat > 0) while (t.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday || t is { Month: 1, Day: 1 }) t = t.AddDays(1);
            return t.AddHours(saat).AddMinutes(dakika);
        }

        var defne = new Avukat { AdSoyad = "Defne Karaca", Telefon = "0500 000 00 01", Eposta = "defne@themis.example", Uzmanlik = "Ceza hukuku" };
        var baris = new Avukat { AdSoyad = "Barış Tunalı", Telefon = "0500 000 00 02", Eposta = "baris@themis.example", Uzmanlik = "İş hukuku" };
        var ilgaz = new Avukat { AdSoyad = "Ilgaz Sezer", Telefon = "0500 000 00 03", Eposta = "ilgaz@themis.example", Uzmanlik = "Aile ve icra hukuku" };

        Muvekkil M(string ad, int no, string adres) => new()
        { AdSoyad = ad, Telefon = $"0500 000 01 {no:00}", Eposta = $"muvekkil{no}@ornek.example", Adres = adres };
        var tuna = M("Tuna Erdem", 1, "Elazığ, Merkez");
        var selin = M("Selin Aksoy", 2, "Malatya, Battalgazi");
        var kerem = M("Kerem Yalın", 3, "Elazığ, Kovancılar");
        var nil = M("Nil Özgen", 4, "Diyarbakır, Kayapınar");
        var poyraz = M("Poyraz Lojistik Ltd.", 5, "Elazığ, OSB");
        var asya = M("Asya Demirel", 6, "Bingöl, Merkez");
        var mavi = M("Mavi Yapı A.Ş.", 7, "Ankara, Çankaya");

        var y = bugun.Year;
        db.AddRange(
            new CezaDavasi
            {
                DosyaNo = $"{y}/114 E.", Baslik = "Depo hırsızlığı isnadı", Mahkeme = "2. Asliye Ceza Mahkemesi", TutukluMu = true,
                Durum = DavaDurumu.DevamEdiyor, AcilisTarihi = Gun(-96), VekaletUcreti = 60_000, Muvekkil = tuna, Avukat = defne,
                Aciklama = "Müvekkil, çalıştığı depodan elektronik malzeme çalmakla suçlanıyor. Olay saatinde şehir dışında olduğunu söylüyor. Kamera kaydındaki kişinin yüzü seçilemiyor.",
                Durusmalar = [new() { Baslangic = Gun(1, 10), SureDakika = 45, Salon = "Salon 3", Aciklama = "Tanık dinlenecek" }, new() { Baslangic = Gun(-40, 11), Salon = "Salon 3", Aciklama = "İlk duruşma yapıldı" }],
                Gorevler = [new() { Baslik = "Tahliye talebini hazırla", SonTarih = Gun(0) }, new() { Baslik = "Otobüs bileti kaydını dosyaya sun", SonTarih = Gun(-2) }, new() { Baslik = "İddianameyi incele", SonTarih = Gun(-60), Tamamlandi = true }],
                Notlar = [new() { Tarih = Gun(-38), Metin = "İlk duruşmada tutukluluğun devamına karar verildi. Mahkeme kamera kaydı için bilirkişi incelemesi istedi." }, new() { Tarih = Gun(-9), Metin = "Bilirkişi raporu geldi. Raporda görüntüdeki kişinin kimliğinin kesin tespit edilemediği yazıyor. Bu rapor tahliye talebinin ana dayanağı olacak." }, new() { Tarih = Gun(-3), Metin = "Müvekkilin kardeşi otobüs biletinin ekran görüntüsünü iletti. Firmadan resmi yolcu kaydı istenecek." }],
                Hareketler = [new Tahsilat { Tutar = 25_000, Aciklama = "Peşinat", Tarih = Gun(-95) }, new Masraf { Tutar = 3_200, Aciklama = "Bilirkişi ücreti", Tarih = Gun(-30) }]
            },
            new IsDavasi
            {
                DosyaNo = $"{y}/287 E.", Baslik = "Kıdem ve fazla mesai alacağı", Mahkeme = "1. İş Mahkemesi", ArabuluculukTamam = true,
                IseGiris = Gun(-2600), IstenCikis = Gun(-210), DavaDegeri = 385_000, Durum = DavaDurumu.DevamEdiyor, AcilisTarihi = Gun(-150), VekaletUcreti = 45_000, Muvekkil = selin, Avukat = baris,
                Aciklama = "Müvekkil yedi yıla yakın çalıştığı işyerinden bildirim yapılmadan çıkarıldı. Kıdem tazminatı ve ödenmeyen fazla mesai ücreti talep ediliyor.",
                Durusmalar = [new() { Baslangic = Gun(3, 9, 30), Salon = "Salon 1", Aciklama = "Bilirkişi raporuna itirazlar" }],
                Gorevler = [new() { Baslik = "Bilirkişi raporuna itiraz dilekçesi", SonTarih = Gun(2) }, new() { Baslik = "Bordroları topla", SonTarih = Gun(-90), Tamamlandi = true }],
                Notlar = [new() { Tarih = Gun(-120), Metin = "Arabuluculukta işveren 90.000 TL teklif etti. Müvekkil teklifi kabul etmedi." }, new() { Tarih = Gun(-8), Metin = "Bilirkişi raporu fazla mesaiyi haftada 6 saat olarak hesapladı. Tanık beyanlarına göre bu süre 11 saat olmalı, itiraz edilecek." }],
                Hareketler = [new Tahsilat { Tutar = 15_000, Aciklama = "Peşinat", Tarih = Gun(-148) }, new Tahsilat { Tutar = 10_000, Aciklama = "2. taksit", Tarih = Gun(-62) }, new Masraf { Tutar = 4_750, Aciklama = "Harç ve gider avansı", Tarih = Gun(-150) }]
            },
            new AileDavasi
            {
                DosyaNo = $"{y}/402 E.", Baslik = "Çekişmeli boşanma ve velayet", Mahkeme = "3. Aile Mahkemesi", CocukSayisi = 2,
                Durum = DavaDurumu.DevamEdiyor, AcilisTarihi = Gun(-74), VekaletUcreti = 70_000, Muvekkil = nil, Avukat = ilgaz,
                Aciklama = "Taraflar on bir yıllık evli. Müvekkil iki çocuğun velayetini ve nafaka talep ediyor. Karşı taraf ortak velayet istiyor.",
                Durusmalar = [new() { Baslangic = Gun(6, 14), SureDakika = 60, Salon = "Salon 2", Aciklama = "Sosyal inceleme raporu görüşülecek" }],
                Gorevler = [new() { Baslik = "Tanık listesini teslim et", SonTarih = Gun(-1) }, new() { Baslik = "Okul kayıtlarını iste", SonTarih = Gun(5) }],
                Notlar = [new() { Tarih = Gun(-20), Metin = "Pedagog görüşmesi yapıldı. Çocuklar okul düzeninin değişmesini istemiyor." }],
                Hareketler = [new Tahsilat { Tutar = 30_000, Aciklama = "Peşinat", Tarih = Gun(-73) }, new Masraf { Tutar = 2_100, Aciklama = "Harç", Tarih = Gun(-74) }]
            },
            new IcraDosyasi
            {
                DosyaNo = $"{y}/5561 İcra", Baslik = "Ödenmeyen nakliye faturaları", Mahkeme = "4. İcra Dairesi", DavaDegeri = 212_400, YillikFaizYuzde = 48, ItirazVar = true,
                Durum = DavaDurumu.DevamEdiyor, AcilisTarihi = Gun(-58), VekaletUcreti = 28_000, Muvekkil = poyraz, Avukat = ilgaz,
                Aciklama = "Borçlu firma üç nakliye faturasını ödemedi. Takip başlatıldı, borçlu borcun tamamına itiraz etti.",
                Gorevler = [new() { Baslik = "İtirazın iptali davasını değerlendir", SonTarih = Gun(3) }, new() { Baslik = "Teslim irsaliyelerini topla", SonTarih = Gun(1) }],
                Notlar = [new() { Tarih = Gun(-15), Metin = "Borçlu malların eksik teslim edildiğini öne sürüyor. İmzalı irsaliyeler bu iddiayı çürütüyor." }],
                Hareketler = [new Tahsilat { Tutar = 28_000, Aciklama = "Vekâlet ücreti", Tarih = Gun(-57) }, new Masraf { Tutar = 1_950, Aciklama = "Takip harcı", Tarih = Gun(-58) }]
            },
            new IsDavasi
            {
                DosyaNo = $"{y}/310 E.", Baslik = "İşe iade talebi", Mahkeme = "2. İş Mahkemesi", ArabuluculukTamam = false,
                IseGiris = Gun(-1400), IstenCikis = Gun(-25), DavaDegeri = 140_000, Durum = DavaDurumu.Hazirlik, AcilisTarihi = Gun(-12), VekaletUcreti = 35_000, Muvekkil = kerem, Avukat = baris,
                Aciklama = "Müvekkil performans düşüklüğü gerekçesiyle işten çıkarıldı. Savunması alınmadı, daha önce yazılı uyarı almadı.",
                Gorevler = [new() { Baslik = "Arabuluculuk başvurusunu yap", SonTarih = Gun(2) }, new() { Baslik = "Fesih bildirimini temin et", SonTarih = Gun(4) }],
                Hareketler = [new Tahsilat { Tutar = 12_000, Aciklama = "Peşinat", Tarih = Gun(-11) }]
            },
            new AileDavasi
            {
                DosyaNo = $"{y}/433 E.", Baslik = "Anlaşmalı boşanma", Mahkeme = "1. Aile Mahkemesi", AnlasmaliMi = true,
                Durum = DavaDurumu.DevamEdiyor, AcilisTarihi = Gun(-30), VekaletUcreti = 30_000, Muvekkil = asya, Avukat = ilgaz,
                Aciklama = "Taraflar protokol üzerinde anlaştı. Çocuk yok, mal paylaşımı tamamlandı.",
                Durusmalar = [new() { Baslangic = Gun(9, 11), SureDakika = 30, Salon = "Salon 1", Aciklama = "Protokolün onayı" }],
                Hareketler = [new Tahsilat { Tutar = 30_000, Aciklama = "Vekâlet ücreti", Tarih = Gun(-29) }]
            },
            new CezaDavasi
            {
                DosyaNo = $"{y}/198 E.", Baslik = "İnternet dolandırıcılığı şikâyeti", Mahkeme = "1. Ağır Ceza Mahkemesi",
                Durum = DavaDurumu.DevamEdiyor, AcilisTarihi = Gun(-120), VekaletUcreti = 40_000, Muvekkil = asya, Avukat = defne,
                Aciklama = "Müvekkil sahte bir satış sitesine para gönderdi. Banka kayıtları ve yazışmalar dosyada.",
                Durusmalar = [new() { Baslangic = Gun(13, 10, 30), Salon = "Salon 5" }],
                Gorevler = [new() { Baslik = "Banka dekontlarını onaylat", SonTarih = Gun(8) }],
                Hareketler = [new Tahsilat { Tutar = 20_000, Aciklama = "Peşinat", Tarih = Gun(-119) }, new Masraf { Tutar = 850, Aciklama = "Tebligat gideri", Tarih = Gun(-90) }]
            },
            new IcraDosyasi
            {
                DosyaNo = $"{y}/6120 İcra", Baslik = "Senet alacağı takibi", Mahkeme = "2. İcra Dairesi", DavaDegeri = 95_000, YillikFaizYuzde = 48,
                Durum = DavaDurumu.DevamEdiyor, AcilisTarihi = Gun(-35), VekaletUcreti = 15_000, Muvekkil = mavi, Avukat = ilgaz,
                Aciklama = "Vadesi geçmiş senet için takip başlatıldı. Borçlu taksit teklif ediyor.",
                Hareketler = [new Tahsilat { Tutar = 15_000, Aciklama = "Vekâlet ücreti", Tarih = Gun(-34) }, new Masraf { Tutar = 980, Aciklama = "Takip harcı", Tarih = Gun(-35) }]
            },
            new IsDavasi
            {
                DosyaNo = $"{y - 1}/901 E.", Baslik = "İş kazası tazminatı", Mahkeme = "1. İş Mahkemesi", ArabuluculukTamam = true,
                IseGiris = Gun(-1900), IstenCikis = Gun(-480), DavaDegeri = 520_000, Durum = DavaDurumu.Kapandi, AcilisTarihi = Gun(-430), VekaletUcreti = 80_000, Muvekkil = kerem, Avukat = baris,
                Aciklama = "Dava kısmen kabul edildi ve karar kesinleşti.",
                Hareketler = [new Tahsilat { Tutar = 50_000, Aciklama = "Ara ödeme", Tarih = Gun(-100) }, new Tahsilat { Tutar = 36_000, Aciklama = "Son ödeme", Tarih = Gun(-28) }, new Masraf { Tutar = 6_000, Aciklama = "Kusur raporu ücreti", Tarih = Gun(-125) }]
            });
        db.SaveChanges();
    }
}
