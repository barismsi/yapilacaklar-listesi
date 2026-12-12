List<Gorev> gorevler = new List<Gorev>();
bool devam = true;

while (devam)
{
    Console.WriteLine("1) Görev ekle");
    Console.WriteLine("2) Görevleri listele");
    Console.WriteLine("3) Görevi tamamla");
    Console.WriteLine("0) Çıkış");
    string secim = Console.ReadLine();

    if (secim == "1")
    {
        Console.WriteLine("Görev yazın:");
        string ad = Console.ReadLine();
        Gorev yeni = new Gorev(ad);
        gorevler.Add(yeni);
        Console.WriteLine($"Toplam görev: {gorevler.Count}");
    }
    else if (secim == "2")
    {
        for (int i = 0; i < gorevler.Count; i++)
        {
            gorevler[i].Yazdir(i + 1);
        }
    }
    else if (secim == "3")
    {
        Console.WriteLine("Tamamlanan görev numarası:");
        string giris = Console.ReadLine();

        try
        {
            int no = int.Parse(giris);
            gorevler[no - 1].Tamam = true;
            Console.WriteLine("Görev tamamlandı.");
        }
        catch
        {
            Console.WriteLine("Geçersiz numara!");
        }
    }
    else if (secim == "0")
    {
        devam = false;
    }
}

class Gorev
{
    public string Ad;
    public bool Tamam;

    public Gorev(string a)
    {
        Ad = a;
        Tamam = false;
    }

    public void Yazdir(int sira)
    {
        if (Tamam)
        {
            Console.WriteLine($"{sira}. {Ad} (tamamlandı)");
        }
        else
        {
            Console.WriteLine($"{sira}. {Ad}");
        }
    }
}
