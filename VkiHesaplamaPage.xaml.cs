namespace GörselProgramlama_Odev2;

public partial class VkiHesaplamaPage : ContentPage
{
    public VkiHesaplamaPage()
    {
        InitializeComponent();
        // Sayfa ilk açıldığında varsayılan değerlere (70 kg, 170 cm) göre ilk hesaplamayı yapar
        VkiHesapla();
    } // <-- İşte bu parantez eksik olduğu için metotlar iç içe girmişti

    // Kilo veya Boy Slider'ı her değiştiğinde anlık olarak tetiklenen olay metodu
    private void OnVkiParametreChanged(object sender, ValueChangedEventArgs e)
    {
        VkiHesapla();
    }

    // VKİ değerini hesaplayan, kategori belirleyen ve arayüzü güncelleyen metot
    private void VkiHesapla()
    {
        // Slider'lardan güncel değerlerin okunması (Kilo 1 ondalık, Boy tam sayı hassasiyetinde)
        double kilo = Math.Round(SliderKilo.Value, 1);
        double boyCm = Math.Round(SliderBoy.Value);

        // Etiketlerin güncel değerlerle güncellenmesi
        LblKilo.Text = $"{kilo:F1} kg";
        LblBoy.Text = $"{boyCm:F0} cm";

        // Validasyon: Sıfıra bölme hatasını önlemek için boy kontrolü
        if (boyCm <= 0)
        {
            LblVkiDeger.Text = "0.00";
            LblVkiDurum.Text = "Geçersiz Boy Değeri";
            return;
        }

        // Santimetre cinsinden boyun metreye çevrilmesi ve VKİ formülünün uygulanması
        double boyMetre = boyCm / 100.0;
        double vki = kilo / (boyMetre * boyMetre);

        // Hesaplanan VKİ değerinin 2 ondalık basamakla yazdırılması
        LblVkiDeger.Text = $"{vki:F2}";

        // Ödev dokümanındaki aralıklara göre kategori ve durum renginin belirlenmesi
        if (vki < 16.0)
        {
            LblVkiDurum.Text = "İleri Düzeyde Zayıf";
            LblVkiDeger.TextColor = Color.FromArgb("#38BDF8");
            BadgeDurum.BackgroundColor = Color.FromArgb("#0C4A6E");
            LblVkiDurum.TextColor = Color.FromArgb("#BAE6FD");
        }
        else if (vki >= 16.0 && vki <= 16.99)
        {
            LblVkiDurum.Text = "Orta Düzeyde Zayıf";
            LblVkiDeger.TextColor = Color.FromArgb("#38BDF8");
            BadgeDurum.BackgroundColor = Color.FromArgb("#0C4A6E");
            LblVkiDurum.TextColor = Color.FromArgb("#BAE6FD");
        }
        else if (vki >= 17.0 && vki <= 18.49)
        {
            LblVkiDurum.Text = "Hafif Düzeyde Zayıf";
            LblVkiDeger.TextColor = Color.FromArgb("#2DD4BF");
            BadgeDurum.BackgroundColor = Color.FromArgb("#134E4A");
            LblVkiDurum.TextColor = Color.FromArgb("#99F6E4");
        }
        else if (vki >= 18.50 && vki <= 24.99)
        {
            LblVkiDurum.Text = "Normal Kilolu";
            LblVkiDeger.TextColor = Color.FromArgb("#22C55E");
            BadgeDurum.BackgroundColor = Color.FromArgb("#14532D");
            LblVkiDurum.TextColor = Color.FromArgb("#86EFAC");
        }
        else if (vki >= 25.0 && vki <= 29.99)
        {
            LblVkiDurum.Text = "Hafif Şişman / Fazla Kilolu";
            LblVkiDeger.TextColor = Color.FromArgb("#FACC15");
            BadgeDurum.BackgroundColor = Color.FromArgb("#713F12");
            LblVkiDurum.TextColor = Color.FromArgb("#FEF08A");
        }
        else if (vki >= 30.0 && vki <= 34.99)
        {
            LblVkiDurum.Text = "1. Derecede Obez";
            LblVkiDeger.TextColor = Color.FromArgb("#FB923C");
            BadgeDurum.BackgroundColor = Color.FromArgb("#7C2D12");
            LblVkiDurum.TextColor = Color.FromArgb("#FED7AA");
        }
        else if (vki >= 35.0 && vki <= 39.99)
        {
            LblVkiDurum.Text = "2. Derecede Obez";
            LblVkiDeger.TextColor = Color.FromArgb("#F87171");
            BadgeDurum.BackgroundColor = Color.FromArgb("#7F1D1D");
            LblVkiDurum.TextColor = Color.FromArgb("#FECACA");
        }
        else
        {
            LblVkiDurum.Text = "3. Derecede Obez / Morbid Obez";
            LblVkiDeger.TextColor = Color.FromArgb("#EF4444");
            BadgeDurum.BackgroundColor = Color.FromArgb("#450A0A");
            LblVkiDurum.TextColor = Color.FromArgb("#FCA5A5");
        }
    }
}