using System;
using System.Collections.Generic;
using System.Threading;

namespace modul9_2
{
    class Urun
    {
        public string Ad { get; set; }
        public double Fiyat { get; set; }
    }

    class Sepet
    {
        public delegate void UrunEklendiHandler();

        public event UrunEklendiHandler UrunEklendi;

        public List<Urun> urunler = new List<Urun>();

        public void UrunEkle(Urun u)
        {
            urunler.Add(u);

            if (UrunEklendi != null)
            {
                UrunEklendi();
            }
        }
    }

    class Makine
    {
        public delegate void SicaklikHandler();

        public event SicaklikHandler SicaklikYukseldi;

        public int Sicaklik { get; set; }

        public void Calistir()
        {
            Random rnd = new Random();

            while (true)
            {
                Sicaklik = rnd.Next(900, 1100);

                Console.WriteLine("Sıcaklık: " + Sicaklik);

                if (Sicaklik > 1000)
                {
                    if (SicaklikYukseldi != null)
                    {
                        SicaklikYukseldi();
                    }

                    break;
                }

                Thread.Sleep(1000);
            }
        }

        public void Kapat()
        {
            Console.WriteLine("Makine kapatıldı!");
        }
    }

    internal class Program
    {
        static Sepet sepet = new Sepet();

        static void Main(string[] args)
        {
            sepet.UrunEklendi += ToplamTutariHesapla;

            for (int i = 0; i < 2; i++)
            {
                Urun u = new Urun();

                Console.Write("Ürün adı: ");
                u.Ad = Console.ReadLine();

                Console.Write("Ürün fiyatı: ");
                u.Fiyat = Convert.ToDouble(Console.ReadLine());

                sepet.UrunEkle(u);
            }

            Makine m = new Makine();

            m.SicaklikYukseldi += m.Kapat;

            m.Calistir();

            Console.ReadLine();
        }

        static void ToplamTutariHesapla()
        {
            double toplam = 0;

            foreach (Urun item in sepet.urunler)
            {
                toplam += item.Fiyat;
            }

            Console.WriteLine("Toplam Tutar: " + toplam);
        }
    }
}