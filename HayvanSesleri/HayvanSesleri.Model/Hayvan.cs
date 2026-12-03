namespace HayvanSesleri.Model;

public abstract class Hayvan
{
    public string Ad { get; }
    public string? SesDosyasi { get; private set; }
    public abstract string Tur { get; }

    protected Hayvan(string ad)
    {
        if (string.IsNullOrWhiteSpace(ad)) throw new ArgumentException("Hayvan adı boş olamaz.", nameof(ad));
        Ad = ad.Trim();
    }

    public void SesDosyasiAta(string dosya)
    {
        if (string.IsNullOrWhiteSpace(dosya) || !File.Exists(dosya))
            throw new ArgumentException("Ses dosyası bulunamadı.", nameof(dosya));
        if (!string.Equals(Path.GetExtension(dosya), ".wav", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Yalnız WAV dosyası kullanılabilir.", nameof(dosya));
        SesDosyasi = Path.GetFullPath(dosya);
    }

    // Her ture ait somut sinif bu metodu yazmak zorundadir.
    public abstract string SesCikar();
    public override string ToString() => $"{Ad} ({Tur})";
}
