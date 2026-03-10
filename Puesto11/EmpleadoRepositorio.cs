using Newtonsoft.Json;
using Puesto11;
using Regitro_De_Empleado;
using System.Security.Cryptography.X509Certificates;
using System.Text;

public class EmpleadoRepositorio
{
    

    public static List<Empleado> Empleados { get; private set; }


    public static void InicializarRepositorio()
    {
        
           Empleados = new List<Empleado>();
        
    }

    public static void AñadirEmpleado(Empleado Empleado)
    {
        Empleados.Add(Empleado);
        
        


    }

    public static void EliminarEmpleado(string id)
    {
        Empleados.RemoveAll(e => e.Id.Equals(id));
       
        

    }

    public static void ActualizarEmpleado(String idEmpleadoOrigen, Empleado empleadoModificado)
    {
        int indiceEmpleadoOriginal = Empleados.FindIndex(e => e.Id == idEmpleadoOrigen);

        if (indiceEmpleadoOriginal != -1)
        {
            Empleados[indiceEmpleadoOriginal] = empleadoModificado;
          
        }

       
    }
    private static void conectarAlServidor()
    {
        Cliente cliente = new Cliente();
        
    }


}


