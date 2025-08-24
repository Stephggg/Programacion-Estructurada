using System;

class Program
{
    static void Main(string[] args)
    {
        int max = int.MinValue; // Inicializamos el máximo con el valor más pequeño posible
        int min = int.MaxValue; // Inicializamos el mínimo con el valor más grande posible
        bool PrimerNumero = true; // Bandera para determinar si es el primer número

        Console.WriteLine("Ingrese una serie de números (ingrese 0 para finalizar):");

        for (; ; ) // Ciclo for infinito hasta que se ingrese un 0
        {
            Console.Write("Ingrese un número: ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int numero))
            {
                Console.WriteLine("Error: debe ingresar un número entero.");
                continue; // Saltamos al próximo ciclo
            }

            if (numero == 0)
            {
                break; // Salimos del ciclo si se ingresa un 0
            }

            if (PrimerNumero)
            {
                max = numero;
                min = numero;
                PrimerNumero = false;
            }
            else
            {
                if (numero > max)
                {
                    max = numero;
                }
                else if (numero < min)
                {
                    min = numero;
                }
            }
        }

        if (PrimerNumero)
        {
            Console.WriteLine();
            Console.WriteLine("No se ingresó ningún número.");
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine("El número máximo es: " + max);
            Console.WriteLine("El número mínimo es: " + min);
        }
    }
}


