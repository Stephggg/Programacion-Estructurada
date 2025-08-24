using System;

namespace Operaciones
{
    class Programa
    {
        static void Main(string[] args)
        {
            bool valor1, valor2;

            // Pedir el primer valor booleano
            Console.Write("Ingrese el primer valor booleano (true/false): ");
            while (!bool.TryParse(Console.ReadLine(), out valor1))
            {
                Console.Write("Valor inválido. Ingrese true o false: ");
            }

            // Pedir el segundo valor booleano
            Console.Write("Ingrese el segundo valor booleano (true/false): ");
            while (!bool.TryParse(Console.ReadLine(), out valor2))
            {
                Console.Write("Valor inválido. Ingrese true o false: ");
            }

            // Operaciones booleanas
            bool andResultado = valor1 && valor2;
            bool orResultado = valor1 || valor2;
            bool notResultado1 = !valor1;
            bool notResultado2 = !valor2;

            // Imprimir resultados
            Console.WriteLine("Resultado de la operación AND: " + andResultado);
            Console.WriteLine("Resultado de la operación OR: " + orResultado);
            Console.WriteLine("Resultado de la operación NOT del primer valor: " + notResultado1);
            Console.WriteLine("Resultado de la operación NOT del segundo valor: " + notResultado2);

            Console.ReadLine();
        }
    }
}


