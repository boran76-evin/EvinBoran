using System;

namespace Modul9_1.Models;

public delegate int MatematikselIslem(int sayi);

public delegate void DiziSiralaTemsilcisi(ref string[] dizi);

public class TemsilciYoneticisi
{
    // --- Matematiksel Metotlar (Geri dönüşlü ve parametreli) ---

    public static int KaresiniAl(int sayi)
    {
        int sonuc = sayi * sayi;
        Console.WriteLine($"[Metot 1] {sayi} sayısının karesi hesaplandı: {sonuc}");
        return sonuc;
    }

    public static int KupunuAl(int sayi)
    {
        int sonuc = sayi * sayi * sayi;
        Console.WriteLine($"[Metot 2] {sayi} sayısının küpü hesaplandı: {sonuc}");
        return sonuc;
    }

    public static int IkiKatiniAl(int sayi)
    {
        int sonuc = sayi * 2;
        Console.WriteLine($"[Metot 3] {sayi} sayısının 2 katı hesaplandı: {sonuc}");
        return sonuc;
    }

    // --- Sıralama Metotları (void dönüşlü ve ref parametreli) ---

    // A-Z Sıralama Metodu
    public static void AlfabetikSirala(ref string[] dizi)
    {
        Array.Sort(dizi);
        Console.WriteLine("--> [Metot] Dizi A-Z olacak şekilde başarıyla sıralandı.");
    }

    // Z-A Sıralama Metodu
    public static void TersAlfabetikSirala(ref string[] dizi)
    {
        Array.Sort(dizi);
        Array.Reverse(dizi);
        Console.WriteLine("--> [Metot] Dizi Z-A olacak şekilde başarıyla tersten sıralandı.");
    }

    // Yardımcı Metot: Diziyi ekrana yazdırmak için
    public static void DiziYazdir(string baslik, string[] dizi)
    {
        Console.WriteLine($"\n--- {baslik} ---");
        Console.WriteLine(string.Join(", ", dizi));
    }
}