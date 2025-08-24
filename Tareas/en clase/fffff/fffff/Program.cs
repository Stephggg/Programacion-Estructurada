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
        string archivoJson = "alumnos.json";  // Archivo JSON
        string archivoBinario = "alumnos.dat"; // Archivo binario

        // Cargar los alumnos desde el archivo binario si existe
        if (File.Exists(archivoBinario))
        {
            alumnos = CargarAlumnosBinario(archivoBinario);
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
            Console.WriteLine("5. CRUD Clases y Calificaciones");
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
                    GuardarAlumnosJson(archivoJson, alumnos);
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
                        GuardarAlumnosJson(archivoJson, alumnos);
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
                        GuardarAlumnosJson(archivoJson, alumnos);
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
                    // CRUD Clases y Calificaciones
                    matricula = IngresarDato("Introduce la matrícula del alumno para ingresar a CRUD de clases", true);
                    index = alumnos.FindIndex(a => a.Matricula == matricula);
                    if (index != -1)
                    {
                        Alumno alumno = alumnos[index];
                        bool salirCRUD = false;

                        while (!salirCRUD)
                        {
                            Console.Clear();
                            Console.WriteLine($"\n--- CRUD de Clases y Calificaciones para {alumno.Nombre} ---");
                            Console.WriteLine("1. Agregar Clase y Calificaciones");
                            Console.WriteLine("2. Ver Calificaciones");
                            Console.WriteLine("3. Modificar Calificaciones");
                            Console.WriteLine("4. Eliminar Clase");
                            Console.WriteLine("5. Regresar al menú principal");
                            Console.Write("Selecciona una opción: ");

                            int opcionCRUD = Convert.ToInt32(Console.ReadLine());

                            switch (opcionCRUD)
                            {
                                case 1:
                                    Console.Clear();
                                    // Agregar Clase y Calificaciones
                                    string nombreClase = IngresarDato("Nombre de la Clase", true);
                                    float corte1 = IngresarNota("Nota del Corte 1");
                                    float corte2 = IngresarNota("Nota del Corte 2");
                                    float corte3 = IngresarNota("Nota del Corte 3");

                                    alumno.Clases.Add(new Clase(nombreClase, corte1, corte2, corte3));
                                    alumnos[index] = alumno;
                                    GuardarAlumnosJson(archivoJson, alumnos);
                                    Console.WriteLine("Clase y notas agregadas correctamente.");
                                    Esperar();
                                    break;

                                case 2:
                                    Console.Clear();
                                    // Ver Calificaciones
                                    if (alumno.Clases.Count > 0)
                                    {
                                        GenerarReporte(alumno);
                                    }
                                    else
                                    {
                                        Console.WriteLine("No hay clases registradas para este alumno.");
                                    }
                                    Esperar();
                                    break;

                                case 3:
                                    Console.Clear();
                                    // Modificar Calificaciones
                                    nombreClase = IngresarDato("Nombre de la Clase a modificar", true);
                                    int claseIndex = alumno.Clases.FindIndex(c => c.NombreClase == nombreClase);

                                    if (claseIndex != -1)
                                    {
                                        Clase clase = alumno.Clases[claseIndex];
                                        clase.Corte1 = IngresarNota("Nueva Nota del Corte 1");
                                        clase.Corte2 = IngresarNota("Nueva Nota del Corte 2");
                                        clase.Corte3 = IngresarNota("Nueva Nota del Corte 3");

                                        alumno.Clases[claseIndex] = clase;
                                        alumnos[index] = alumno;
                                        GuardarAlumnosJson(archivoJson, alumnos);
                                        Console.WriteLine("Notas modificadas correctamente.");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Clase no encontrada.");
                                    }
                                    Esperar();
                                    break;

                                case 4:
                                    Console.Clear();
                                    // Eliminar Clase
                                    nombreClase = IngresarDato("Nombre de la Clase a eliminar", true);
                                    claseIndex = alumno.Clases.FindIndex(c => c.NombreClase == nombreClase);

                                    if (claseIndex != -1)
                                    {
                                        alumno.Clases.RemoveAt(claseIndex);
                                        alumnos[index] = alumno;
                                        GuardarAlumnosJson(archivoJson, alumnos);
                                        Console.WriteLine("Clase eliminada correctamente.");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Clase no encontrada.");
                                    }
                                    Esperar();
                                    break;

                                case 5:
                                    salirCRUD = true;
                                    break;

                                default:
                                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                                    Esperar();
                                    break;
                            }
                        }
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

        // Al salir, guardar los alumnos en el archivo binario
        GuardarAlumnosBinario(archivoBinario, alumnos);
    }

    static void Esperar()
    {
        Console.WriteLine("\nPresiona cualquier tecla para continuar...");
        Console.ReadKey();
    }

    // Guardar alumnos en un archivo JSON
    static void GuardarAlumnosJson(string archivo, List<Alumno> alumnos)
    {
        string json = JsonSerializer.Serialize(alumnos);
        File.WriteAllText(archivo, json);
    }

    // Cargar alumnos desde un archivo JSON
    static List<Alumno> CargarAlumnosJson(string archivo)
    {
        if (!File.Exists(archivo)) return new List<Alumno>();

        string json = File.ReadAllText(archivo);
        return JsonSerializer.Deserialize<List<Alumno>>(json);
    }

    // Buscar Alumno
    static Alumno? BuscarAlumno(List<Alumno> alumnos, string matricula)
    {
        return alumnos.Find(a => a.Matricula == matricula);
    }

    // Generar reporte de calificaciones en formato tabular
    static void GenerarReporte(Alumno alumno)
    {
        Console.WriteLine($"\n--- Reporte de Calificaciones de {alumno.Nombre} ---");

        // Encabezado de la tabla
        Console.WriteLine("Clase".PadRight(20) + "Corte 1".PadRight(10) + "Corte 2".PadRight(10) + "Corte 3".PadRight(10) + "Promedio".PadRight(10));
        Console.WriteLine(new string('-', 70)); // Línea divisoria

        // Detalle de cada clase
        foreach (var clase in alumno.Clases)
        {
            Console.WriteLine($"{clase.NombreClase.PadRight(20)} {clase.Corte1.ToString("F2").PadRight(10)} {clase.Corte2.ToString("F2").PadRight(10)} {clase.Corte3.ToString("F2").PadRight(10)} {clase.Promedio().ToString("F2").PadRight(10)}");
        }

        // Total del promedio general
        if (alumno.Clases.Count > 0)
        {
            float promedioGeneral = 0;
            foreach (var clase in alumno.Clases)
            {
                promedioGeneral += clase.Promedio();
            }
            promedioGeneral /= alumno.Clases.Count;

            Console.WriteLine(new string('-', 70)); // Línea divisoria
            Console.WriteLine($"Promedio General".PadRight(20) + $"{promedioGeneral:F2}".PadRight(10));
        }
        else
        {
            Console.WriteLine("No hay clases registradas para este alumno.");
        }
    }


    // Ingresar dato (con validación)
    static string IngresarDato(string mensaje, bool obligatorio)
    {
        string dato;
        do
        {
            Console.Write(mensaje + (obligatorio ? ": " : " (puede dejar en blanco): "));
            dato = Console.ReadLine();
        } while (obligatorio && string.IsNullOrWhiteSpace(dato));
        return dato;
    }

    // Ingresar nota con validación
    static float IngresarNota(string mensaje)
    {
        float nota;
        while (true)
        {
            Console.Write(mensaje + ": ");
            if (float.TryParse(Console.ReadLine(), out nota) && nota >= 0 && nota <= 100) // Asegúrate de que las notas estén entre 0 y 100
            {
                return nota;
            }
            Console.WriteLine("Nota inválida. Por favor, ingrese un valor entre 0 y 100.");
        }
    }


    // Guardar alumnos en un archivo binario
    static void GuardarAlumnosBinario(string archivo, List<Alumno> alumnos)
    {
        using (FileStream stream = new FileStream(archivo, FileMode.Create))
        using (BinaryWriter writer = new BinaryWriter(stream))
        {
            writer.Write(alumnos.Count);
            foreach (var alumno in alumnos)
            {
                writer.Write(alumno.Matricula);
                writer.Write(alumno.Nombre);
                writer.Write(alumno.Carrera);
                writer.Write(alumno.Clases.Count);
                foreach (var clase in alumno.Clases)
                {
                    writer.Write(clase.NombreClase);
                    writer.Write(clase.Corte1);
                    writer.Write(clase.Corte2);
                    writer.Write(clase.Corte3);
                }
            }
        }
    }

    // Cargar alumnos desde un archivo binario
    static List<Alumno> CargarAlumnosBinario(string archivo)
    {
        List<Alumno> alumnos = new List<Alumno>();

        using (FileStream stream = new FileStream(archivo, FileMode.Open))
        using (BinaryReader reader = new BinaryReader(stream))
        {
            int count = reader.ReadInt32();
            for (int i = 0; i < count; i++)
            {
                string matricula = reader.ReadString();
                string nombre = reader.ReadString();
                string carrera = reader.ReadString();
                Alumno alumno = new Alumno(matricula, nombre, carrera);

                int clasesCount = reader.ReadInt32();
                for (int j = 0; j < clasesCount; j++)
                {
                    string nombreClase = reader.ReadString();
                    float corte1 = reader.ReadSingle();
                    float corte2 = reader.ReadSingle();
                    float corte3 = reader.ReadSingle();
                    alumno.Clases.Add(new Clase(nombreClase, corte1, corte2, corte3));
                }

                alumnos.Add(alumno);
            }
        }

        return alumnos;
    }
}
