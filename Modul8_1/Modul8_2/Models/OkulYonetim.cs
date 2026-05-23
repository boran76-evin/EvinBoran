using System;
using System.Collections.Generic;
using System.Text;

namespace Modul8_2.Models;

public interface IInsan
{
    void Buyu();
}

public abstract class OkuyanInsan
{
    public void Oku()
    {
        Console.WriteLine("Okudum.");
    }
}

public class Ogrenci : OkuyanInsan, IInsan
{
    public void Buyu()
    {
        Console.WriteLine("Hızlı büyüdüm.");
    }
}

public class Ogretmen : OkuyanInsan, IInsan
{
    public void Buyu()
    {
        Console.WriteLine("Yavaş büyüdüm.");
    }
}