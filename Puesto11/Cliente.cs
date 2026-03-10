using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Puesto11
{
    public class Cliente
    {
        private const string DIRECCION_SERVIDOR = "10.0.34.118"; // Cambia a la dirección de tu servidor
        private const int PUERTO = 8000;

        public async Task ConectarYEnviarAsync(List<Producto> productos)
        {
            try
            {
                using (TcpClient cliente = new TcpClient())
                {
                    await cliente.ConnectAsync(DIRECCION_SERVIDOR, PUERTO);

                    using (NetworkStream networkStream = cliente.GetStream())
                    using (StreamWriter escritor = new StreamWriter(networkStream))
                    {
                        escritor.AutoFlush = true;

                        // Serializar la lista de productos a JSON
                        string json = JsonConvert.SerializeObject(productos);

                        // Enviar en segundo plano
                        await escritor.WriteLineAsync(json);

                        Console.WriteLine("Lista de productos enviada correctamente al servidor.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al conectar y enviar datos: " + ex.Message);
            }
        }

        public async Task<List<Producto>> RecibirJsonDelServidorAsync()
        {
            try
            {
                using (TcpClient cliente = new TcpClient())
                {
                    await cliente.ConnectAsync(DIRECCION_SERVIDOR, PUERTO);

                    using (NetworkStream networkStream = cliente.GetStream())
                    using (StreamReader lector = new StreamReader(networkStream))
                    {
                        string jsonProductos = await lector.ReadToEndAsync();
                        List<Producto> productos = JsonConvert.DeserializeObject<List<Producto>>(jsonProductos);
                        return productos;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al conectar y recibir datos: " + ex.Message);
                return null;
            }
        }
    }
}

