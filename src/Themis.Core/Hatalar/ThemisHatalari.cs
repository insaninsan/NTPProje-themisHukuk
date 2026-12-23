namespace Themis.Core.Hatalar;

/// <summary>Uygulamanın kendi hatalarının atası. Mesajları doğrudan kullanıcıya gösterilebilir.</summary>
public abstract class ThemisHatasi(string mesaj) : Exception(mesaj);

/// <summary>Bir alana geçersiz değer verildiğinde fırlatılır.</summary>
public class DogrulamaHatasi(string mesaj) : ThemisHatasi(mesaj);

/// <summary>Bir avukata çakışan iki duruşma verilmeye çalışıldığında fırlatılır.</summary>
public class DurusmaCakismasiHatasi(string mesaj) : ThemisHatasi(mesaj);

/// <summary>İşlem, veriler arasındaki bir kuralı bozacağı için reddedildiğinde fırlatılır.</summary>
public class IsKuraliHatasi(string mesaj) : ThemisHatasi(mesaj);
