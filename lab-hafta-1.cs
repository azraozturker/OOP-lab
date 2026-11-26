using System;
using System.Collections.Generic;

enum CihazTuru
{
    Lamba,
    Klima,
    GuvenlikSistemi
}

class Cihaz
{
    public int Kimlik { get; set; }
    public string Ad { get; set; }
    public CihazTuru Tur { get; set; }
    public bool AcikMi { get; private set; }

    public Cihaz(int kimlik, string ad, CihazTuru tur)
    {
        Kimlik = kimlik;
        Ad = ad;
        Tur = tur;
        AcikMi = false; // baslangicta kapali
    }

    public void Ac()
    {
        AcikMi = true;
        Console.WriteLine($"{Ad} acildi.");
    }

    public void Kapat()
    {
        AcikMi = false;
        Console.WriteLine($"{Ad} kapatildi.");
    }

    public void BilgileriGoster()
    {
        string durum = AcikMi ? "Acik" : "Kapali";
        Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tur: {Tur} | Durum: {durum}");
    }
}

class Program
{
    static Cihaz CihazBul(List<Cihaz> cihazlar, int kimlik)
    {
        foreach (Cihaz c in cihazlar)
        {
            if (c.Kimlik == kimlik)
                return c;
        }
        return null;
    }

    static void Listele(List<Cihaz> cihazlar)
    {
        if (cihazlar.Count == 0)
        {
            Console.WriteLine("Kayitli cihaz yok.");
            return;
        }
        foreach (Cihaz c in cihazlar)
            c.BilgileriGoster();
    }

    static void CihazEkle(List<Cihaz> cihazlar)
    {
        Console.Write("Kimlik: ");
        if (!int.TryParse(Console.ReadLine(), out int kimlik))
        {
            Console.WriteLine("Hata: Gecersiz kimlik.");
            return;
        }

        if (CihazBul(cihazlar, kimlik) != null)
        {
            Console.WriteLine("Hata: Bu kimlikte bir cihaz zaten var.");
            return;
        }

        Console.Write("Ad: ");
        string ad = Console.ReadLine();

        Console.WriteLine("Tur: 1-Lamba  2-Klima  3-GuvenlikSistemi");
        Console.Write("Seciminiz: ");
        string secim = Console.ReadLine();

        CihazTuru tur;
        if (secim == "1") tur = CihazTuru.Lamba;
        else if (secim == "2") tur = CihazTuru.Klima;
        else if (secim == "3") tur = CihazTuru.GuvenlikSistemi;
        else
        {
            Console.WriteLine("Hata: Gecersiz tur.");
            return;
        }

        cihazlar.Add(new Cihaz(kimlik, ad, tur));
        Console.WriteLine("Cihaz eklendi.");
    }

    static void CihazAc(List<Cihaz> cihazlar)
    {
        Console.Write("Acilacak cihazin kimligi: ");
        if (!int.TryParse(Console.ReadLine(), out int kimlik))
        {
            Console.WriteLine("Hata: Gecersiz kimlik.");
            return;
        }

        Cihaz c = CihazBul(cihazlar, kimlik);
        if (c == null)
            Console.WriteLine("Hata: Bu kimlikte cihaz bulunamadi.");
        else
            c.Ac();
    }

    static void CihazKapat(List<Cihaz> cihazlar)
    {
        Console.Write("Kapatilacak cihazin kimligi: ");
        if (!int.TryParse(Console.ReadLine(), out int kimlik))
        {
            Console.WriteLine("Hata: Gecersiz kimlik.");
            return;
        }

        Cihaz c = CihazBul(cihazlar, kimlik);
        if (c == null)
            Console.WriteLine("Hata: Bu kimlikte cihaz bulunamadi.");
        else
            c.Kapat();
    }

    static void Main()
    {
        // Cihazlar Main icinde List<Cihaz> ile saklaniyor
        List<Cihaz> cihazlar = new List<Cihaz>();

        // Baslangicta birkac cihaz
        cihazlar.Add(new Cihaz(1, "Salon Lambasi", CihazTuru.Lamba));
        cihazlar.Add(new Cihaz(2, "Yatak Odasi Klimasi", CihazTuru.Klima));
        cihazlar.Add(new Cihaz(3, "Giris Guvenlik", CihazTuru.GuvenlikSistemi));

        bool devam = true;
        while (devam)
        {
            Console.WriteLine();
            Console.WriteLine("=== Akilli Ev Menu ===");
            Console.WriteLine("1 - Cihazlari listele");
            Console.WriteLine("2 - Yeni cihaz ekle");
            Console.WriteLine("3 - Cihaz ac");
            Console.WriteLine("4 - Cihaz kapat");
            Console.WriteLine("0 - Cikis");
            Console.Write("Seciminiz: ");

            switch (Console.ReadLine())
            {
                case "1": Listele(cihazlar); break;
                case "2": CihazEkle(cihazlar); break;
                case "3": CihazAc(cihazlar); break;
                case "4": CihazKapat(cihazlar); break;
                case "0": devam = false; break;
                default: Console.WriteLine("Hata: Gecersiz secim."); break;
            }
        }
    }
}