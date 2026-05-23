using System;

class Program
{
    static void Main(string[] args)
    {
        int[] sayi = { 1, 2, 3, 4};
        int toplam = 0 ;

        foreach (int i in sayi)
        {
            toplam += i;
        }
        Console.WriteLine(toplam);

        Console.ReadKey();
    }
}