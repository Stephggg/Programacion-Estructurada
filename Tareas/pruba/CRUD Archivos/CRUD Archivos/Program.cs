using System;
using System.IO;
using System.Text;

public class Estudiante
{
    public int CIF;
    public string Nombre;
    public string Apellido;

    public Estudiante(int cif, string nombre, string apellido)
    {
        this.CIF = cif;
        this.Nombre = nombre;
        this.Apellido = apellido;

    }
}

public class Asignatura
{
    public int Id;
    public string Nombre;
    public string Semestre;

    public Asignatura(int id, string nombre, string semestre)
    {
        this.Id = id;
        this.Nombre = nombre;
        this.Semestre = semestre;
    }
}

public class Calificacion
{
    public int EstudianteCIF;
    public int AsignaturaId;
    public double Nota;

    public Calificacion(int estudiantecif, int asignaturaId, double nota)
    {
        this.EstudianteCIF = estudiantecif;
        this.AsignaturaId = asignaturaId;
        this.Nota = nota;
    }
}

class GestionAcademica
{
    static Estudiante[] estudiantes = new Estudiante[100];
    static Asignatura[] asignaturas = new Asignatura[100];
    static Calificacion[] calificaciones = new Calificacion[100];

    static int contarEstudiantes = 0;
    static int contarAsignaturas = 0;
    static int contarCalificaciones = 0;

    const string archivoEstudiantes = "estudiantes.bin";
    const string archivoAsignaturas = "asignaturas.bin";
    const string archivoCalificaciones = "calificaciones.bin";

    static void Main(string[] args)
    {
        int eleccion;
        do
        {
            Console.WriteLine("*************************************");
            Console.WriteLine("| Menu:                             |");
            Console.WriteLine("| 1. Agregar nuevo estudiante       |");
            Console.WriteLine("| 2. Mostrar estudiantes            |");
            Console.WriteLine("| 3. Agregar nueva asignatura       |");
            Console.WriteLine("| 4. Mostrar asignaturas            |");
            Console.WriteLine("| 5. Agregar calificacion           |");
            Console.WriteLine("| 6. Mostrar calificaciones         |");
            Console.WriteLine("| 7. Guardar registros en disco     |");
            Console.WriteLine("| 8. Cargar registros desde disco   |");
            Console.WriteLine("| 9. Salir                          |");
            Console.WriteLine("*************************************");

            try
            {
                Console.Write("Ingrese una opcion del menu: ");
                eleccion = Convert.ToInt32(Console.ReadLine());

                try
                {
                    switch (eleccion)
                    {
                        case 1: AgregarEstudiante(); break;
                        case 2: MostrarEstudiantes(); break;
                        case 3: AgregarAsignatura(); break;
                        case 4: MostrarAsignaturas(); break;
                        case 5: AgregarCalificacion(); break;
                        case 6: MostrarCalificaciones(); break;
                        case 7: GuardarEnDisco(); break;
                        case 8: CargarDesdeDisco(); break;
                        case 9: break;
                        default: Console.WriteLine("Opcion incorrecta. Inténtelo de nuevo."); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ocurrió un error: {ex.Message}");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Entrada inválida. Por favor ingrese un número válido.");
                eleccion = 0;
            }

        } while (eleccion != 9);
    }

    static void AgregarEstudiante()
    {
        try
        {
            Console.Write("CIF del estudiante: ");
            int cif = Convert.ToInt32(Console.ReadLine());
            Console.Write("Nombre del estudiante: ");
            string nombre = Console.ReadLine();
            Console.Write("Apellido del estudiante: ");
            string apellido = Console.ReadLine();

            estudiantes[contarEstudiantes] = new Estudiante(cif, nombre, apellido);
            contarEstudiantes++;
            Console.Clear();
            Console.WriteLine("Estudiante agregado correctamente.");
        }
        catch (FormatException ex)
        {
            Console.Clear();
            Console.WriteLine($"Entrada inválida. Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.Clear();
            Console.WriteLine($"Error al agregar estudiante: {ex.Message}");
        }
    }

    static void MostrarEstudiantes()
    {
        try
        {
            if (contarEstudiantes == 0)
            {
                Console.Clear();
                Console.WriteLine("No hay estudiantes registrados.");
                return;
            }
            Console.Clear();
            Console.WriteLine($"***************************************************************");
            Console.WriteLine($" Estudiante   |       Nombre    |     Apellido    |    CIF    |");
            for (int i = 0; i < contarEstudiantes; i++)
            {
                Console.WriteLine($" Estudiante {i + 1}:| {estudiantes[i].Nombre}            | {estudiantes[i].Apellido}        | {estudiantes[i].CIF}  |");

            }
            Console.WriteLine($"***************************************************************");

            Console.WriteLine("\n\n Presione Enter para continuar");

            Console.ReadKey();
            Console.Clear();


        }
        catch (Exception ex)
        {
            Console.Clear();
            Console.WriteLine($"Error al mostrar estudiantes: {ex.Message}");
        }
    }

    static void AgregarAsignatura()
    {


        try
        {
            Console.Write("ID de la asignatura: ");
            int id = Convert.ToInt32(Console.ReadLine());
            Console.Write("Nombre de la asignatura: ");
            string nombre = Console.ReadLine();
            Console.Write("Semestre: ");
            string semestre = Console.ReadLine();

            asignaturas[contarAsignaturas] = new Asignatura(id, nombre, semestre);
            contarAsignaturas++;
            Console.WriteLine("Asignatura agregada correctamente.");
        }
        catch (FormatException ex)
        {
            Console.Clear();
            Console.WriteLine($"Entrada inválida. Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.Clear();
            Console.WriteLine($"Error al agregar asignatura: {ex.Message}");
        }
    }

    static void MostrarAsignaturas()
    {
        try
        {
            if (contarAsignaturas == 0)
            {
                Console.WriteLine("No hay asignaturas registradas.");
                return;
            }
            Console.Clear();
            Console.WriteLine($"***************************************************************");
            Console.WriteLine($" Asignatura     |                    Nombre                   |       Semestre      |");
            for (int i = 0; i < contarAsignaturas; i++)
            {
                Console.WriteLine($" Asignatura {asignaturas[i].Id}:| {asignaturas[i].Nombre}        | {asignaturas[i].Semestre}          |");

            }

            Console.WriteLine($"***************************************************************");

            Console.WriteLine("\n\n Presione Enter para continuar");
            Console.ReadKey();
            Console.Clear();

        }
        catch (Exception ex)
        {
            Console.Clear();
            Console.WriteLine($"Error al mostrar asignaturas: {ex.Message}");
        }
    }

    static void AgregarCalificacion()
    {
        Console.WriteLine($"*************************************************************************************");
        Console.WriteLine($" Asignatura     |                    Nombre                   |       Semestre      |");
        for (int i = 0; i < contarAsignaturas; i++)
        {
            Console.WriteLine($" Asignatura {asignaturas[i].Id}:| {asignaturas[i].Nombre}             | {asignaturas[i].Semestre}          |");

        }

        Console.WriteLine($"**************************************************************************************");


        try
        {
            Console.Write("CIF del estudiante: ");
            int estudianteId = Convert.ToInt32(Console.ReadLine());
            Console.Write("ID de la asignatura: ");
            int asignaturaId = Convert.ToInt32(Console.ReadLine());
            Console.Write("Calificación: ");
            double nota = Convert.ToDouble(Console.ReadLine());

            calificaciones[contarCalificaciones] = new Calificacion(estudianteId, asignaturaId, nota);
            contarCalificaciones++;
            Console.WriteLine("Calificación agregada correctamente.");
        }
        catch (FormatException ex)
        {
            Console.Clear();
            Console.WriteLine($"Entrada inválida. Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.Clear();
            Console.WriteLine($"Error al agregar calificación: {ex.Message}");
        }
    }

    static void MostrarCalificaciones()
    {
        try
        {
            if (contarCalificaciones == 0)
            {
                Console.WriteLine("No hay calificaciones registradas.");
                return;
            }

            Console.WriteLine($"*************************************************************************************");
            Console.WriteLine($" Asignatura     |                    Nombre                   |       Semestre      |");
            for (int i = 0; i < contarAsignaturas; i++)
            {
                Console.WriteLine($" Asignatura {asignaturas[i].Id}:| {asignaturas[i].Nombre}             | {asignaturas[i].Semestre}          |");

            }

            Console.WriteLine($"**************************************************************************************");

            Console.Write("Ingrese el ID o Nombre de la asignatura: ");
            string filtro = Console.ReadLine();


            for (int i = 0; i < contarAsignaturas; i++)
            {
                if (asignaturas[i].Id.ToString() == filtro || asignaturas[i].Nombre.Equals(filtro, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"\nCalificaciones para la asignatura: {asignaturas[i].Nombre} (ID: {asignaturas[i].Id})");

                    for (int j = 0; j < contarCalificaciones; j++)
                    {
                        if (calificaciones[j].AsignaturaId == asignaturas[i].Id)
                        {
                            Estudiante estudiante = null;
                            for (int k = 0; k < contarEstudiantes; k++)
                            {
                                if (estudiantes[k].CIF == calificaciones[j].EstudianteCIF)
                                {
                                    estudiante = estudiantes[k];
                                    break;
                                }
                            }

                            if (estudiante != null)
                            {
                                Console.WriteLine($"Estudiante CIF: {estudiante.CIF} | Nombre: {estudiante.Nombre} {estudiante.Apellido} | Nota: {calificaciones[j].Nota} |");
                            }
                        }
                    }
                    return;
                }
            }

            Console.WriteLine("No se encontró ninguna asignatura con el ID o Nombre proporcionado.");
        }
        catch (Exception ex)
        {
            Console.Clear();
            Console.WriteLine($"Error al mostrar calificaciones: {ex.Message}");
        }
    }


    static void GuardarEnDisco()
    {
        try
        {
            // Guardar estudiantes
            if (contarEstudiantes > 0)
            {
                using (FileStream fsEstudiantes = new FileStream(archivoEstudiantes, FileMode.Append, FileAccess.Write))
                {
                    using (MemoryStream msEstudiantes = new MemoryStream())
                    {
                        for (int i = 0; i < contarEstudiantes; i++)
                        {
                            EscribirCadenaBinaria(msEstudiantes, estudiantes[i].CIF.ToString());
                            EscribirCadenaBinaria(msEstudiantes, estudiantes[i].Nombre);
                            EscribirCadenaBinaria(msEstudiantes, estudiantes[i].Apellido);
                        }
                        fsEstudiantes.Write(msEstudiantes.ToArray(), 0, (int)msEstudiantes.Length);
                    }
                }
            }

            // Guardar asignaturas
            if (contarAsignaturas > 0)
            {
                using (FileStream fsAsignaturas = new FileStream(archivoAsignaturas, FileMode.Append, FileAccess.Write))
                {
                    using (MemoryStream msAsignaturas = new MemoryStream())
                    {
                        for (int i = 0; i < contarAsignaturas; i++)
                        {
                            EscribirCadenaBinaria(msAsignaturas, asignaturas[i].Id.ToString());
                            EscribirCadenaBinaria(msAsignaturas, asignaturas[i].Nombre);
                            EscribirCadenaBinaria(msAsignaturas, asignaturas[i].Semestre);
                        }
                        fsAsignaturas.Write(msAsignaturas.ToArray(), 0, (int)msAsignaturas.Length);
                    }
                }
            }

            // Guardar calificaciones
            if (contarCalificaciones > 0)
            {
                using (FileStream fsCalificaciones = new FileStream(archivoCalificaciones, FileMode.Append, FileAccess.Write))
                {
                    using (MemoryStream msCalificaciones = new MemoryStream())
                    {
                        for (int i = 0; i < contarCalificaciones; i++)
                        {
                            EscribirCadenaBinaria(msCalificaciones, calificaciones[i].EstudianteCIF.ToString());
                            EscribirCadenaBinaria(msCalificaciones, calificaciones[i].AsignaturaId.ToString());
                            EscribirCadenaBinaria(msCalificaciones, calificaciones[i].Nota.ToString());
                        }
                        fsCalificaciones.Write(msCalificaciones.ToArray(), 0, (int)msCalificaciones.Length);
                    }
                }
            }
            Console.Clear();
            Console.WriteLine("Registros guardados en disco.");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Error al guardar en disco: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error general: {ex.Message}");
        }
    }


    static void CargarDesdeDisco()
    {
        try
        {
            if (File.Exists(archivoEstudiantes) && File.Exists(archivoAsignaturas) && File.Exists(archivoCalificaciones))
            {
                byte[] datosEstudiantes = File.ReadAllBytes(archivoEstudiantes);
                byte[] datosAsignaturas = File.ReadAllBytes(archivoAsignaturas);
                byte[] datosCalificaciones = File.ReadAllBytes(archivoCalificaciones);

                using (MemoryStream msEstudiantes = new MemoryStream(datosEstudiantes))
                using (MemoryStream msAsignaturas = new MemoryStream(datosAsignaturas))
                using (MemoryStream msCalificaciones = new MemoryStream(datosCalificaciones))
                {
                    contarEstudiantes = 0;
                    contarAsignaturas = 0;
                    contarCalificaciones = 0;

                    // Cargar estudiantes
                    while (msEstudiantes.Position < msEstudiantes.Length)
                    {
                        int id = int.Parse(LeerCadenaBinaria(msEstudiantes));
                        string nombre = LeerCadenaBinaria(msEstudiantes);
                        string apellido = LeerCadenaBinaria(msEstudiantes);
                        estudiantes[contarEstudiantes] = new Estudiante(id, nombre, apellido);
                        contarEstudiantes++;
                    }

                    // Cargar asignaturas
                    while (msAsignaturas.Position < msAsignaturas.Length)
                    {
                        int id = int.Parse(LeerCadenaBinaria(msAsignaturas));
                        string nombre = LeerCadenaBinaria(msAsignaturas);
                        string semestre = LeerCadenaBinaria(msAsignaturas);
                        asignaturas[contarAsignaturas] = new Asignatura(id, nombre, semestre);
                        contarAsignaturas++;
                    }

                    // Cargar calificaciones
                    while (msCalificaciones.Position < msCalificaciones.Length)
                    {
                        int estudianteId = int.Parse(LeerCadenaBinaria(msCalificaciones));
                        int asignaturaId = int.Parse(LeerCadenaBinaria(msCalificaciones));
                        double nota = double.Parse(LeerCadenaBinaria(msCalificaciones));
                        calificaciones[contarCalificaciones] = new Calificacion(estudianteId, asignaturaId, nota);
                        contarCalificaciones++;
                    }
                }
                Console.Clear();

                Console.WriteLine("Registros cargados desde disco.");
            }
            else
            {
                Console.WriteLine("No se encontraron archivos de datos.");
            }
        }
        catch (IOException ex)
        {
            Console.Clear();
            Console.WriteLine($"Error al cargar desde disco: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.Clear();
            Console.WriteLine($"Error general: {ex.Message}");
        }
    }

    static void EscribirCadenaBinaria(MemoryStream memoria, string texto)
    {
        byte[] longitudBytes = BitConverter.GetBytes(texto.Length);
        byte[] textoBytes = Encoding.UTF8.GetBytes(texto);
        memoria.Write(longitudBytes, 0, longitudBytes.Length);
        memoria.Write(textoBytes, 0, textoBytes.Length);
    }

    static string LeerCadenaBinaria(MemoryStream memoria)
    {
        byte[] longitudBytes = new byte[4];
        memoria.Read(longitudBytes, 0, 4);
        int longitud = BitConverter.ToInt32(longitudBytes, 0);
        byte[] textoBytes = new byte[longitud];
        memoria.Read(textoBytes, 0, longitud);
        return Encoding.UTF8.GetString(textoBytes);
    }
}

