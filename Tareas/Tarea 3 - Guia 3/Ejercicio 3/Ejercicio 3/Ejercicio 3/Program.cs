using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int cantidad;

        // Solicitar la cantidad de personas al usuario
        Console.Write("¿Cuántas personas desea ingresar? ");
        while (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad <= 0)
        {
            Console.Write("Entrada inválida. Por favor, ingrese un número entero positivo: ");
        }

        // Crear una lista para almacenar los datos
        var datos = new List<string[]>();

        for (int i = 0; i < cantidad; i++)
        {
            string nombre;
            int edad;
            string categoria;

            // Solicitar el nombre y la edad de la persona
            Console.Write($"Ingrese el nombre de la persona {i + 1}: ");
            nombre = Console.ReadLine();

            Console.Write($"Ingrese la edad de {nombre}: ");
            while (!int.TryParse(Console.ReadLine(), out edad) || edad < 0)
            {
                Console.Write("Edad inválida. Por favor, ingrese una edad válida (número entero positivo): ");
            }

            // Determinar la categoría según la edad
            if (edad < 13)
            {
                categoria = "Niño";
            }
            else if (edad >= 13 && edad <= 19)
            {
                categoria = "Adolescente";
            }
            else if (edad >= 20 && edad <= 64)
            {
                categoria = "Adulto";
            }
            else
            {
                categoria = "Anciano";
            }

            // Agregar los datos a la lista
            datos.Add(new string[] { nombre, edad.ToString(), categoria });
        }

        // Mostrar la tabla
        Console.WriteLine("\nNombre          Edad  Categoría");
        Console.WriteLine("--------------------------------");

        foreach (var dato in datos)
        {
            // Ajuste sencillo para alineación
            Console.WriteLine($"{dato[0],-10} {dato[1],8}   {dato[2],-10}");
        }
    }
}
