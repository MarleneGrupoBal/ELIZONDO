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
    public partial class frmABCACMs : GForm
    {
        private int _id;
        private string _nombre;
        private string _codigo;
        private string _descripcion;
        public bool HuboCambios = false;
        private bool SeDebeGuardar = false;

        public frmABCACMs()
        {
            InitializeComponent();
        }

        public frmABCACMs(int id, string nombre, string codigo, string descripcion)
        {
            InitializeComponent();
            _id = id;
            _nombre = nombre;
            _codigo = codigo;
            _descripcion = descripcion;
        }

        private void frmABCACMs_Load(object sender, EventArgs e)
        {
            if (_id > 0)  
            {
                //Es una modificacón
                this.Text = "Modificar ACM";
                txtNombre.Text = _nombre;
                txtCodigo.Text = _codigo;
                txtDescripcion.Text = _descripcion;
            }
            else
            {
                this.Text = "Agregar ACM";
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (Guardar())
            {
                this.Close();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmABCACMs_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (SeDebeGuardar)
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
                                if (!Guardar())
                                {
                                    e.Cancel = true;
                                }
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

        private bool Guardar()
        {
            try
            {
                if (this.txtNombre.Text.Trim().Length == 0 || txtCodigo.Text.Trim().Length == 0)
                {
                    MessageBox.Show("Los campos 'Nombre' y 'Código' son datos requeridos", "Datos Requeridos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return false;
                }

                string nombre = txtNombre.Text.Trim();
                string codigo = txtCodigo.Text.Trim();
                string descripcion = txtDescripcion.Text.Trim();

                if (_id == 0) // Guardar nuevo registro
                {
                    ACMDAL.Insertar(nombre, codigo, descripcion);
                }
                else // Modificar registro existente
                {
                    ACMDAL.Actualizar(_id, nombre, codigo, descripcion);
                }

                SeDebeGuardar = false;
                HuboCambios = true;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la ACM: " + ex.Message, "Guardar ACM - Dosis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
