using System;
using System.IO;
using System.Text;

public class Estudiante
{
    public int CIF; // Este se usa como identificador único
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
    public int Id; // Este se usa como identificador único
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
    public int EstudianteCIF; // Usamos CIF del estudiante como identificador
    public int AsignaturaId; // ID de la asignatura
    public double Nota; // Valor de la calificación

    public Calificacion(int estudianteCIF, int asignaturaId, double nota)
    {
        this.EstudianteCIF = estudianteCIF;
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
        int eleccion = 0; // Inicializar eleccion
        do
        {
            Console.WriteLine("*************************************");
            Console.WriteLine("| Menu:                             |");
            Console.WriteLine("| 1. Agregar nuevo estudiante       |");
            Console.WriteLine("| 2. Editar estudiante              |");
            Console.WriteLine("| 3. Eliminar estudiante            |");
            Console.WriteLine("| 4. Agregar nueva asignatura       |");
            Console.WriteLine("| 5. Editar asignatura              |");
            Console.WriteLine("| 6. Eliminar asignatura            |");
            Console.WriteLine("| 7. Agregar calificacion           |");
            Console.WriteLine("| 8. Editar calificacion            |");
            Console.WriteLine("| 9. Eliminar calificacion          |");
            Console.WriteLine("| 10. Mostrar estudiantes            |");
            Console.WriteLine("| 11. Mostrar asignaturas            |");
            Console.WriteLine("| 12. Mostrar calificaciones         |");
            Console.WriteLine("| 13. Guardar registros en disco     |");
            Console.WriteLine("| 14. Cargar registros desde disco   |");
            Console.WriteLine("| 15. Salir                          |");
            Console.WriteLine("*************************************");

            try
            {
                Console.Write("Ingrese una opcion del menu: ");
                eleccion = Convert.ToInt32(Console.ReadLine());

                switch (eleccion)
                {
                    case 1: AgregarEstudiante(); break;
                    case 2: EditarEstudiante(); break;
                    case 3: EliminarEstudiante(); break;
                    case 4: AgregarAsignatura(); break;
                    case 5: EditarAsignatura(); break;
                    case 6: EliminarAsignatura(); break;
                    case 7: AgregarCalificacion(); break;
                    case 8: EditarCalificacion(); break;
                    case 9: EliminarCalificacion(); break;
                    case 10: MostrarEstudiantes(); break;
                    case 11: MostrarAsignaturas(); break;
                    case 12: MostrarCalificaciones(); break;
                    case 13: GuardarEnDisco(); break;
                    case 14: CargarDesdeDisco(); break;
                    case 15: Console.WriteLine("Saliendo..."); break; // Salir
                    default: Console.WriteLine("Opcion incorrecta. Inténtelo de nuevo."); break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Entrada inválida. Por favor ingrese un número válido.");
                eleccion = 0; // Reiniciar elección para continuar el bucle
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocurrió un error: {ex.Message}");
            }
        } while (eleccion != 15);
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
                    Console.WriteLine($" Estudiante {i + 1}:| {estudiantes[i].Nombre.PadRight(15)} | {estudiantes[i].Apellido.PadRight(15)} | {estudiantes[i].CIF.ToString().PadRight(10)} |");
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

        static void EditarEstudiante()
        {
            try
            {
                Console.Write("Ingrese el CIF del estudiante a editar: ");
                int cif = Convert.ToInt32(Console.ReadLine());

                // Buscar el estudiante por CIF
                for (int i = 0; i < contarEstudiantes; i++)
                {
                    if (estudiantes[i].CIF == cif)
                    {
                        Console.Write("Nuevo nombre del estudiante: ");
                        estudiantes[i].Nombre = Console.ReadLine();
                        Console.Write("Nuevo apellido del estudiante: ");
                        estudiantes[i].Apellido = Console.ReadLine();

                        Console.Clear();
                        Console.WriteLine("Estudiante editado correctamente.");
                        return;
                    }
                }

                Console.Clear();
                Console.WriteLine("Estudiante no encontrado.");
            }
            catch (FormatException ex)
            {
                Console.Clear();
                Console.WriteLine($"Entrada inválida. Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.Clear();
                Console.WriteLine($"Error al editar estudiante: {ex.Message}");
            }
        }

        static void EliminarEstudiante()
        {
            try
            {
                Console.Write("Ingrese el CIF del estudiante a eliminar: ");
                int cif = Convert.ToInt32(Console.ReadLine());

                for (int i = 0; i < contarEstudiantes; i++)
                {
                    if (estudiantes[i].CIF == cif)
                    {
                        // Mover los elementos siguientes una posición hacia atrás
                        for (int j = i; j < contarEstudiantes - 1; j++)
                        {
                            estudiantes[j] = estudiantes[j + 1];
                        }
                        contarEstudiantes--;
                        estudiantes[contarEstudiantes] = null; // Opcional: limpiar la referencia del último estudiante
                        Console.Clear();
                        Console.WriteLine("Estudiante eliminado correctamente.");
                        return;
                    }
                }

                Console.Clear();
                Console.WriteLine("Estudiante no encontrado.");
            }
            catch (FormatException ex)
            {
                Console.Clear();
                Console.WriteLine($"Entrada inválida. Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.Clear();
                Console.WriteLine($"Error al eliminar estudiante: {ex.Message}");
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
                Console.WriteLine($"********************************************************************************");
                Console.WriteLine($" Asignatura     | Nombre                                  | Semestre           |");
                Console.WriteLine($"********************************************************************************");
                for (int i = 0; i < contarAsignaturas; i++)
                {
                    Console.WriteLine($" {asignaturas[i].Id.ToString().PadRight(15)}| {asignaturas[i].Nombre.PadRight(40)}| {asignaturas[i].Semestre.PadRight(18)}|");
                }
                Console.WriteLine($"********************************************************************************");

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
            Console.WriteLine($"*************************************************************************************");

            for (int i = 0; i < contarAsignaturas; i++)
            {
                Console.WriteLine($" Asignatura {asignaturas[i].Id.ToString().PadRight(15)} | {asignaturas[i].Nombre.PadRight(40)} | {asignaturas[i].Semestre.ToString().PadRight(20)} |");
            }

            Console.WriteLine($"*************************************************************************************");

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

        static void EditarAsignatura()
        {
            try
            {
                Console.Write("Ingrese el ID de la asignatura a editar: ");
                int id = Convert.ToInt32(Console.ReadLine());

                Asignatura asignatura = null;
                for (int i = 0; i < contarAsignaturas; i++)
                {
                    if (asignaturas[i].Id == id)
                    {
                        asignatura = asignaturas[i];
                        break;
                    }
                }

                if (asignatura != null)
                {
                    Console.Write("Nuevo nombre de la asignatura (dejar en blanco para no cambiar): ");
                    string nuevoNombre = Console.ReadLine();
                    Console.Write("Nuevo semestre (dejar en blanco para no cambiar): ");
                    string nuevoSemestre = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(nuevoNombre))
                    {
                        asignatura.Nombre = nuevoNombre;
                    }

                    if (!string.IsNullOrWhiteSpace(nuevoSemestre))
                    {
                        asignatura.Semestre = nuevoSemestre;
                    }

                    Console.Clear();
                    Console.WriteLine("Asignatura editada correctamente.");
                }
                else
                {
                    Console.WriteLine("No se encontró ninguna asignatura con ese ID.");
                }
            }
            catch (FormatException ex)
            {
                Console.Clear();
                Console.WriteLine($"Entrada inválida. Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.Clear();
                Console.WriteLine($"Error al editar asignatura: {ex.Message}");
            }
        }

        static void EliminarAsignatura()
        {
            try
            {
                Console.Write("Ingrese el ID de la asignatura a eliminar: ");
                int id = Convert.ToInt32(Console.ReadLine());

                int index = -1;
                for (int i = 0; i < contarAsignaturas; i++)
                {
                    if (asignaturas[i].Id == id)
                    {
                        index = i;
                        break;
                    }
                }

                if (index != -1)
                {
                    // Desplazar las asignaturas hacia la izquierda para eliminar la asignatura
                    for (int i = index; i < contarAsignaturas - 1; i++)
                    {
                        asignaturas[i] = asignaturas[i + 1];
                    }
                    asignaturas[contarAsignaturas - 1] = null; // Limpiar la última posición
                    contarAsignaturas--;
                    Console.Clear();
                    Console.WriteLine("Asignatura eliminada correctamente.");
                }
                else
                {
                    Console.WriteLine("No se encontró ninguna asignatura con ese ID.");
                }
            }
            catch (FormatException ex)
            {
                Console.Clear();
                Console.WriteLine($"Entrada inválida. Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.Clear();
                Console.WriteLine($"Error al eliminar asignatura: {ex.Message}");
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

                Console.Clear();
                Console.Write("Ingrese el ID de la asignatura para mostrar las calificaciones: ");
                int asignaturaId = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine($"*******************************************************************************************************");
                Console.WriteLine($" Estudiante CIF  | Nombre                                    | Asignatura        | Nota               |");
                Console.WriteLine($"-----------------|-------------------------------------------|-------------------|--------------------|");

                bool hayCalificaciones = false;

                for (int j = 0; j < contarCalificaciones; j++)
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

                    if (estudiante != null && calificaciones[j].AsignaturaId == asignaturaId)
                    {
                        Asignatura asignatura = null;
                        for (int m = 0; m < contarAsignaturas; m++)
                        {
                            if (asignaturas[m].Id == calificaciones[j].AsignaturaId)
                            {
                                asignatura = asignaturas[m];
                                break;
                            }
                        }

                        if (asignatura != null)
                        {
                            Console.WriteLine($" {estudiante.CIF.ToString().PadRight(15)}| {estudiante.Nombre.PadRight(40)}| {asignatura.Nombre.PadRight(18)}| {calificaciones[j].Nota.ToString().PadRight(18)}|");
                            hayCalificaciones = true;
                        }
                    }
                }

                if (!hayCalificaciones)
                {
                    Console.WriteLine("No hay calificaciones registradas para esta asignatura.");
                }

                Console.WriteLine($"*****************************************************************************************************");

                Console.WriteLine("\nPresione Enter para continuar");
                Console.ReadKey();
                Console.Clear();
            }
            catch (Exception ex)
            {
                Console.Clear();
                Console.WriteLine($"Error al mostrar calificaciones: {ex.Message}");
            }
        }

        static void EditarCalificacion()
        {
            try
            {
                Console.Write("Ingrese el CIF del estudiante para editar la calificación: ");
                int cifEstudiante = Convert.ToInt32(Console.ReadLine());
                Console.Write("Ingrese el ID de la asignatura para editar la calificación: ");
                int idAsignatura = Convert.ToInt32(Console.ReadLine());

                // Buscar la calificación correspondiente
                Calificacion calificacion = Array.Find(calificaciones, c => c.EstudianteCIF == cifEstudiante && c.AsignaturaId == idAsignatura);

                if (calificacion != null)
                {
                    Console.Write("Nueva calificación: ");
                    double nuevaCalificacion = Convert.ToDouble(Console.ReadLine());

                    calificacion.Nota = nuevaCalificacion;

                    Console.Clear();
                    Console.WriteLine("Calificación editada correctamente.");
                }
                else
                {
                    Console.WriteLine("No se encontró ninguna calificación para ese estudiante y asignatura.");
                }
            }
            catch (FormatException ex)
            {
                Console.Clear();
                Console.WriteLine($"Entrada inválida. Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.Clear();
                Console.WriteLine($"Error al editar calificación: {ex.Message}");
            }
        }

        static void EliminarCalificacion()
        {
            try
            {
                Console.Write("Ingrese el CIF del estudiante para eliminar la calificación: ");
                int cifEstudiante = Convert.ToInt32(Console.ReadLine());
                Console.Write("Ingrese el ID de la asignatura para eliminar la calificación: ");
                int idAsignatura = Convert.ToInt32(Console.ReadLine());

                // Buscar el índice de la calificación correspondiente
                int index = Array.FindIndex(calificaciones, c => c.EstudianteCIF == cifEstudiante && c.AsignaturaId == idAsignatura);

                if (index != -1)
                {
                    // Desplazar las calificaciones hacia la izquierda para eliminar la calificación
                    for (int i = index; i < contarCalificaciones - 1; i++)
                    {
                        calificaciones[i] = calificaciones[i + 1];
                    }
                    calificaciones[contarCalificaciones - 1] = null; // Limpiar la última posición
                    contarCalificaciones--;

                    Console.Clear();
                    Console.WriteLine("Calificación eliminada correctamente.");
                }
                else
                {
                    Console.WriteLine("No se encontró ninguna calificación para ese estudiante y asignatura.");
                }
            }
            catch (FormatException ex)
            {
                Console.Clear();
                Console.WriteLine($"Entrada inválida. Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.Clear();
                Console.WriteLine($"Error al eliminar calificación: {ex.Message}");
            }
        }


        static void GuardarEnDisco()
        {
            try
            {
                // Guardar estudiantes
                if (contarEstudiantes > 0)
                {
                    using (FileStream fsEstudiantes = new FileStream(archivoEstudiantes, FileMode.Create, FileAccess.Write))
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
                    using (FileStream fsAsignaturas = new FileStream(archivoAsignaturas, FileMode.Create, FileAccess.Write))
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
                    using (FileStream fsCalificaciones = new FileStream(archivoCalificaciones, FileMode.Create, FileAccess.Write))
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


