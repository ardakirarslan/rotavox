using System.Media;
using HayvanSesleri.Model;

namespace HayvanSesleri.WinForms;

public class AnaForm : Form
{
    private readonly List<Hayvan> hayvanlar = new();
    private readonly ListBox liste = new() { Dock = DockStyle.Fill, IntegralHeight = false };
    private readonly ListBox gecmis = new() { Dock = DockStyle.Fill, IntegralHeight = false, HorizontalScrollbar = true };
    private readonly ComboBox tur = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
    private readonly TextBox ad = new() { Text = "Karabaş", Width = 180 };
    private readonly Label durum = new() { Dock = DockStyle.Fill, Padding = new Padding(8) };
    private readonly SesKaydedici kaydedici = new();
    private readonly SoundPlayer oynatici = new();
    private readonly Button kayitBaslat;
    private readonly Button kayitBitir;
    private readonly Button dosyaSec;
    private Hayvan? kayitHayvani;

    public AnaForm()
    {
        Text = "Hayvan Sesleri - Abstract Sınıf";
        ClientSize = new Size(940, 640);
        MinimumSize = new Size(880, 600);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
        BackColor = Color.FromArgb(246, 248, 251);
        tur.Items.AddRange(["Köpek", "Ördek"]);
        tur.SelectedIndex = 0;
        var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20), ColumnCount = 1, RowCount = 7 };
        foreach (int h in new[] { 48, 30, 52, 150, 80, 52 }) duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, h));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        duzen.Controls.Add(new Label { Text = "HAYVAN SESLERİ", Font = new Font(Font, FontStyle.Bold), AutoSize = true }, 0, 0);
        duzen.Controls.Add(new Label { Text = "Hayvan (abstract) • Köpek / Ördek • SesCikar()", AutoSize = true }, 0, 1);
        var giris = new FlowLayoutPanel { Dock = DockStyle.Fill };
        giris.Controls.AddRange([new Label { Text = "Tür:", AutoSize = true, Padding = new Padding(0, 6, 0, 0) }, tur,
            new Label { Text = "Ad:", AutoSize = true, Padding = new Padding(10, 6, 0, 0) }, ad, Buton("Hayvan ekle", Ekle)]);
        duzen.Controls.Add(giris, 0, 2);
        duzen.Controls.Add(liste, 0, 3);
        duzen.Controls.Add(durum, 0, 4);
        var islemler = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        dosyaSec = Buton("WAV dosyası seç", DosyaSec);
        kayitBaslat = Buton("Kaydı başlat", KayitBaslat);
        kayitBitir = Buton("Durdur ve kaydet", KayitBitir);
        kayitBitir.Enabled = false;
        islemler.Controls.AddRange([Buton("Ses çıkar / çal", SesCikar), dosyaSec, kayitBaslat, kayitBitir]);
        duzen.Controls.Add(islemler, 0, 5);
        duzen.Controls.Add(gecmis, 0, 6);
        Controls.Add(duzen);
        liste.SelectedIndexChanged += (_, _) => DurumGuncelle();
        hayvanlar.Add(new Kopek("Karabaş"));
        hayvanlar.Add(new Ordek("Minik"));
        foreach (Hayvan hayvan in hayvanlar) liste.Items.Add(hayvan);
        liste.SelectedIndex = 0;
        FormClosing += (_, e) =>
        {
            if (kaydedici.KayitYapiliyor)
            {
                MessageBox.Show("Kapatmadan önce kaydı durdurup kaydedin.", "Kayıt sürüyor");
                e.Cancel = true;
            }
        };
    }

    private static Button Buton(string metin, Action islem)
    {
        var b = new Button { Text = metin, AutoSize = true, MinimumSize = new Size(120, 36), Margin = new Padding(3, 3, 8, 3) };
        b.Click += (_, _) => islem();
        return b;
    }

    private Hayvan? Secili => liste.SelectedItem as Hayvan;

    private void Ekle()
    {
        try
        {
            Hayvan hayvan = tur.SelectedIndex == 0 ? new Kopek(ad.Text) : new Ordek(ad.Text);
            hayvanlar.Add(hayvan);
            liste.Items.Add(hayvan);
            liste.SelectedIndex = liste.Items.Count - 1;
        }
        catch (ArgumentException hata) { MessageBox.Show(hata.Message, "Bilgileri kontrol edin"); }
    }

    private void SesCikar()
    {
        if (Secili is not Hayvan hayvan) return;
        // Tek cagrida override edilen ture ozel davranis calisir (polimorfizm).
        gecmis.Items.Add($"{hayvan}: {hayvan.SesCikar()}");
        gecmis.TopIndex = gecmis.Items.Count - 1;
        if (hayvan.SesDosyasi is null)
        {
            durum.Text = $"{hayvan.SesCikar()}\nGerçek sesi dinlemek için WAV seçin veya mikrofondan kaydedin.";
            return;
        }
        try
        {
            oynatici.Stop();
            oynatici.SoundLocation = hayvan.SesDosyasi;
            oynatici.Load();
            oynatici.Play();
            durum.Text = $"{hayvan.SesCikar()}\nÇalınıyor: {Path.GetFileName(hayvan.SesDosyasi)}";
        }
        catch (Exception hata) when (hata is IOException or InvalidOperationException or TimeoutException)
        { MessageBox.Show(hata.Message, "Ses çalınamadı"); }
    }

    private void DosyaSec()
    {
        if (Secili is not Hayvan hayvan) return;
        using var sec = new OpenFileDialog { Filter = "PCM WAV dosyası (*.wav)|*.wav", CheckFileExists = true };
        if (sec.ShowDialog() != DialogResult.OK) return;
        try
        {
            using var deneme = new SoundPlayer(sec.FileName);
            deneme.Load();
            string klasor = KayitKlasoru();
            string hedef = Path.Combine(klasor, Guid.NewGuid().ToString("N") + ".wav");
            File.Copy(sec.FileName, hedef);
            hayvan.SesDosyasiAta(hedef);
            DurumGuncelle();
            gecmis.Items.Add($"{hayvan}: WAV dosyası arşive kaydedildi.");
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException or InvalidOperationException or TimeoutException)
        { MessageBox.Show(hata.Message, "Dosya eklenemedi"); }
    }

    private static string KayitKlasoru()
    {
        string yol = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NesneSonOdev", "HayvanSesleri", "Kayitlar");
        Directory.CreateDirectory(yol);
        return yol;
    }

    private void KayitBaslat()
    {
        if (Secili is not Hayvan hayvan) return;
        try
        {
            oynatici.Stop();
            kaydedici.Baslat();
            kayitHayvani = hayvan;
            KayitDurumu(true);
            durum.Text = $"{hayvan} için mikrofon kaydı sürüyor. Bitirmek için Durdur ve kaydet'e basın.";
        }
        catch (InvalidOperationException hata) { MessageBox.Show(hata.Message, "Kayıt başlatılamadı"); }
    }

    private void KayitBitir()
    {
        if (kayitHayvani is null) return;
        try
        {
            string yol = Path.Combine(KayitKlasoru(), Guid.NewGuid().ToString("N") + ".wav");
            kaydedici.Kaydet(yol);
            kayitHayvani.SesDosyasiAta(yol);
            gecmis.Items.Add($"{kayitHayvani}: mikrofon kaydı WAV olarak kaydedildi.");
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException)
        { MessageBox.Show(hata.Message, "Kayıt kaydedilemedi"); }
        finally
        {
            kaydedici.Dispose();
            kayitHayvani = null;
            KayitDurumu(false);
            DurumGuncelle();
        }
    }

    private void KayitDurumu(bool suruyor)
    {
        kayitBaslat.Enabled = !suruyor;
        kayitBitir.Enabled = suruyor;
        dosyaSec.Enabled = !suruyor;
        liste.Enabled = !suruyor;
    }

    private void DurumGuncelle()
    {
        if (Secili is not Hayvan h) return;
        durum.Text = $"Seçili: {h}    Ses: {h.SesCikar()}\n" +
            (h.SesDosyasi is null ? "Henüz WAV yok. Dosya seçebilir veya mikrofondan kaydedebilirsiniz." : "WAV: " + Path.GetFileName(h.SesDosyasi));
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { kaydedici.Dispose(); oynatici.Dispose(); }
        base.Dispose(disposing);
    }
}
