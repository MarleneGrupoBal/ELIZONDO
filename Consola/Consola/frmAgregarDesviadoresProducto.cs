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
    public partial class frmAgregarDesviadoresProducto : GForm
    {
        private Accion _accion;
        public bool HuboCambios { get; private set; }
        public bool SeDebeGuardar { get; private set; }
        public bool VieneDeEliminar { get; private set; }
        private int _id_producto;
        private int _id_harina_secundaria;
        private int _id_producto_desviador;
        int indiceAnterior = -1;
        bool omiteSelectIndex = false;
        private frmABCProductos _formaPadre;


        public frmAgregarDesviadoresProducto()
        {
            InitializeComponent();
        }

        public frmAgregarDesviadoresProducto(frmABCProductos formaPadre, Accion accion, int idproducto = 0, int idproductodesviador = 0, int idHarinaSecundaria = 0)
        {
            InitializeComponent();
            HuboCambios = false;
            SeDebeGuardar = false;
            _accion = accion;
            _id_producto = idproducto;
            _id_producto_desviador = idproductodesviador;
            _id_harina_secundaria = idHarinaSecundaria;
            _formaPadre = formaPadre;
        }

        private void frmAgregarDesviadoresProducto_Load(object sender, EventArgs e)
        {
            omiteSelectIndex = true;
            try
            {
                switch (_accion)
                {
                    case Accion.Agregar:
                        this.Text = "Agregar Harina Secundaria";
                        LlenaComboHarinaSecundaria();  
                        //AL AGREGAR PARAMETROS (DESVIADORES) TENEMOS DOS ESCENARIOS
                        //PRIMERO PUEDE ESTAR VACIO EL GRID DE DESVIADORES
                        //EN CASO DE QUE ESTÉ VACIO, SOLO COLOCAMOS EL COMBO HARINAS
                        //SECUNDARIAS EN EL INDEX 0 Y LLENAMOS COMBO CON EL ID DE HARINAS
                        //SECUNDARIAS
                        if (_id_harina_secundaria == 0)
                        {
                            //Quiere decir que tiene registros el combo de harinas secundarias
                            if (comHarinaSecundaria.Items.Count > 0)
                            {
                                this.comHarinaSecundaria.SelectedIndex = 0;
                                indiceAnterior = 0;
                                LlenaComboDesviadoresPorHarina(_id_producto, Convert.ToInt32(comHarinaSecundaria.SelectedValue));
                            }
                        }
                        else 
                        { 
                            //EN CASO DE QUE YA HAYA REGISTROS EN EL GRID, BUSCAMOS A QUE
                            //HARINA SECUNDARIA ESTA{A ASIGNADA Y COLOCAMOS EL COMBO EN EL
                            //INDICE QUE CORRESPONDE A ESA HARINA Y LLENAMOS EL COMBO DE
                            //PARAMETROS CON LOS DESVIADORES DISPONIBLES
                            //Quiere decir que tiene registros el combo de harinas secundarias
                            if (comHarinaSecundaria.Items.Count > 0)
                            {
                                this.comHarinaSecundaria.SelectedValue = _id_harina_secundaria;
                                indiceAnterior = comHarinaSecundaria.SelectedIndex;
                                LlenaComboDesviadoresPorHarina(_id_producto, _id_harina_secundaria);
                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar pantalla: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            HuboCambios = false;
            SeDebeGuardar = false;
            omiteSelectIndex = false;
            this.comHarinaSecundaria.SelectedIndexChanged += new System.EventHandler(this.comHarinaSecundaria_SelectedIndexChanged);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LlenaComboHarinaSecundaria()
        {
            try
            {
                var dtHarinaSecundaria = Elizondo.DAL.ConexionSQL.RecuperaHarinasSecundariasCombo();
                this.comHarinaSecundaria.DataSource = dtHarinaSecundaria;
                comHarinaSecundaria.DisplayMember = "nombre";
                comHarinaSecundaria.ValueMember = "id_harina";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar harinas secundarias: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LlenaComboDesviadoresPorHarina(int idProducto, int idHarinaSecundaria)
        {
            try
            {
                var dtDesviadoresProducto = Elizondo.DAL.ConexionSQL.RecuperaDesviadoresCombo(idProducto, idHarinaSecundaria);
                this.comParametro.DataSource = dtDesviadoresProducto;
                comParametro.DisplayMember = "parametro";
                comParametro.ValueMember = "id_desviador";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar desviadores (motores): " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comHarinaSecundaria_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (omiteSelectIndex) { return; }

            if (indiceAnterior != -1) // evitar la primera carga
            {
                if (_formaPadre.dtvDesviadores.Rows.Count > 0)
                { 
                    DialogResult result = MessageBox.Show(
                        "La harina secundaria está asignada a HARINA 2.\n\nSi cambia de harina secundaria, se eliminará la información configurada para este producto.\n\n¿Desea continuar y eliminar dicha información?",
                        "Confirmar cambio de harina secundaria",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    //Si quieren cambiar de HARINA SECUNDARIA debemos eliminar lo que haya 
                    //en desviadores de esos productos

                    if (result == DialogResult.No)
                    {
                        omiteSelectIndex = true;
                        comHarinaSecundaria.SelectedIndex = indiceAnterior;
                        omiteSelectIndex = false;
                        return;
                    }
                    else
                    { 
                        // Si dijeron que sí, puedes poner aquí el código para eliminar la configuración
                        EliminarDesviadoresPorProducto(_id_producto);
                        _formaPadre.HuboCambios = true;
                        VieneDeEliminar = true;
                        SeDebeGuardar = false;
                    }
                }
                LlenaComboDesviadoresPorHarina(this._id_producto, Convert.ToInt32(comHarinaSecundaria.SelectedValue));
             }
        }

        private void EliminarDesviadoresPorProducto(int idProducto)
        {
            try
            {
                Elizondo.DAL.ConexionSQL.EliminarDesviadoresPorProducto(idProducto);
                _formaPadre.CargaDesviadores(_id_producto);
                _formaPadre.gpbDesviadores.Text = "HARINA SECUNDARIA";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar desviadores (motores): " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Guardar();
            SeDebeGuardar = false;
        }

        private void CargaDesviadoresDisponibles(int idProducto, int idHarina)
        {
            try
            {
                DataTable dt = Elizondo.DAL.ConexionSQL.RecuperaDesviadoresDisponibles(idProducto, idHarina);
                this.comParametro.DataSource = dt;
                comParametro.DisplayMember = "parametro";
                comParametro.ValueMember = "id_desviador";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar desviadores disponibles: " + ex.Message, "Agregar Harina Secundaria", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comParametro_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!VieneDeEliminar)
            {             
                SeDebeGuardar = true;
            }
        }

        private void Guardar()
        {
            if (this.comHarinaSecundaria.Items.Count == 0 || comParametro.Items.Count == 0)
            {
                MessageBox.Show("No existen los datos suficientes para esta acción. No se pueden asignar harinas secundarias al producto", "Agregar Harina Secundaria", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            try
            {
                 if (_id_producto_desviador == 0)
                {
                    String result = Elizondo.DAL.ConexionSQL.GuardaHarinaSecundariaProducto(_id_producto, Convert.ToInt32(this.comParametro.SelectedValue), Convert.ToInt32(comHarinaSecundaria.SelectedValue));

                    if (result.Length == 0)
                    {
                        //MessageBox.Show("Microingrediente agregado con éxito.", "Agregar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //Es para refrescar el grid de frmABCProductos
                        HuboCambios = true;
                        SeDebeGuardar = false;
                        _formaPadre.gpbDesviadores.Text = "HARINA SECUNDARIA: (" + comHarinaSecundaria.Text + ")";
                        _formaPadre.CargaDesviadores(_id_producto);
                        _formaPadre.AjustaAnchoColumnasdtvDesviadores();
                        _formaPadre.HuboCambios = true;
                        Globals.FormatearDataGridView(_formaPadre.dtvDesviadores);

                        CargaDesviadoresDisponibles(_id_producto, Convert.ToInt32(comHarinaSecundaria.SelectedValue));
                    }
                    else
                    {
                        MessageBox.Show("Error al agregar harina secundaria: " + result, "Modificar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar desviador: " + ex.Message, "Agregar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmAgregarDesviadoresProducto_FormClosing(object sender, FormClosingEventArgs e)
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
                        Guardar();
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
    }
}
