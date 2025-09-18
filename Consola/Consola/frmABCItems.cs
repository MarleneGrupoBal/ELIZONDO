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
using System.Data.SqlClient;

namespace Consola
{
    public partial class frmABCItems : GForm
    {
        public bool HuboCambios { get; set; }
        public bool SeDebeGuardar { get; private set; }
        public bool FormatosGridProductos { get; private set; }
        public bool FormatosGridACMs { get; private set; }
        private Accion _accion;
        private int _id;

        public frmABCItems()
        {
            InitializeComponent();
            HuboCambios = false;
            SeDebeGuardar = false;
        }

        public frmABCItems(Accion accion, int id = 0)
        {
            InitializeComponent();
            HuboCambios = false;
            SeDebeGuardar = false;
            _accion = accion;
            _id = id;
        }

        private void frmABCItems_Load(object sender, EventArgs e)
        {
            try
            {
                switch (_accion)
                {
                    case Accion.Agregar:
                        this.Text = "Agregar Item";
                        //Deshabilitar botones hasta que se cree un Item
                        //Vamos a dejar habilitados el campo txtNombre, txtDescripcion y el botón btnGuardarItem
                        //Validamos que al dar guardar, haya info en el campo txtNombre
                        //Creamos la clase Elizondo.DAL.ItemDAL para guardar la información del nuevo Producto
                        //El método debe recuperar el ID de nuevo registro agregado en la tabla Item
                        //Haz el store procedure para guardar el Item (nombre varchar(50), descripcion varchar(100), id_categoria)
                        // el id_categoria = 3, es fijo
                        btnAgregarProducto.Enabled = false;
                        btnModificarProducto.Enabled = false;
                        btnEliminarProducto.Enabled = false;
                        btnAgregarACM.Enabled = false;
                        btnModificarACM.Enabled = false;
                        btnEliminarACM.Enabled = false;

                        FormatosGridProductos = false;
                        FormatosGridACMs = false;
                        break;

                    case Accion.Modificar:
                        this.Text = "Modificar Item";
                        CargarDatosItemExistente(_id);
                        Globals.FormatearDataGridView(dtgProductos);
                        Globals.FormatearDataGridView(dtgACMs);
                        AjustaAnchoColumnasdtgProductos();
                        AjustaAnchoColumnasdtgACMs();


                        this.dtgProductos.ClearSelection(); // 🔥 Esto quita la selección visual "fantasma"
                        this.dtgACMs.ClearSelection();
                        FormatosGridProductos = true;
                        FormatosGridACMs = true;
                        break;
                }

                SumaPorcentajes();
                HuboCambios = false;
                SeDebeGuardar = false;

                #region "Redimensionar iconos"
                int ancho = 18;
                int alto = 18;

                Image redimensionadaGuardar = Globals.RedimensionarImagen(Properties.Resources.Save_icon, 12, 12);
                this.btnGuardarItem.Image = redimensionadaGuardar;

                // Alinear la imagen a la derecha
                btnGuardarItem.ImageAlign = ContentAlignment.MiddleRight;
                // Alinear el texto a la izquierda
                btnGuardarItem.TextAlign = ContentAlignment.MiddleCenter;
                // Configurar relación imagen-texto
                btnGuardarItem.TextImageRelation = TextImageRelation.TextBeforeImage;

                Image redimensionada3 = Globals.RedimensionarImagen(Properties.Resources.Button_Add_icon, ancho, alto);
                this.btnAgregarProducto.Image = redimensionada3;

                // Alinear la imagen a la derecha
                btnAgregarProducto.ImageAlign = ContentAlignment.MiddleRight;
                // Alinear el texto a la izquierda
                btnAgregarProducto.TextAlign = ContentAlignment.MiddleCenter;
                // Configurar relación imagen-texto
                btnAgregarProducto.TextImageRelation = TextImageRelation.TextBeforeImage;

                Image redimensionada4 = Globals.RedimensionarImagen(Properties.Resources.Button_edit_icon, ancho, alto);
                this.btnModificarProducto.Image = redimensionada4;

                // Alinear la imagen a la derecha
                this.btnModificarProducto.ImageAlign = ContentAlignment.MiddleRight;
                // Alinear el texto a la izquierda
                btnModificarProducto.TextAlign = ContentAlignment.MiddleCenter;
                // Configurar relación imagen-texto
                btnModificarProducto.TextImageRelation = TextImageRelation.TextBeforeImage;

                Image redimensionada5 = Globals.RedimensionarImagen(Properties.Resources.Button_Delete_icon, ancho, alto);
                this.btnEliminarProducto.Image = redimensionada5;

                // Alinear la imagen a la derecha
                this.btnEliminarProducto.ImageAlign = ContentAlignment.MiddleRight;
                // Alinear el texto a la izquierda
                btnEliminarProducto.TextAlign = ContentAlignment.MiddleCenter;
                // Configurar relación imagen-texto
                btnEliminarProducto.TextImageRelation = TextImageRelation.TextBeforeImage;

                Image redimensionada6 = Globals.RedimensionarImagen(Properties.Resources.Button_Delete_icon, ancho, alto);
                this.btnEliminarACM.Image = redimensionada6;

                // Alinear la imagen a la derecha
                this.btnEliminarACM.ImageAlign = ContentAlignment.MiddleRight;
                // Alinear el texto a la izquierda
                btnEliminarACM.TextAlign = ContentAlignment.MiddleCenter;
                // Configurar relación imagen-texto
                btnEliminarACM.TextImageRelation = TextImageRelation.TextBeforeImage;

                Image redimensionada7 = Globals.RedimensionarImagen(Properties.Resources.Button_Add_icon, ancho, alto);
                this.btnAgregarACM.Image = redimensionada7;

                // Alinear la imagen a la derecha
                btnAgregarACM.ImageAlign = ContentAlignment.MiddleRight;
                // Alinear el texto a la izquierda
                btnAgregarACM.TextAlign = ContentAlignment.MiddleCenter;
                // Configurar relación imagen-texto
                btnAgregarACM.TextImageRelation = TextImageRelation.TextBeforeImage;

                Image redimensionada8 = Globals.RedimensionarImagen(Properties.Resources.Button_edit_icon, ancho, alto);
                this.btnModificarACM.Image = redimensionada8;

                // Alinear la imagen a la derecha
                btnModificarACM.ImageAlign = ContentAlignment.MiddleRight;
                // Alinear el texto a la izquierda
                btnModificarACM.TextAlign = ContentAlignment.MiddleCenter;
                // Configurar relación imagen-texto
                btnModificarACM.TextImageRelation = TextImageRelation.TextBeforeImage;

                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar pantalla: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SumaPorcentajes()
        {
            int suma = 0;

            if (dtgProductos.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in dtgProductos.Rows)
                {
                    if (row.IsNewRow) continue;

                    object val = row.Cells["%"].Value;
                    int num;

                    // Intentamos convertir a entero
                    if (val != null && int.TryParse(val.ToString(), out num))
                    {
                        suma += num;
                    }
                }

                lblTotalInfo.Text = suma.ToString() + "%";
            }
            else
            {
                lblTotalInfo.Text = "0%";
            }
        }

        private void AjustaAnchoColumnasdtgProductos()
        {
            dtgProductos.Columns[0].Visible = false;
            dtgProductos.Columns[1].Visible = false;
            dtgProductos.Columns[2].Width = 200;
            dtgProductos.Columns[3].Width = 70;
            dtgProductos.Columns[3].DefaultCellStyle.Format = "F2";
        }

        public void AjustaAnchoColumnasdtgACMs()
        {
            dtgACMs.Columns[0].Visible = false; //id_item_acm
            dtgACMs.Columns[1].Visible = false; // id_acm
            dtgACMs.Columns[2].Visible = false; // id_unidad
            dtgACMs.Columns[3].Width = 130;
            dtgACMs.Columns[4].Width = 60;
            dtgACMs.Columns[4].DefaultCellStyle.Format = "F2";
            dtgACMs.Columns[5].Width = 70;
        }

        private void CargarDatosItemExistente(int idItem)
        {
            // 🔹 1. Obtener información básica del producto
            DataTable dtItem = Elizondo.DAL.ItemDAL.ObtenerItem(idItem);
            if (dtItem.Rows.Count > 0)
            {
                DataRow row = dtItem.Rows[0];
                txtNombre.Text = row["nombre"].ToString();
                txtDescripcion.Text = row["descripcion"].ToString(); // Ajustado a descripción
            }
            else
            {
                MessageBox.Show("Item no encontrado.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🔹 2. Cargar Productos relacionados
            DataTable dtProductos = Elizondo.DAL.ItemDAL.ObtenerProductos(idItem);
            dtgProductos.DataSource = dtProductos;

            // 🔹 3. Cargar ACMs relacionados
            DataTable dtACMs = Elizondo.DAL.ItemDAL.ObtenerACMs(idItem);
            dtgACMs.DataSource = dtACMs;
        }

        private void CargaProductos(int idItem)
        {
            try
            {
                // 🔹 2. Cargar microingredientes relacionados
                DataTable dtProductos = Elizondo.DAL.ItemDAL.ObtenerProductos(idItem);
                dtgProductos.DataSource = dtProductos;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void CargaACMs(int idItem)
        {
            try
            {
                // 🔹 3. Cargar ACMs relacionados
                DataTable dtACMs = Elizondo.DAL.ItemDAL.ObtenerACMs(idItem);
                dtgACMs.DataSource = dtACMs;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void btnGuardarItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es un dato requerido", "Agregar Item", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            string nombre = txtNombre.Text.Trim();
            string descripcion = txtDescripcion.Text.Trim();

            try
            {
                if (_id == 0)
                {
                    _id = Elizondo.DAL.ItemDAL.GuardarItem(nombre, descripcion);
                    MessageBox.Show("Item guardado con éxito.", "Agregar Item", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Aquí puedes habilitar botones, limpiar campos, cargar detalles, etc.
                    btnAgregarProducto.Enabled = true;
                    btnModificarProducto.Enabled = true;
                    btnEliminarProducto.Enabled = true;
                    btnAgregarACM.Enabled = true;
                    btnModificarACM.Enabled = true;
                    btnEliminarACM.Enabled = true;

                    //Es para refrescar el grid de frmConsola - Item
                    HuboCambios = true;
                    SeDebeGuardar = false;
                }
                else
                {
                    String result = Elizondo.DAL.ItemDAL.ModificarItem(_id, nombre, descripcion);

                    if (result.Length == 0)
                    {
                        MessageBox.Show("Item modificado con éxito.", "Modificar Item", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //Es para refrescar el grid de frmConsola - Item
                        HuboCambios = true;
                        SeDebeGuardar = false;
                    }
                    else
                    {
                        MessageBox.Show("Error al modificar Item: " + result, "Modificar Item", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar Item: " + ex.Message, "Item", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            frmAMProductosItem frm = new frmAMProductosItem(this, Accion.Agregar, _id);
            frm.ShowDialog();

            if (frm.HuboCambios)
            {
                CargaProductos(_id); // Tu método para recargar el DataGridView
                SumaPorcentajes();
                HuboCambios = true;
                if (FormatosGridProductos == false)
                {
                    Globals.FormatearDataGridView(dtgProductos);
                    AjustaAnchoColumnasdtgProductos();
                    this.dtgProductos.ClearSelection();
                }
            }
        }

        private void btnModificarProducto_Click(object sender, EventArgs e)
        {
            if (this.dtgProductos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un Producto válido.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int idProducto = ObtenerIdProductoSeleccionado(); // función que crearemos

            frmAMProductosItem frm = new frmAMProductosItem(this, Accion.Modificar, _id, idProducto);
            frm.ShowDialog();

            if (frm.HuboCambios)
            {
                CargaProductos(_id); // Tu método para recargar el DataGridView
                SumaPorcentajes();
                HuboCambios = true;
            }
        }

        private void btnEliminarProducto_Click(object sender, EventArgs e)
        {
            if (this.dtgProductos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un registro válido.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = ObtenerIdProductoSeleccionado();

            var resultado = MessageBox.Show("Se eliminará la relación del producto seleccionado con el item. ¿Confirma que desea eliminar la relación?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    Elizondo.DAL.ItemDAL.EliminaProductoItem(id);
                    //MessageBox.Show("Producto eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargaProductos(_id);
                    SumaPorcentajes();
                    HuboCambios = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAgregarACM_Click(object sender, EventArgs e)
        {
            frmAMACMsItem frm = new frmAMACMsItem(this, Accion.Agregar, _id);
            frm.ShowDialog();

            if (frm.HuboCambios)
            {
                CargaACMs(_id); // Tu método para recargar el DataGridView
                HuboCambios = true;
                if (FormatosGridACMs == false)
                {
                    Globals.FormatearDataGridView(dtgACMs);
                    AjustaAnchoColumnasdtgACMs();
                    this.dtgACMs.ClearSelection();
                }

            }
        }

        private void btnModificarACM_Click(object sender, EventArgs e)
        {
            if (this.dtgACMs.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un ACM válido.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int IdItemACM = ObtenerIdACMSeleccionado(); // función que crearemos

            frmAMACMsItem frm = new frmAMACMsItem(this, Accion.Modificar, _id, IdItemACM);
            frm.ShowDialog();

            if (frm.HuboCambios)
            {
                CargaACMs(_id); // Tu método para recargar el DataGridView
                HuboCambios = true;
            }
        }

        private void btnEliminarACM_Click(object sender, EventArgs e)
        {
            if (this.dtgACMs.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un registro válido.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = ObtenerIdACMSeleccionado();

            var resultado = MessageBox.Show("Se eliminará la relación del ACM seleccionado con el Item. ¿Confirma que desea eliminar la relación?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    Elizondo.DAL.ItemDAL.EliminaACMItem(id);
                    //MessageBox.Show("Producto eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargaACMs(_id);
                    HuboCambios = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar ACM: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            SeDebeGuardar = true;
        }

        private void txtDescripcion_TextChanged(object sender, EventArgs e)
        {
            SeDebeGuardar = true;
        }

        private bool IntentarGuardar()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es un dato requerido", "Item", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            string nombre = txtNombre.Text.Trim();
            string descripcion = txtDescripcion.Text.Trim();

            try
            {
                if (_id == 0)
                {
                    _id = Elizondo.DAL.ItemDAL.GuardarItem(nombre, descripcion);
                    MessageBox.Show("Item guardado con éxito.", "Agregar Item", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    String result = Elizondo.DAL.ItemDAL.ModificarItem(_id, nombre, descripcion);

                    if (result.Length == 0)
                    {
                        MessageBox.Show("Item modificado con éxito.", "Modificar Item", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //Es para refrescar el grid de frmConsola - Item
                    }
                    else
                    {
                        MessageBox.Show("Error al modificar Item: " + result, "Modificar Item", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }

                //Es para refrescar el grid de frmConsola - Item
                HuboCambios = true;
                SeDebeGuardar = false;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar Item: " + ex.Message, "Item", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void frmABCItems_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (lblTotalInfo.Text != "100%")
            {
                DialogResult resultado = MessageBox.Show("La suma de los porcentajes de todos los productos debe ser 100%. Si sale, el Item será borrado. ¿Desea salir?", "Item", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);

                switch (resultado)
                {
                    case DialogResult.No:
                        e.Cancel = true;
                        break;

                    case DialogResult.Yes:
                        // Debemos Borrar el ITEM en cuestión
                        try
                        {
                            Elizondo.DAL.ItemDAL.EliminaItem(_id);
                            HuboCambios = true;
                        }
                        catch (SqlException ex)
                        {
                            if (ex.Number == 547)
                            {
                                MessageBox.Show("El Item no puede ser eliminado porque está asignado a un Empaque", "Eliminar Item", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Error al eliminar Item: " + ex.Message, "Eliminar Item", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        break;
                }
            }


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

        private int ObtenerIdProductoSeleccionado()
        {
            // Asume que la primera columna del dgv contiene el ID
            // Puedes ajustarlo si el nombre exacto del campo cambia por categoría
            if (this.dtgProductos.CurrentRow == null)
                return 0;

            object valor = dtgProductos.CurrentRow.Cells[0].Value;
            return valor != null ? Convert.ToInt32(valor) : 0;
        }

        private int ObtenerIdACMSeleccionado()
        {
            // Asume que la primera columna del dgv contiene el ID
            // Puedes ajustarlo si el nombre exacto del campo cambia por categoría
            if (this.dtgACMs.CurrentRow == null)
                return 0;

            object valor = dtgACMs.CurrentRow.Cells[0].Value;
            return valor != null ? Convert.ToInt32(valor) : 0;
        }

        private void dtgProductos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                btnModificarProducto_Click(sender, e);
            }
        }

        private void dtgACMs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                btnModificarACM_Click(sender, e);
            }
        }
    }
}
