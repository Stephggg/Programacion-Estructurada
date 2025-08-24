using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

[Serializable]
public struct Alumno
{
    public string Matricula;
    public string Nombre;
    public string Carrera;
    public List<Clase> Clases;

    public Alumno(string matricula, string nombre, string carrera)
    {
        Matricula = matricula;
        Nombre = nombre;
        Carrera = carrera;
        Clases = new List<Clase>();
    }
}

[Serializable]
public struct Clase
{
    public string NombreClase;
    public float Corte1;
    public float Corte2;
    public float Corte3;

    public Clase(string nombreClase, float corte1, float corte2, float corte3)
    {
        NombreClase = nombreClase;
        Corte1 = corte1;
        Corte2 = corte2;
        Corte3 = corte3;
    }

    public float Promedio()
    {
        return (Corte1 + Corte2 + Corte3) / 3;
    }
}

class Program
{
    static void Main(string[] args)
    {
        List<Alumno> alumnos = new List<Alumno>();
        string archivo = "alumnos.json";  // Archivo JSON

        // Cargar los alumnos desde el archivo JSON si existe
        if (File.Exists(archivo))
        {
            alumnos = CargarAlumnosJson(archivo);
        }

        bool salir = false;

        while (!salir)
        {
            Console.Clear();
            Console.WriteLine("\n--- MENÚ ---");
            Console.WriteLine("1. Agregar Alumno");
            Console.WriteLine("2. Buscar Alumno");
            Console.WriteLine("3. Modificar Alumno");
            Console.WriteLine("4. Eliminar Alumno");
            Console.WriteLine("5. Ingresar Clases y Notas");
            Console.WriteLine("6. Generar Reporte de Calificaciones");
            Console.WriteLine("7. Salir");
            Console.Write("Selecciona una opción: ");

            int opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Clear();
                    // Agregar Alumno
                    string matricula = IngresarDato("Matrícula", true);
                    string nombre = IngresarDato("Nombre", true);
                    string carrera = IngresarDato("Carrera", true);

                    alumnos.Add(new Alumno(matricula, nombre, carrera));
                    GuardarAlumnosJson(archivo, alumnos);
                    Console.WriteLine("Alumno agregado correctamente.");
                    Esperar();
                    break;

                case 2:
                    Console.Clear();
                    // Buscar Alumno
                    matricula = IngresarDato("Introduce la matrícula del alumno a buscar", true);
                    Alumno? alumnoEncontrado = BuscarAlumno(alumnos, matricula);
                    if (alumnoEncontrado.HasValue)
                    {
                        Console.WriteLine($"Matrícula: {alumnoEncontrado.Value.Matricula}, Nombre: {alumnoEncontrado.Value.Nombre}, Carrera: {alumnoEncontrado.Value.Carrera}");
                    }
                    else
                    {
                        Console.WriteLine("Alumno no encontrado.");
                    }
                    Esperar();
                    break;

                case 3:
                    Console.Clear();
                    // Modificar Alumno
                    matricula = IngresarDato("Introduce la matrícula del alumno a modificar", true);
                    int index = alumnos.FindIndex(a => a.Matricula == matricula);
                    if (index != -1)
                    {
                        Alumno alumno = alumnos[index];

                        alumno.Nombre = IngresarDato("Nuevo Nombre (deja vacío para no modificar)", false) ?? alumno.Nombre;
                        alumno.Carrera = IngresarDato("Nueva Carrera (deja vacío para no modificar)", false) ?? alumno.Carrera;

                        alumnos[index] = alumno;
                        GuardarAlumnosJson(archivo, alumnos);
                        Console.WriteLine("Alumno modificado correctamente.");
                    }
                    else
                    {
                        Console.WriteLine("Alumno no encontrado.");
                    }
                    Esperar();
                    break;

                case 4:
                    Console.Clear();
                    // Eliminar Alumno
                    matricula = IngresarDato("Introduce la matrícula del alumno a eliminar", true);
                    index = alumnos.FindIndex(a => a.Matricula == matricula);
                    if (index != -1)
                    {
                        alumnos.RemoveAt(index);
                        GuardarAlumnosJson(archivo, alumnos);
                        Console.WriteLine("Alumno eliminado correctamente.");
                    }
                    else
                    {
                        Console.WriteLine("Alumno no encontrado.");
                    }
                    Esperar();
                    break;

                case 5:
                    Console.Clear();
                    // Ingresar Clases y Notas
                    matricula = IngresarDato("Introduce la matrícula del alumno para ingresar clases", true);
                    index = alumnos.FindIndex(a => a.Matricula == matricula);
                    if (index != -1)
                    {
                        Alumno alumno = alumnos[index];

                        string nombreClase = IngresarDato("Nombre de la Clase", true);
                        float corte1 = IngresarNota("Nota del Corte 1");
                        float corte2 = IngresarNota("Nota del Corte 2");
                        float corte3 = IngresarNota("Nota del Corte 3");

                        alumno.Clases.Add(new Clase(nombreClase, corte1, corte2, corte3));
                        alumnos[index] = alumno;
                        GuardarAlumnosJson(archivo, alumnos);
                        Console.WriteLine("Clase y notas agregadas correctamente.");
                    }
                    else
                    {
                        Console.WriteLine("Alumno no encontrado.");
                    }
                    Esperar();
                    break;

                case 6:
                    Console.Clear();
                    // Generar Reporte de Calificaciones
                    matricula = IngresarDato("Introduce la matrícula del alumno para generar el reporte", true);
                    alumnoEncontrado = BuscarAlumno(alumnos, matricula);
                    if (alumnoEncontrado.HasValue)
                    {
                        GenerarReporte(alumnoEncontrado.Value);
                    }
                    else
                    {
                        Console.WriteLine("Alumno no encontrado.");
                    }
                    Esperar();
                    break;

                case 7:
                    // Salir
                    salir = true;
                    Console.WriteLine("Saliendo...");
                    break;

                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    Esperar();
                    break;
            }
        }
    }

    static void Esperar()
    {
        Console.WriteLine("\nPresiona cualquier tecla para continuar...");
        Console.ReadKey();
    }

    // Guardar alumnos en un archivo JSON
    static void GuardarAlumnosJson(string archivo, List<Alumno> alumnos)
    {
        string json = JsonSerializer.Serialize(alumnos, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(archivo, json);
    }

    // Cargar alumnos desde un archivo JSON
    static List<Alumno> CargarAlumnosJson(string archivo)
    {
        string json = File.ReadAllText(archivo);
        return JsonSerializer.Deserialize<List<Alumno>>(json) ?? new List<Alumno>();
    }

    // Buscar un alumno por matrícula
    static Alumno? BuscarAlumno(List<Alumno> alumnos, string matricula)
    {
        foreach (Alumno alumno in alumnos)
        {
            if (alumno.Matricula == matricula)
            {
                return alumno;
            }
        }
        return null;
    }

    // Generar el reporte de calificaciones en formato tabular usando PadRight
    static void GenerarReporte(Alumno alumno)
    {
        Console.WriteLine($"\n--- Reporte de Calificaciones para {alumno.Nombre} (Matrícula: {alumno.Matricula}) ---");
        Console.WriteLine($"Carrera: {alumno.Carrera}");
        Console.WriteLine($"{"Clase".PadRight(20)}{"Corte 1".PadRight(10)}{"Corte 2".PadRight(10)}{"Corte 3".PadRight(10)}{"Promedio".PadRight(10)}");

        foreach (var clase in alumno.Clases)
        {
            Console.WriteLine($"{clase.NombreClase.PadRight(20)}{clase.Corte1.ToString().PadRight(10)}{clase.Corte2.ToString().PadRight(10)}{clase.Corte3.ToString().PadRight(10)}{clase.Promedio().ToString("F2").PadRight(10)}");
        }
    }

    // Validar entrada de notas
    static float IngresarNota(string mensaje)
    {
        float nota;
        do
        {
            Console.Write($"{mensaje} (entre 0 y 100): ");
            if (!float.TryParse(Console.ReadLine(), out nota) || nota < 0 || nota > 100)
            {
                Console.WriteLine("Error: La nota debe estar entre 0 y 100.");
            }
        } while (nota < 0 || nota > 100);
        return nota;
    }

    // Ingresar dato con validación (puede ser opcional si allowEmpty es false)
    static string IngresarDato(string mensaje, bool obligatorio)
    {
        string dato;
        do
        {
            Console.Write($"{mensaje}: ");
            dato = Console.ReadLine();
            if (obligatorio && string.IsNullOrEmpty(dato))
            {
                Console.WriteLine("Este campo es obligatorio.");
            }
        } while (obligatorio && string.IsNullOrEmpty(dato));
        return dato;
    }
}
