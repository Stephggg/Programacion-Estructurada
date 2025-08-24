using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;

namespace NumerosRandom
{
    internal class Program
    {
        class Cedula
        {
            public string NumeroCedula;
            public char Sexo;
            public string FechaEmision;
            public string FechaExpiracion;
            public string FechaNacimiento;
            public string LugarNacimiento;
            public string Nombres;
            public string Apellidos;
            public string Firma;
            public string Domicilio;
            public string Municipio;
            public string Departamento;
        }

        static void Main(string[] args)
        {
            List<Cedula> cedulas = new List<Cedula>();
            int i;
            string numeroCedula, firma, nombres, apellidos, fechaNacimiento;
            char sexo;
            string fechaEmision;
            string fechaExpiracion;
            string lNacimiento, domicilio, municipio, departamento;

            Console.WriteLine("Cuántas cédulas desea ingresar?: ");
            int numero = int.Parse(Console.ReadLine());

            for (i = 0; i < numero; i++)
            {
                Console.WriteLine("Ingrese su primer nombre:");
                string fNombre = Console.ReadLine();
                Console.WriteLine("Ingrese su segundo nombre:");
                string sNombre = Console.ReadLine();
                Console.WriteLine("Ingrese su primer apellido:");
                string fApellido = Console.ReadLine();
                Console.WriteLine("Ingrese su segundo apellido:");
                string sApellido = Console.ReadLine();
                Console.WriteLine("Cual es su numero de cedula: ");
                numeroCedula = Console.ReadLine();
                Console.WriteLine("Ingrese su fecha de nacimiento :");
                Console.WriteLine("Día:");
                int dia = int.Parse(Console.ReadLine());
                Console.WriteLine("Mes:");
                int mes = int.Parse(Console.ReadLine());
                Console.WriteLine("Año:");
                int year = int.Parse(Console.ReadLine());
                Console.WriteLine("Cual es su lugar de nacimiento");
                lNacimiento = Console.ReadLine();
                Console.WriteLine("Cual es tu genero(M/F)?");
                sexo = char.Parse(Console.ReadLine());
                Console.WriteLine("Cual es la fecha de emision de su cedula?");
                Console.WriteLine("Día:");
                int diaC = int.Parse(Console.ReadLine());
                Console.WriteLine("Mes:");
                int mesC = int.Parse(Console.ReadLine());
                Console.WriteLine("Año:");
                int yearC = int.Parse(Console.ReadLine());
                Console.WriteLine("Cual es la fecha de expiracion de su cedula?");
                Console.WriteLine("Día:");
                int diaE = int.Parse(Console.ReadLine());
                Console.WriteLine("Mes:");
                int mesE = int.Parse(Console.ReadLine());
                Console.WriteLine("Año:");
                int yearE = int.Parse(Console.ReadLine());
                Console.WriteLine("Cual es su Domicilio: ");
                domicilio = Console.ReadLine();
                Console.WriteLine("Cual es su Municipio: ");
                municipio = Console.ReadLine();
                Console.WriteLine("Cual es su Departamento: ");
                departamento = Console.ReadLine();


                fechaEmision = string.Concat(diaC, "/", mesC, "/", yearC);
                fechaExpiracion = string.Concat(diaE, "/", mesE, "/", yearE);



                fechaNacimiento = string.Concat(dia, "/", mes, "/", year);
                firma = string.Concat(fNombre, " ", fApellido);
                nombres = string.Concat(fNombre, " ", sNombre);
                apellidos = string.Concat(fApellido, " ", sApellido);


                Cedula nuevaCedula = new Cedula
                {
                    NumeroCedula = numeroCedula,
                    Sexo = sexo,
                    FechaEmision = fechaEmision,
                    FechaExpiracion = fechaExpiracion,
                    FechaNacimiento = fechaNacimiento,
                    LugarNacimiento = lNacimiento,
                    Nombres = nombres,
                    Apellidos = apellidos,
                    Firma = firma,
                    Domicilio = domicilio,
                    Municipio = municipio,
                    Departamento = departamento
                };

                cedulas.Add(nuevaCedula);

                Console.WriteLine("¿Desea mostrar esta cédula? (si/no): ");
                string mostrar = Console.ReadLine().ToLower();

                if (mostrar == "si")
                {
                    MostrarCedula(nuevaCedula);
                    Console.WriteLine("Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }

            Console.WriteLine("¿Desea mostrar todas las cédulas? (si/no): ");
            string mostrarCedulas = Console.ReadLine().ToLower();

            if (mostrarCedulas == "si")
            {
                for (i = 0; i < cedulas.Count; i++)
                {
                    MostrarCedula(cedulas[i]);

                    Console.WriteLine("Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        static void MostrarCedula(Cedula cedula)
        {
            string formatoNombre = cedula.Nombres.PadRight(25);
            string formatoApellido = cedula.Apellidos.PadRight(25);
            string formatoFirma = cedula.Firma.PadRight(25);
            string formatoDomicilio = cedula.Domicilio.PadRight(50);
            string formatoMunicipio = cedula.Municipio.PadRight(15);
            string formatoDepartamento = cedula.Departamento.PadRight(15);

            Console.WriteLine("+------------------------------------------------------------------------+");
            Console.WriteLine("|                          REPÚBLICA DE NICARAGUA                        |");
            Console.WriteLine("|                        CONSEJO SUPREMO ELECTORAL                       |");
            Console.WriteLine("|                           CÉDULA DE IDENTIDAD                          |");
            Console.WriteLine($"|                            {cedula.NumeroCedula}                            |");
            Console.WriteLine("|   -----------------------------------------                            |");
            Console.WriteLine($"|   |  +--------------------+   |    Nombre: {formatoNombre}   |");
            Console.WriteLine($"|   |  |  _____             |   |    Apellido: {formatoApellido} |");
            Console.WriteLine($"|   |  | /     |            |   |    Fecha de Nacimiento: {cedula.FechaNacimiento}      |");
            Console.WriteLine($"|   |  | | o o |            |   |    Lugar de Nacimiento: {cedula.LugarNacimiento}           |");
            Console.WriteLine($"|   |  | |  <  |            |   |    Sexo: {cedula.Sexo}                             |");
            Console.WriteLine("|   |  | |  ___|            |   |                                        |");
            Console.WriteLine("|   |  | |_____/            |   |                                        |");
            Console.WriteLine($"|   |  +--------------------+   |    Firma: {cedula.Firma}                  |");
            Console.WriteLine("|   -----------------------------------------                            |");
            Console.WriteLine("|    Firma Director:         Fecha de emision:       Fecha de expiracion:|");
            Console.WriteLine("|    ____________________    ___________________     ____________________         |");
            Console.WriteLine($"|    |Juan Perez             |{cedula.FechaEmision}        |{cedula.FechaExpiracion}              |");
            Console.WriteLine("|------------------------------------------------------------------------|");
            Console.WriteLine("+------------------------------------------------------------------------+\n\n\n");

            Console.WriteLine("+------------------------------------------------------------------------+");
            Console.WriteLine("|------------------------------------------------------------------------|");
            Console.WriteLine("|                                                                        |");
            Console.WriteLine("|        Domicilio:                                                      |");
            Console.WriteLine($"|       {formatoDomicilio}               |");
            Console.WriteLine("|                                                                        |");
            Console.WriteLine("|                                                                        |");
            Console.WriteLine("|        Municipio:          Departamento:                               |");
            Console.WriteLine($"|        {formatoMunicipio}     {formatoDepartamento}                             |");
            Console.WriteLine("|                                                                        |");
            Console.WriteLine("|                                                                        |");
            Console.WriteLine("|                                                                        |");
            Console.WriteLine("|   --------------------------------------------                         |");
            Console.WriteLine("|   | IDNIC0410000Y5<<<<<                                                |");
            Console.WriteLine($"|   | 9404210F2512163NIC<<<<<<<<<<<<<<{formatoNombre}<<        |");
            Console.WriteLine("|   --------------------------------------------                         |");
            Console.WriteLine("|                                                                        |");
            Console.WriteLine("|                                                                        |");
            Console.WriteLine("|------------------------------------------------------------------------|");
            Console.WriteLine("+------------------------------------------------------------------------+");
        }
    }
}


