using System;

namespace Modul9_2.Models;

public class Makine
{
    private const int KritikSicaklik = 1000;
    private int _sicaklik;
    public event EventHandler? YuksekSicaklikUyarisi;

    public int Sicaklik
    {
        get => _sicaklik;
        set
        {
            _sicaklik = value;
            Console.WriteLine($"Makine Mevcut Sıcaklığı: {_sicaklik}°C");

            if (_sicaklik > KritikSicaklik)
            {
                OnYuksekSicaklikUyarisi();
            }
        }
    }
    public void Kapat()
    {
        Console.WriteLine("ACİL DURUM: Sıcaklık kritik seviyeyi aştı! Makine güvenli bir şekilde KAPATILDI.");
    }

    protected virtual void OnYuksekSicaklikUyarisi()
    {
        YuksekSicaklikUyarisi?.Invoke(this, EventArgs.Empty);
    }
}
