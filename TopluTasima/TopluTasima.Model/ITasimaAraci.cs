namespace TopluTasima.Model;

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
