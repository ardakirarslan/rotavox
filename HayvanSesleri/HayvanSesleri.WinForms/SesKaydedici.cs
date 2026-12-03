using System.Runtime.InteropServices;
using System.Text;

namespace HayvanSesleri.WinForms;

// Windows'un yerlesik MCI API'si. Dis paket ya da internet gerektirmez.
internal sealed class SesKaydedici : IDisposable
{
    private readonly string takmaAd = "hayvan" + Guid.NewGuid().ToString("N");
    public bool KayitYapiliyor { get; private set; }

    [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
    private static extern int mciSendString(string komut, StringBuilder? sonuc, int boyut, IntPtr pencere);

    [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool mciGetErrorString(int hata, StringBuilder metin, int boyut);

    private static void Komut(string komut)
    {
        int hata = mciSendString(komut, null, 0, IntPtr.Zero);
        if (hata == 0) return;
        var metin = new StringBuilder(256);
        mciGetErrorString(hata, metin, metin.Capacity);
        throw new InvalidOperationException("Ses aygıtı: " + metin);
    }

    public void Baslat()
    {
        if (KayitYapiliyor) throw new InvalidOperationException("Kayıt zaten sürüyor.");
        Komut($"open new type waveaudio alias {takmaAd}");
        try
        {
            Komut($"set {takmaAd} time format milliseconds bitspersample 16 channels 1 samplespersec 22050");
            Komut($"record {takmaAd}");
            KayitYapiliyor = true;
        }
        catch { mciSendString($"close {takmaAd}", null, 0, IntPtr.Zero); throw; }
    }

    public void Kaydet(string dosya)
    {
        if (!KayitYapiliyor) throw new InvalidOperationException("Önce kaydı başlatın.");
        try
        {
            Komut($"stop {takmaAd}");
            Komut($"save {takmaAd} \"{dosya}\"");
        }
        finally { Dispose(); }
    }

    public void Dispose()
    {
        if (!KayitYapiliyor) return;
        mciSendString($"close {takmaAd}", null, 0, IntPtr.Zero);
        KayitYapiliyor = false;
    }
}
