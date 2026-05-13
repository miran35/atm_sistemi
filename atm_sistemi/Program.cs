using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atm_sistemi
{
    internal class Program
    {
        static void Main()
        {
            int bakiye = 1000;

            while (true)
            {
                Console.WriteLine("\n--- ATM ---");
                Console.WriteLine("1- Para Yatır");
                Console.WriteLine("2- Para Çek");
                Console.WriteLine("3- Bakiye Gör");
                Console.WriteLine("4- Çıkış");

                Console.Write("Seçim: ");
                int secim = Convert.ToInt32(Console.ReadLine());

                switch (secim)
                {
                    case 1:
                        Console.Write("Yatırılacak para: ");
                        int yatir = Convert.ToInt32(Console.ReadLine());

                        bakiye += yatir;
                        Console.WriteLine("Para yatırıldı. Yeni bakiye: " + bakiye);
                        break;

                    case 2:
                        Console.Write("Çekilecek para: ");
                        int cek = Convert.ToInt32(Console.ReadLine());

                        if (cek <= bakiye)
                        {
                            bakiye -= cek;
                            Console.WriteLine("Para çekildi. Yeni bakiye: " + bakiye);
                        }
                        else
                        {
                            Console.WriteLine("Yetersiz bakiye!");
                        }
                        break;

                    case 3:
                        Console.WriteLine("Güncel bakiye: " + bakiye);
                        break;

                    case 4:
                        Console.WriteLine("Çıkış yapıldı.");
                        return;

                    default:
                        Console.WriteLine("Hatalı seçim!");
                        break;
                    }
                }
            }
        }
    }

