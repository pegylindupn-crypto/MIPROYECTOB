using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sem3_Ejemplos_parte1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" DESCUENTOS DE UNA TIENDA");
            Console.WriteLine(" -------------------------");
            bool esClienteFrecuente;
            Console.WriteLine("¿El cliente es frecuente?, Si/No");
            string respuesta = Console.ReadLine();
            esClienteFrecuente = (respuesta.ToLower() == "si");

            Console.WriteLine("Ingrese monto de la compra: $");
            if (!double.TryParse(Console.ReadLine(), out double montoCompra))
            {
                Console.WriteLine("No es un valor correcto!");
                return;
            }
            double descuento = 0.0;

            if (esClienteFrecuente)
            {
                Console.WriteLine("el cliente es frecuente!");
               
                if (montoCompra > 50)
                {
                    descuento = montoCompra * 0.10;
                    Console.WriteLine("Su monto es mayor a 50, aplica descuento");
                }
                else
                {
                    Console.WriteLine("Su monto es menor a 50, NO aplica descuento");
                }
            }
            else
            {
                Console.WriteLine("el cliente NO es frecuente!");
            }
            double totalPagar = montoCompra - descuento;

            Console.WriteLine($"El total a pagar es:{totalPagar:F2}");
            Console.ReadKey(); 

        }
    }
}
