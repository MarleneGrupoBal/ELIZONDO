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
    public partial class frmABCMicroingredientes : GForm
    {
        private int _idMicroingrediente = 0;
        private int _idMotor = 0;
        public bool HuboCambios { get; private set; }
        private bool SeDebeGuardar = false;

        // Constructor para MODO AGREGAR
        public frmABCMicroingredientes()
        {
            InitializeComponent();
            _idMicroingrediente = 0; 
        }

        // Constructor para MODO MODIFICAR
        public frmABCMicroingredientes(int idMicroingrediente, int idMotor)
        {
            InitializeComponent();
            _idMicroingrediente = idMicroingrediente;
            _idMotor = idMotor; // Se usa para pre-seleccionar el motor en el Load
        }

        private void frmABCMicroingredientes_Load(object sender, EventArgs e)
        {
            CargarComboMotores();

            if (_idMicroingrediente == 0)
            {
                this.Text = "Agregar Microingrediente";
                gpbFrecuencias.Enabled = false; // Se habilitan los botones al guardar por primera vez [cite: 129]
            }
            else
            {
                this.Text = "Modificar Microingrediente";
                gpbFrecuencias.Enabled = true;
                CargarDatosMicroingrediente();
                CargarGridFrecuencias();
                Globals.FormatearDataGridView(dtgFrecuencias);
                AjustaAnchoColumnasdtvFrecuencias();
                cbbMotores.SelectedValue = _idMotor;
            }

            SeDebeGuardar = false;
        }

        private void CargarComboMotores()
        {
            // Llenar el combobox llamando directamente al DAL
            cbbMotores.DataSource = Elizondo.DAL.MicroingredienteDAL.ObtenerMotores();
            cbbMotores.DisplayMember = "codigo";
            cbbMotores.ValueMember = "id_motor";
        }

        public void AjustaAnchoColumnasdtvFrecuencias()
        {
            this.dtgFrecuencias.Columns[0].Visible = false;
            dtgFrecuencias.Columns[1].Width = 130;
            dtgFrecuencias.Columns[2].Width = 140;
            dtgFrecuencias.Columns[1].DefaultCellStyle.Format = "F2";
            dtgFrecuencias.Columns[2].DefaultCellStyle.Format = "F2";
        }

        private void CargarDatosMicroingrediente()
        {
            var dt = Elizondo.DAL.MicroingredienteDAL.RecuperarInfoMicroingrediente(_idMicroingrediente); // [cite: 161]
            if (dt.Rows.Count > 0)
            {
                txtNombre.Text = dt.Rows[0]["nombre"].ToString();
                txtDescripcion.Text = dt.Rows[0]["descripcion"].ToString();
                cbbMotores.SelectedValue = _idMotor;
            }
        }

        public void CargarGridFrecuencias()
        {
            DataTable dt =  Elizondo.DAL.MicroingredienteDAL.ObtenerFrecuencias(_idMicroingrediente); // [cite: 162]
            this.dtgFrecuencias.DataSource = dt;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtNombre.Text.Trim().Length == 0)
                {
                    MessageBox.Show("El nombre del microingrediente es requerido","Guarda Microingrediente",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                    return;
                }

                int idMotorSeleccionado = (int)cbbMotores.SelectedValue;

                if (_idMicroingrediente == 0) // Guardar Nuevo
                {
                    // Llamada directa al DAL para guardar y recuperar ID
                    _idMicroingrediente = Elizondo.DAL.MicroingredienteDAL.GuardarMicroingrediente(txtNombre.Text, txtDescripcion.Text, idMotorSeleccionado);
                    MessageBox.Show("Microingrediente guardado con éxito. Ahora puede agregar frecuencias.","Guardar Microingrediente",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    this.Text = "Modificar Microingrediente";
                    gpbFrecuencias.Enabled = true;
                }
                else // Actualizar Existente
                {
                    // Llamada directa al DAL para actualizar
                    Elizondo.DAL.MicroingredienteDAL.ActualizarMicroingrediente(_idMicroingrediente, txtNombre.Text, txtDescripcion.Text, idMotorSeleccionado);
                    MessageBox.Show("Microingrediente actualizado con éxito.", "Actualizar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                HuboCambios = true;
                SeDebeGuardar = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Microingrediente",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            using (var formFrecuencia = new frmABCFrecuenciasMicroingrediente(this,_idMicroingrediente))
            {
                formFrecuencia.ShowDialog();

                if (formFrecuencia.HuboCambios)
                { 
                    CargarGridFrecuencias();
                    HuboCambios = true;
                }
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dtgFrecuencias.CurrentRow == null)
            {
                MessageBox.Show("Debe seleccionar un registro de frecuencia para modificar.","Modificar Frecuencia",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                return;
            }

            int idFrecuencia = (int)dtgFrecuencias.CurrentRow.Cells["id_frecuencia_peso"].Value;
            int frecuencia = Convert.ToInt32(dtgFrecuencias.CurrentRow.Cells["frecuencia"].Value); 
            float dosificacion = Convert.ToSingle(dtgFrecuencias.CurrentRow.Cells[2].Value);

            using (var formFrecuencia = new frmABCFrecuenciasMicroingrediente(_idMicroingrediente, idFrecuencia, frecuencia, dosificacion))
            {
                formFrecuencia.ShowDialog();

                if (formFrecuencia.HuboCambios)
                { 
                    CargarGridFrecuencias();
                    HuboCambios = true;
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dtgFrecuencias.CurrentRow == null)
            {
                MessageBox.Show("Debe seleccionar un registro de frecuencia para eliminar.","Eliminar Frecuencia",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                return;
            }

            if (MessageBox.Show("¿Está seguro de que desea eliminar esta frecuencia?", "Confirmar Eliminación", MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var idFrecuencia = (int)dtgFrecuencias.CurrentRow.Cells["id_frecuencia_peso"].Value;
                    Elizondo.DAL.MicroingredienteDAL.EliminarFrecuencia(idFrecuencia); // Llamada directa al DAL
                    CargarGridFrecuencias();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message,"Eliminar Frecuencia",MessageBoxButtons.OK,MessageBoxIcon.Error);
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

        private void cbbMotores_SelectedIndexChanged(object sender, EventArgs e)
        {
            SeDebeGuardar = true;
        }

        private void frmABCMicroingredientes_FormClosing(object sender, FormClosingEventArgs e)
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
                        try
                        {
                            btnGuardar_Click(null, null);
                        }
                        catch (Exception)
                        {
                            e.Cancel = true; // Cancelar cierre si falló el guardado                            
                            throw;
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
    }
}