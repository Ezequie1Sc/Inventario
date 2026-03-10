using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puesto11
{
    public class Ventas { 
        public string IdVenta {  get; private set; }
        public string producto { get; private set; }
        public Double cantidad { get; private set; }
        public DateTime fecha { get; private set; }
        public string pago { get; private set; }
       
        public Double total { get; private set; }
     

    
        public  Ventas(string IdVenta,string producto,DateTime fecha,Double cantidad, string pago, Double total)
    {
            this.IdVenta = IdVenta;
            this.producto = producto;
             this.cantidad = cantidad;
             this.fecha = fecha;
            this.pago = pago;
           this.total = total;
          
    }
    }

   

}
