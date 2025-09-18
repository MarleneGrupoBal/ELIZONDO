using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Elizondo.DAL;

namespace Consola
{
    public partial class frmABCEmpaques : GForm
    {
        private bool SeDebeGuardar = false;
        public bool HuboCambios = false;
        private int _id;

        public frmABCEmpaques()
        {
            InitializeComponent();
        }

        public frmABCEmpaques(int id)
        {
            InitializeComponent();
            _id = id;
        }

        private void frmABCEmpaques_Load(object sender, EventArgs e)
        {
            InicializarCombos();

            if (_id > 0)
            {
                this.Text = "Modificar Empaque";
                CargarDatosEmpaque(_id);
            }
            else
            {
                this.Text = "Agregar Empaque";
            }

            SeDebeGuardar = false;
         
        }

        private void CargarDatosEmpaque(int idEmpaque)
        {
            DataRow dr = EmpaqueDAL.ObtenerEmpaquePorId(idEmpaque); // Debes crear este método

            if (dr != null)
            {
                txtSKU.Text = dr["sku"].ToString();
                txtDescripcion.Text = dr["nombre"].ToString();
                cbbQueu.SelectedValue = Convert.ToInt32(dr["id_queu"]);

                //Código para marcar los checks seleccionados para el empaque
                var idsRelacionados = Elizondo.DAL.EmpaqueDAL.ObtenerItemsPorEmpaque(_id);
                MarcarItemsRelacionados(idsRelacionados);
            }
        }

        private void MarcarItemsRelacionados(List<int> idsRelacionados)
        {
            foreach (Control ctrl in this.flpItems.Controls)
            {
                CheckBox chk = ctrl as CheckBox;
                if (chk != null && chk.Tag != null)
                {
                    int idItem;
                    if (int.TryParse(chk.Tag.ToString(), out idItem))
                    {
                        chk.Checked = idsRelacionados.Contains(idItem);
                    }
                }
            }
        }

        private void InicializarCombos()
        {
            CargarCombosQueu();
            CargarItemsEnCheckboxes();
        }

        private void CargarItemsEnCheckboxes()
        {
            try
            {
                this.flpItems.Controls.Clear(); // Limpia si es recarga

                var items = Elizondo.DAL.EmpaqueDAL.ObtenerItems();

                foreach (var item in items)
                {
                    CheckBox chk = new CheckBox
                    {
                        Text = item.Nombre,
                        Tag = item.IdItem,
                        AutoSize = true
                    };

                    chk.CheckedChanged += new EventHandler(chk_CheckedChanged);
                    flpItems.Controls.Add(chk);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar Items en control CheckBox: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chk_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chk = sender as CheckBox;
            if (chk != null)
            {
                int idItem = (int)chk.Tag; // Suponiendo que Tag tiene el ID
                bool estaMarcado = chk.Checked;

                // Marcar bandera para guardar
                SeDebeGuardar = true;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (Guardar())
                { 
                    this.Close();                
                }
            }
            catch (Exception)
            {   
                throw;
            }
        }

        private bool Guardar()
        {
            if (!SeDebeGuardar && _id == 0)
            {
                MessageBox.Show("No hay cambios para guardar.", "Empaque", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            if (cbbQueu.SelectedIndex == -1)
            {
                MessageBox.Show("El campo Queu es requerido, si la lista desplegable no tiene registros, llene primero el catálogo Queu.", "Empaque", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            if (txtSKU.Text.Trim().Length == 0)
            {
                MessageBox.Show("El campo SKU es requerido", "Empaque", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            try
            {
                string sku = txtSKU.Text.Trim();
                string nombre = txtDescripcion.Text.Trim();
                int idQueu = Convert.ToInt32(cbbQueu.SelectedValue);
                int? idEmpaque = _id;

                // Armar tabla de items seleccionadas
                DataTable dtItems = new DataTable();
                dtItems.Columns.Add("id_item", typeof(int));

                foreach (Control ctrl in this.flpItems.Controls)
                {
                    CheckBox chk = ctrl as CheckBox;
                    if (chk != null && chk.Checked && chk.Tag != null)
                    {
                        int idItem;
                        if (int.TryParse(chk.Tag.ToString(), out idItem))
                        {
                            dtItems.Rows.Add(idItem);
                        }
                    }
                }

                // Guardar todo en una sola llamada
                Elizondo.DAL.EmpaqueDAL.GuardarEmpaqueConTodo(
                    _id,
                    sku,
                    nombre,
                    idQueu,
                    dtItems
                );

                SeDebeGuardar = false;
                HuboCambios = true;
                return true;

                //MessageBox.Show("Guardado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message,"Empaque",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return false;
            }       
        }

        private void CargarCombosQueu()
        {
            DataTable dt = EmpaqueDAL.ObtenerQueues();
            cbbQueu.DataSource = dt;
            cbbQueu.DisplayMember = "nombre";
            cbbQueu.ValueMember = "id_queu";

            if (cbbQueu.Items.Count > 0)
            {
                cbbQueu.SelectedIndex = 0;
            }
        }

        private void frmABCEmpaques_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (SeDebeGuardar)
            {
                DialogResult resultado = MessageBox.Show(
                    "Hay cambios sin guardar. ¿Deseas guardar antes de salir?",
                    "Confirmación",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button1);

                switch (resultado)
                {
                    case DialogResult.Yes:
                        if (!Guardar())
                        {
                            e.Cancel = true; // Cancelar cierre si falló el guardado
                        }
                        break;

                    case DialogResult.No:
                        // No hacer nada, cerrar sin guardar
                        break;

                    case DialogResult.Cancel:
                        e.Cancel = true; // Cancelar cierre
                        break;
                }
            }
        }

        private void txtSKU_TextChanged(object sender, EventArgs e)
        {
            SeDebeGuardar = true;
        }

        private void txtDescripcion_TextChanged(object sender, EventArgs e)
        {
            SeDebeGuardar = true;
        }

        private void cbbQueu_SelectedIndexChanged(object sender, EventArgs e)
        {
            SeDebeGuardar = true;
        }
    }
}
