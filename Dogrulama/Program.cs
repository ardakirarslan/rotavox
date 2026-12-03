using TopluTasima.Model;
using HayvanSesleri.Model;

int kontrol = 0;
void Dogrula(bool kosul, string ad)
{
    if (!kosul) throw new Exception("BAŞARISIZ: " + ad);
    Console.WriteLine("OK: " + ad);
    kontrol++;
}
void HataBekle<T>(Action islem, string ad) where T : Exception
{
    try { islem(); }
    catch (T) { Dogrula(true, ad); return; }
    throw new Exception("Beklenen hata oluşmadı: " + ad);
}

ITasimaAraci[] araclar = [new Otobus(1, "48", 20m), new Metro(1, "M1", 25m)];
foreach (ITasimaAraci a in araclar)
{
    HataBekle<InvalidOperationException>(() => a.UcretTahsilEt(), a.AracTuru + ": yolcusuz tahsilat engeli");
    a.YolcuAl();
    Dogrula(a.YolcuSayisi == 1, a.AracTuru + ": interface üzerinden yolcu alma");
    HataBekle<InvalidOperationException>(() => a.YolcuAl(), a.AracTuru + ": kapasite sınırı");
    Dogrula(a.YolcuSayisi == 1, a.AracTuru + ": başarısız işlem sayacı değiştirmedi");
    string sonuc = a.UcretTahsilEt();
    Dogrula(a.ToplamGelir == a.BirimUcret, a.AracTuru + ": doğru tahsilat");
    Dogrula(sonuc.Contains(a is Otobus ? "Kart okuyucu" : "Turnike"), a.AracTuru + ": farklı davranış");
    HataBekle<InvalidOperationException>(() => a.UcretTahsilEt(), a.AracTuru + ": mükerrer tahsilat engeli");
    Dogrula(a.ToplamGelir == a.BirimUcret, a.AracTuru + ": gelir değişmedi");
}
HataBekle<ArgumentOutOfRangeException>(() => new Otobus(0, "48", 20), "Geçersiz kapasite");
HataBekle<ArgumentException>(() => new Metro(10, " ", 20), "Boş güzergâh");
HataBekle<ArgumentOutOfRangeException>(() => new Metro(10, "M1", -1), "Negatif ücret");
Hayvan[] hayvanlar = [new Kopek("Karabaş"), new Ordek("Minik")];
Dogrula(typeof(Hayvan).IsAbstract, "Hayvan abstract sınıf");
Dogrula(hayvanlar[0].SesCikar() == "Hav hav!", "Hayvan referansından köpek sesi");
Dogrula(hayvanlar[1].SesCikar() == "Vak vak!", "Hayvan referansından ördek sesi");
HataBekle<ArgumentException>(() => new Kopek(" "), "Boş hayvan adı");
HataBekle<ArgumentException>(() => hayvanlar[0].SesDosyasiAta("olmayan.wav"), "Eksik ses dosyası");
Console.WriteLine($"Toplam {kontrol} kontrol başarılı.");
