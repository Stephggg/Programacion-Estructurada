using System;

namespace Exrcise
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numero;
            int sumaPares = 0;

            // Validar la entrada para asegurarse de que sea un número entero positivo
            Console.Write("Ingresa un número positivo: ");
            while (!int.TryParse(Console.ReadLine(), out numero) || numero < 0)
            {
                Console.WriteLine("Entrada inválida. Por favor, ingrese un número entero positivo:");
            }

            // Calcular la suma de números pares
            for (int i = 1; i <= numero; i++)
            {
                if (i % 2 == 0)
                {
                    Console.Write($"{i} \n");
                    sumaPares += i;
                }
            }

            Console.WriteLine($"La suma de todos los números pares es: {sumaPares}");
        }
    }
}
