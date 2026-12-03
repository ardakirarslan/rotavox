using TopluTasima.Model;

namespace TopluTasima.WinForms;

public class AnaForm : Form
{
    private readonly List<ITasimaAraci> araclar = new();
    private readonly ComboBox tur = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
    private readonly TextBox guzergah = new() { Width = 130, Text = "48-1" };
    private readonly NumericUpDown kapasite = new() { Minimum = 1, Maximum = 2000, Value = 45, Width = 90 };
    private readonly NumericUpDown ucret = new() { Minimum = 1, Maximum = 1000, Value = 20, DecimalPlaces = 2, Width = 100 };
    private readonly ListBox aracListesi = new() { Dock = DockStyle.Fill, IntegralHeight = false };
    private readonly ListBox gecmis = new() { Dock = DockStyle.Fill, IntegralHeight = false, HorizontalScrollbar = true };
    private readonly Label bilgi = new() { Dock = DockStyle.Fill, AutoSize = false, Padding = new Padding(8) };

    public AnaForm()
    {
        Text = "Toplu Taşıma Yönetimi - Interface";
        ClientSize = new Size(940, 640);
        MinimumSize = new Size(880, 600);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
        BackColor = Color.FromArgb(246, 248, 251);
        tur.Items.AddRange(["Otobüs", "Metro"]);
        tur.SelectedIndex = 0;

        var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20), ColumnCount = 1, RowCount = 7 };
        foreach (int yukseklik in new[] { 48, 30, 78, 160, 66, 48 })
            duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        duzen.Controls.Add(new Label { Text = "TOPLU TAŞIMA YÖNETİMİ", Font = new Font(Font, FontStyle.Bold), AutoSize = true }, 0, 0);
        duzen.Controls.Add(new Label { Text = "ITasimaAraci • Otobüs kart okuyucu / Metro turnike", AutoSize = true }, 0, 1);
        var giris = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        giris.Controls.AddRange([Alan("Araç türü", tur), Alan("Güzergâh", guzergah), Alan("Kapasite", kapasite), Alan("Ücret (TL)", ucret), Buton("Araç ekle", AracEkle)]);
        duzen.Controls.Add(giris, 0, 2);
        duzen.Controls.Add(aracListesi, 0, 3);
        duzen.Controls.Add(bilgi, 0, 4);
        var islemler = new FlowLayoutPanel { Dock = DockStyle.Fill };
        islemler.Controls.AddRange([Buton("Yolcu al", () => Islem(a => a.YolcuAl())), Buton("Ücret tahsil et", () => Islem(a => a.UcretTahsilEt()))]);
        duzen.Controls.Add(islemler, 0, 5);
        duzen.Controls.Add(gecmis, 0, 6);
        Controls.Add(duzen);
        aracListesi.SelectedIndexChanged += (_, _) => BilgiGuncelle();
        araclar.Add(new Otobus(45, "48-1", 20));
        araclar.Add(new Metro(300, "M1", 25));
        ListeGuncelle(0);
    }

    private static Control Alan(string baslik, Control kontrol)
    {
        var panel = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, Width = kontrol.Width + 12, Height = 72, WrapContents = false };
        panel.Controls.Add(new Label { Text = baslik, AutoSize = true });
        panel.Controls.Add(kontrol);
        return panel;
    }

    private static Button Buton(string metin, Action islem)
    {
        var buton = new Button { Text = metin, AutoSize = true, Height = 36, MinimumSize = new Size(110, 36), Margin = new Padding(3, 7, 8, 3) };
        buton.Click += (_, _) => islem();
        return buton;
    }

    private void AracEkle()
    {
        try
        {
            ITasimaAraci arac = tur.SelectedIndex == 0
                ? new Otobus((int)kapasite.Value, guzergah.Text, ucret.Value)
                : new Metro((int)kapasite.Value, guzergah.Text, ucret.Value);
            araclar.Add(arac);
            ListeGuncelle(araclar.Count - 1);
            gecmis.Items.Add($"{arac.AracTuru} eklendi: {arac.GuzergahNumarasi}");
        }
        catch (ArgumentException hata) { MessageBox.Show(hata.Message, "Bilgileri kontrol edin"); }
    }

    private void Islem(Func<ITasimaAraci, string> islem)
    {
        int secim = aracListesi.SelectedIndex;
        if (secim < 0) { MessageBox.Show("Önce bir araç seçin."); return; }
        try
        {
            // Somut sinifin turunu sorgulamadan interface uzerinden cagrilir.
            ITasimaAraci arac = araclar[secim];
            gecmis.Items.Add($"[{arac.GuzergahNumarasi}] {islem(arac)}");
            gecmis.TopIndex = gecmis.Items.Count - 1;
            ListeGuncelle(secim);
        }
        catch (InvalidOperationException hata) { MessageBox.Show(hata.Message, "İşlem yapılamadı"); }
    }

    private void ListeGuncelle(int secim)
    {
        aracListesi.Items.Clear();
        foreach (ITasimaAraci arac in araclar)
            aracListesi.Items.Add($"{arac.AracTuru} | Hat: {arac.GuzergahNumarasi} | Yolcu: {arac.YolcuSayisi}/{arac.Kapasite}");
        aracListesi.SelectedIndex = secim;
        BilgiGuncelle();
    }

    private void BilgiGuncelle()
    {
        if (aracListesi.SelectedIndex < 0) return;
        ITasimaAraci a = araclar[aracListesi.SelectedIndex];
        bilgi.Text = $"Seçili: {a.AracTuru} / {a.GuzergahNumarasi}     Yolcu: {a.YolcuSayisi}/{a.Kapasite}\nBirim ücret: {a.BirimUcret:N2} TL     Toplam tahsilat: {a.ToplamGelir:N2} TL";
    }
}
