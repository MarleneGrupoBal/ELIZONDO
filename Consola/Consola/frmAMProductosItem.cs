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
    public partial class frmAMProductosItem : GForm
    {
        private Accion _accion;
        public bool HuboCambios { get; private set; }
        public bool SeDebeGuardar { get; private set; }
        private int _id_item;
        private int _id_item_producto;
        frmABCItems _frmABCItems;

        public frmAMProductosItem()
        {
            InitializeComponent();
        }

        public frmAMProductosItem(frmABCItems frmABCItems, Accion accion, int iditem = 0, int iditemproducto = 0)
        {
            InitializeComponent();
            HuboCambios = false;
            SeDebeGuardar = false;
            _accion = accion;
            _id_item = iditem;
            _id_item_producto = iditemproducto;
            _frmABCItems = frmABCItems;
        }

        private void frmAMProductosItem_Load(object sender, EventArgs e)
        {
            try
            {
                switch (_accion)
                {
                    case Accion.Agregar:
                        this.Text = "Agregar Producto";
                        //Vamos a cargar la información del combo productos
                        LlenaComboProductos();
                        this.txtProducto.Visible = false;
                        this.cbbProducto.Visible = true;
                        break;

                    case Accion.Modificar:
                        this.Text = "Modificar Producto";
                        //Modificar un Producto implica que sólo se puede modificar dosis
                        //Si se requiere cambiar de Producto se debe eliminar y volver a agregar
                        txtProducto.Visible = true;
                        cbbProducto.Visible = false;
                        CargaInformacionItemProducto(_id_item_producto);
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

        private void LlenaComboProductos()
        {
            try
            {
                var dt = Elizondo.DAL.ItemDAL.RecuperaProductosCombo(_id_item);
                cbbProducto.DataSource = dt;
                cbbProducto.DisplayMember = "nombre";
                cbbProducto.ValueMember = "id_producto";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar Productos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargaInformacionItemProducto(int idItemProducto)
        {
            try
            {
                // 🔹 1. Obtener información básica del item
                DataTable dtItem = Elizondo.DAL.ItemDAL.ObtenerItemProducto(idItemProducto);
                if (dtItem.Rows.Count > 0)
                {
                    DataRow row = dtItem.Rows[0];
                    this.txtProducto.Text = row["nombre"].ToString();
                    txtPorcentaje.Text = row["porcentaje"].ToString();
                }
                else
                {
                    MessageBox.Show("Item no encontrado.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la información del producto por item: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtPorcentaje_KeyPress(object sender, KeyPressEventArgs e)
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

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cbbProducto.Items.Count == 0 && cbbProducto.Visible)
            {
                MessageBox.Show("No existen producto a agregar.", "Agregar Producto", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPorcentaje.Text))
            {
                MessageBox.Show("El porcentaje es un dato requerido", "Agregar Producto", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            try
            {
                if (_id_item_producto == 0)
                {
                    String result = Elizondo.DAL.ItemDAL.GuardarProductoPorItem(_id_item, Convert.ToInt32(cbbProducto.SelectedValue), float.Parse(txtPorcentaje.Text));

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
                        MessageBox.Show("Error al agregar producto: " + result, "Agregar Producto", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    String result = Elizondo.DAL.ItemDAL.ModificarProductoPorItem(_id_item_producto, float.Parse(txtPorcentaje.Text));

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
                        MessageBox.Show("Error al modificar el producto: " + result, "Modificar Producto", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar producto: " + ex.Message, "Agregar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmAMProductosItem_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (SeDebeGuardar && this.cbbProducto.Items.Count > 0)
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
            if (string.IsNullOrWhiteSpace(txtPorcentaje.Text))
            {
                MessageBox.Show("El porcentaje es un dato requerido", "Agregar Producto", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            try
            {
                if (_id_item_producto == 0)
                {
                    String result = Elizondo.DAL.ItemDAL.GuardarProductoPorItem(_id_item, Convert.ToInt32(cbbProducto.SelectedValue), float.Parse(txtPorcentaje.Text));
                    MessageBox.Show("Producto guardado con éxito.", "Agregar Producto", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    if (result.Length == 0)
                    {
                        MessageBox.Show("Producto agregado con éxito.", "Agregar Producto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //Es para refrescar el grid de frmABCProductos
                        HuboCambios = true;
                        SeDebeGuardar = false;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error al agregar producto: " + result, "Modificar Producto", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
                else
                {
                    String result = Elizondo.DAL.ItemDAL.ModificarProductoPorItem(_id_item_producto, float.Parse(txtPorcentaje.Text));

                    if (result.Length == 0)
                    {
                        MessageBox.Show("Producto modificado con éxito.", "Modificar Producto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //Es para refrescar el grid de frmABCProductos
                        HuboCambios = true;
                        SeDebeGuardar = false;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error al modificar el producto: " + result, "Modificar Producto", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar producto: " + ex.Message, "Agregar Producto", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void txtPorcentaje_TextChanged(object sender, EventArgs e)
        {
            SeDebeGuardar = true;
        }

        private void cbbProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            SeDebeGuardar = true;
        }
    }
}
