using System.Collections;

ArrayList sayi = new();
int[] num = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

for(int i =0; i<num.Length;i++)
{
    sayi.Add(num[i]);
}
sayi.RemoveAt(2);

sayi.Insert(5,235);

for(int i = 0; i<sayi.Count;i++)
{
    Console.WriteLine(sayi[i]);
}
Console.ReadKey();