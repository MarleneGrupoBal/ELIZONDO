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
    public partial class frmABCProductos : GForm
    {
        public bool HuboCambios { get; set; }
        public bool SeDebeGuardar { get; private set; }
        public bool FormatosGridMicroingredientes { get; private set; }
        public bool FormatosGridDesviadores { get; private set; }
        private Accion _accion;
        private int _id;

        public frmABCProductos()
        {
            InitializeComponent();
            HuboCambios = false;
            SeDebeGuardar = false;
        }

        public frmABCProductos(Accion accion, int id = 0)
        {
            InitializeComponent();
            HuboCambios = false;
            SeDebeGuardar = false;
            _accion = accion;
            _id = id;
        }

        private void frmABCProductos_Load(object sender, EventArgs e)
        {
            try
            {
               switch (_accion)
                {
                    case Accion.Agregar:
                        this.Text = "Agregar Producto";
                        //Deshabilitar botones hasta que se cree un Producto
                        //Vamos a dejar habilitados el campo txtNombre, txtDescripcion y el botón btnGuardarProducto
                        //Validamos que al dar guardar, haya info en el campo txtNombre
                        //Creamos método en Elizondo.DAL.ConexionSQL para guardar la información del nuevo Producto
                        //El método debe recuperar el ID de nuevo registro agregado en la tabla Producto
                        //Haz el store procedure para guardar el Producto (nombre varchar(100), descripcion text, id_categoria)
                        // el id_categoria = 1, es fijo
                        btnAgregarMI.Enabled = false;
                        btnModificarMI.Enabled = false;
                        btnEliminarMI.Enabled = false;
                        btnAgregarD.Enabled = false;
                        btnEliminarD.Enabled = false;

                        FormatosGridMicroingredientes = false;
                        FormatosGridDesviadores = false;
                        break;

                    case Accion.Modificar:
                        this.Text = "Modificar Producto";
                        CargarDatosProductoExistente(_id);
                        Globals.FormatearDataGridView(dtvMicroingredientes);
                        Globals.FormatearDataGridView(dtvDesviadores);
                        AjustaAnchoColumnasdtvMicroingredientes();
                        AjustaAnchoColumnasdtvDesviadores();

              
                        this.dtvMicroingredientes.ClearSelection(); // 🔥 Esto quita la selección visual "fantasma"
                        this.dtvDesviadores.ClearSelection();
                        FormatosGridMicroingredientes = true;
                        FormatosGridDesviadores = true;
                        break;
                }

                HuboCambios = false;
                SeDebeGuardar = false;

                #region "Redimensionar iconos"
                int ancho = 18;
                int alto = 18;

                Image redimensionadaGuardar = Globals.RedimensionarImagen(Properties.Resources.Save_icon, 12, 12);
                this.btnGuardarProducto.Image = redimensionadaGuardar;

                // Alinear la imagen a la derecha
                btnGuardarProducto.ImageAlign = ContentAlignment.MiddleRight;
                // Alinear el texto a la izquierda
                btnGuardarProducto.TextAlign = ContentAlignment.MiddleCenter;
                // Configurar relación imagen-texto
                btnGuardarProducto.TextImageRelation = TextImageRelation.TextBeforeImage;

                Image redimensionada3 = Globals.RedimensionarImagen(Properties.Resources.Button_Add_icon, ancho, alto);
                this.btnAgregarMI.Image = redimensionada3;

                // Alinear la imagen a la derecha
                btnAgregarMI.ImageAlign = ContentAlignment.MiddleRight;
                // Alinear el texto a la izquierda
                btnAgregarMI.TextAlign = ContentAlignment.MiddleCenter;
                // Configurar relación imagen-texto
                btnAgregarMI.TextImageRelation = TextImageRelation.TextBeforeImage;

                Image redimensionada4 = Globals.RedimensionarImagen(Properties.Resources.Button_edit_icon, ancho, alto);
                this.btnModificarMI.Image = redimensionada4;

                // Alinear la imagen a la derecha
                this.btnModificarMI.ImageAlign = ContentAlignment.MiddleRight;
                // Alinear el texto a la izquierda
                btnModificarMI.TextAlign = ContentAlignment.MiddleCenter;
                // Configurar relación imagen-texto
                btnModificarMI.TextImageRelation = TextImageRelation.TextBeforeImage;

                Image redimensionada5 = Globals.RedimensionarImagen(Properties.Resources.Button_Delete_icon, ancho, alto);
                this.btnEliminarMI.Image = redimensionada5;

                // Alinear la imagen a la derecha
                this.btnEliminarMI.ImageAlign = ContentAlignment.MiddleRight;
                // Alinear el texto a la izquierda
                btnEliminarMI.TextAlign = ContentAlignment.MiddleCenter;
                // Configurar relación imagen-texto
                btnEliminarMI.TextImageRelation = TextImageRelation.TextBeforeImage;

                Image redimensionada6 = Globals.RedimensionarImagen(Properties.Resources.Button_Delete_icon, ancho, alto);
                this.btnEliminarD.Image = redimensionada6;

                // Alinear la imagen a la derecha
                this.btnEliminarD.ImageAlign = ContentAlignment.MiddleRight;
                // Alinear el texto a la izquierda
                btnEliminarD.TextAlign = ContentAlignment.MiddleCenter;
                // Configurar relación imagen-texto
                btnEliminarD.TextImageRelation = TextImageRelation.TextBeforeImage;

                Image redimensionada7 = Globals.RedimensionarImagen(Properties.Resources.Button_Add_icon, ancho, alto);
                this.btnAgregarD.Image = redimensionada7;

                // Alinear la imagen a la derecha
                btnAgregarD.ImageAlign = ContentAlignment.MiddleRight;
                // Alinear el texto a la izquierda
                btnAgregarD.TextAlign = ContentAlignment.MiddleCenter;
                // Configurar relación imagen-texto
                btnAgregarD.TextImageRelation = TextImageRelation.TextBeforeImage;

                Image redimensionada8 = Globals.RedimensionarImagen(Properties.Resources.Button_edit_icon, ancho, alto);
                this.btnCambiarHarina.Image = redimensionada8;

                // Alinear la imagen a la derecha
                btnCambiarHarina.ImageAlign = ContentAlignment.MiddleRight;
                // Alinear el texto a la izquierda
                btnCambiarHarina.TextAlign = ContentAlignment.MiddleCenter;
                // Configurar relación imagen-texto
                btnCambiarHarina.TextImageRelation = TextImageRelation.TextBeforeImage;

                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar pantalla: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AjustaAnchoColumnasdtvMicroingredientes()
        {
            dtvMicroingredientes.Columns[0].Visible = false;
            dtvMicroingredientes.Columns[1].Visible = false;
            dtvMicroingredientes.Columns[2].Width = 320;
            dtvMicroingredientes.Columns[3].Width = 70;
            dtvMicroingredientes.Columns[3].DefaultCellStyle.Format = "F2";
            dtvMicroingredientes.Columns[4].Width = 70;
        }

        public void AjustaAnchoColumnasdtvDesviadores()
        {
            dtvDesviadores.Columns[0].Visible = false;
            dtvDesviadores.Columns[1].Visible = false;
            dtvDesviadores.Columns[2].Visible = false;
            dtvDesviadores.Columns[3].Visible = false;
            dtvDesviadores.Columns[4].Visible = false;
            dtvDesviadores.Columns[5].Width = 100;
            dtvDesviadores.Columns[6].Width = 100;
        }

        private void CargarDatosProductoExistente(int idProducto)
        {
            // 🔹 1. Obtener información básica del producto
            DataTable dtProducto = Elizondo.DAL.ConexionSQL.ObtenerProducto(idProducto);
            if (dtProducto.Rows.Count > 0)
            {
                DataRow row = dtProducto.Rows[0];
                txtNombre.Text = row["nombre"].ToString();
                txtDescripcion.Text = row["descripcion"].ToString(); // Ajustado a descripción

            }
            else
            {
                MessageBox.Show("Producto no encontrado.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🔹 2. Cargar microingredientes relacionados
            DataTable dtMicro = Elizondo.DAL.ConexionSQL.ObtenerMicroingredientes(idProducto);
            dtvMicroingredientes.DataSource = dtMicro;

            // 🔹 3. Cargar desviadores relacionados
            DataTable dtDesviadores = Elizondo.DAL.ConexionSQL.ObtenerDesviadores(idProducto);
            dtvDesviadores.DataSource = dtDesviadores;

            if (dtvDesviadores.RowCount > 0) 
            {
                gpbDesviadores.Text = "HARINA SECUNDARIA (" + dtvDesviadores.Rows[0].Cells["harina_secundaria"].Value + ")";
            }
        }

        private void CargaMicroingredientes(int idProducto)
        {
            try
            {
                // 🔹 2. Cargar microingredientes relacionados
                DataTable dtMicro = Elizondo.DAL.ConexionSQL.ObtenerMicroingredientes(idProducto);
                dtvMicroingredientes.DataSource = dtMicro;
            }
            catch (Exception)
            {   
                throw;
            }
        }

        public void CargaDesviadores(int idProducto)
        {
            try
            {
                // 🔹 3. Cargar desviadores relacionados
                DataTable dtDesviadores = Elizondo.DAL.ConexionSQL.ObtenerDesviadores(idProducto);
                dtvDesviadores.DataSource = dtDesviadores;     
            }
            catch (Exception)
            {    
                throw;
            }
        }

        private void btnGuardarProducto_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es un dato requerido","Agregar Producto",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                return;
            }

            string nombre = txtNombre.Text.Trim();
            string descripcion = txtDescripcion.Text.Trim();

            try
            {
                if (_id == 0)
                {
                    _id = Elizondo.DAL.ConexionSQL.GuardarProducto(nombre, descripcion);
                    MessageBox.Show("Producto guardado con éxito.","Agregar Producto",MessageBoxButtons.OK,MessageBoxIcon.Information);

                    // Aquí puedes habilitar botones, limpiar campos, cargar detalles, etc.
                    btnAgregarMI.Enabled = true;
                    btnModificarMI.Enabled = true;
                    btnEliminarMI.Enabled = true;
                    btnAgregarD.Enabled = true;
                    btnEliminarD.Enabled = true;

                    //Es para refrescar el grid de frmConsola - Producto
                    HuboCambios = true;
                    SeDebeGuardar = false;
                }
                else
                {
                    String result = Elizondo.DAL.ConexionSQL.ModificarProducto(_id, nombre, descripcion);

                    if (result.Length == 0)
                    {
                        MessageBox.Show("Producto modificado con éxito.", "Modificar Producto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //Es para refrescar el grid de frmConsola - Producto
                        HuboCambios = true;
                        SeDebeGuardar = false;
                    }
                    else
                    {
                        MessageBox.Show("Error al modificar el producto: " + result,"Modificar Producto",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el producto: " + ex.Message,"Agregar Producto",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void btnAgregarMI_Click(object sender, EventArgs e)
        {
            frmAgregarMicroingredientesProducto frm = new frmAgregarMicroingredientesProducto(this, Accion.Agregar, _id);
            frm.ShowDialog();

            if (frm.HuboCambios)
            {
                CargaMicroingredientes(_id); // Tu método para recargar el DataGridView
                HuboCambios = true;
                if (FormatosGridMicroingredientes == false)
                { 
                    Globals.FormatearDataGridView(dtvMicroingredientes);
                    AjustaAnchoColumnasdtvMicroingredientes();
                    this.dtvMicroingredientes.ClearSelection();                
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
                MessageBox.Show("El nombre es un dato requerido.", "Guardar Producto", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            string nombre = txtNombre.Text.Trim();
            string descripcion = txtDescripcion.Text.Trim();

            try
            {
                if (_id == 0)
                {
                    _id = Elizondo.DAL.ConexionSQL.GuardarProducto(nombre, descripcion);
                    MessageBox.Show("Producto guardado con éxito.", "Guardar Producto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string result = Elizondo.DAL.ConexionSQL.ModificarProducto(_id, nombre, descripcion);
                    if (!string.IsNullOrEmpty(result))
                    {
                        MessageBox.Show("Error al modificar el producto: " + result, "Modificar Producto", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }

                    MessageBox.Show("Producto modificado con éxito.", "Modificar Producto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                HuboCambios = true;
                SeDebeGuardar = false;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void frmABCProductos_FormClosing(object sender, FormClosingEventArgs e)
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

        private void btnModificarMI_Click(object sender, EventArgs e)
        {
            if (this.dtvMicroingredientes.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un microingrediente válido.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            int idMicroingrediente = ObtenerIdMicroingredienteSeleccionado(); // función que crearemos

            frmAgregarMicroingredientesProducto frm = new frmAgregarMicroingredientesProducto(this, Accion.Modificar, _id, idMicroingrediente);
            frm.ShowDialog();

            if (frm.HuboCambios)
            {
                CargaMicroingredientes(_id); // Tu método para recargar el DataGridView
                HuboCambios = true;
            }
        }

        private int ObtenerIdMicroingredienteSeleccionado()
        {
            // Asume que la primera columna del dgv contiene el ID
            // Puedes ajustarlo si el nombre exacto del campo cambia por categoría
            if (this.dtvMicroingredientes.CurrentRow == null)
                return 0;

            object valor = dtvMicroingredientes.CurrentRow.Cells[0].Value;
            return valor != null ? Convert.ToInt32(valor) : 0;
        }

        private void dtvMicroingredientes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                btnModificarMI_Click(sender, e);
            }
        }

        private void btnEliminarMI_Click(object sender, EventArgs e)
        {
            if (this.dtvMicroingredientes.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un registro válido.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            int id = ObtenerIdSeleccionado();

            var resultado = MessageBox.Show("Se eliminará la relación del microingrediente seleccionado con el producto. ¿Confirma que desea eliminar la relación?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    Elizondo.DAL.ConexionSQL.EliminaMicroingredienteProducto(id);
                    //MessageBox.Show("Producto eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargaMicroingredientes(_id);
                    HuboCambios = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar microingrediente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private int ObtenerIdSeleccionado()
        {
            // Asume que la primera columna del dgv contiene el ID
            if (this.dtvMicroingredientes.CurrentRow == null)
                return 0;

            object valor = this.dtvMicroingredientes.CurrentRow.Cells[0].Value;
            return valor != null ? Convert.ToInt32(valor) : 0;
        }

        private int ObtenerIdDesviadorSeleccionado()
        {
            // Asume que la primera columna del dgv contiene el ID
            if (this.dtvDesviadores.CurrentRow == null)
                return 0;

            object valor = this.dtvDesviadores.CurrentRow.Cells[0].Value;
            return valor != null ? Convert.ToInt32(valor) : 0;
        }

        private int ObtenerIdHarinaSecundaria()
        {
            // Asume que la primera columna del dgv contiene el ID
            if (this.dtvDesviadores.Rows.Count == 0)
                return 0;

            object valor = dtvDesviadores.Rows[0].Cells["id_harina_secundaria"].Value;
            return valor != null ? Convert.ToInt32(valor) : 0;
        }

        private void btnAgregarD_Click(object sender, EventArgs e)
        {
            int id_harina_secundaria = ObtenerIdHarinaSecundaria();

            frmAgregarDesviadoresProducto frm = new frmAgregarDesviadoresProducto(this, Accion.Agregar, _id, 0, id_harina_secundaria);
            frm.ShowDialog();

            if (frm.HuboCambios)
            {
                CargaDesviadores(_id); // Tu método para recargar el DataGridView

                if (FormatosGridDesviadores == false)
                {
                    Globals.FormatearDataGridView(dtvDesviadores);
                    AjustaAnchoColumnasdtvDesviadores();
                    this.dtvDesviadores.ClearSelection();
                }

            }
        }

        private void btnEliminarD_Click(object sender, EventArgs e)
        {
            if (this.dtvDesviadores.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un registro válido.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            int id = ObtenerIdDesviadorSeleccionado();

            var resultado = MessageBox.Show("Se eliminará el registro seleccionado. ¿Confirma esta acción?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    Elizondo.DAL.ConexionSQL.EliminaDesviadorProducto(id);
                    //MessageBox.Show("Producto eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargaDesviadores(_id);
                    HuboCambios = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar registro: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCambiarHarina_Click(object sender, EventArgs e)
        {
            if (this.dtvDesviadores.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un registro válido.", "Modificar Harina Desviador", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            var resultado = MessageBox.Show("Se cambiará la HARINA al DESVIADOR seleccionado. ¿Confirma esta acción?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    int idProductoDesviador = ObtenerIdDesviadorSeleccionado();
                    String HarinaSecundaria = this.dtvDesviadores.CurrentRow.Cells["harina_secundaria"].Value.ToString();

                    String result = Elizondo.DAL.ConexionSQL.CambiaHarinaDesviador(idProductoDesviador, HarinaSecundaria);

                    if (result.Length == 0)
                    {
                        CargaDesviadores(_id);
                        //MessageBox.Show("Cambio de harina exitoso.", "Cambiar Harina Desviador", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        HuboCambios = true;
                    }
                    else
                    {
                        MessageBox.Show("Error al cambiar harina desviador: " + result, "Modificar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cambiar harina al desviador seleccionado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
