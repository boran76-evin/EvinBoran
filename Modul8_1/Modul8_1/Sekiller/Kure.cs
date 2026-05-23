namespace Modul8_1.Sekiller;

public class Kure : Sekil
{
    public Kure(double r) : base(r, 0) { }

    public override double Alan()
    {
        return 4 * PI * X * X;
    }
}
