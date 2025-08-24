using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

[Serializable]
public struct Producto
{
    public int Codigo { get; set; }          // Mantiene el campo Código
    public string Descripcion { get; set; }  // Utiliza Descripción como nombre del producto
    public decimal Precio { get; set; }      // Precisión con decimal
}

class Program
{
    static void Main()
    {
        // Lista de productos, usando solo "Descripción"
        List<Producto> productos = new List<Producto>
        {
            new Producto { Codigo = 1, Descripcion = "Laptop", Precio = 999.99m },
            new Producto { Codigo = 2, Descripcion = "Cargador", Precio = 10.50m },
            new Producto { Codigo = 3, Descripcion = "Audifonos", Precio = 20.00m },
            new Producto { Codigo = 4, Descripcion = "Microfono", Precio = 30.75m }
        };

        // Serialización a archivo JSON
        string jsonFilePath = "productos.json";
        using (FileStream fs = new FileStream(jsonFilePath, FileMode.Create))
        {
            JsonSerializer.Serialize(fs, productos);
        }
        Console.WriteLine("Productos escritos exitosamente en el archivo JSON.");

        // Leer la lista de productos desde el archivo JSON
        List<Producto> productosLeidosJson;
        using (FileStream fs = new FileStream(jsonFilePath, FileMode.Open, FileAccess.Read))
        {
            productosLeidosJson = JsonSerializer.Deserialize<List<Producto>>(fs);
        }
        Console.WriteLine("\nProductos leídos desde el archivo JSON:");
        foreach (var producto in productosLeidosJson)
        {
            Console.WriteLine($"Código: {producto.Codigo}, Descripción: {producto.Descripcion}, Precio: {producto.Precio}");
        }

        // Serialización binaria de la lista completa de productos
        string binaryFilePath = "productos.dat";
        using (FileStream fs = new FileStream(binaryFilePath, FileMode.Create))
        {
            BinaryWriter writer = new BinaryWriter(fs);
            writer.Write(productos.Count); // Escribir cantidad de productos
            foreach (var prod in productos)
            {
                writer.Write(prod.Codigo);
                writer.Write(prod.Descripcion);  
                writer.Write(prod.Precio);
            }
        }
        Console.WriteLine("\nProductos serializados exitosamente en el archivo binario.");

        // Leer desde archivo binario
        List<Producto> productosLeidosBinario = new List<Producto>();
        using (FileStream fs = new FileStream(binaryFilePath, FileMode.Open))
        {
            BinaryReader reader = new BinaryReader(fs);
            int count = reader.ReadInt32(); // Leer cantidad de productos
            for (int i = 0; i < count; i++)
            {
                Producto prod = new Producto
                {
                    Codigo = reader.ReadInt32(),
                    Descripcion = reader.ReadString(),
                    Precio = reader.ReadDecimal()
                };
                productosLeidosBinario.Add(prod);
            }
        }

        Console.WriteLine("\nProductos leídos desde el archivo binario:");
        foreach (var producto in productosLeidosBinario)
        {
            Console.WriteLine($"Código: {producto.Codigo}, Descripción: {producto.Descripcion}, Precio: {producto.Precio}");
        }
    }
}
