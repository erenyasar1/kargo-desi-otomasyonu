using System;

// Akif Kandemir
// Bu dosya: desi metodu, paket sınıfı, taban ücret (switch), dizilere kayıt ve listeleme
partial class Program
{
    const int Kapasite = 50;
    const double DesiBolen = 3000;

    // Bu diziler sınıf düzeyindedir; tüm metotlar aynı kayıtları görür.
    static int kayitSayisi = 0;
    static int takipSayaci = 1000;

    static string[] takipNolari = new string[Kapasite];
    static string[] gondericiler = new string[Kapasite];
    static string[] alicilar = new string[Kapasite];
    static string[] paketSiniflari = new string[Kapasite];
    static double[] enler = new double[Kapasite];
    static double[] boylar = new double[Kapasite];
    static double[] yukseklikler = new double[Kapasite];
    static double[] desiler = new double[Kapasite];
    static double[] tabanUcretler = new double[Kapasite];
    static double[] ekUcretler = new double[Kapasite];
    static double[] netUcretler = new double[Kapasite];
    static int[] bolgeSayilari = new int[Kapasite];

    // Değer döndüren metot. Desi = (En x Boy x Yükseklik) / 3000
    static double DesiHesapla(double en, double boy, double yukseklik)
    {
        double desi = (en * boy * yukseklik) / DesiBolen;
        return desi;
    }

    static string PaketSinifiBelirle(double desi)
    {
        if (desi <= 1)
        {
            return "Küçük";
        }
        else if (desi <= 10)
        {
            return "Orta";
        }
        else
        {
            return "Büyük";
        }
    }

    static double TabanUcretBelirle(string sinif)
    {
        switch (sinif)
        {
            case "Küçük":
                return 80;
            case "Orta":
                return 150;
            case "Büyük":
                return 280;
            default:
                return 0;
        }
    }

    static void KaydetGonderi(string gonderici, string alici, double en, double boy, double yukseklik, int bolge)
    {
        double desi = DesiHesapla(en, boy, yukseklik);
        string sinif = PaketSinifiBelirle(desi);
        double taban = TabanUcretBelirle(sinif);
        double ek = MesafeEkUcreti(bolge);
        double net = taban + ek;

        takipSayaci = takipSayaci + 1;
        string takipNo = "KRG" + takipSayaci.ToString();

        int i = kayitSayisi;
        takipNolari[i] = takipNo;
        gondericiler[i] = gonderici;
        alicilar[i] = alici;
        paketSiniflari[i] = sinif;
        enler[i] = en;
        boylar[i] = boy;
        yukseklikler[i] = yukseklik;
        desiler[i] = desi;
        tabanUcretler[i] = taban;
        ekUcretler[i] = ek;
        netUcretler[i] = net;
        bolgeSayilari[i] = bolge;
        kayitSayisi = kayitSayisi + 1;

        Console.WriteLine("Kayıt alındı. Takip no: " + takipNo);
        KayitYazdir(i);
    }
}
