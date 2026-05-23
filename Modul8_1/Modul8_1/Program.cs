using Modul8_1.Models;
using Modul8_1.Sekiller;
using System;

// 1. Öğrenci Testi
Ogrenci birOgrenci = new("Ali UZUN");

Console.WriteLine("Adı");
Console.WriteLine(birOgrenci.Ad);

Console.WriteLine("Boyu");
Console.WriteLine(birOgrenci.Boy);

Console.WriteLine("Kilosu");
Console.WriteLine(birOgrenci.Kilo);

Console.WriteLine("\n");

// 2. Daire Alanı Testi
Daire daire = new(3.0);

Console.WriteLine("Kürenin Alanı:");
Console.WriteLine(daire.Alan());

Console.ReadLine();