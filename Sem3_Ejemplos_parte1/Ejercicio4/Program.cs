using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bloque For");
            Console.WriteLine("Ingrese el número");
            if (!decimal.TryParse(Console.ReadLine(), out decimal numero) || numero < 0)
            {
                Console.WriteLine("Ingrese un valor válido y positivo!");
                return;
            }
            else
            {
                int suma = 0;
                for (int i = 1; i <= numero; i++)
                {
                    suma += 1; 
                    Console.WriteLine($"la suma de los primeros números es:  {suma} ");
                    Console.ReadKey();
                }
            }
        }
    }
}
