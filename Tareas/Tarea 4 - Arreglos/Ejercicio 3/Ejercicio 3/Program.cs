using System;

class VentasEmpresa
{
    static void Main()
    {
        const int vendedores = 4;
        const int productos = 5;
        decimal[,] sales = new decimal[productos, vendedores]; // Arreglo para almacenar ventas
        string input;
        int vendedor, producto, volantes;
        decimal valorVenta;
        bool salir = false;

        while (!salir)
        {
            // Menú principal
            Console.WriteLine("\n--- Menú de Opciones ---");
            Console.WriteLine("1. Ingresar ventas de un vendedor");
            Console.WriteLine("2. Mostrar ventas totales");
            Console.WriteLine("3. Salir");
            Console.Write("Seleccione una opción: ");
            input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    // Validar selección de vendedor
                    do
                    {
                        Console.Write($"Seleccione el número del vendedor (1 a {vendedores}): ");
                        input = Console.ReadLine();
                    } while (!ValidarEntero(input, 1, vendedores, out vendedor));

                    // Validar la cantidad de volantes a ingresar para el vendedor
                    do
                    {
                        Console.Write($"Ingrese la cantidad de volantes que desea agregar para el Vendedor {vendedor}: ");
                        input = Console.ReadLine();
                    } while (!ValidarEntero(input, 0, 5, out volantes));

                    for (int i = 0; i < volantes; i++)
                    {
                        Console.WriteLine($"\nVolante {i + 1}:");

                        // Validar número de producto
                        do
                        {
                            Console.Write($"Ingrese el número del producto (1 a {productos}): ");
                            input = Console.ReadLine();
                        } while (!ValidarEntero(input, 1, productos, out producto));

                        // Validar valor de venta
                        do
                        {
                            Console.Write("Ingrese el valor total de la venta: ");
                            input = Console.ReadLine();
                        } while (!ValidarDecimal(input, 0, out valorVenta));

                        // Agregar la venta al arreglo
                        sales[producto - 1, vendedor - 1] += valorVenta;
                    }
                    break;

                case "2":
                    // Mostrar los resultados en forma tabular
                    Console.WriteLine("\n--- Ventas Totales ---");
                    Console.WriteLine("Producto \\ Vendedor\tV1\tV2\tV3\tV4\tTotal Producto");

                    decimal[] totalPorVendedor = new decimal[vendedores];
                    for (int i = 0; i < productos; i++)
                    {
                        decimal totalProducto = 0;
                        Console.Write($"Producto {i + 1}:\t\t");

                        for (int j = 0; j < vendedores; j++)
                        {
                            Console.Write($"{sales[i, j]:F2}\t");
                            totalProducto += sales[i, j];
                            totalPorVendedor[j] += sales[i, j];
                        }

                        Console.WriteLine($"{totalProducto:F2}"); // Total por producto
                    }

                    // Mostrar el total por vendedor
                    Console.Write("Total por Vendedor:\t");
                    for (int j = 0; j < vendedores; j++)
                    {
                        Console.Write($"{totalPorVendedor[j]:F2}\t");
                    }
                    Console.WriteLine();
                    break;

                case "3":
                    // Salir del programa
                    salir = true;
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    break;
            }
        }
    }

    // Método para validar un número entero dentro de un rango
    static bool ValidarEntero(string input, int min, int max, out int valor)
    {
        if (int.TryParse(input, out valor) && valor >= min && valor <= max)
        {
            return true;
        }
        Console.WriteLine("Entrada inválida. Intente de nuevo.");
        return false;
    }

    // Método para validar un número decimal positivo
    static bool ValidarDecimal(string input, decimal min, out decimal valor)
    {
        if (decimal.TryParse(input, out valor) && valor >= min)
        {
            return true;
        }
        Console.WriteLine("Entrada inválida. Intente de nuevo.");
        return false;
    }
}

