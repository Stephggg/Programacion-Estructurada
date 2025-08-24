using System;

namespace Comparacion
{
    class Programa
    {
        static void Main(string[] args)
        {
            // Declaración de variables
            int num1, num2;

            // Pedir valores al usuario
            Console.Write("Ingrese el primer valor entero: ");
            while (!int.TryParse(Console.ReadLine(), out num1))
            {
                Console.Write("Valor inválido. Ingrese un número entero: ");
            }

            Console.Write("Ingrese el segundo valor entero: ");
            while (!int.TryParse(Console.ReadLine(), out num2))
            {
                Console.Write("Valor inválido. Ingrese un número entero: ");
            }

            // Comparaciones utilizando el operador condicional
            string mayor = (num1 > num2) ? num1.ToString() : num2.ToString();
            string menor = (num1 < num2) ? num1.ToString() : num2.ToString();
            string iguales = (num1 == num2) ? "Sí" : "No";
            string diferentes = (num1 != num2) ? "Sí" : "No";

            // Mostrar resultados
            Console.WriteLine($"El mayor es: {mayor}");
            Console.WriteLine($"El menor es: {menor}");
            Console.WriteLine($"¿Son iguales?: {iguales}");
            Console.WriteLine($"¿Son diferentes?: {diferentes}");

        }
    }
}
