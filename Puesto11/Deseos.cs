using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puesto11
{
    public class Deseos
    {
        public string idDeseo { get; private set; }
        public string productoDe {  get; private set; }
        public string marca {  get; private set; }

        public Deseos(string idDeseos, string productoDe, string marca) { 
        this.idDeseo = idDeseos;
        this.productoDe = productoDe;
        this.marca = marca;
        }
    }
}
