namespace MauiApp1;

public partial class VkiPage : ContentPage
{
    public VkiPage()
    {
        InitializeComponent();
        VkiHesapla();
    }

    // Kilo veya boy slider deðeri deðiþtiðinde VKÝ deðerini anlýk yeniden hesaplar
    private void OnDegerChanged(object sender, ValueChangedEventArgs e)
    {
        VkiHesapla();
    }

    // Seçilen kilo ve boya göre VKÝ deðerini ve durum kategorisini günceller
    private void VkiHesapla()
    {
        if (KiloSlider == null || BoySlider == null || KiloLabel == null || BoyLabel == null)
            return;

        double kilo = Math.Round(KiloSlider.Value, 1);
        double boyCm = Math.Round(BoySlider.Value, 0);

        KiloLabel.Text = $"{kilo:F1} kg";
        BoyLabel.Text = $"{boyCm:F0} cm";

        // Boyu santimetreden metreye çevirip VKÝ = kilo / (boy * boy) formülünü uygular
        double boyMetre = boyCm / 100.0;
        double vki = kilo / (boyMetre * boyMetre);

        VkiSonucLabel.Text = $"{vki:F2}";
        VkiDurumLabel.Text = GetVkiDurumu(vki);
    }

    // Ödev kriterindeki VKÝ aralýklarýna göre durumu döndürür
    private static string GetVkiDurumu(double vki)
    {
        if (vki < 16.0)
            return "Ýleri Düzeyde Zayýf";
        if (vki < 17.0)
            return "Orta Düzeyde Zayýf";
        if (vki < 18.5)
            return "Hafif Düzeyde Zayýf";
        if (vki < 25.0)
            return "Normal Kilolu";
        if (vki < 30.0)
            return "Hafif Þiman / Fazla Kilolu";
        if (vki < 35.0)
            return "1. Derecede Obez";
        if (vki < 40.0)
            return "2. Derecede Obez";
        return "3. Derecede Obez / Morbid Obez";
    }
}