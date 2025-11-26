using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace izracunBrojeva
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int suma = 0;
            string unos;

            Console.WriteLine("Unesite pozitivne brojeve za kraj unesite stop:");

            while (true)
            {
                unos = Console.ReadLine();

                if (unos.ToLower() == "stop")
                {
                    break;
                }

                int broj = int.Parse(unos);
                
                    suma += broj;
            }
        
            Console.WriteLine("Ukupna suma unesenih brojeva je:"+suma);
            Console.ReadKey();
        
            }
       

    }
    
}
