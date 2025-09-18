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
    public partial class frmABCEmpaquesSubproductos : GForm
    {
        private int _id;
        private string _sku;
        private string _descripcion;
        private int _id_subproducto;
        public bool HuboCambios = false;
        private bool SeDebeGuardar = false;

        public frmABCEmpaquesSubproductos()
        {
            InitializeComponent();
        }

        public frmABCEmpaquesSubproductos(int id, string sku, string descripcion, int idSubproducto)
        {
            InitializeComponent();
            _id = id;
            _sku = sku;
            _descripcion = descripcion;
            _id_subproducto = idSubproducto;
        }

        private void frmABCEmpaquesSubproductos_Load(object sender, EventArgs e)
        {
            CargarComboSubproductos();
            CargarTolvasEnCheckboxes();

            try
            {
                if (_id == 0)
                {
                    this.Text = "Agregar Empaque Subproducto";
                }
                else
                {
                    this.Text = "Modificar Empaque Subproducto";
                    CargarDatosEmpaqueSubproducto();

                    //Código para marcar los checks seleccionados para el empaque
                    var idsRelacionados = Elizondo.DAL.EmpaqueSubproductoDAL.ObtenerTolvasPorEmpaqueSubproducto(_id);
                    MarcarTolvasRelacionadas(idsRelacionados);
                }

                SeDebeGuardar = false;  
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al iniciar Empaque Suproductos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }  
        }

        private void MarcarTolvasRelacionadas(List<int> idsRelacionados)
        {
            foreach (Control ctrl in this.flpTolvas.Controls)
            {
                CheckBox chk = ctrl as CheckBox;
                if (chk != null && chk.Tag != null)
                {
                    int idTolva;
                    if (int.TryParse(chk.Tag.ToString(), out idTolva))
                    {
                        chk.Checked = idsRelacionados.Contains(idTolva);
                    }
                }
            }
        }

        private void CargarDatosEmpaqueSubproducto()
        {
            try
            {
                txtSKU.Text = _sku;
                txtDescripcion.Text = _descripcion;
                cbbSubproductos.SelectedValue = _id_subproducto;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar Empaque Subproducto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarComboSubproductos()
        {
            try
            {
                var dt = Elizondo.DAL.EmpaqueSubproductoDAL.RecuperaSubproductoCombo();
                cbbSubproductos.DataSource = dt;
                cbbSubproductos.DisplayMember = "codigo";
                cbbSubproductos.ValueMember = "id_subproducto";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar Suproductos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarTolvasEnCheckboxes()
        {
            try
            {
                this.flpTolvas.Controls.Clear(); // Limpia si es recarga

                var tolvas = Elizondo.DAL.EmpaqueSubproductoDAL.ObtenerTolvas();

                foreach (var tolva in tolvas)
                {
                    CheckBox chk = new CheckBox
                    {
                        Text = tolva.Nombre,
                        Tag = tolva.IdTolva,
                        AutoSize = true
                    };

                    chk.CheckedChanged += new EventHandler(chk_CheckedChanged);
                    flpTolvas.Controls.Add(chk);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar Tolvas en control CheckBox: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (Guardar())
            {
                SeDebeGuardar = false;
                this.Close();
            }
        }

        private bool Guardar()
        {
            try
            {
                string sku = txtSKU.Text.Trim();
                string nombre = txtDescripcion.Text.Trim();
                int idSubproducto = Convert.ToInt32(cbbSubproductos.SelectedValue);
                int? idEmpaqueSubproducto = _id;

                // Armar tabla de tolvas seleccionadas
                DataTable dtTolvas = new DataTable();
                dtTolvas.Columns.Add("id_tolva", typeof(int));

                foreach (Control ctrl in this.flpTolvas.Controls)
                {
                    CheckBox chk = ctrl as CheckBox;
                    if (chk != null && chk.Checked && chk.Tag != null)
                    {
                        int idTolva;
                        if (int.TryParse(chk.Tag.ToString(), out idTolva))
                        {
                            dtTolvas.Rows.Add(idTolva);
                        }
                    }
                }

                // Guardar todo en una sola llamada
                Elizondo.DAL.EmpaqueSubproductoDAL.GuardarEmpaqueSubproductoConTodo(
                    idEmpaqueSubproducto,
                    sku,
                    nombre,
                    idSubproducto,
                    dtTolvas
                );

                //MessageBox.Show("Registro guardado exitosamente.", "Empaque Subproducto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HuboCambios = true;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar registro: " + ex.Message, "Empaque Subproducto", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }        
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chk_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chk = sender as CheckBox;
            if (chk != null)
            {
                int idTolva = (int)chk.Tag; // Suponiendo que Tag tiene el ID
                bool estaMarcado = chk.Checked;

                // Marcar bandera para guardar
                SeDebeGuardar = true;
            }
        }

        private void frmABCEmpaquesSubproductos_FormClosing(object sender, FormClosingEventArgs e)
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

        private void cbbSubproductos_SelectedIndexChanged(object sender, EventArgs e)
        {
            SeDebeGuardar = true;
        }
    }
}
