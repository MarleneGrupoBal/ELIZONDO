using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;

namespace Consola
{
    static class Program
    {
        // Campo estático a nivel de clase (NO lo pongas dentro del método Main)
        static Mutex mutex;
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            bool creadoNuevo;
            mutex = new Mutex(true, "ELIZONDO_APP_MUTEX", out creadoNuevo);

            if (!creadoNuevo)
            {
                // Ya hay una instancia corriendo
                MessageBox.Show("La aplicación ya está en ejecución.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Mostrar Splash
            using (var splash = new frmSplash())
            {
                splash.ShowDialog();
            }

            Application.Run(new frmConsola());
        }
    }
}
