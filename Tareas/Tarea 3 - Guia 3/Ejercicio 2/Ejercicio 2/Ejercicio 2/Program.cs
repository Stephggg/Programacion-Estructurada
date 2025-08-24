using System;

class Programa
{
    static void Main()
    {
        int cantidad;

        // Solicitar al usuario la cantidad de años a verificar
        while (true)
        {
            Console.Write("¿Cuántos años le gustaría verificar? ");

            // Validar que la entrada sea un número entero
            if (int.TryParse(Console.ReadLine(), out cantidad) && cantidad > 0)
            {
                Console.WriteLine(); // Salto de línea después de la confirmación
                break; // Salir del bucle si la entrada es válida
            }
            else
            {
                Console.WriteLine("Entrada inválida. Por favor, ingrese un número entero positivo.");
            }
        }

        // Bucle para verificar cada año ingresado por el usuario
        for (int i = 0; i < cantidad; i++)
        {
            int anio;

            // Bucle para asegurar que el usuario ingrese un año válido
            while (true)
            {
                Console.Write($"Ingrese el año #{i + 1}: ");

                // Intentar convertir la entrada a un número entero
                if (int.TryParse(Console.ReadLine(), out anio))
                {
                    break; // Salir del bucle si la entrada es válida
                }
                else
                {
                    Console.WriteLine("Entrada inválida. Por favor, ingrese un año válido (un número entero).");
                }
            }

            // Verificar si el año es bisiesto usando una declaración if
            if (anio % 4 == 0 && (anio % 100 != 0 || anio % 400 == 0))
            {
                Console.WriteLine($"{anio} es un año bisiesto.");
            }
            else
            {
                Console.WriteLine($"{anio} no es un año bisiesto.");
            }

            // Salto de línea después de la confirmación
            Console.WriteLine();
        }
    }
}
