using System.Globalization;

namespace GörselProgramlama_Odev2;

public partial class KrediHesaplamaPage : ContentPage
{
    public KrediHesaplamaPage()
    {
        InitializeComponent();
        // Başlangıçta varsayılan olarak ilk kredi türünü seçili getirir
        PickerKrediTuru.SelectedIndex = 0;
    }

    // Vade Slider'ı kaydırıldıkça etiketi tam sayı olarak anlık günceller
    private void SliderVade_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        int vadeAy = (int)Math.Round(e.NewValue);
        LblVade.Text = $"{vadeAy} Ay";
    }

    // Hesapla butonuna tıklandığında validasyonları kontrol eder ve kredi hesabını yapar
    private async void BtnHesapla_Clicked(object sender, EventArgs e)
    {
        // 1. Validasyon: Kredi türü seçilmiş mi?
        if (PickerKrediTuru.SelectedIndex == -1 || PickerKrediTuru.SelectedItem == null)
        {
            await DisplayAlert("Eksik Bilgi", "Lütfen bir kredi türü seçiniz.", "Tamam");
            return;
        }

        // 2. Validasyon: Tutar ve faiz oranı boş bırakılmış mı?
        if (string.IsNullOrWhiteSpace(EntryTutar.Text) || string.IsNullOrWhiteSpace(EntryFaiz.Text))
        {
            await DisplayAlert("Eksik Bilgi", "Lütfen kredi tutarı ve faiz oranı alanlarını doldurunuz.", "Tamam");
            return;
        }

        // 3. Validasyon: Sayısal değer kontrolü (hem nokta hem virgül girişini destekler)
        string tutarMetin = EntryTutar.Text.Replace(',', '.');
        string faizMetin = EntryFaiz.Text.Replace(',', '.');

        bool tutarGecerli = double.TryParse(tutarMetin, NumberStyles.Any, CultureInfo.InvariantCulture, out double tutar);
        bool faizGecerli = double.TryParse(faizMetin, NumberStyles.Any, CultureInfo.InvariantCulture, out double oran);

        if (!tutarGecerli || !faizGecerli)
        {
            await DisplayAlert("Hatalı Giriş", "Lütfen tutar ve faiz oranı için geçerli sayısal değerler giriniz.", "Tamam");
            return;
        }

        // 4. Validasyon: Negatif veya sıfır değer kontrolü
        if (tutar <= 0 || oran <= 0)
        {
            await DisplayAlert("Geçersiz Değer", "Kredi tutarı ve faiz oranı 0'dan büyük olmalıdır.", "Tamam");
            return;
        }

        // Seçilen vade ayını tam sayı olarak alıyoruz
        int vade = (int)Math.Round(SliderVade.Value);

        // Kredi türüne göre KKDF ve BSMV vergi oranlarının belirlenmesi
        double kkdf = 0;
        double bsmv = 0;
        string secilenTur = PickerKrediTuru.SelectedItem.ToString()!;

        switch (secilenTur)
        {
            case "İhtiyaç Kredisi":
                kkdf = 0.15; // %15
                bsmv = 0.10; // %10
                break;
            case "Konut Kredisi":
                kkdf = 0.0;  // %0
                bsmv = 0.0;  // %0
                break;
            case "Taşıt Kredisi":
                kkdf = 0.15; // %15
                bsmv = 0.05; // %5
                break;
            case "Ticari Kredi":
                kkdf = 0.0;  // %0
                bsmv = 0.05; // %5
                break;
        }

        // Ödev dokümanında verilen kredi hesaplama formülleri
        double brutFaiz = ((oran + (oran * bsmv) + (oran * kkdf)) / 100.0);
        double taksit = ((Math.Pow(1 + brutFaiz, vade) * brutFaiz) / (Math.Pow(1 + brutFaiz, vade) - 1)) * tutar;
        double toplam = taksit * vade;
        double toplamFaiz = toplam - tutar;

        // Sonuçların para birimi formatında etiketlere yazdırılması
        LblAylikTaksit.Text = $"{taksit:N2} ₺";
        LblToplamOdeme.Text = $"{toplam:N2} ₺";
        LblToplamFaiz.Text = $"{toplamFaiz:N2} ₺";
    }
}