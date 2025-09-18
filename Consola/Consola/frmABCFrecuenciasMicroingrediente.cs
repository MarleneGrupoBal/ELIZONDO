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
    public partial class frmABCFrecuenciasMicroingrediente : GForm
    {
        private int _idMicroingrediente;
        private int _idFrecuencia = 0; // 0 para nuevo, >0 para modificar
        private bool SeDebeGuardar = false;
        private frmABCMicroingredientes _formaPadre;
        public bool HuboCambios = false;

        public frmABCFrecuenciasMicroingrediente()
        {
            InitializeComponent();
        }

        //Constructor para agregar
        public frmABCFrecuenciasMicroingrediente(frmABCMicroingredientes formaPadre, int idMicroingrediente)
        {
            InitializeComponent();
            _idMicroingrediente = idMicroingrediente;
            this.Text = "Agregar Frecuencia";
            _formaPadre = formaPadre;
        }

        //Constructor para modificar
        public frmABCFrecuenciasMicroingrediente(int idMicroingrediente, int idFrecuencia, int frecuencia, float dosificacion)
        {
            InitializeComponent();
            _idMicroingrediente = idMicroingrediente;
            _idFrecuencia = idFrecuencia;
            txtFrecuencia.Text = frecuencia.ToString();
            txtDosificacion.Text = dosificacion.ToString();
            this.Text = "Modificar Frecuencia";
        }

        private void frmABCFrecuenciasMicroingrediente_Load(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtFrecuencia.Text.Trim().Length == 0 || txtDosificacion.Text.Trim().Length == 0)
                {
                    MessageBox.Show("Ambos campos son requeridos","Datos Requeridos",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                    return;
                }

                double frecuencia = Convert.ToDouble(txtFrecuencia.Text);
                double dosificacion = Convert.ToDouble(txtDosificacion.Text);

                if (_idFrecuencia == 0) // Guardar nuevo registro
                {
                    MicroingredienteDAL.GuardarFrecuencia(_idMicroingrediente, frecuencia, dosificacion);
                    //MessageBox.Show("Frecuencia guardada.");
                    // Limpiar campos para seguir agregando
                    txtFrecuencia.Clear();
                    txtDosificacion.Clear();
                    txtFrecuencia.Focus();
                    SeDebeGuardar = false;
                    _formaPadre.CargarGridFrecuencias();
                    Globals.FormatearDataGridView(_formaPadre.dtgFrecuencias);
                    _formaPadre.AjustaAnchoColumnasdtvFrecuencias();
                }
                else // Modificar registro existente
                {
                    MicroingredienteDAL.ActualizarFrecuencia(_idFrecuencia, frecuencia, dosificacion);
                    //MessageBox.Show("Frecuencia actualizada.");
                    SeDebeGuardar = false;
                    this.Close(); // Cerrar después de modificar
                }

                HuboCambios = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la frecuencia: " + ex.Message, "Guardar Frecuencia - Dosis", MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFrecuencia_TextChanged(object sender, EventArgs e)
        {
            SeDebeGuardar = true;
        }

        private void txtDosificacion_TextChanged(object sender, EventArgs e)
        {
            SeDebeGuardar = true;
        }

        private void frmABCFrecuenciasMicroingrediente_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.SeDebeGuardar)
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

        private void txtFrecuencia_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtDosificacion_KeyPress(object sender, KeyPressEventArgs e)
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
    }
}
