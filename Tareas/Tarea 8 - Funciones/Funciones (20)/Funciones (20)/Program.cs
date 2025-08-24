using System;
using System.Collections.Generic;

struct Producto
{
    public int Codigo { get; }
    public string Nombre { get; }
    public int Cantidad { get; }
    public decimal Precio { get; }

    public Producto(int codigo, string nombre, int cantidad, decimal precio)
    {
        Codigo = codigo;
        Nombre = nombre;
        Cantidad = cantidad;
        Precio = precio;
    }

    public Producto Modificar(string nombre, int cantidad, decimal precio)
    {
        return new Producto(Codigo, nombre, cantidad, precio);
    }
}

class ProgramaInventario
{
    static List<Producto> inventario = new List<Producto>();

    static void Main()
    {
        int opcion;

        do
        {
            Console.WriteLine("\n--- Menú de Inventario ---");
            Console.WriteLine("1. Agregar producto");
            Console.WriteLine("2. Eliminar producto");
            Console.WriteLine("3. Modificar producto");
            Console.WriteLine("4. Consultar producto");
            Console.WriteLine("5. Mostrar todos los productos");
            Console.WriteLine("6. Salir");
            Console.Write("Elija una opción: ");

            if (int.TryParse(Console.ReadLine(), out opcion))
            {
                switch (opcion)
                {
                    case 1:
                        AgregarProducto();
                        break;
                    case 2:
                        EliminarProducto();
                        break;
                    case 3:
                        ModificarProducto();
                        break;
                    case 4:
                        ConsultarProducto();
                        break;
                    case 5:
                        MostrarTodosLosProductos();
                        break;
                    case 6:
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida, por favor elija una opción entre 1 y 6.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Entrada no válida. Por favor ingrese un número.");
            }

        } while (opcion != 6);
    }

    static void AgregarProducto()
    {
        int codigo = PedirEntero("Ingrese el código del producto: ");
        string nombre = PedirTexto("Ingrese el nombre del producto: ");
        int cantidad = PedirEntero("Ingrese la cantidad del producto: ");
        decimal precio = PedirDecimal("Ingrese el precio del producto: ");

        Producto nuevoProducto = new Producto(codigo, nombre, cantidad, precio);
        inventario.Add(nuevoProducto);
        Console.WriteLine("Producto agregado exitosamente.");
    }

    static void EliminarProducto()
    {
        int codigo = PedirEntero("Ingrese el código del producto a eliminar: ");
        Producto? producto = inventario.Find(p => p.Codigo == codigo);

        if (producto.HasValue)
        {
            inventario.Remove(producto.Value);
            Console.WriteLine("Producto eliminado exitosamente.");
        }
        else
        {
            Console.WriteLine("Producto no encontrado.");
        }
    }

    static void ModificarProducto()
    {
        int codigo = PedirEntero("Ingrese el código del producto a modificar: ");
        Producto? producto = inventario.Find(p => p.Codigo == codigo);

        if (producto.HasValue)
        {
            string nuevoNombre = PedirTexto("Ingrese el nuevo nombre del producto: ");
            int nuevaCantidad = PedirEntero("Ingrese la nueva cantidad del producto: ");
            decimal nuevoPrecio = PedirDecimal("Ingrese el nuevo precio del producto: ");

            Producto productoModificado = producto.Value.Modificar(nuevoNombre, nuevaCantidad, nuevoPrecio);
            inventario[inventario.FindIndex(p => p.Codigo == codigo)] = productoModificado;
            Console.WriteLine("Producto modificado exitosamente.");
        }
        else
        {
            Console.WriteLine("Producto no encontrado.");
        }
    }

    static void ConsultarProducto()
    {
        int codigo = PedirEntero("Ingrese el código del producto a consultar: ");
        Producto? producto = inventario.Find(p => p.Codigo == codigo);

        if (producto.HasValue)
        {
            Console.WriteLine($"Código: {producto.Value.Codigo}");
            Console.WriteLine($"Nombre: {producto.Value.Nombre}");
            Console.WriteLine($"Cantidad: {producto.Value.Cantidad}");
            Console.WriteLine($"Precio: {producto.Value.Precio:C}");
        }
        else
        {
            Console.WriteLine("Producto no encontrado.");
        }
    }

    static void MostrarTodosLosProductos()
    {
        if (inventario.Count > 0)
        {
            Console.WriteLine("\n--- Inventario de Productos ---");
            foreach (var producto in inventario)
            {
                Console.WriteLine($"Código: {producto.Codigo}, Nombre: {producto.Nombre}, Cantidad: {producto.Cantidad}, Precio: {producto.Precio:C}");
            }
        }
        else
        {
            Console.WriteLine("No hay productos en el inventario.");
        }
    }

    static int PedirEntero(string mensaje)
    {
        int valor;
        Console.Write(mensaje);
        while (!int.TryParse(Console.ReadLine(), out valor))
        {
            Console.WriteLine("Valor inválido. Ingrese un número entero.");
        }
        return valor;
    }

    static decimal PedirDecimal(string mensaje)
    {
        decimal valor;
        Console.Write(mensaje);
        while (!decimal.TryParse(Console.ReadLine(), out valor))
        {
            Console.WriteLine("Valor inválido. Ingrese un número decimal.");
        }
        return valor;
    }

    static string PedirTexto(string mensaje)
    {
        Console.Write(mensaje);
        return Console.ReadLine();
    }
}
