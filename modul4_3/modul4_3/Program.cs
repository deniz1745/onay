using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace modul4_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            int sayi = 25;

          
            object kutu = sayi;

            Console.WriteLine("Boxing İşlemi:");
            Console.WriteLine("sayi değeri: " + sayi);
            Console.WriteLine("kutu değeri: " + kutu);

            int yeniSayi = (int)kutu;

            Console.WriteLine("\nUnBoxing İşlemi:");
            Console.WriteLine("yeniSayi değeri: " + yeniSayi);

            object veri1 = "Merhaba";
            object veri2 = 45;
            object veri3 = 3.14;

            
            Console.WriteLine("\n'is' İşleci Kullanımı:");

            Console.WriteLine(veri1 is string);
            Console.WriteLine(veri2 is int);
            Console.WriteLine(veri3 is double);

            Console.WriteLine("\n'as' İşleci Kullanımı:");

            string metin = veri1 as string;

            if (metin != null)
            {
                Console.WriteLine("veri 1 bir string türündedir.");
            }

            Console.ReadLine();
        }
    }
}
