namespace TopluTasima.Model;

public class Otobus : ITasimaAraci
{
    public string AracTuru => "Otobüs";
    public int Kapasite { get; }
    public string GuzergahNumarasi { get; }
    public int YolcuSayisi { get; private set; }
    public decimal BirimUcret { get; }
    public decimal ToplamGelir { get; private set; }
    private int odenmemisYolcu;

    public Otobus(int kapasite, string guzergahNumarasi, decimal birimUcret)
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
        if (YolcuSayisi >= Kapasite) throw new InvalidOperationException("Otobüs kapasitesi doldu.");
        YolcuSayisi++;
        odenmemisYolcu++;
        return "Otobüse bir yolcu alındı; kart okutması bekleniyor.";
    }

    public string UcretTahsilEt()
    {
        if (odenmemisYolcu == 0) throw new InvalidOperationException("Ücreti beklenen yolcu yok.");
        odenmemisYolcu--;
        ToplamGelir += BirimUcret;
        return $"Kart okuyucu: {BirimUcret:N2} TL tahsil edildi.";
    }
}
