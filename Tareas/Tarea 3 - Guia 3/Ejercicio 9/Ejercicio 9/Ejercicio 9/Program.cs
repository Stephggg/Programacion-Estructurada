using System;

class Fibonacci
{
    static void Main(string[] args)
    {
        int n;
        while (true)
        {
            Console.Write("Ingrese el número de términos de la secuencia de Fibonacci: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out n))
            {
                if (n > 0)
                {
                    break; // Salir del bucle si la entrada es válida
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

        int a = 0;
        int b = 1;

        Console.WriteLine("La secuencia de Fibonacci hasta el término " + n + " es:");

        for (int i = 1; i <= n; i++)
        {
            if (i == 1)
            {
                Console.WriteLine(a);
            }
            else if (i == 2)
            {
                Console.WriteLine(b);
            }
            else
            {
                int temp = a + b;
                Console.WriteLine(temp);
                a = b;
                b = temp;
            }
        }

        Console.WriteLine("La secuencia de Fibonacci es una serie de números en la que cada número es la suma de los dos anteriores. Empieza con 0 y 1.");
    }
}
