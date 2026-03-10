using System;

namespace Puesto11
{
    public class Producto
    {
        public string IdProducto { get; private set; }
        public string Nombre { get; private set; }
        public string Descripcion { get; private set; }
        public double EnExistencia { get; private set; }
        public double Precio { get; private set; }

        public Producto(string idProducto, string nombre, string descripcion, double enExistencia, double precio)
        {
            IdProducto = idProducto;
            Nombre = nombre;
            Descripcion = descripcion;
            EnExistencia = enExistencia;
            Precio = precio;
        }
    }
}