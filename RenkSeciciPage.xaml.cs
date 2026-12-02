namespace GörselProgramlama_Odev2;

public partial class RenkSeciciPage : ContentPage
{
    // Rastgele renk üretimi için Random nesnesi
    private readonly Random _random = new Random();

    public RenkSeciciPage()
    {
        InitializeComponent();
        // Başlangıç slider değerlerine göre ilk rengi uygular
        RengiGuncelle();
    }

    // Kırmızı, Yeşil veya Mavi Slider değiştiğinde tetiklenen olay metodu
    private void OnRgbSliderChanged(object sender, ValueChangedEventArgs e)
    {
        RengiGuncelle();
    }

    // RGB değerlerini okuyarak #RRGGBB kodunu oluşturan ve arka planı güncelleyen metot
    private void RengiGuncelle()
    {
        // Validasyon: Değerlerin 0-255 tam sayı aralığında kalmasını garanti altına alır
        int r = Math.Clamp((int)Math.Round(SliderRed.Value), 0, 255);
        int g = Math.Clamp((int)Math.Round(SliderGreen.Value), 0, 255);
        int b = Math.Clamp((int)Math.Round(SliderBlue.Value), 0, 255);

        // Slider yanındaki değer etiketlerinin güncellenmesi
        LblRedDeger.Text = r.ToString();
        LblGreenDeger.Text = g.ToString();
        LblBlueDeger.Text = b.ToString();

        // RGB değerlerinden #RRGGBB formatında Hex renk kodu üretimi
        string renkKodu = $"#{r:X2}{g:X2}{b:X2}";
        LblRenkKodu.Text = renkKodu;

        // Oluşturulan rengin sayfa arka planına ve önizleme kutusuna atanması
        Color secilenRenk = Color.FromRgb(r, g, b);
        this.BackgroundColor = secilenRenk;
        BoxRenkOnizleme.BackgroundColor = secilenRenk;
    }

    // Rastgele Renk butonuna basıldığında 0-255 arası rastgele RGB değerleri atar
    private void BtnRastgeleRenk_Clicked(object sender, EventArgs e)
    {
        SliderRed.Value = _random.Next(0, 256);
        SliderGreen.Value = _random.Next(0, 256);
        SliderBlue.Value = _random.Next(0, 256);

        // Değerler atandıktan sonra renk görünümünü günceller
        RengiGuncelle();
    }

    // Kopyala butonuna basıldığında üretilen Hex renk kodunu panoya kopyalar
    private async void BtnKopyala_Clicked(object sender, EventArgs e)
    {
        string renk_kodu = LblRenkKodu.Text;

        // Validasyon: Renk kodu boş değilse panoya kopyalama işlemini gerçekleştirir
        if (!string.IsNullOrWhiteSpace(renk_kodu))
        {
            await Clipboard.SetTextAsync(renk_kodu);
            await DisplayAlert("Kopyalandı", $"{renk_kodu}", "OK");
        }
    }
}