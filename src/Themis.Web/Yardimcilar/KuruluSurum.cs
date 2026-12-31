using System.Diagnostics;
using System.Net.Sockets;

namespace Themis.Web.Yardimcilar;

/// <summary>
/// Kurulum dosyasıyla yüklenen sürümün ayarları. Kurulum, program klasörüne "kurulu.txt" koyar;
/// bu dosya yoksa uygulama kaynak koddan çalışıyor demektir ve burası devreye girmez.
/// </summary>
public static class KuruluSurum
{
    private const int Port = 5276;
    public static readonly string Adres = $"http://localhost:{Port}";

    public static bool Mi => File.Exists(Path.Combine(AppContext.BaseDirectory, "kurulu.txt"));

    /// <summary>Kayıtlar program klasöründen ayrı durur, güncellemede silinmez.</summary>
    public static string VeriKlasoru =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Themis", "veri");

    public static bool ZatenCalisiyor()
    {
        try
        {
            using var istemci = new TcpClient();
            istemci.Connect("localhost", Port);
            return true;
        }
        catch (SocketException)
        {
            return false;
        }
    }

    public static void TarayiciyiAc()
    {
        try
        {
            Process.Start(new ProcessStartInfo(Adres) { UseShellExecute = true });
        }
        catch (Exception)
        {
            Console.WriteLine($"Tarayıcı açılamadı. Şu adresi elle açın: {Adres}");
        }
    }
}
