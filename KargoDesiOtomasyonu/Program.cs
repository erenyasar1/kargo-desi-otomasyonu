using System;

// Eren Yaşar (ekip lideri, depo sahibi)
// Bu dosya: program akışı, menü (switch), geçersiz veri kontrolü (TryParse döngüsü).
partial class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Kargo Desi ve Ücret Hesaplama Otomasyonu");
        Console.WriteLine("BLI 1117 | Eren Yaşar, Akif Kandemir, Nadi Keskinkılınç");
        Console.WriteLine();

        bool devam = true;
        while (devam)
        {
            MenuYaz();
            Console.Write("Seçiminiz: ");
            string secim = Console.ReadLine();
            if (secim == null)
            {
                break;
            }

            secim = secim.Trim();
            switch (secim)
            {
                case "1":
                    YeniGonderiAl();
                    break;
                case "2":
                    GonderileriListele();
                    break;
                case "3":
                    GonderiAra();
                    break;
                case "4":
                    UcreteGoreSirala();
                    break;
                case "5":
                    devam = false;
                    Console.WriteLine("Program kapatıldı.");
                    break;
                default:
                    Console.WriteLine("Geçersiz seçim. 1 ile 5 arasında bir değer girin.");
                    break;
            }

            Console.WriteLine();
        }
    }

    static void MenuYaz()
    {
        Console.WriteLine("========== MENÜ ==========");
        Console.WriteLine("Kayıtlı gönderi: " + kayitSayisi);
        Console.WriteLine("1. Yeni gönderi kaydet");
        Console.WriteLine("2. Gönderileri listele");
        Console.WriteLine("3. Takip no veya alıcı adına göre ara");
        Console.WriteLine("4. Ücretlere göre sırala");
        Console.WriteLine("5. Çıkış");
    }

    static void YeniGonderiAl()
    {
        if (kayitSayisi >= Kapasite)
        {
            Console.WriteLine("Kayıt kapasitesi doldu (en fazla " + Kapasite + ").");
            return;
        }

        // gonderici ve alici bu metotta yerel değişkendir.
        string gonderici = MetinOku("Gönderici adı");
        string alici = MetinOku("Alıcı adı");
        double en = PozitifSayiOku("En (cm)");
        double boy = PozitifSayiOku("Boy (cm)");
        double yukseklik = PozitifSayiOku("Yükseklik (cm)");
        int bolge = BolgeSayisiOku();

        KaydetGonderi(gonderici, alici, en, boy, yukseklik, bolge);
    }

    static string MetinOku(string etiket)
    {
        while (true)
        {
            Console.Write(etiket + ": ");
            string giris = Console.ReadLine();
            if (giris == null)
            {
                return "";
            }

            giris = giris.Trim();
            if (!string.IsNullOrWhiteSpace(giris))
            {
                return giris;
            }

            Console.WriteLine("Bu alan boş bırakılamaz.");
        }
    }

    // Sıfır ve negatif ölçüleri kabul etmez. Hatalı girişte döngü tekrar sorar.
    static double PozitifSayiOku(string etiket)
    {
        while (true)
        {
            Console.Write(etiket + ": ");
            string giris = Console.ReadLine();
            double deger;
            if (giris != null && double.TryParse(giris, out deger) && deger > 0)
            {
                return deger;
            }

            Console.WriteLine("Geçersiz değer. Sıfırdan büyük bir sayı girin.");
        }
    }

    static int BolgeSayisiOku()
    {
        while (true)
        {
            Console.Write("Aktarma bölgesi sayısı (0-20): ");
            string giris = Console.ReadLine();
            int deger;
            if (giris != null && int.TryParse(giris, out deger) && deger >= 0 && deger <= 20)
            {
                return deger;
            }

            Console.WriteLine("Geçersiz değer. 0 ile 20 arasında bir tam sayı girin.");
        }
    }
}
