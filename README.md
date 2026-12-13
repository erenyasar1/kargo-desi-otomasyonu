# Kargo Desi ve Ücret Hesaplama Otomasyonu

BLI 1117 Programlama Temelleri ekip projesi. Konsol uygulaması, C#.

Ekip:

- Eren Yaşar — ekip lideri, GitHub depo sahibi (`Program.cs`)
- Akif Kandemir — desi, paket sınıfı, kayıt ve listeleme (`DesiVeKayit.cs`, `Listeleme.cs`)
- Nadi Keskinkılınç — mesafe ek ücreti, arama ve sıralama (`Sorgulama.cs`, `Siralama.cs`)

Veritabanı yok. Gönderiler program çalışırken dizilerde durur.

## Çalıştırma

.NET 10 SDK gerekir.

```powershell
dotnet run --project KargoDesiOtomasyonu
```

Visual Studio ile `KargoDesiOtomasyonu.sln` dosyasını açıp F5 yeterlidir.

Ondalık ölçü girecekseniz Türkçe Windows’ta virgül kullanın (`30,5`). Sunumda tam sayı kullanın.

## Menü

1. Yeni gönderi kaydet
2. Gönderileri listele
3. Takip no veya alıcı adına göre ara
4. Ücretlere göre sırala
5. Çıkış

En, boy veya yükseklik 0 ya da negatifse program kabul etmez ve tekrar sorar (`double.TryParse`).

## Ücret kuralı

Desi = (En × Boy × Yükseklik) / 3000

| Desi | Sınıf | Taban ücret |
| --- | --- | --- |
| 1 ve altı | Küçük | 80 TL |
| 1’den büyük, 10 ve altı | Orta | 150 TL |
| 10’dan büyük | Büyük | 280 TL |

Aktarma bölgesi ek ücreti özyinelemelidir. n. bölge `10 + 5n` TL tutar. 2 bölge = 20 + 15 = 35 TL.

Net ücret = taban ücret + mesafe ek ücreti.

## Örnek

30 × 20 × 10 cm ve 2 aktarma bölgesi:

- Desi = 2 → Orta → taban 150 TL
- Mesafe ek = 35 TL
- Net = 185 TL
- Takip no `KRG1001` biçimindedir

## Prova girişi

`demo-girdi.txt` üç örnek gönderi, bir hatalı ölçü denemesi, arama ve sıralama içerir. Programa elle yazmak yerine prova için kullanılabilir:

```powershell
Get-Content demo-girdi.txt | .\KargoDesiOtomasyonu\bin\Debug\net10.0\KargoDesiOtomasyonu.exe
```
