using System;

// Nadi Keskinkılınç — 1. katkı
// Bu dosya: özyinelemeli mesafe ek ücreti ve string metotlarıyla arama
partial class Program
{
    // Her aktarma bölgesi bir önceki kademeden 5 TL daha pahalıdır.
    // 1. bölge 15 TL, 2. bölge 20 TL, 3. bölge 25 TL... Taban durum: bölge kalmadıysa 0.
    static double MesafeEkUcreti(int kalanBolge)
    {
        if (kalanBolge <= 0)
        {
            return 0;
        }

        double buBolge = 10 + (kalanBolge * 5);
        return buBolge + MesafeEkUcreti(kalanBolge - 1);
    }

    static void GonderiAra()
    {
        if (kayitSayisi == 0)
        {
            Console.WriteLine("Aranacak gönderi yok.");
            return;
        }

        string aranan = MetinOku("Takip no veya alıcı adı");
        string arananBuyuk = aranan.ToUpper();
        bool bulundu = false;

        for (int i = 0; i < kayitSayisi; i++)
        {
            string takip = takipNolari[i].ToUpper();
            string alici = alicilar[i].ToUpper();
            bool takipEslesir = takip.Equals(arananBuyuk) || takip.StartsWith(arananBuyuk);
            bool aliciEslesir = alici.Contains(arananBuyuk);

            if (takipEslesir || aliciEslesir)
            {
                KayitYazdir(i);
                bulundu = true;
            }
        }

        if (!bulundu)
        {
            Console.WriteLine("Kayıt bulunamadı.");
        }
    }
}
