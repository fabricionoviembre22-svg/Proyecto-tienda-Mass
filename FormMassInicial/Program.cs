using System;
using System.Windows.Forms;

namespace ControlRecepcionMass
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Datos.CargarArchivo();
            Application.Run(new FrmMenu()); // Inicia SIN usuario ni contraseña.
        }
    }
}
