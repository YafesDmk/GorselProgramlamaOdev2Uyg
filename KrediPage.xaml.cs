using System.Globalization;

namespace MauiApp1;

public partial class KrediPage : ContentPage
{
    public KrediPage()
    {
        InitializeComponent();
        KrediTuruPicker.SelectedIndex = 0;
    }

    // Vade slider deðeri deðiþtikçe seçilen ay sayýsýný etikette günceller
    private void OnVadeSliderChanged(object sender, ValueChangedEventArgs e)
    {
        int ay = (int)Math.Round(e.NewValue);
        VadeLabel.Text = $"{ay} Ay";
    }

    // Girilen deðerleri doðrular ve taksit, toplam ödeme ile toplam faizi hesaplar
    private void OnHesaplaClicked(object sender, EventArgs e)
    {
        string tutarText = TutarEntry.Text?.Trim().Replace(',', '.') ?? "";
        string faizText = FaizEntry.Text?.Trim().Replace(',', '.') ?? "";

        // Tutar boþsa veya 0 ve altýndaysa kullanýcýyý uyarýr
        if (!double.TryParse(tutarText, NumberStyles.Any, CultureInfo.InvariantCulture, out double tutar) || tutar <= 0)
        {
            DisplayAlert("Uyarý", "Lütfen 0'dan büyük geçerli bir kredi tutarý girin.", "OK");
            return;
        }

        // Faiz oraný boþsa veya negatifse kullanýcýyý uyarýr
        if (!double.TryParse(faizText, NumberStyles.Any, CultureInfo.InvariantCulture, out double oran) || oran < 0)
        {
            DisplayAlert("Uyarý", "Lütfen geçerli bir faiz oraný girin.", "OK");
            return;
        }

        string krediTuru = KrediTuruPicker.SelectedItem?.ToString() ?? "Ýhtiyaç";
        int vade = (int)Math.Round(VadeSlider.Value);

        // Seçilen kredi türüne göre KKDF ve BSMV vergi oranlarýný alýr
        (double kkdf, double bsmv) = GetVergiOranlari(krediTuru);

        // Kredi formülüne göre brüt faiz, aylýk taksit, toplam ödeme ve toplam faiz hesaplanýr
        double brutFaiz = (oran + (oran * bsmv) + (oran * kkdf)) / 100.0;
        double carpim = Math.Pow(1.0 + brutFaiz, vade);
        double taksit = ((carpim * brutFaiz) / (carpim - 1.0)) * tutar;
        double toplam = taksit * vade;
        double toplamFaiz = toplam - tutar;

        SonucLabel.Text =
            $"Kredi Türü: {krediTuru} Kredisi\n" +
            $"Vade: {vade} Ay\n" +
            $"Aylýk Taksit: {taksit:N2}\n" +
            $"Toplam Ödeme: {toplam:N2}\n" +
            $"Toplam Faiz: {toplamFaiz:N2}";
    }

    // Kredi türüne göre KKDF ve BSMV oranlarýný döndürür
    private static (double kkdf, double bsmv) GetVergiOranlari(string tur)
    {
        return tur switch
        {
            "Konut" => (0.0, 0.0),
            "Taþýt" => (0.15, 0.05),
            "Ticari" => (0.0, 0.05),
            _ => (0.15, 0.10) // Ýhtiyaç kredisi: KKDF %15, BSMV %10
        };
    }
}