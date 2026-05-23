static int toplam(params int[] paramList)
{
    int c = paramList[0];

    foreach (int i in paramList)
    {
        if (i < c)
            c = i;
    }
    return c;
}
int toplamen = toplam(9, 4, 5, 6, 19);
Console.WriteLine(toplamen);

Console.ReadKey();