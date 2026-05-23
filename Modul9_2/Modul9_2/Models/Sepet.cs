using Modul9_2.Models;
using System;
using System.Collections.Generic;

namespace Modul9_2.Models;

public class Sepet
{
    private readonly List<Urun> _urunler = new();
    public event EventHandler? UrunEklendi;

    public void UrunEkle(Urun urun)
    {
        _urunler.Add(urun);
        OnUrunEklendi();
    }
    public double ToplamTutariHesapla()
    {
        double toplam = 0;
        foreach (var urun in _urunler)
        {
            toplam += urun.Fiyat;
        }
        return toplam;
    }
    protected virtual void OnUrunEklendi()
    {
        UrunEklendi?.Invoke(this, EventArgs.Empty);
    }
}
