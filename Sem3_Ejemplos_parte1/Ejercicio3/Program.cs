using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ofertas en Restaurante");
            Console.WriteLine("Ingrese el monto de consumo");
            if (!decimal.TryParse(Console.ReadLine(), out decimal consumo) || consumo < 0)
            {
                Console.WriteLine("Ingrese un valor válido y positivo!");
                return;
            }
            const decimal igv = 0.18m;
            string mensaje = "";
            decimal porcentajeDes = 0m;

            if (consumo<=100)
            {
                porcentajeDes = (decimal)0.10;
                mensaje = "Aplica descuento del 10%";
            }
            else if (consumo >= 100)
            {
                porcentajeDes = (decimal)0.20;
                mensaje = "Aplica descuento del 20%";
            }
            else if (consumo > 200)
            {
                porcentajeDes = (decimal)0.30;
                mensaje = "Aplica descuento del 30%";
            }

            decimal descuento = consumo * porcentajeDes;
            decimal subtotal = consumo - descuento;
            decimal montoimpuesto = subtotal * igv;
            decimal montoaPagar = subtotal + montoimpuesto;
            


            Console.WriteLine($"El monto de consumo es: {consumo:F2}");
            Console.WriteLine($"El descuento es: {mensaje}");
            Console.WriteLine($"El monto a pagar con descuento es: {montoaPagar:F2}");

            Console.ReadKey();

        }
    }
}
