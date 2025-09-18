using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Transferencias
{
    public partial class frmTareasTransferencias : Form
    {
        public frmTareasTransferencias()
        {
            InitializeComponent();
        }

        private void frmTareasTransferencias_Load(object sender, EventArgs e)
        {
            LlenaGridTareaActiva();
            LlenaGridTareasEspera();
            Globals.FormatearDataGridView(dtgTransferenciaActiva);
            Globals.FormatearDataGridView(dtgTransferenciasEspera);
        }

        private void LlenaGridTareaActiva()
        {
            DataTable dt = Elizondo.DAL.TransferenciasDAL.ObtenerTareaActiva();
            this.dtgTransferenciaActiva.DataSource = dt;

            AjustaAnchoColumnasdtg(dtgTransferenciaActiva);
        }

        private void LlenaGridTareasEspera()
        {
            DataTable dt = Elizondo.DAL.TransferenciasDAL.ObtenerTareasEspera();
            this.dtgTransferenciasEspera.DataSource = dt;

            AjustaAnchoColumnasdtg(dtgTransferenciasEspera);
        }

        public void AjustaAnchoColumnasdtg(DataGridView dt)
        {
            dt.Columns[0].Visible = false;
            dt.Columns[3].Visible = false;
            dt.Columns[1].Width = 80;
            dt.Columns[2].Width = 150;
            dt.Columns[4].Width = 130;
            dt.Columns[5].Width = 130;
            dt.Columns[6].Width = 100;
            dt.Columns[7].Width = 160;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            frmTareas frm = new frmTareas();
            frm.ShowDialog();

            if (frm.ActualizaGridFormaPadre)
            {
                LlenaGridTareasEspera();
            }
        }
    }
}
