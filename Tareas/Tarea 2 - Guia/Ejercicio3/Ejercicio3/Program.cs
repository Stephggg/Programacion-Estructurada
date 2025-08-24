using System;

class Program
{
    static void Main()
    {
        // Solicitar datos al usuario
        Console.Write("Ingrese su nombre: ");
        string nombre = Console.ReadLine();

        // Obtener el año actual
        int añoActual = DateTime.Now.Year;

        // Validar fecha de nacimiento
        DateTime fechaNacimiento;
        while (true)
        {
            Console.Write("Ingrese su día de nacimiento: ");
            int diaNacimiento = int.Parse(Console.ReadLine());

            Console.Write("Ingrese su mes de nacimiento: ");
            int mesNacimiento = int.Parse(Console.ReadLine());

            Console.Write("Ingrese su año de nacimiento: ");
            int añoNacimiento = int.Parse(Console.ReadLine());

            // Verificar si el año está dentro del rango permitido
            if (añoNacimiento < 1900 || añoNacimiento > añoActual)
            {
                Console.WriteLine($"El año de nacimiento debe estar entre 1900 y {añoActual}. Intente de nuevo.");
                continue;
            }

            // Validar que la fecha sea correcta
            string fechaString = $"{diaNacimiento:D2}/{mesNacimiento:D2}/{añoNacimiento}";
            if (DateTime.TryParseExact(fechaString, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out fechaNacimiento))
            {
                break; // Fecha válida
            }
            else
            {
                Console.WriteLine("Fecha no válida. Por favor, ingrese una fecha correcta.");
            }
        }

        // Validación de estatura en metros
        float estatura;
        while (true)
        {
            Console.Write("Ingrese su estatura en metros (por ejemplo, 1.75): ");
            if (float.TryParse(Console.ReadLine(), out estatura) && estatura > 0)
            {
                break;
            }
            else
            {
                Console.WriteLine("Estatura no válida. Debe ser un número positivo en metros.");
            }
        }

        // Validación de peso en kilogramos
        float pesoKg;
        while (true)
        {
            Console.Write("Ingrese su peso en kilogramos: ");
            if (float.TryParse(Console.ReadLine(), out pesoKg) && pesoKg > 0)
            {
                break;
            }
            else
            {
                Console.WriteLine("Peso no válido. Debe ser un número positivo en kilogramos.");
            }
        }

        // Solicitar sexo con validación
        int sexoInput;
        bool sexo;
        while (true)
        {
            Console.Write("Sexo (1 para masculino, 0 para femenino): ");
            if (int.TryParse(Console.ReadLine(), out sexoInput) && (sexoInput == 1 || sexoInput == 0))
            {
                sexo = sexoInput == 1;
                break; // Entrada válida
            }
            else
            {
                Console.WriteLine("Entrada no válida para el sexo. Debe ser 1 o 0.");
            }
        }

        // Calcular edad en días
        int edadDias = (int)(DateTime.Now - fechaNacimiento).TotalDays;

        // Calcular IMC en kg/m^2
        float imc = pesoKg / (estatura * estatura);

        // Calcular número de la suerte
        int numeroSuerte = nombre.Length;

        // Mostrar resultados
        Console.WriteLine($"\nEdad en días: {edadDias}");
        Console.WriteLine($"IMC en kg/m^2: {imc:F2}");
        Console.WriteLine($"Número de la suerte: {numeroSuerte}");
        Console.WriteLine($"Sexo: {(sexo ? "Masculino" : "Femenino")}");
    }
}
