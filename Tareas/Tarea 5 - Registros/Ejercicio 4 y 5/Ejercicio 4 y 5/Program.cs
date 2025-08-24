using System;
using System.Collections.Generic;

struct Direccion
{
    public string Calle;
    public string Ciudad;
    public string CodigoPostal;
}

struct Empleado
{
    public string Nombre;
    public Direccion Direccion;
}

class Program
{
    static void Main(string[] args)
    {
        List<Empleado> empleados = new List<Empleado>(); // Lista para almacenar empleados
        bool continuar = true;

        while (continuar)
        {
            Console.Clear(); // Limpia la pantalla al inicio del bucle
            Console.WriteLine("Menú:");
            Console.WriteLine("1. Agregar empleado");
            Console.WriteLine("2. Editar empleado");
            Console.WriteLine("3. Mostrar empleados");
            Console.WriteLine("4. Filtrar empleados por ciudad");
            Console.WriteLine("5. Salir");
            Console.Write("Selecciona una opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    empleados.Add(AgregarEmpleado());
                    break;
                case "2":
                    EditarEmpleados(empleados);
                    break;
                case "3":
                    MostrarEmpleados(empleados);
                    break;
                case "4":
                    FiltrarEmpleadosPorCiudad(empleados);
                    break;
                case "5":
                    continuar = false;
                    break;
                default:
                    Console.WriteLine("Opción no válida. Intenta de nuevo.");
                    break;
            }
            Console.WriteLine("Presiona cualquier tecla para continuar...");
            Console.ReadKey(); // Espera a que el usuario presione una tecla antes de continuar
        }
    }

    static Empleado AgregarEmpleado()
    {
        Empleado empleado = new Empleado();
        Console.Write("Ingrese el nombre del empleado: ");
        empleado.Nombre = Console.ReadLine();

        empleado.Direccion = AgregarDireccion();

        return empleado;
    }

    static Direccion AgregarDireccion()
    {
        Direccion direccion = new Direccion();

        Console.Write("Ingrese la calle: ");
        direccion.Calle = Console.ReadLine();

        Console.Write("Ingrese la ciudad: ");
        direccion.Ciudad = Console.ReadLine();

        string codigoPostal;
        do
        {
            Console.Write("Ingrese el código postal (5 dígitos): ");
            codigoPostal = Console.ReadLine();
        } while (!ValidarCodigoPostal(codigoPostal));
        direccion.CodigoPostal = codigoPostal;

        return direccion;
    }

    static void EditarEmpleados(List<Empleado> empleados)
    {
        if (empleados.Count == 0)
        {
            Console.WriteLine("No hay empleados registrados.");
            return;
        }

        MostrarEmpleados(empleados); // Muestra la lista de empleados
        Console.Write("Seleccione el número del empleado a editar: ");
        int indice;
        if (int.TryParse(Console.ReadLine(), out indice) && indice > 0 && indice <= empleados.Count)
        {
            empleados[indice - 1] = EditarEmpleado(empleados[indice - 1]);
        }
        else
        {
            Console.WriteLine("Índice no válido. Regresando al menú.");
        }
    }

    static Empleado EditarEmpleado(Empleado empleado)
    {
        Console.WriteLine("¿Qué deseas editar?");
        Console.WriteLine("1. Nombre");
        Console.WriteLine("2. Dirección");
        string opcion = Console.ReadLine();

        switch (opcion)
        {
            case "1":
                Console.Write("Ingrese el nuevo nombre: ");
                empleado.Nombre = Console.ReadLine();
                break;
            case "2":
                empleado.Direccion = AgregarDireccion();
                break;
            default:
                Console.WriteLine("Opción no válida. Regresando al menú.");
                break;
        }

        return empleado; // Retorna el empleado modificado
    }

    static void MostrarEmpleados(List<Empleado> empleados)
    {
        if (empleados.Count == 0)
        {
            Console.WriteLine("No hay empleados registrados.");
            return;
        }

        Console.WriteLine("\nInformación de los empleados:");
        Console.WriteLine("-------------------------------------------------");
        for (int i = 0; i < empleados.Count; i++)
        {
            Console.WriteLine($"Empleado #{i + 1}");
            Console.WriteLine($"Nombre: {empleados[i].Nombre}");
            Console.WriteLine($"Calle: {empleados[i].Direccion.Calle}");
            Console.WriteLine($"Ciudad: {empleados[i].Direccion.Ciudad}");
            Console.WriteLine($"Código Postal: {empleados[i].Direccion.CodigoPostal}");
            Console.WriteLine("-------------------------------------------------");
        }
    }

    static void FiltrarEmpleadosPorCiudad(List<Empleado> empleados)
    {
        if (empleados.Count == 0)
        {
            Console.WriteLine("No hay empleados registrados.");
            return;
        }

        Console.Write("Ingrese la ciudad para filtrar empleados: ");
        string ciudadBuscada = Console.ReadLine();
        bool hayEmpleados = false;

        Console.WriteLine($"\nEmpleados que viven en {ciudadBuscada}:");
        Console.WriteLine("-------------------------------------------------");

        foreach (var empleado in empleados)
        {
            if (empleado.Direccion.Ciudad.Equals(ciudadBuscada, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"Nombre: {empleado.Nombre}");
                Console.WriteLine($"Calle: {empleado.Direccion.Calle}");
                Console.WriteLine($"Código Postal: {empleado.Direccion.CodigoPostal}");
                Console.WriteLine("-------------------------------------------------");
                hayEmpleados = true;
            }
        }

        if (!hayEmpleados)
        {
            Console.WriteLine($"No se encontraron empleados en la ciudad {ciudadBuscada}.");
        }
    }

    static bool ValidarCodigoPostal(string codigoPostal)
    {
        return codigoPostal.Length == 5 && int.TryParse(codigoPostal, out _);
    }
}
