namespace MauiApp1;

public partial class RenkPage : ContentPage
{
    private readonly Random _random = new();

    public RenkPage()
    {
        InitializeComponent();
        RengiGuncelle();
    }

    private void OnRenkSliderChanged(object sender, ValueChangedEventArgs e)
    {
        RengiGuncelle();
    }


    private void RengiGuncelle()
    {
        if (RedSlider == null || GreenSlider == null || BlueSlider == null)
            return;

        int r = (int)Math.Round(RedSlider.Value);
        int g = (int)Math.Round(GreenSlider.Value);
        int b = (int)Math.Round(BlueSlider.Value);

        RedLabel.Text = r.ToString();
        GreenLabel.Text = g.ToString();
        BlueLabel.Text = b.ToString();

        string renkKodu = $"#{r:X2}{g:X2}{b:X2}";
        HexKodLabel.Text = renkKodu;

  
        this.BackgroundColor = Color.FromRgb(r, g, b);
    }


    private async void OnKopyalaClicked(object sender, EventArgs e)
    {
        string renk_kodu = HexKodLabel.Text ?? "#000000";
        await Clipboard.SetTextAsync(renk_kodu);
        await DisplayAlert("Kopyalandý", $"{renk_kodu}", "OK");
    }

    private void OnRastgeleRenkClicked(object sender, EventArgs e)
    {
        RedSlider.Value = _random.Next(0, 256);
        GreenSlider.Value = _random.Next(0, 256);
        BlueSlider.Value = _random.Next(0, 256);
        RengiGuncelle();
    }
}