using System;
using System.Collections.Generic;

class Araba
{
    public DateTime UretimTarihi { get; set; }
    public string SeriNo { get; set; }
    public string Marka { get; set; }
    public string Model { get; set; }
    public string Renk { get; set; }
    public int KapiSayisi { get; set; }

    public Araba(string seriNo, string marka, string model, string renk, int kapiSayisi)
    {
        UretimTarihi = DateTime.Now; // otomatik atanıyor
        SeriNo = seriNo;
        Marka = marka;
        Model = model;
        Renk = renk;
        KapiSayisi = kapiSayisi;
    }
}

class Program
{
    static void Main()
    {
        List<Araba> arabalar = new List<Araba>();

        while (true)
        {
            Console.Write("Araba üretmek istiyor musunuz? (e/h): ");
            string cevap = Console.ReadLine().ToLower();

            if (cevap == "h")
            {
                Console.WriteLine("Program sonlandırıldı.\n");
                break;
            }
            else if (cevap != "e")
            {
                Console.WriteLine("Geçersiz giriş! Lütfen 'e' veya 'h' giriniz.");
                continue;
            }

            // Araba bilgilerini kullanıcıdan al
            Console.Write("Seri Numarası: ");
            string seriNo = Console.ReadLine();

            Console.Write("Marka: ");
            string marka = Console.ReadLine();

            Console.Write("Model: ");
            string model = Console.ReadLine();

            Console.Write("Renk: ");
            string renk = Console.ReadLine();

        tekrarKapi: // goto etiketi
            Console.Write("Kapı Sayısı: ");
            try
            {
                int kapiSayisi = Convert.ToInt32(Console.ReadLine());

                Araba yeniAraba = new Araba(seriNo, marka, model, renk, kapiSayisi);
                arabalar.Add(yeniAraba);

                Console.WriteLine("Araba başarıyla üretildi!\n");
            }
            catch
            {
                Console.WriteLine("Geçersiz giriş! Kapı sayısı sayısal olmalıdır.");
                goto tekrarKapi;
            }
        }

        // Listeyi yazdır
        Console.WriteLine("\nÜretilen Arabalar:");
        foreach (var araba in arabalar)
        {
            Console.WriteLine($"Seri No: {araba.SeriNo}, Marka: {araba.Marka}");
        }
    }
}