using System;

namespace Exrcise
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int edad;
            decimal tBase = 15;
            decimal tFinal;

            do
            {
                Console.Write("Ingresa la edad del pasajero: ");

                // Validar la entrada usando TryParse
                if (int.TryParse(Console.ReadLine(), out edad))
                {
                    if (edad >= 0 && edad <= 120)
                    {
                        if (edad < 5)
                        {
                            tFinal = 0;
                        }
                        else if (edad >= 5 && edad <= 12)
                        {
                            tFinal = tBase * 0.50m;
                        }
                        else if (edad >= 13 && edad <= 64)
                        {
                            tFinal = tBase;
                        }
                        else
                        {
                            tFinal = tBase * 0.70m;
                        }

                        Console.WriteLine($"La tarifa para el pasajero es: {tFinal}");
                    }
                    else
                    {
                        Console.WriteLine("Creo que no es posible tener esa edad, ingrese la edad de nuevo.");
                    }
                }
                else
                {
                    Console.WriteLine("Entrada inválida. Por favor, ingrese un número entero para la edad.");
                    edad = -1; // Mantener edad en un valor fuera del rango válido para continuar el bucle
                }
            } while (edad < 0 || edad > 120);
        }
    }
}
