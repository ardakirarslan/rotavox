namespace TopluTasima.Model;

// Arayuzun kendisinden nesne olusturulamaz. Her arac bu sozlesmeyi uygular.
public interface ITasimaAraci
{
    string AracTuru { get; }
    int Kapasite { get; }
    string GuzergahNumarasi { get; }
    int YolcuSayisi { get; }
    decimal BirimUcret { get; }
    decimal ToplamGelir { get; }
    string YolcuAl();
    string UcretTahsilEt();
}
