using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace modul6_1
{
    internal class Program
    {
        class Nokta
        {
            private int x, y;
            private static int noktaSayisi = 0;
            public Nokta()
            {
                this.x = 0;
                this.y = 0;
                noktaSayisi++;
                
            }
            public Nokta(int x, int y)
            {
                this.x = x;
                this.y = y;
                noktaSayisi++;
               
            }
            public static int NoktaSayisi()
            {
                return noktaSayisi;
            }
        }
            static void Main(string[] args)
        {
            Nokta nokta1 = new Nokta();
            Nokta nokta2 = new Nokta(3, 5);
            Nokta nokta3 = new Nokta(7, 9);

          
            Console.WriteLine("Oluşturulan nokta sayısı: " + Nokta.NoktaSayisi());

            Console.ReadLine();
        }
       
    }
}
