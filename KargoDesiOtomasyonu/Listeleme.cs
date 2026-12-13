using System;

// Akif Kandemir — 2. katkı
// Kayıtları ekrana yazdırır ve toplam ciroyu hesaplar.
partial class Program
{
    static void GonderileriListele()
    {
        if (kayitSayisi == 0)
        {
            Console.WriteLine("Henüz gönderi yok.");
            return;
        }

        double toplam = 0;
        for (int i = 0; i < kayitSayisi; i++)
        {
            KayitYazdir(i);
            toplam = toplam + netUcretler[i];
        }

        double ortalama = toplam / kayitSayisi;
        Console.WriteLine("Toplam ciro: " + toplam.ToString("0.00") + " TL");
        Console.WriteLine("Ortalama net ücret: " + ortalama.ToString("0.00") + " TL");
    }

    static void KayitYazdir(int i)
    {
        Console.WriteLine("----");
        Console.WriteLine("Takip No : " + takipNolari[i]);
        Console.WriteLine("Gönderici: " + gondericiler[i]);
        Console.WriteLine("Alıcı    : " + alicilar[i]);
        Console.WriteLine("Ölçü (cm): " + enler[i] + " x " + boylar[i] + " x " + yukseklikler[i]);
        Console.WriteLine("Desi     : " + desiler[i].ToString("0.00"));
        Console.WriteLine("Sınıf    : " + paketSiniflari[i]);
        Console.WriteLine("Bölge    : " + bolgeSayilari[i]);
        Console.WriteLine("Taban    : " + tabanUcretler[i].ToString("0.00") + " TL");
        Console.WriteLine("Mesafe ek: " + ekUcretler[i].ToString("0.00") + " TL");
        Console.WriteLine("Net ücret: " + netUcretler[i].ToString("0.00") + " TL");
    }
}
