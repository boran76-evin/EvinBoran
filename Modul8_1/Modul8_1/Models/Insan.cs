
using System;

namespace Modul8_1.Models;

public class Insan
{
    public double Boy { get; set; }
    public double Kilo { get; set; }
    public string Ad { get; set; }

    public Insan(string ad)
    {
        Ad = ad;
        Boy = 0.45;
        Kilo = 3.5;
    }

    public virtual void Buyu()
    {
        Boy += 0.5;
        Kilo += 0.5;
    }
}