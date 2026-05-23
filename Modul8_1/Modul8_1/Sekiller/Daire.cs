namespace Modul8_1.Sekiller;

public class Daire : Sekil
{
    public Daire(double r) : base(r, 0) { }

    public override double Alan()
    {
        return PI * X * X;
    }
}
