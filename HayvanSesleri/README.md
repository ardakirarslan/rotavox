# Soru 2 - Hayvan Sesleri

`HayvanSesleri.Model/Hayvan.cs`: Abstract sınıf ve zorunlu `SesCikar()` metodu.

`HayvanSesleri.Model/Kopek.cs` ve `Ordek.cs`: Kalıtım ve override.

`HayvanSesleri.WinForms/AnaForm.cs`: Hayvan seçme, ses metnini gösterme, WAV bağlama ve çalma.

`HayvanSesleri.WinForms/SesKaydedici.cs`: Windows MCI ile mikrofon kaydı.

```powershell
dotnet run --project HayvanSesleri.WinForms
```

Komutu bu klasörde çalıştırın. Gerçek sesi çalmak için WAV seçin veya mikrofondan kaydedin. Depoda hazır hayvan sesi bulunmaz. Diğer ayrıntılar için [ana açıklamaya](../README.md) bakın.
