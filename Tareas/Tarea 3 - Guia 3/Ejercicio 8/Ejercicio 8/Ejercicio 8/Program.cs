using System;

class MultiplosDe5
{
    static void Main(string[] args)
    {
        int numero = 0;

        while (true)
        {
            Console.Write("Ingrese un número: ");
            string input = Console.ReadLine();

            // Verificar si la entrada es un número entero
            if (int.TryParse(input, out numero))
            {
                // Verificar si el número es mayor que 0
                if (numero > 0)
                {
                    break; // Salir del bucle si el dato es correcto
                }
                else
                {
                    Console.WriteLine("Error: debe ingresar un número mayor que 0.");
                }
            }
            else
            {
                Console.WriteLine("Error: debe ingresar un número entero.");
            }
        }

        Console.WriteLine("Los múltiplos de 5 entre 1 y " + numero + " son:");

        // Ciclo for para iterar sobre los números
        for (int i = 1; i <= numero; i++)
        {
            // Verificar si cada número es múltiplo de 5
            if (i % 5 == 0)
            {
                Console.WriteLine(i);
            }
        }
    }
}
