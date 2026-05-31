using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoList
{
  


class Program
    {
        static void Main()
        {
            List<string> gorevler = new List<string>();

            while (true)
            {
                Console.WriteLine("\n1- Görev ekle");
                Console.WriteLine("2- Görevleri göster");
                Console.WriteLine("3- Çıkış");

                string secim = Console.ReadLine();

                if (secim == "1")
                {
                    Console.Write("Görev yaz: ");
                    string gorev = Console.ReadLine();
                    gorevler.Add(gorev);
                    Console.WriteLine("Eklendi!");
                }
                else if (secim == "2")
                {
                    Console.WriteLine("\n--- Görevler ---");
                    foreach (string g in gorevler)
                    {
                        Console.WriteLine("- " + g);
                    }
                }
                else if (secim == "3")
                {
                    break;
                }
            }
        }
    }
}

