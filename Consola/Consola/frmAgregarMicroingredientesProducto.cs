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
    public partial class frmAgregarMicroingredientesProducto : GForm
    {
        private Accion _accion;
        public bool HuboCambios { get; private set; }
        public bool SeDebeGuardar { get; private set; }
        private int _id_producto;
        private int _id_producto_microingrediente;
        frmABCProductos _frmABCProductos;

        public frmAgregarMicroingredientesProducto()
        {
            InitializeComponent();
        }

        public frmAgregarMicroingredientesProducto(frmABCProductos frmABCProductos, Accion accion, int idproducto = 0, int idproductomicroingrediente = 0)
        {
            InitializeComponent();
            HuboCambios = false;
            SeDebeGuardar = false;
            _accion = accion;
            _id_producto = idproducto;
            _id_producto_microingrediente = idproductomicroingrediente;
            _frmABCProductos = frmABCProductos;
        }

        private void frmAgregarMicroingredientesProducto_Load(object sender, EventArgs e)
        {
            try
            {
                switch (_accion)
                {
                    case Accion.Agregar:
                        this.Text = "Agregar microingrediente";
                        //Vamos a cargar la información del combo microingredientes
                        LlenaComboMicroingredientes();
                        //Vamos a cargar la información del combo unidades
                        LlenaComboUnidades();
                        txtMicroingrediente.Visible = false;
                        comMicroingredientes.Visible = true;
                        break;

                    case Accion.Modificar:
                        this.Text = "Modificar microingrediente";
                        //Modificar un microingrediente implica que solo se puede modificar dosis y unidad
                        //Si se requiere cambiar de microingrediente se debe eliminar y volver a agregar
                        LlenaComboUnidades();
                        txtMicroingrediente.Visible = true;
                        comMicroingredientes.Visible = false;
                        CargaInformacionProductoMicroingrediente(_id_producto_microingrediente);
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

        private void LlenaComboMicroingredientes()
        {
            try
            {
                var dtMicroingredientes = Elizondo.DAL.ConexionSQL.RecuperaMicroingredientesCombo(_id_producto);
                comMicroingredientes.DataSource = dtMicroingredientes;
                comMicroingredientes.DisplayMember = "nombre";
                comMicroingredientes.ValueMember = "id_microingrediente";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar microingredientes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LlenaComboUnidades()
        {
            try
            {
                var dtUnidades = Elizondo.DAL.ConexionSQL.RecuperaUnidadesCombo();
                comUnidades.DataSource = dtUnidades;
                comUnidades.DisplayMember = "nombre";
                comUnidades.ValueMember = "id_unidad";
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

        private void CargaInformacionProductoMicroingrediente(int idProductoMicroingrediente)
        {
            try
            {
                // 🔹 1. Obtener información básica del producto
                DataTable dtProducto = Elizondo.DAL.ConexionSQL.ObtenerProductoMicroingrediente(idProductoMicroingrediente);
                if (dtProducto.Rows.Count > 0)
                {
                    DataRow row = dtProducto.Rows[0];
                    txtMicroingrediente.Text = row["nombre"].ToString();
                    txtDosis.Text = row["dosis"].ToString();

                    //Debemos setear el combo de Unidades con el valor obtenido
                    comUnidades.SelectedValue = row["id_unidad"].ToString();
                }
                else
                {
                    MessageBox.Show("Producto no encontrado.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (Exception ex)
            {               
                MessageBox.Show("Error al cargar la información del microingrediente por producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (comMicroingredientes.Items.Count == 0 && comMicroingredientes.Visible)
            {
                MessageBox.Show("No existen microingredientes a agregar.", "Agregar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDosis.Text))
            {
                MessageBox.Show("La dosis es un dato requerido", "Agregar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            try
            {
                if (_id_producto_microingrediente == 0)
                {
                    String result = Elizondo.DAL.ConexionSQL.GuardarMicroingredientePorProducto(_id_producto, Convert.ToInt32(comMicroingredientes.SelectedValue), float.Parse(txtDosis.Text), Convert.ToInt32(comUnidades.SelectedValue));

                    if (result.Length == 0)
                    {
                        //MessageBox.Show("Microingrediente agregado con éxito.", "Agregar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //Es para refrescar el grid de frmABCProductos
                        HuboCambios = true;
                        SeDebeGuardar = false;
                        _frmABCProductos.HuboCambios = true;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Error al agregar microingrediente: " + result, "agregar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    String result = Elizondo.DAL.ConexionSQL.ModificarMicroingredientePorProducto(_id_producto_microingrediente, float.Parse(txtDosis.Text), Convert.ToInt32(comUnidades.SelectedValue));

                    if (result.Length == 0)
                    {
                        //MessageBox.Show("Microingrediente modificado con éxito.", "Modificar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //Es para refrescar el grid de frmABCProductos
                        HuboCambios = true;
                        SeDebeGuardar = false;
                        _frmABCProductos.HuboCambios = true;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Error al modificar el microingrediente: " + result, "Modificar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar microingrediente: " + ex.Message, "Agregar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmAgregarMicroingredientesProducto_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (SeDebeGuardar && comMicroingredientes.Items.Count > 0 )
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
                MessageBox.Show("La dosis es un dato requerido", "Agregar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            try
            {
                if (_id_producto_microingrediente == 0)
                {
                    String result = Elizondo.DAL.ConexionSQL.GuardarMicroingredientePorProducto(_id_producto, Convert.ToInt32(comMicroingredientes.SelectedValue), float.Parse(txtDosis.Text), Convert.ToInt32(comUnidades.SelectedValue));
                    MessageBox.Show("Microingrediente guardado con éxito.", "Agregar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    if (result.Length == 0)
                    {
                        MessageBox.Show("Microingrediente agregado con éxito.", "Modificar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //Es para refrescar el grid de frmABCProductos
                        HuboCambios = true;
                        SeDebeGuardar = false;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error al agregar microingrediente: " + result, "Modificar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
                else
                {
                    String result = Elizondo.DAL.ConexionSQL.ModificarMicroingredientePorProducto(_id_producto_microingrediente, float.Parse(txtDosis.Text), Convert.ToInt32(comUnidades.SelectedValue));

                    if (result.Length == 0)
                    {
                        MessageBox.Show("Microingrediente modificado con éxito.", "Modificar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //Es para refrescar el grid de frmABCProductos
                        HuboCambios = true;
                        SeDebeGuardar = false;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error al modificar el microingrediente: " + result, "Modificar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar microingrediente: " + ex.Message, "Agregar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void txtDosis_TextChanged(object sender, EventArgs e)
        {
            SeDebeGuardar = true;
        }

        private void comUnidades_SelectedIndexChanged(object sender, EventArgs e)
        {
            SeDebeGuardar = true;
        }

        private void comMicroingredientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            SeDebeGuardar = true;
        }
    }
}
