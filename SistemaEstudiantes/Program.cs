using System.Windows.Forms;
using SistemaEstudiantes.Presentacion;
namespace SistemaEstudiantes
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
            Application.Run(new Form1()); // Asegúrese de que la clase Form1 exista y esté en el mismo espacio de nombres
        }
    }
}