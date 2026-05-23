
using System;

namespace Modul8_1.Models;

public class Ogrenci : Insan
{
    public Ogrenci(string ad) : base(ad) { }

    public new void Buyu()
    {
        Boy += 1.5;
        Kilo += 1.5;
    }
}
