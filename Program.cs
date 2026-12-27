using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double gider = 0;
            double gelir = 0;
            string secim = "";
            

            while (secim != "0")


            {
               Console.WriteLine("1-Gelir Ekleme:");
            Console.WriteLine("2-Gider Ekle:");
            Console.WriteLine("3-Bakiyeyi Göster:");
            Console.WriteLine("0-Çıkış");
            secim= Console.ReadLine(); 



                if (secim == "1")
            { 
                Console.Write("Gelir miktari:");
            gelir =gelir+Convert.ToDouble(Console.ReadLine());
        }
            if (secim == "2")
            {
                Console.Write("Giderinizi girin:");
                gider =gider+ Convert.ToDouble(Console.ReadLine());
            }

            if (secim == "3")
                {
                    Console.WriteLine("Kalan bakiye:" + (gelir - gider));

                }
                if (secim == "0")
                    {
                    Console.WriteLine("Program kapatılıyor...");



                }
            }
           

        }
    }
}
