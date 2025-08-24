using System;

class Program
{
    struct CuentaBancaria
    {
        public int id;
        public string nombre;
        public string apellido;
        public string tipoTarjeta;
        public string numeroTarjeta;
        public decimal saldo;
    }

    static void Main(string[] args)
    {
        CuentaBancaria[] cuentas = new CuentaBancaria[100];
        int cantidadCuentas = 0;

        bool salir = false;

        while (!salir)
        {
            Console.WriteLine("\n====== Menú de opciones ======");
            Console.WriteLine("|1. Registrar nuevo usuario    |");
            Console.WriteLine("|2. Consultar saldo por ID     |");
            Console.WriteLine("|3. Depositar dinero           |");
            Console.WriteLine("|4. Retirar dinero             |");
            Console.WriteLine("|5. Mostrar todos los clientes |");
            Console.WriteLine("|6. Salir                      |");
            Console.WriteLine("================================");

            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    if (cantidadCuentas < 100)
                    {
                        cuentas[cantidadCuentas] = RegistrarUsuario(cantidadCuentas + 1);
                        cantidadCuentas++;
                    }
                    else
                    {
                        Console.WriteLine("Límite de usuarios alcanzado.");
                    }
                    break;
                case "2":
                    ConsultarSaldo(cuentas, cantidadCuentas);
                    break;
                case "3":
                    DepositarDinero(cuentas, cantidadCuentas);
                    break;
                case "4":
                    RetirarDinero(cuentas, cantidadCuentas);
                    break;
                case "5":
                    MostrarTodosLosClientes(cuentas, cantidadCuentas);
                    break;
                case "6":
                    salir = true;
                    Console.WriteLine("Gracias por usar el programa.");
                    break;
                default:
                    Console.WriteLine("Opción no válida, por favor intente nuevamente.(Presione una tecla para continuar)"); Console.ReadKey(); Console.Clear();
                    break;
            }
        }
    }
    static CuentaBancaria RegistrarUsuario(int id)
    {
        CuentaBancaria cuenta = new CuentaBancaria();
        cuenta.id = id;

        Console.Write("Ingrese el nombre: ");
        cuenta.nombre = Console.ReadLine();

        Console.Write("Ingrese el apellido: ");
        cuenta.apellido = Console.ReadLine();

        Console.Write("Ingrese el tipo de tarjeta (Ej. Mastercard, Visa): ");
        cuenta.tipoTarjeta = Console.ReadLine();

        cuenta.numeroTarjeta = GenerarNumeroTarjeta();

        cuenta.saldo = 0;
        Console.WriteLine($"Usuario registrado exitosamente con ID: {cuenta.id}");

        return cuenta;
    }
    static string GenerarNumeroTarjeta()
    {
        Random random = new Random();
        string numeroTarjeta = "";
        for (int i = 0; i < 4; i++)
        {
            numeroTarjeta += random.Next(1000, 9999).ToString();
            if (i < 3)
            {
                numeroTarjeta += " ";
            }
        }
        return numeroTarjeta;
    }

    static void ConsultarSaldo(CuentaBancaria[] cuentas, int cantidadCuentas)
    {
        Console.Write("Ingrese el ID del usuario: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            for (int i = 0; i < cantidadCuentas; i++)
            {
                if (cuentas[i].id == id)
                {
                    Console.WriteLine($"\nEl saldo del usuario {cuentas[i].nombre} {cuentas[i].apellido} es: {cuentas[i].saldo:C}");
                    return;
                }
            }
            Console.WriteLine("Usuario no encontrado. (Presione una tecla para continuar)"); Console.ReadKey(); Console.Clear();
        }
        else
        {
            Console.WriteLine("ID no válido.(Presione una tecla para continuar)"); Console.ReadKey(); Console.Clear();
        }
    }

    static void DepositarDinero(CuentaBancaria[] cuentas, int cantidadCuentas)
    {
        Console.Write("Ingrese el ID del usuario: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            for (int i = 0; i < cantidadCuentas; i++)
            {
                if (cuentas[i].id == id)
                {
                    Console.Write("Ingrese la cantidad a depositar: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal deposito) && deposito > 0)
                    {
                        cuentas[i].saldo += deposito;
                        Console.WriteLine($"Depósito exitoso. El nuevo saldo es: {cuentas[i].saldo:C}");
                    }
                    else
                    {
                        Console.WriteLine("Cantidad no válida.(Presione una tecla para continuar)"); Console.ReadKey(); Console.Clear();
                    }
                    return;
                }
            }
            Console.WriteLine("Usuario no encontrado.(Presione una tecla para continuar)"); Console.ReadKey(); Console.Clear();
        }
        else
        {
            Console.WriteLine("ID no válido.(Presione una tecla para continuar)"); Console.ReadKey(); Console.Clear();
        }
    }

    static void RetirarDinero(CuentaBancaria[] cuentas, int cantidadCuentas)
    {
        Console.Write("Ingrese el ID del usuario: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            for (int i = 0; i < cantidadCuentas; i++)
            {
                if (cuentas[i].id == id)
                {
                    Console.Write("Ingrese la cantidad a retirar: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal retiro) && retiro > 0)
                    {
                        if (retiro <= cuentas[i].saldo)
                        {
                            cuentas[i].saldo -= retiro;
                            Console.WriteLine($"Retiro exitoso. El nuevo saldo es: {cuentas[i].saldo:C}");
                        }
                        else
                        {
                            Console.WriteLine("Fondos insuficientes.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Cantidad no válida.(Presione una tecla para continuar)"); Console.ReadKey(); Console.Clear();
                    }
                    return;
                }
            }
            Console.WriteLine("Usuario no encontrado.(Presione una tecla para continuar)"); Console.ReadKey(); Console.Clear();
        }
        else
        {
            Console.WriteLine("ID no válido.(Presione una tecla para continuar)"); Console.ReadKey(); Console.Clear();
        }
    }

    static void MostrarTodosLosClientes(CuentaBancaria[] cuentas, int cantidadCuentas)
    {

        if (cantidadCuentas > 0)
        {
            Console.WriteLine("\n--- Lista de todos los clientes ---");
            Console.WriteLine("ID".PadRight(5) + "Nombre".PadRight(15) + "Apellido".PadRight(15) + "Tipo".PadRight(15) + "Número de Tarjeta".PadRight(20));

            for (int i = 0; i < cantidadCuentas; i++)
            {
                Console.WriteLine($"{cuentas[i].id.ToString().PadRight(5)}{cuentas[i].nombre.PadRight(15)}{cuentas[i].apellido.PadRight(15)}{cuentas[i].tipoTarjeta.PadRight(15)}{cuentas[i].numeroTarjeta.PadRight(20)}");
            }
        }
        else { Console.WriteLine("Aun no se han ingresado usuario (Presione una tecla para continuar)"); Console.ReadKey(); Console.Clear(); }
    }
}


