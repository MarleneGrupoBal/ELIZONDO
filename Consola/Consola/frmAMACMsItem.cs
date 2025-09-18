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
    public partial class frmAMACMsItem : GForm
    {
        private Accion _accion;
        public bool HuboCambios { get; private set; }
        public bool SeDebeGuardar { get; private set; }
        private int _id_item;
        private int _id_item_acm;
        frmABCItems _frmABCItems;

        public frmAMACMsItem()
        {
            InitializeComponent();
        }

        public frmAMACMsItem(frmABCItems frmABCItems, Accion accion, int iditem = 0, int iditemacm = 0)
        {
            InitializeComponent();
            HuboCambios = false;
            SeDebeGuardar = false;
            _accion = accion;
            _id_item = iditem;
            _id_item_acm = iditemacm;
            _frmABCItems = frmABCItems;
        }

        private void frmAMACMsItem_Load(object sender, EventArgs e)
        {
            try
            {
                switch (_accion)
                {
                    case Accion.Agregar:
                        this.Text = "Agregar ACM";
                        //Vamos a cargar la información del combo microingredientes
                        LlenaComboACMs();
                        //Vamos a cargar la información del combo unidades
                        LlenaComboUnidades();
                        txtACM.Visible = false;
                        cbbACMs.Visible = true;
                        break;

                    case Accion.Modificar:
                        this.Text = "Modificar ACM";
                        //Modificar un ACM implica que solo se puede modificar dosis y unidad
                        //Si se requiere cambiar de ACM se debe eliminar y volver a agregar
                        LlenaComboUnidades();
                        txtACM.Visible = true;
                        cbbACMs.Visible = false;
                        CargaInformacionItemACM(_id_item_acm);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar pantalla: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            HuboCambios = false;
            SeDebeGuardar = false;
        }

        private void LlenaComboACMs()
        {
            try
            {
                var dt = Elizondo.DAL.ItemDAL.RecuperaACMsCombo(_id_item);
                cbbACMs.DataSource = dt;
                cbbACMs.DisplayMember = "nombre";
                cbbACMs.ValueMember = "id_acm";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar ACMs: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LlenaComboUnidades()
        {
            try
            {
                var dtUnidades = Elizondo.DAL.ConexionSQL.RecuperaUnidadesCombo();
                cbbUnidades.DataSource = dtUnidades;
                cbbUnidades.DisplayMember = "nombre";
                cbbUnidades.ValueMember = "id_unidad";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar unidades: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CargaInformacionItemACM(int idItemACM)
        {
            try
            {
                // 🔹 1. Obtener información básica del ACM
                DataTable dt = Elizondo.DAL.ItemDAL.ObtenerItemACM(idItemACM);
                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtACM.Text = row["codigo"].ToString();
                    txtDosis.Text = row["dosis_diluida"].ToString();

                    //Debemos setear el combo de Unidades con el valor obtenido
                    cbbUnidades.SelectedValue = row["id_unidad"].ToString();
                }
                else
                {
                    MessageBox.Show("Producto no encontrado.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la información del ACM: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtDosis_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;

            // Permitir control keys (Backspace, Delete, etc.)
            if (char.IsControl(e.KeyChar))
                return;

            // Permitir solo números y punto decimal
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
                return;
            }

            // Solo un punto decimal permitido
            if (e.KeyChar == '.' && txt.Text.Contains("."))
            {
                e.Handled = true;
                return;
            }

            // Validar número de decimales
            if (txt.Text.Contains("."))
            {
                int indexDecimal = txt.Text.IndexOf(".");
                string decimales = txt.Text.Substring(indexDecimal + 1);

                if (txt.SelectionStart > indexDecimal && decimales.Length >= 2)
                {
                    e.Handled = true;
                    return;
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cbbACMs.Items.Count == 0 && cbbACMs.Visible)
            {
                MessageBox.Show("No existen ACMs a agregar.", "Agregar ACM", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDosis.Text))
            {
                MessageBox.Show("La dosis es un dato requerido", "Agregar ACM", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            try
            {
                if (_id_item_acm == 0)
                {
                    String result = Elizondo.DAL.ItemDAL.GuardarACMPorItem(_id_item, Convert.ToInt32(cbbACMs.SelectedValue), float.Parse(txtDosis.Text), Convert.ToInt32(cbbUnidades.SelectedValue));

                    if (result.Length == 0)
                    {
                        //MessageBox.Show("Microingrediente agregado con éxito.", "Agregar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //Es para refrescar el grid de frmABCProductos
                        HuboCambios = true;
                        SeDebeGuardar = false;
                        _frmABCItems.HuboCambios = true;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Error al agregar ACM: " + result, "Agregar ACM", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    String result = Elizondo.DAL.ItemDAL.ModificarACMPorItem(_id_item_acm, float.Parse(txtDosis.Text), Convert.ToInt32(cbbUnidades.SelectedValue));

                    if (result.Length == 0)
                    {
                        //MessageBox.Show("Microingrediente modificado con éxito.", "Modificar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //Es para refrescar el grid de frmABCProductos
                        HuboCambios = true;
                        SeDebeGuardar = false;
                        _frmABCItems.HuboCambios = true;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Error al modificar el ACM: " + result, "Modificar ACM", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar ACM: " + ex.Message, "Agregar ACM", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmAMACMsItem_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (SeDebeGuardar && cbbACMs.Items.Count > 0)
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
                        if (!IntentarGuardar())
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

        private bool IntentarGuardar()
        {
            if (string.IsNullOrWhiteSpace(txtDosis.Text))
            {
                MessageBox.Show("La dosis es un dato requerido", "Agregar ACM", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            try
            {
                if (_id_item_acm == 0)
                {
                    String result = Elizondo.DAL.ItemDAL.GuardarACMPorItem(_id_item, Convert.ToInt32(cbbACMs.SelectedValue), float.Parse(txtDosis.Text), Convert.ToInt32(cbbUnidades.SelectedValue));
                    MessageBox.Show("ACM guardado con éxito.", "Agregar ACM", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    if (result.Length == 0)
                    {
                        MessageBox.Show("ACM agregado con éxito.", "Agregar ACM", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //Es para refrescar el grid de frmABCProductos
                        HuboCambios = true;
                        SeDebeGuardar = false;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error al agregar ACM: " + result, "Agregar ACM", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
                else
                {
                    String result = Elizondo.DAL.ItemDAL.ModificarACMPorItem(_id_item_acm, float.Parse(txtDosis.Text), Convert.ToInt32(cbbUnidades.SelectedValue));

                    if (result.Length == 0)
                    {
                        MessageBox.Show("ACM modificado con éxito.", "Modificar ACM", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //Es para refrescar el grid de frmABCProductos
                        HuboCambios = true;
                        SeDebeGuardar = false;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error al modificar ACM: " + result, "Modificar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar ACM: " + ex.Message, "Agregar ACM", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void txtDosis_TextChanged(object sender, EventArgs e)
        {
            SeDebeGuardar = true;
        }

        private void cbbUnidades_SelectedIndexChanged(object sender, EventArgs e)
        {
            SeDebeGuardar = true;
        }

        private void cbbACMs_SelectedIndexChanged(object sender, EventArgs e)
        {
            SeDebeGuardar = true;
        }
    }
}
