using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exrcise
{
    internal class Program
    {
        static void Main(string[] args)
        {




            Console.Write("Ingrese el precio original del producto: ");
            decimal pOriginal = decimal.Parse(Console.ReadLine());

            decimal descuento = 0;
            int tCliente = 1;

            do
            {
                Console.Write("Ingresa el tipo de cliente 1(Regular) 2(VIP): ");

                tCliente = int.Parse(Console.ReadLine());

                if (tCliente == 1)
                {
                    descuento = 0.10m;
                }
                else if (tCliente == 2)
                {
                    descuento = 0.20m;
                }
                else
                {
                    Console.WriteLine("Tipo de cliente no válido.");
                }



            } while (tCliente != 1 && tCliente != 2);

            decimal precioFinal = pOriginal - (pOriginal * descuento);
            Console.WriteLine($"El precio final después del descuento es: {precioFinal}");

        }
    }
}

