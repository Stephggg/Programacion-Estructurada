using System;

class ConversorUnidades
{
    static void Main(string[] args)
    {
        MostrarMenu();
    }

    static void MostrarMenu()
    {
        int opcion = 0;
        do
        {
            Console.Clear(); // Limpia la pantalla
            Console.WriteLine("==== Conversor de Unidades ====");
            Console.WriteLine("1. Convertir metros a kilómetros");
            Console.WriteLine("2. Convertir kilogramos a gramos");
            Console.WriteLine("3. Convertir litros a mililitros");
            Console.WriteLine("4. Convertir Celsius a Fahrenheit");
            Console.WriteLine("5. Convertir horas a minutos");
            Console.WriteLine("6. Salir");
            Console.WriteLine("===============================");
            Console.Write("Seleccione una opción: ");

            try
            {
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        ConvertirMetrosAKilometros();
                        break;
                    case 2:
                        ConvertirKilogramosAGramos();
                        break;
                    case 3:
                        ConvertirLitrosAMililitros();
                        break;
                    case 4:
                        ConvertirCelsiusAFahrenheit();
                        break;
                    case 5:
                        ConvertirHorasAMinutos();
                        break;
                    case 6:
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida, intente de nuevo. (Presione Enter para continuar)");
                        Console.ReadKey();
                        break;
                }

                Console.WriteLine();
            }
            catch (FormatException e)
            {
                Console.WriteLine($"Error: {e.Message} (Presione Enter para continuar)");
                Console.ReadKey();
            }

        } while (opcion != 6);
    }

    static void ConvertirMetrosAKilometros()
    {
        Console.Write("Ingrese la cantidad en metros: ");
        double metros = ObtenerNumeroValido();
        double kilometros = metros / 1000;
        Console.WriteLine($"{metros} metros son {kilometros} kilómetros. (Presione Enter para continuar)");
        Console.ReadKey();
    }

    static void ConvertirKilogramosAGramos()
    {
        Console.Write("Ingrese la cantidad en kilogramos: ");
        double kilogramos = ObtenerNumeroValido();
        double gramos = kilogramos * 1000;
        Console.WriteLine($"{kilogramos} kilogramos son {gramos} gramos. (Presione Enter para continuar)");
        Console.ReadKey();
    }

    static void ConvertirLitrosAMililitros()
    {
        Console.Write("Ingrese la cantidad en litros: ");
        double litros = ObtenerNumeroValido();
        double mililitros = litros * 1000;
        Console.WriteLine($"{litros} litros son {mililitros} mililitros. (Presione Enter para continuar)");
        Console.ReadKey();
    }

    static void ConvertirCelsiusAFahrenheit()
    {
        Console.Write("Ingrese la temperatura en Celsius: ");
        double celsius = ObtenerNumeroValido();
        double fahrenheit = (celsius * 9 / 5) + 32;
        Console.WriteLine($"{celsius} grados Celsius son {fahrenheit} grados Fahrenheit. (Presione Enter para continuar)");
        Console.ReadKey();
    }

    static void ConvertirHorasAMinutos()
    {
        Console.Write("Ingrese la cantidad en horas: ");
        double horas = ObtenerNumeroValido();
        double minutos = horas * 60;
        Console.WriteLine($"{horas} horas son {minutos} minutos. (Presione Enter para continuar)");
        Console.ReadKey();
    }

    static double ObtenerNumeroValido()
    {
        double numero;
        while (!double.TryParse(Console.ReadLine(), out numero))
        {
            Console.Write("Entrada no válida. Intente de nuevo: ");
        }
        return numero;
    }
}
