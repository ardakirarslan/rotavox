namespace TopluTasima.Model;

public class Metro : ITasimaAraci
{
    public string AracTuru => "Metro";
    public int Kapasite { get; }
    public string GuzergahNumarasi { get; }
    public int YolcuSayisi { get; private set; }
    public decimal BirimUcret { get; }
    public decimal ToplamGelir { get; private set; }
    private int odenmemisYolcu;

    public Metro(int kapasite, string guzergahNumarasi, decimal birimUcret)
    {
        if (kapasite <= 0) throw new ArgumentOutOfRangeException(nameof(kapasite));
        if (string.IsNullOrWhiteSpace(guzergahNumarasi))
            throw new ArgumentException("Güzergâh boş bırakılamaz.", nameof(guzergahNumarasi));
        if (birimUcret <= 0) throw new ArgumentOutOfRangeException(nameof(birimUcret));
        Kapasite = kapasite;
        GuzergahNumarasi = guzergahNumarasi.Trim();
        BirimUcret = birimUcret;
    }

    public string YolcuAl()
    {
        if (YolcuSayisi >= Kapasite) throw new InvalidOperationException("Metro kapasitesi doldu.");
        YolcuSayisi++;
        odenmemisYolcu++;
        return "Metro yolcusu turnike alanına alındı; geçiş ücreti bekleniyor.";
    }

    public string UcretTahsilEt()
    {
        if (odenmemisYolcu == 0) throw new InvalidOperationException("Ücreti beklenen yolcu yok.");
        odenmemisYolcu--;
        ToplamGelir += BirimUcret;
        return $"Turnike: {BirimUcret:N2} TL tahsil edildi, geçiş açıldı.";
    }
}
