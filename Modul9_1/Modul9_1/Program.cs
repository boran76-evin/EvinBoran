using Modul9_1.Models;
using System;

#region BÖLÜM 1: Geri Dönüş Tipli ve Parametreli Temsilci Testi (Tekli ve Çoklu Çağrım)

Console.WriteLine("===== BÖLÜM 1: MATEMATİKSEL TEMSİLCİ TESTLERİ =====");

MatematikselIslem islemTemsilcisi = TemsilciYoneticisi.KaresiniAl;

// Tekli Çağrım
Console.WriteLine("\n--- Tekli Çağrım (Sadece KaresiniAl) ---");
int tekliSonuc = islemTemsilcisi(5);

// Çoklu Çağrım (Multicast Delegate) zincirine diğer metotları ekleme (+= ile)
islemTemsilcisi += TemsilciYoneticisi.KupunuAl;
islemTemsilcisi += TemsilciYoneticisi.IkiKatiniAl;

Console.WriteLine("\n--- Çoklu Çağrım (Zincirleme 3 Metot Birden) ---");
int cokluSonuc = islemTemsilcisi(4);
Console.WriteLine($"Çoklu çağrım sonucu (En son çalışan metodun dönen değeri): {cokluSonuc}\n");

#endregion


#region BÖLÜM 2: Dizi Sıralama Temsilcisi (ref Parametreli ve Void Dönüşlü)

Console.WriteLine("\n===== BÖLÜM 2: DİZİ SIRALAMA TEMSİLCİSİ TESTLERİ =====");

// Test amaçlı sıralanmamış string dizisi
string[] sehirler = { "İzmir", "Ankara", "İstanbul", "Bursa", "Eskişehir" };

TemsilciYoneticisi.DiziYazdir("Sıralanmamış İlk Dizi", sehirler);

// Sıralama temsilcisinin örneğini oluşturup metotları zincirleme (Multicast Delegate)
DiziSiralaTemsilcisi siraTemsilcisi = TemsilciYoneticisi.AlfabetikSirala;
siraTemsilcisi += TemsilciYoneticisi.TersAlfabetikSirala;

siraTemsilcisi(ref sehirler);

TemsilciYoneticisi.DiziYazdir("Temsilci Çalıştıktan Sonraki Son Durum (Z-A)", sehirler);

Console.ReadLine();

#endregion