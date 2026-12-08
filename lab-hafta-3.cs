using System;
using System.Collections.Generic;

interface IBildirimServisi
{
    void Gonder(string mesaj);
}

class KonsolBildirimServisi : IBildirimServisi
{
    public void Gonder(string mesaj)
    {
        Console.WriteLine($"[Bildirim] {mesaj}");
    }
}

interface IAyarlanabilir
{
    string AyarAdi { get; }
    string AyarSonucu { get; }
    bool Ayarla(int deger);
}

abstract class Cihaz
{
    public int Kimlik { get; private set; }
    public string Ad { get; private set; }
    public bool AcikMi { get; private set; }

    public abstract string TurAdi { get; }

    protected Cihaz(int kimlik, string ad)
    {
        Kimlik = kimlik;
        Ad = ad;
        AcikMi = false;
    }

    public bool Ac()
    {
        if (AcikMi)
            return false;
        AcikMi = true;
        return true;
    }

    public bool Kapat()
    {
        if (!AcikMi)
            return false;
        AcikMi = false;
        return true;
    }

    protected abstract string EkBilgi();

    public string Bilgi()
    {
        string durum = AcikMi ? "Acik" : "Kapali";
        return $"Kimlik: {Kimlik,-4} Ad: {Ad,-20} Tur: {TurAdi,-17} Durum: {durum,-7} {EkBilgi()}";
    }
}

class Lamba : Cihaz, IAyarlanabilir
{
    public const int MinParlaklik = 1;
    public const int MaxParlaklik = 100;

    public int Parlaklik { get; private set; }

    public override string TurAdi => "Lamba";
    public string AyarAdi => $"Parlaklik (%{MinParlaklik}-%{MaxParlaklik})";
    public string AyarSonucu => $"parlakligi %{Parlaklik} olarak ayarlandi.";

    public Lamba(int kimlik, string ad) : base(kimlik, ad)
    {
        Parlaklik = 50;
    }

    public bool Ayarla(int deger)
    {
        if (!AcikMi || deger < MinParlaklik || deger > MaxParlaklik)
            return false;
        Parlaklik = deger;
        return true;
    }

    protected override string EkBilgi() => $"Parlaklik: %{Parlaklik}";
}

class Klima : Cihaz, IAyarlanabilir
{
    public const int MinSicaklik = 16;
    public const int MaxSicaklik = 30;

    public int HedefSicaklik { get; private set; }

    public override string TurAdi => "Klima";
    public string AyarAdi => $"Hedef sicaklik ({MinSicaklik}-{MaxSicaklik} °C)";
    public string AyarSonucu => $"{HedefSicaklik} dereceye ayarlandi.";

    public Klima(int kimlik, string ad) : base(kimlik, ad)
    {
        HedefSicaklik = 24;
    }

    public bool Ayarla(int deger)
    {
        if (!AcikMi || deger < MinSicaklik || deger > MaxSicaklik)
            return false;
        HedefSicaklik = deger;
        return true;
    }

    protected override string EkBilgi() => $"Hedef sicaklik: {HedefSicaklik} °C";
}

class GuvenlikSistemi : Cihaz
{
    public override string TurAdi => "Guvenlik Sistemi";

    public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
    {
    }

    protected override string EkBilgi() => AcikMi ? "(Devrede)" : "(Devre disi)";
}

class CihazYoneticisi
{
    private readonly List<Cihaz> cihazlar = new List<Cihaz>();
    private readonly IBildirimServisi bildirimServisi;

    public CihazYoneticisi(IBildirimServisi bildirimServisi)
    {
        this.bildirimServisi = bildirimServisi;
    }

    public bool CihazEkle(Cihaz cihaz)
    {
        if (CihazBul(cihaz.Kimlik) != null)
        {
            Console.WriteLine($"Hata: {cihaz.Kimlik} kimligine sahip bir cihaz zaten var.");
            return false;
        }

        cihazlar.Add(cihaz);
        bildirimServisi.Gonder($"{cihaz.Ad} sisteme eklendi.");
        return true;
    }

    public Cihaz? CihazBul(int kimlik)
    {
        foreach (Cihaz c in cihazlar)
        {
            if (c.Kimlik == kimlik)
                return c;
        }
        return null;
    }

    public IReadOnlyList<Cihaz> CihazlariListele()
    {
        return cihazlar;
    }

    public bool CihazAc(int kimlik)
    {
        Cihaz? cihaz = CihazBulVeBildir(kimlik);
        if (cihaz == null)
            return false;

        if (!cihaz.Ac())
        {
            Console.WriteLine($"{cihaz.Ad} zaten acik.");
            return false;
        }

        bildirimServisi.Gonder($"{cihaz.Ad} acildi.");
        return true;
    }

    public bool CihazKapat(int kimlik)
    {
        Cihaz? cihaz = CihazBulVeBildir(kimlik);
        if (cihaz == null)
            return false;

        if (!cihaz.Kapat())
        {
            Console.WriteLine($"{cihaz.Ad} zaten kapali.");
            return false;
        }

        bildirimServisi.Gonder($"{cihaz.Ad} kapatildi.");
        return true;
    }

    public bool AyarlamayaHazirMi(int kimlik, out Cihaz? cihaz)
    {
        cihaz = CihazBulVeBildir(kimlik);
        if (cihaz == null)
            return false;

        if (cihaz is not IAyarlanabilir)
        {
            Console.WriteLine($"{cihaz.Ad} ayarlanabilir bir cihaz degildir. Yalnizca acilip kapatilabilir.");
            return false;
        }

        if (!cihaz.AcikMi)
        {
            Console.WriteLine($"Hata: {cihaz.Ad} kapali. Kapali bir cihaz ayarlanamaz, once cihazi acin.");
            return false;
        }

        return true;
    }

    public bool CihazAyarla(int kimlik, int deger)
    {
        if (!AyarlamayaHazirMi(kimlik, out Cihaz? cihaz) || cihaz is not IAyarlanabilir ayarlanabilir)
            return false;

        if (!ayarlanabilir.Ayarla(deger))
        {
            Console.WriteLine("Hata: Gecersiz deger. Mevcut deger korundu.");
            return false;
        }

        bildirimServisi.Gonder($"{cihaz.Ad} {ayarlanabilir.AyarSonucu}");
        return true;
    }

    private Cihaz? CihazBulVeBildir(int kimlik)
    {
        Cihaz? cihaz = CihazBul(kimlik);
        if (cihaz == null)
            Console.WriteLine($"Hata: {kimlik} kimligine sahip bir cihaz bulunamadi.");
        return cihaz;
    }
}

class Program
{
    static void Main()
    {
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
        CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

        yonetici.CihazEkle(new Lamba(1, "Salon Lambasi"));
        yonetici.CihazEkle(new Lamba(2, "Yatak Odasi Lambasi"));
        yonetici.CihazEkle(new Klima(3, "Salon Klimasi"));
        yonetici.CihazEkle(new GuvenlikSistemi(4, "Guvenlik Sistemi"));

        bool devam = true;
        while (devam)
        {
            Console.WriteLine();
            Console.WriteLine("===== AKILLI EV MENUSU =====");
            Console.WriteLine("1 - Cihazlari listele");
            Console.WriteLine("2 - Yeni cihaz ekle");
            Console.WriteLine("3 - Cihaz ac");
            Console.WriteLine("4 - Cihaz kapat");
            Console.WriteLine("5 - Cihaz ayarla");
            Console.WriteLine("0 - Cikis");
            Console.Write("Seciminiz: ");

            string? secim = Console.ReadLine();
            Console.WriteLine();

            switch (secim)
            {
                case "1":
                    CihazlariListele(yonetici);
                    break;
                case "2":
                    CihazEkle(yonetici);
                    break;
                case "3":
                    if (KimlikOku(out int acKimlik))
                        yonetici.CihazAc(acKimlik);
                    break;
                case "4":
                    if (KimlikOku(out int kapatKimlik))
                        yonetici.CihazKapat(kapatKimlik);
                    break;
                case "5":
                    CihazAyarla(yonetici);
                    break;
                case "0":
                case null:
                    devam = false;
                    Console.WriteLine("Programdan cikiliyor...");
                    break;
                default:
                    Console.WriteLine("Hata: Gecersiz secim! Lutfen menudeki numaralardan birini girin.");
                    break;
            }
        }
    }

    static bool KimlikOku(out int kimlik)
    {
        Console.Write("Cihaz kimligi: ");
        if (!int.TryParse(Console.ReadLine(), out kimlik))
        {
            Console.WriteLine("Hata: Kimlik bir sayi olmalidir.");
            return false;
        }
        return true;
    }

    static void CihazlariListele(CihazYoneticisi yonetici)
    {
        IReadOnlyList<Cihaz> cihazlar = yonetici.CihazlariListele();
        if (cihazlar.Count == 0)
        {
            Console.WriteLine("Sistemde kayitli cihaz yok.");
            return;
        }

        Console.WriteLine("--- Cihaz Listesi ---");
        foreach (Cihaz c in cihazlar)
        {
            Console.WriteLine(c.Bilgi());
        }
    }

    static void CihazEkle(CihazYoneticisi yonetici)
    {
        Console.Write("Cihaz kimligi (sayi): ");
        if (!int.TryParse(Console.ReadLine(), out int kimlik))
        {
            Console.WriteLine("Hata: Kimlik bir sayi olmalidir.");
            return;
        }

        if (yonetici.CihazBul(kimlik) != null)
        {
            Console.WriteLine($"Hata: {kimlik} kimligine sahip bir cihaz zaten var.");
            return;
        }

        Console.Write("Cihaz adi: ");
        string? ad = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(ad))
        {
            Console.WriteLine("Hata: Cihaz adi bos olamaz.");
            return;
        }
        ad = ad.Trim();

        Console.WriteLine("Cihaz turu:");
        Console.WriteLine("  1 - Lamba");
        Console.WriteLine("  2 - Klima");
        Console.WriteLine("  3 - Guvenlik Sistemi");
        Console.Write("Tur seciniz: ");

        Cihaz yeni;
        switch (Console.ReadLine())
        {
            case "1":
                yeni = new Lamba(kimlik, ad);
                break;
            case "2":
                yeni = new Klima(kimlik, ad);
                break;
            case "3":
                yeni = new GuvenlikSistemi(kimlik, ad);
                break;
            default:
                Console.WriteLine("Hata: Gecersiz tur secimi.");
                return;
        }

        yonetici.CihazEkle(yeni);
    }

    static void CihazAyarla(CihazYoneticisi yonetici)
    {
        if (!KimlikOku(out int kimlik))
            return;

        if (!yonetici.AyarlamayaHazirMi(kimlik, out Cihaz? cihaz) || cihaz is not IAyarlanabilir ayarlanabilir)
            return;

        Console.Write($"Yeni {ayarlanabilir.AyarAdi}: ");
        if (!int.TryParse(Console.ReadLine(), out int deger))
        {
            Console.WriteLine("Hata: Gecerli bir sayi girilmedi. Mevcut deger korundu.");
            return;
        }

        yonetici.CihazAyarla(kimlik, deger);
    }
}
