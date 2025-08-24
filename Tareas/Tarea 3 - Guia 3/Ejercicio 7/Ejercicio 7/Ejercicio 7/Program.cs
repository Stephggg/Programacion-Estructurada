using System;

namespace Factorial
{
    class Program
    {
        static void Main(string[] args)
        {
            int cantidadNumeros;

            while (true)
            {
                Console.Write("Ingrese la cantidad de números para calcular el factorial: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out cantidadNumeros) && cantidadNumeros >= 0)
                {
                    break; // Salir del bucle cuando el valor es válido
                }

                Console.WriteLine("Error: El valor ingresado no es un número válido o es negativo. Intente de nuevo.");
            }

            int[] numeros = new int[cantidadNumeros];
            for (int i = 0; i < cantidadNumeros; i++)
            {
                int numero;

                while (true)
                {
                    Console.Write($"Ingrese el número {i + 1}: ");
                    string inputNumero = Console.ReadLine();

                    if (int.TryParse(inputNumero, out numero) && numero >= 0)
                    {
                        break; // Salir del bucle cuando el valor es válido
                    }

                    Console.WriteLine("Error: El valor ingresado no es un número válido o es negativo. Intente de nuevo.");
                }

                numeros[i] = numero;
            }

            Console.WriteLine();
            Console.WriteLine("Factoriales:");
            for (int i = 0; i < cantidadNumeros; i++)
            {
                int numero = numeros[i];
                int factorial = 1;
                int j = 1;
                while (j <= numero)
                {
                    factorial *= j;
                    j++;
                }

                Console.WriteLine($"Número {numero}; Factorial = {factorial}");
            }

            Console.WriteLine();
            Console.WriteLine("El factorial de un número es el producto de todos los números enteros positivos desde 1 hasta ese número.");
        }
    }
}
