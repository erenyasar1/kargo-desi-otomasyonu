using System;

// Nadi Keskinkılınç — 2. katkı
// Ücret dizisinin kopyasını Array.Sort ile sıralar. Asıl kayıt sırası bozulmaz.
partial class Program
{
    static void UcreteGoreSirala()
    {
        if (kayitSayisi == 0)
        {
            Console.WriteLine("Sıralanacak gönderi yok.");
            return;
        }

        double[] ucretAnahtari = new double[kayitSayisi];
        int[] indeks = new int[kayitSayisi];

        for (int i = 0; i < kayitSayisi; i++)
        {
            ucretAnahtari[i] = netUcretler[i];
            indeks[i] = i;
        }

        Array.Sort(ucretAnahtari, indeks);

        Console.WriteLine("Net ücrete göre artan sıra:");
        foreach (int i in indeks)
        {
            Console.WriteLine(takipNolari[i] + " | " + alicilar[i] + " | " + netUcretler[i].ToString("0.00") + " TL");
        }
    }
}
