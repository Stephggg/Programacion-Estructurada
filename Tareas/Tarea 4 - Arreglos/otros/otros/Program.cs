using System;

class ProgramaSalarios
{
    static void Main()
    {
        int cantidadVendedores = 0;

        // Validación de la cantidad de vendedores 
        while (true)
        {
            Console.Write("Ingrese la cantidad de vendedores: ");
            string input = Console.ReadLine();

            // Intentar convertir la entrada a un número entero
            if (int.TryParse(input, out cantidadVendedores) && cantidadVendedores > 0)
            {
                break; // Si es un número válido y positivo, salir del ciclo
            }
            else
            {
                Console.WriteLine("Error: Ingrese un número válido mayor a 0.");
            }
        }

        // Arreglo de contadores para los rangos
        int[] rangoVendedores = new int[9];

        // Procesar las ventas de cada vendedor
        for (int i = 0; i < cantidadVendedores; i++)
        {
            double ventasBrutas = 0;

            // Validación de las ventas brutas 
            while (true)
            {
                Console.Write("\nIngrese las ventas brutas del vendedor #" + (i + 1) + ": ");
                string inputVentas = Console.ReadLine();

                // Intentar convertir la entrada a un número double
                if (double.TryParse(inputVentas, out ventasBrutas) && ventasBrutas >= 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Error: Ingrese un valor válido de ventas brutas.");
                }
            }

            // Calcular el salario semanal
            double salario = 200 + 0.09 * ventasBrutas;
            int salarioEntero = (int)salario; // Truncar a entero

            // Mostrar el salario total de cada vendedor
            Console.WriteLine("Salario total del vendedor #" + (i + 1) + ":");
            Console.WriteLine("$200 de salario base + 9% de $" + ventasBrutas + " de ventas = $" + salarioEntero);

            // Determinar el rango del salario y aumentar el contador adecuado
            if (salarioEntero >= 1000)
            {
                rangoVendedores[8]++;
            }
            else if (salarioEntero >= 900)
            {
                rangoVendedores[7]++;
            }
            else if (salarioEntero >= 800)
            {
                rangoVendedores[6]++;
            }
            else if (salarioEntero >= 700)
            {
                rangoVendedores[5]++;
            }
            else if (salarioEntero >= 600)
            {
                rangoVendedores[4]++;
            }
            else if (salarioEntero >= 500)
            {
                rangoVendedores[3]++;
            }
            else if (salarioEntero >= 400)
            {
                rangoVendedores[2]++;
            }
            else if (salarioEntero >= 300)
            {
                rangoVendedores[1]++;
            }
            else
            {
                rangoVendedores[0]++;
            }
        }

        // Mostrar los resultados
        Console.WriteLine("\nDistribución de salarios:");
        Console.WriteLine("$200 - $299: " + rangoVendedores[0]);
        Console.WriteLine("$300 - $399: " + rangoVendedores[1]);
        Console.WriteLine("$400 - $499: " + rangoVendedores[2]);
        Console.WriteLine("$500 - $599: " + rangoVendedores[3]);
        Console.WriteLine("$600 - $699: " + rangoVendedores[4]);
        Console.WriteLine("$700 - $799: " + rangoVendedores[5]);
        Console.WriteLine("$800 - $899: " + rangoVendedores[6]);
        Console.WriteLine("$900 - $999: " + rangoVendedores[7]);
        Console.WriteLine("$1000 o más: " + rangoVendedores[8]);
    }
}




