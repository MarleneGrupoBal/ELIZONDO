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
    public partial class frmABCSubproductos : GForm
    {
        private int _id;
        private string _codigo;
        private string _descripcion;
        public bool HuboCambios = false;
        private bool SeDebeGuardar = false;

        public frmABCSubproductos()
        {
            InitializeComponent();
        }

        public frmABCSubproductos(int id, string codigo, string descripcion)
        {
            InitializeComponent();
            _id = id;
            _codigo = codigo;
            _descripcion = descripcion;
        }

        private void frmABCSubproductos_Load(object sender, EventArgs e)
        {
            if (_id > 0)
            {
                //Es una modificacón
                this.Text = "Modificar Subproducto";
                txtCodigo.Text = _codigo;
                txtDescripcion.Text = _descripcion;
            }
            else {
                this.Text = "Agregar Subproducto";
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

        private void frmABCSubproductos_FormClosing(object sender, FormClosingEventArgs e)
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
                if (txtCodigo.Text.Trim().Length == 0)
                {
                    MessageBox.Show("El Código es un dato requeridos", "Datos Requeridos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return false;
                }

                string codigo = txtCodigo.Text.Trim();
                string descripcion = txtDescripcion.Text.Trim();

                if (_id == 0) // Guardar nuevo registro
                {
                    SubproductoDAL.Insertar(codigo, descripcion);
                }
                else // Modificar registro existente
                {
                    SubproductoDAL.Actualizar(_id, codigo, descripcion);
                }

                SeDebeGuardar = false;
                HuboCambios = true;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la Subproducto: " + ex.Message, "Guardar ACM - Dosis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    
    }
}
