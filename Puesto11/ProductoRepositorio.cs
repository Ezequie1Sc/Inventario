using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Puesto11;

public class ProductoRepositorio
{
    private const string RUTA_FICHERO_MOSTRAR = @"C:\Users\52996\Documents\Servidorr\Productos.json";
    public static List<Producto> Productos { get; private set; }

    public static void InicializarRepositorio()
    {
        Productos = CargarProductosDesdeArchivo(RUTA_FICHERO_MOSTRAR);
    }

    public static void AgregarProducto(Producto producto)
    {
        Productos.Add(producto);
        ConectarYEnviarDatos();
    }

    public static void ActualizarProducto(string idProducto, Producto productoModificado)
    {
        int indice = Productos.FindIndex(p => p.IdProducto == idProducto);
        if (indice != -1)
        {
            Productos[indice] = productoModificado;
        }
        else
        {
            Console.WriteLine("El producto con ID {0} no existe en el repositorio.", idProducto);
        }
    }

    public static void EliminarProducto(string id)
    {
        int indice = Productos.FindIndex(p => p.IdProducto == id);
        if (indice != -1)
        {
            Productos.RemoveAt(indice);
        }
        else
        {
            Console.WriteLine("El producto con ID {0} no existe en el repositorio.", id);
        }
    }

    public static void ConectarYEnviarDatos()
    {
        Cliente cliente = new Cliente();
        cliente.ConectarYEnviarAsync(Productos);
    }

    private static List<Producto> CargarProductosDesdeArchivo(string rutaArchivo)
    {
        List<Producto> productos = new List<Producto>();
        try
        {
            if (File.Exists(rutaArchivo))
            {
                string json = File.ReadAllText(rutaArchivo);
                productos = JsonConvert.DeserializeObject<List<Producto>>(json);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al cargar los productos desde el archivo JSON: " + ex.Message);
        }
        return productos;
    }
}
