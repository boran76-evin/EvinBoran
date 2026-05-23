namespace Modul8_1.Sekiller;

public class Silindir : Sekil
{
    public Silindir(double r, double h) : base(r, h) { }

    public override double Alan()
    {
        return (2 * PI * X * X) + (2 * PI * X * Y);
    }
}
