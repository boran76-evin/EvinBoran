using System;

namespace Modul8_1.Sekiller;

public class Sekil
{
    public const double PI = Math.PI;
    protected double X;
    protected double Y;

    public Sekil() { }

    public Sekil(double x, double y)
    {
        X = x;
        Y = y;
    }

    public virtual double Alan()
    {
        return X * Y;
    }
}
