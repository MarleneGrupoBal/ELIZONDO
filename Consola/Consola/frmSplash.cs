using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Consola
{
    public partial class frmSplash : GForm
    {
        private Timer timer;

        public frmSplash()
        {
            InitializeComponent();
            timer = new Timer();
            timer.Interval = 2500; // 2.5 segundos
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            timer.Stop();
            this.Close(); // Cierra el splash
        }
    }
}
