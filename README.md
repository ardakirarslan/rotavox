# Nesne Yönelimli Programlama - Ders Ödevi

1 Aralık 2026 tarihli ders ödevi için iki C# Windows Forms uygulaması.

| Soru | Uygulama | Temel kavram |
| --- | --- | --- |
| 1 | [Toplu Taşıma Yönetimi](TopluTasima) | Interface, ortak sözleşme, polimorfizm |
| 2 | [Hayvan Sesleri](HayvanSesleri) | Abstract sınıf, kalıtım, override |

Model sınıfları ayrı Class Library projelerinde; arayüzler Windows Forms projelerindedir. Harici NuGet paketi kullanılmaz.

## Gereksinimler ve çalıştırma

- Windows 10/11
- .NET 10 SDK; Visual Studio ile açmak için .NET 10 destekleyen sürüm ve masaüstü geliştirme iş yükü

`NesneSonOdev.slnx` çözümünü açıp istediğiniz WinForms projesini başlangıç projesi seçebilirsiniz. Komut satırından:

```powershell
dotnet build NesneSonOdev.slnx -c Release
dotnet run --project TopluTasima/TopluTasima.WinForms
dotnet run --project HayvanSesleri/HayvanSesleri.WinForms
```

## 1. Toplu Taşıma Yönetimi

`ITasimaAraci`, kapasite, güzergâh, yolcu sayısı ve ücret bilgileri ile `YolcuAl()` ve `UcretTahsilEt()` metotlarını tanımlar. Interface üzerinden doğrudan nesne oluşturulamaz. `Otobus` ve `Metro` bu sözleşmeyi ayrı ayrı uygular. UI, araçları `List<ITasimaAraci>` içinde tutar ve işlemleri interface referansıyla çağırır.

1. Hazır araçlardan birini seçin veya tür, güzergâh, kapasite ve ücret girerek araç ekleyin.
2. **Yolcu al** düğmesiyle bir yolcu ekleyin.
3. **Ücret tahsil et** düğmesiyle o yolcunun ücretini tahsil edin.
4. Otobüs kart okuyucu, metro turnike davranışı gösterir. Kapasite aşımı ve aynı yolcu için tekrar tahsilat engellenir.

Bu, ödev için bir işlem simülasyonudur; gerçek ödeme sistemi veya fiziksel turnike bağlantısı içermez.

![Otobüs çalışma ekranı](ekran-goruntuleri/toplu-tasima-otobus.png)
![Metro çalışma ekranı](ekran-goruntuleri/toplu-tasima-metro.png)

## 2. Hayvan Sesleri

`Hayvan` abstract sınıfından doğrudan nesne oluşturulamaz. `Kopek` ve `Ordek`, zorunlu `SesCikar()` metodunu override eder. UI, `Hayvan` referansı üzerinden tek çağrıyla türe uygun metni alır: köpek için **Hav hav!**, ördek için **Vak vak!**.

- Hayvan seçin veya ad ve tür girerek yeni hayvan ekleyin.
- **Ses çıkar / çal**: Türe özgü metni geçmişe ekler; atanmış WAV varsa ayrıca sesi çalar.
- **WAV dosyası seç**: Kendi PCM WAV dosyanızı seçerek hayvana bağlayın. Dosya uygulamanın yerel kayıt klasörüne kopyalanır.
- **Kaydı başlat**, ardından **Durdur ve kaydet**: Varsayılan mikrofonla WAV kaydı yapıp seçili hayvana bağlar. Mikrofonun Windows tarafından kullanılabilir olması gerekir.

Kayıtlar `%LOCALAPPDATA%/NesneSonOdev/HayvanSesleri/Kayitlar` altında saklanır. Bu örnekte hayvan listesi ve dosya eşleştirmeleri oturumluk tutulur; uygulamayı tekrar açınca daha önce kaydedilen WAV dosyasını yeniden seçebilirsiniz. Depoda hazır gerçek hayvan sesi veya kişisel mikrofon kaydı yoktur. WAV atanmadan yalnız sesin metni gösterilir.

![Köpek çalışma ekranı](ekran-goruntuleri/hayvan-sesleri-kopek.png)
![Ördek çalışma ekranı](ekran-goruntuleri/hayvan-sesleri-ordek.png)

## Doğrulama

```powershell
dotnet run --project Dogrulama -c Release
```

- Release derlemesi: 0 uyarı, 0 hata.
- 24 otomatik model kontrolü: interface çağrıları, kapasite, ücret, tekrar tahsilat engeli, abstract sınıf ve türe özgü sesler.
- İki uygulama Windows üzerinde açılıp otobüs/metro tahsilatı ve köpek/ördek davranışları kontrol edildi. Yukarıdaki görüntüler çalışan uygulamalardan alındı.
- Mikrofon kaydı donanıma ve Windows mikrofon erişimine bağlıdır; mikrofonla kayıt testi yapılmadı.

## Teknik kaynaklar

OOP kavramları ders ödevindeki interface ve abstract sınıf gereksinimlerine göre uygulanmıştır. Ek ses dosyası desteği için Windows/.NET API'leri kullanılır:

- [Microsoft: SoundPlayer (WAV çalma)](https://learn.microsoft.com/en-us/dotnet/api/system.media.soundplayer?view=windowsdesktop-10.0)
- [Microsoft: mciSendString (Windows ses kaydı komutları)](https://learn.microsoft.com/en-us/windows/win32/api/mciapi/nf-mciapi-mcisendstringw)

Ses kaydı/çalma bölümü ders PDF'lerindeki örneklerin ötesinde ek uygulamadır.
