using System;
using Modul9_2.Models;

#region SENARYO 1: Alışveriş Sepeti Uygulaması (Olay Dinleme)

Console.WriteLine("=== SENARYO 1: ALIŞVERİŞ SEPETİ ===");

Sepet sepet = new Sepet();

sepet.UrunEklendi += (sender, e) =>
{
    double toplamTutar = sepet.ToplamTutariHesapla();
    Console.WriteLine($"[OLAY TETİKLENDİ] Sepete yeni ürün eklendi! Güncel Toplam Tutar: {toplamTutar} TL\n");
};

while (true)
{
    Console.Write("Ürün adı giriniz (Çıkış yapmak için 'exit' yazın): ");
    string ad = Console.ReadLine() ?? "";

    if (ad.ToLower() == "exit") break;

    Console.Write("Ürün fiyatını giriniz: ");
    string fiyatGirdisi = Console.ReadLine() ?? "";

    if (double.TryParse(fiyatGirdisi, out double fiyat))
    {
        Urun yeniUrun = new Urun(ad, fiyat);
        sepet.UrunEkle(yeniUrun);
    }
    else
    {
        Console.WriteLine("Geçersiz fiyat girdiniz! Lütfen tekrar deneyin.\n");
    }
}

#endregion


#region SENARYO 2: Kritik Sıcaklık ve Makine Kapatma (Olay Dinleme)

Console.WriteLine("\n=== SENARYO 2: MAKİNE SICAKLIK KONTROLÜ ===");

Makine endustriyelMakine = new Makine();

endustriyelMakine.YuksekSicaklikUyarisi += (sender, e) =>
{
    endustriyelMakine.Kapat();
};

Random rastgele = new Random();

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"\n--- Ölçüm {i} ---");

    int uretilenSicaklik = rastgele.Next(900, 1051);

    endustriyelMakine.Sicaklik = uretilenSicaklik;

    if (uretilenSicaklik > 1000)
    {
        break;
    }
    System.Threading.Thread.Sleep(1000);
}

Console.WriteLine("\nUygulama sonlandı. Çıkmak için Enter'a basın.");
Console.ReadLine();

#endregion