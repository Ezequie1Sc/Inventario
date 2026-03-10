using Newtonsoft.Json;
using Smart.Blazor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puesto11
{
    public class VentaRepositorio
    {
        private const string RUTA_FICHERO_VENTAS = @"C:\Users\52996\Documents\jsON\Ventas.json";
        public static List<Ventas>Ventas{  get; private set; }
        public static void InicializarRepositorioVentas()
        {
            Ventas = new List<Ventas>();
            if (File.Exists(RUTA_FICHERO_VENTAS))
            {
                string json = File.ReadAllText(RUTA_FICHERO_VENTAS);
                Ventas = JsonConvert.DeserializeObject<List<Ventas>>(json);
               
            }
            else
            {
            Ventas = new List<Ventas>();
            }
           
        }
        public static void añadirVenta(Ventas Venta)
        {
            
                Ventas.Add(Venta);
            string json = JsonConvert.SerializeObject(Ventas,Formatting.Indented);
            File.WriteAllText(RUTA_FICHERO_VENTAS, json);
            



        }

        public static void EliminarVentas(String id)
        {
            
            Ventas.RemoveAll(e=>e.IdVenta == id);
            string json = JsonConvert.SerializeObject(Ventas, Formatting.Indented);
            File.WriteAllText(RUTA_FICHERO_VENTAS, json);
            
        }

        public static void actualizarVentas(String idVentasOrigen, Ventas idVentasModificado)
        {

            int indiceVentasoriginal = Ventas.FindIndex(e => e.IdVenta == idVentasOrigen);
            if (indiceVentasoriginal != -1)
            {
                Ventas[indiceVentasoriginal] = idVentasModificado;
            }
            string json = JsonConvert.SerializeObject(Ventas, Formatting.Indented);
            File.WriteAllText(RUTA_FICHERO_VENTAS, json);



        }
        
    }
}
