namespace Puesto11
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

           //Application.Run(new FormularioLoggin());
            //Application.Run(new Form1());
            Application.Run(new FormularioWelcome());
            //Application.Run(new Ajustes());
           //Application.Run(new FormularioHome());
          //Application.Run(new FormularioAdmin());
          //Application.Run(new Form2());
        }
    }
}