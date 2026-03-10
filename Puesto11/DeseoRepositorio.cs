using Newtonsoft.Json;
using Regitro_De_Empleado;
using System;
using System.IO;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puesto11
{
    public class DeseoRepositorio
    {
      
        
        public static List<Deseos> Deseos { get; private set; }
        public static void iniciarDeseoRepositorio()
        {
            
              Deseos= new List<Deseos>();
         

        }
        public static void AñadirDeseo(Deseos Deseo)
        {
            Deseos.Add(Deseo);
            
     



        }
        
        public static void EliminarDeseo(string idDeseos)
        {
         
            Deseos.RemoveAll(e => e.idDeseo.Equals(idDeseos));
       
       
           




        }
        public static void ActualizarEmpleado(String idDeseoOrigen, Deseos deseoModificado)
        {
            int indiceDeseoOriginal = Deseos.FindIndex(e => e.idDeseo == idDeseoOrigen);

            if (indiceDeseoOriginal != -1)
            {
                Deseos[indiceDeseoOriginal] = deseoModificado;
            }
        }
     

    }
}
