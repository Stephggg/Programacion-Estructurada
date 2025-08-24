using System;
using System.Collections.Generic;

public class Program
{
    public static void Main()
    {
        int numeroDeGrupos;
        int numeroDeEstudiantes;
        string nombreEstudiante;
        float notaCorte1, notaCorte2, notaCorte3;
        float promedioEstudiante;
        float promedioGrupo;
        float sumaPromediosGrupo;
        string letraCorte1, letraCorte2, letraCorte3, letraPromedioEstudiante, letraPromedioGrupo;

        // Lista para almacenar los resultados de cada grupo
        List<string> resultados = new List<string>();

        // Validación para el número de grupos
        numeroDeGrupos = LeerNumeroEntero("¿Cuántos grupos desea ingresar? ");

        for (int indiceGrupo = 1; indiceGrupo <= numeroDeGrupos; indiceGrupo++)
        {
            // Validación para el número de estudiantes en cada grupo
            numeroDeEstudiantes = LeerNumeroEntero($"¿Cuántos estudiantes hay en el grupo {indiceGrupo}? ");

            sumaPromediosGrupo = 0;  // Reiniciar la suma de promedios del grupo para cada grupo
            Console.WriteLine($"Ingrese las notas de los estudiantes del grupo {indiceGrupo}:");

            // Encabezado de la tabla para cada grupo
            resultados.Add($"\nGrupo {indiceGrupo}");
            resultados.Add("+-------------------------------+------------+------------+------------+--------------+");
            resultados.Add("| Nombre                        | Corte 1    | Corte 2    | Corte 3    | Promedio     |");
            resultados.Add("+-------------------------------+------------+------------+------------+--------------+");

            for (int i = 0; i < numeroDeEstudiantes; i++)
            {
                Console.Write($"Ingrese el nombre del estudiante {i + 1}: ");
                nombreEstudiante = Console.ReadLine();  // Pedir el nombre del estudiante

                // Pedir las notas de los 3 cortes con validación
                notaCorte1 = LeerNota($"Ingrese la nota del corte 1 de {nombreEstudiante} (0 a 100): ");
                notaCorte2 = LeerNota($"Ingrese la nota del corte 2 de {nombreEstudiante} (0 a 100): ");
                notaCorte3 = LeerNota($"Ingrese la nota del corte 3 de {nombreEstudiante} (0 a 100): ");

                // Calcular el promedio del estudiante basado en los 3 cortes
                promedioEstudiante = (notaCorte1 + notaCorte2 + notaCorte3) / 3;
                sumaPromediosGrupo += promedioEstudiante;  // Acumular el promedio del estudiante

                // Determinar la letra de calificación para cada corte y promedio
                letraCorte1 = DeterminarLetraCalificacion(notaCorte1);
                letraCorte2 = DeterminarLetraCalificacion(notaCorte2);
                letraCorte3 = DeterminarLetraCalificacion(notaCorte3);
                letraPromedioEstudiante = DeterminarLetraCalificacion(promedioEstudiante);

                // Guardar los datos del estudiante en la lista con formato de tabla
                resultados.Add($"| {nombreEstudiante,-29} | {notaCorte1,6:F2} ({letraCorte1}) | {notaCorte2,6:F2} ({letraCorte2}) | {notaCorte3,6:F2} ({letraCorte3}) | {promedioEstudiante,6:F2} ({letraPromedioEstudiante})   |");
            }

            // Calcular el promedio general del grupo
            promedioGrupo = sumaPromediosGrupo / numeroDeEstudiantes;
            letraPromedioGrupo = DeterminarLetraCalificacion(promedioGrupo);

            // Mostrar los resultados de la tabla del grupo
            resultados.Add("+-------------------------------+------------+------------+------------+--------------+");
            resultados.Add($"| Promedio del grupo {indiceGrupo}: {promedioGrupo,29:F2} ({letraPromedioGrupo}) |");
            resultados.Add("+-----------------------------------------------------------------------+");
        }

        // Mostrar todos los resultados en una tabla
        Console.WriteLine("\nResultados Finales:");
        foreach (var resultado in resultados)
        {
            Console.WriteLine(resultado);
        }
    }

    // Método para leer una nota con validación
    public static float LeerNota(string mensaje)
    {
        float nota;
        while (true)
        {
            Console.Write(mensaje);
            if (float.TryParse(Console.ReadLine(), out nota) && nota >= 0 && nota <= 100)
                return nota;
            else
                Console.WriteLine("Entrada inválida. Por favor, ingrese un número entre 0 y 100.");
        }
    }

    // Método para leer un número entero con validación
    public static int LeerNumeroEntero(string mensaje)
    {
        int numero;
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine(), out numero) && numero > 0)
                return numero;
            else
                Console.WriteLine("Entrada inválida. Por favor, ingrese un número entero positivo.");
        }
    }

    // Método para determinar la letra de calificación según la nota
    public static string DeterminarLetraCalificacion(float nota)
    {
        if (nota >= 90)
            return "A";
        else if (nota >= 80)
            return "B";
        else if (nota >= 70)
            return "C";
        else if (nota >= 60)
            return "D";
        else
            return "F";
    }
}
