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

namespace Transferencias
{
    public partial class frmTareas : GForm
    {
        private bool HuboCambios = false;
        public bool ActualizaGridFormaPadre { get; private set; }
        private int indiceAnterior = -1;
        private string numlote = "";
        private int porcentaje = 0;

        public frmTareas()
        {
            InitializeComponent();

            // Evita autoscalado y autoajustes
            this.AutoScaleMode = AutoScaleMode.None;
            this.AutoSize = false;

            // Ajusta SOLO el área cliente (la que ves en diseño)
            this.ClientSize = new System.Drawing.Size(875, 490); // usa tu tamaño de diseño exacto

            // Centrar en pantalla y estado normal
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Normal;
        }

        private void frmTareas_Load(object sender, EventArgs e)
        {
            try
            {
                LlenaComboItems();
                Globals.FormatearDataGridView(this.dtgTolvasOrigenDisp);
                Globals.FormatearDataGridView(this.dtgTolvasOrigenSeleccionadas);
                Globals.FormatearDataGridView(this.dtgTolvasDestinoDisp);
                Globals.FormatearDataGridView(this.dtgTolvasDestinoSeleccionadas);
                AjustaAnchoColumnasdtg(dtgTolvasOrigenSeleccionadas);
                AjustaAnchoColumnasdtg(dtgTolvasDestinoSeleccionadas);
                
                //De primera se usará el lote automatico
                lblLoteTexto.Visible = false;
                txtLoteNumero.Visible = false;
                lblLoteItem.Visible = true;
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        private void LlenaComboItems()
        {
            try
            {
                var dt = TransferenciasDAL.ObtenerItems();
                this.cbbItems.DataSource = dt;
                cbbItems.DisplayMember = "nombre";
                cbbItems.ValueMember = "id_item";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar items: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbbItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (HuboCambios)
            {
                DialogResult resultado = MessageBox.Show(
                      "Hay cambios sin guardar, si cambia de Item, perderá la configuración seleccionada. ¿Desea continuar?",
                      "Confirmación",
                      MessageBoxButtons.YesNo,
                      MessageBoxIcon.Question,
                      MessageBoxDefaultButton.Button1);

                switch (resultado)
                {
                    case DialogResult.Yes:

                        if (cbbItems.SelectedIndex > 0)
                        {
                            numlote = "";
                            porcentaje = 0;
                            //Aqui vamos a lanzar la consulta que usamos en CONSOLA (Items) pero le vamos a mandar
                            //El Id del item consultado
                            RecuperaDatosItemSeleccionado();
                            LlenaGridTolvasOrigenDisponibles();

                            dtgTolvasOrigenSeleccionadas.Rows.Clear();
                            dtgTolvasDestinoSeleccionadas.Rows.Clear();
                            indiceAnterior = cbbItems.SelectedIndex;

                            if (dtgTolvasOrigenDisp.RowCount == 1 && porcentaje == 100)
                            {
                                lblLoteItem.Text = cbbItems.Text + numlote;
                            }
                            else
                            {
                                GeneraLoteItem();
                            }

                            LlenaGridTolvasDestinoDisponibles();
                        }
                        HuboCambios = false;
                        break;

                    case DialogResult.No:
                        HuboCambios = false;
                        cbbItems.SelectedIndex = indiceAnterior;
                        break;
                }
            }
            else 
            {
                if (cbbItems.SelectedIndex > 0)
                {
                    numlote = "";
                    porcentaje = 0;
                    //Aqui vamos a lanzar la consulta que usamos en CONSOLA (Items) pero le vamos a mandar
                    //El Id del item consultado
                    RecuperaDatosItemSeleccionado();
                    LlenaGridTolvasOrigenDisponibles();

                    dtgTolvasOrigenSeleccionadas.Rows.Clear();
                    dtgTolvasDestinoSeleccionadas.Rows.Clear();
                    indiceAnterior = cbbItems.SelectedIndex;

                    if (dtgTolvasOrigenDisp.RowCount == 1 && porcentaje == 100)
                    {
                        lblLoteItem.Text = cbbItems.Text + numlote;
                    }
                    else
                    {
                        GeneraLoteItem();
                    }

                    LlenaGridTolvasDestinoDisponibles();
                }
            }
        }

        private void GeneraLoteItem()
        {
            //Vamos a buscar el último registro almacenado en la tabla Tareas Transferencias del ITEM y agregarle un consecutivo
            try
            {
                lblLoteItem.Text = TransferenciasDAL.RecuperaLoteFormateado(cbbItems.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar tolvas origen: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LlenaGridTolvasOrigenDisponibles()
        {
            try
            {
                DataTable dt = TransferenciasDAL.ObtenerTolvasOrigenDisponibles(Convert.ToInt32(cbbItems.SelectedValue));
                this.dtgTolvasOrigenDisp.DataSource = dt;

                AjustaAnchoColumnasdtg(dtgTolvasOrigenDisp);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar tolvas origen: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LlenaGridTolvasDestinoDisponibles()
        {
            try
            {
                DataTable dt = TransferenciasDAL.ObtenerTolvasDestinoDisponibles(lblLoteItem.Text);
                this.dtgTolvasDestinoDisp.DataSource = dt;

                if (dtgTolvasDestinoDisp.Rows.Count > 0)
                {
                    AjustaAnchoColumnasdtg(dtgTolvasDestinoDisp);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar tolvas destino: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void AjustaAnchoColumnasdtg(DataGridView dtg)
        {
            if (dtg.Name == dtgTolvasOrigenDisp.Name)
            {
                dtg.Columns[1].Width = 100;
                dtg.Columns[2].Width = 110;
                dtg.Columns[0].Visible = false;
                dtg.Columns[3].Visible = false;
                dtg.Columns[4].Visible = false;

                //Quiere decir que puede ser un item con 1 solo producto al 100%
                //Debemos validar esto para poner el mismo numero de lote 
                //al ITEM que tienbe el Producto
                if (dtg.Rows.Count == 1)
                {
                    numlote = dtg.Rows[0].Cells["lote"].Value.ToString();
                    porcentaje = Convert.ToInt32(dtg.Rows[0].Cells["porcentaje"].Value);
                }
            }
            else 
            {
                dtg.Columns[0].Width = 100;
                dtg.Columns[1].Width = 110;
            }
        }

        private void RecuperaDatosItemSeleccionado()
        {
            int selectedValue = Convert.ToInt32(cbbItems.SelectedValue);
            DataTable dt = TransferenciasDAL.ObtenerItemsCombo(selectedValue);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                this.lblProductosInfo.Text = row["Producto"].ToString();
                lblACMsInfo.Text = row["ACM"].ToString();
            }
            else
            {
                MessageBox.Show("Información no encontrada.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }

        private void PasarUna()
        {
            if (dtgTolvasOrigenDisp.CurrentRow == null) return;

            DataGridViewRow f = dtgTolvasOrigenDisp.CurrentRow;
            string tolvaSeleccionada = f.Cells["Tolva"].Value.ToString();

            // Primera letra de la Tolva seleccionada
            string letraReferencia = tolvaSeleccionada.Substring(0, 1).ToUpper();

            // Pasar el registro al grid de seleccionadas
            dtgTolvasOrigenSeleccionadas.Rows.Add(
                f.Cells["id_producto"].Value,
                f.Cells["Tolva"].Value,
                f.Cells["Producto"].Value
            );

            // Eliminar la fila seleccionada del grid de disponibles
            dtgTolvasOrigenDisp.Rows.Remove(f);

            /*
            if (letraReferencia == "E" || letraReferencia == "C")
            {
                lblCantidad.Text = "CANTIDAD (Kg.)";
            }
            else if(letraReferencia == "D")
            {
                lblCantidad.Text = "TIEMPO (min.)";
            }
            */

            // Caso especial: Tolva que empieza con "E"
            if (letraReferencia == "E")
            {
                // Limpiar el grid según su origen de datos
                if (dtgTolvasOrigenDisp.DataSource != null)
                {
                    if (dtgTolvasOrigenDisp.DataSource is BindingSource)
                    {
                        BindingSource bs = (BindingSource)dtgTolvasOrigenDisp.DataSource;
                        bs.Clear();
                    }
                    else if (dtgTolvasOrigenDisp.DataSource is DataTable)
                    {
                        DataTable dt = (DataTable)dtgTolvasOrigenDisp.DataSource;
                        dt.Rows.Clear();
                    }
                }
                else
                {
                    dtgTolvasOrigenDisp.Rows.Clear();
                }

                // Mensaje informativo
                MessageBox.Show(         
                    "Solo se permite seleccionar una Tolva Origen de tipo 'E'.\n" +
                    "Las Tolvas 'E' no pueden mezclarse.",
                    "Selección de Tolvas",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            else
            {
                // Quitar todas las filas que no empiecen con la misma letra
                for (int i = dtgTolvasOrigenDisp.Rows.Count - 1; i >= 0; i--)
                {
                    string valorTolva = dtgTolvasOrigenDisp.Rows[i].Cells["Tolva"].Value.ToString();
                    if (!valorTolva.StartsWith(letraReferencia, StringComparison.OrdinalIgnoreCase))
                    {
                        dtgTolvasOrigenDisp.Rows.RemoveAt(i);
                    }
                }
            }

            HuboCambios = true;
        }


        private void PasarUnaDestino()
        {
            try
            {
                if (this.dtgTolvasDestinoDisp.CurrentRow == null) return;

                var f = dtgTolvasDestinoDisp.CurrentRow;


                dtgTolvasDestinoSeleccionadas.Rows.Add(
                    f.Cells["Tolva"].Value,
                    f.Cells["Producto"].Value
                );

                dtgTolvasDestinoDisp.Rows.Remove(f);

                HuboCambios = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al asignar tolvas destino: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAsignarOrigen_Click(object sender, EventArgs e)
        {
            PasarUna();

            if (dtgTolvasOrigenSeleccionadas.RowCount > 1)
            {
                if (lblLoteItem.Visible == true)
                {
                    // Es una mezcla, el lote se puede hacer manual
                    btnCambiarLote.Visible = true;
                }
            }
        }

        private void txtSetPoint_TextChanged(object sender, EventArgs e)
        {
            HuboCambios = true;
        }

        private void btnClearTolvasOrigenSeleccionadas_Click(object sender, EventArgs e)
        {
            if (dtgTolvasOrigenSeleccionadas.Rows.Count > 0)
            {
                DialogResult resultado = MessageBox.Show(
                     "La configuración de Tolvas Origen será reiniciada. ¿Desea continuar?",
                     "Confirmación",
                     MessageBoxButtons.YesNo,
                     MessageBoxIcon.Question,
                     MessageBoxDefaultButton.Button1);

                switch (resultado)
                {
                    case DialogResult.Yes:
                        //Limpiar el dtgTolvasOrigenSeleccionadas
                        dtgTolvasOrigenSeleccionadas.Rows.Clear();
                        //Cargar nuevamente el dtgTolvasDestinoSeleccionadas
                        LlenaGridTolvasOrigenDisponibles();
                        //Si se resetea se usará el lote automatico
                        GeneraLoteItem();
                        lblLoteTexto.Text = "";
                        txtLoteNumero.Text = "";
                        lblLoteTexto.Visible = false;
                        txtLoteNumero.Visible = false;
                        lblLoteItem.Visible = true;
                        btnCambiarLote.Visible = false;
                        break;
                }

            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAsignarDestino_Click(object sender, EventArgs e)
        {
            if (dtgTolvasDestinoSeleccionadas.Rows.Count <= 0)
            {
                PasarUnaDestino();
            }
            else {
                MessageBox.Show("Solo puede seleccionar una Tolva Destino", "Transferencia", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnClearTolvaDestinoSeleccionada_Click(object sender, EventArgs e)
        {
            if (dtgTolvasDestinoSeleccionadas.Rows.Count > 0)
            {
                DialogResult resultado = MessageBox.Show(
                     "La configuración de Tolvas Destino será reiniciada. ¿Desea continuar?",
                     "Confirmación",
                     MessageBoxButtons.YesNo,
                     MessageBoxIcon.Question,
                     MessageBoxDefaultButton.Button1);

                switch (resultado)
                {
                    case DialogResult.Yes:
                        //Limpiar el dtgTolvasDestinoSeleccionadas
                        dtgTolvasDestinoSeleccionadas.Rows.Clear();
                        //Cargar nuevamente el dtgTolvasDestinoSeleccionadas
                        LlenaGridTolvasDestinoDisponibles();  
                        break;
                }
          
            }
        }

        private void txtSetPoint_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo números y teclas de control como Backspace
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Bloquea la tecla
            }
        }

        private void txtLoteNumero_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo números y teclas de control como Backspace
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Bloquea la tecla
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cbbItems.SelectedIndex <= 0)
            {
                MessageBox.Show("El Item es un dato requerido.", "Dato Requerido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!lblLoteItem.Visible)
            {
                if (this.txtLoteNumero.Text.Trim().Length == 0)
                {
                    MessageBox.Show("El lote es un dato requerido.", "Dato Requerido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            if (this.dtgTolvasOrigenSeleccionadas.RowCount <= 0)
            {
                MessageBox.Show("Debe seleccionar al menos una Tolva Origen.", "Dato Requerido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (this.dtgTolvasDestinoSeleccionadas.RowCount <= 0)
            {
                MessageBox.Show("Debe seleccionar la Tolva Destino.", "Dato Requerido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (this.txtSetPoint.Text.Trim().Length == 0)
            {
                MessageBox.Show("El SetPoint (Cantidad/Tiempo) es un dato requerido.", "Dato Requerido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (Convert.ToInt32(this.txtSetPoint.Text.Trim()) == 0)
            {
                MessageBox.Show("El SetPoint (Cantidad/Tiempo) debe ser mayor que 0.", "Dato Requerido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            //Al pasar todas la validaciones, debemos guardar la informacion en la tabla Tarea_Transferencia
            double lote = 0;
            
            if (lblLoteItem.Visible == true)
            {
                string texto = lblLoteItem.Text;
                string letras = "";
                string numeros = "";

                foreach (char c in texto)
                {
                    if (char.IsDigit(c))
                        numeros += c;
                    else
                        letras += c;
                }

                lote = Convert.ToDouble(numeros);
            }
            else
            {
                try
                {
                    lote = Convert.ToDouble(txtLoteNumero.Text);
                }
                catch (Exception)
                {
                    MessageBox.Show("El lote debe ser un número", "Dato Requerido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }

            int idItem = Convert.ToInt32(cbbItems.SelectedValue);
            string referencia = txtReferencia.Text.Trim();
            string item = cbbItems.Text;
            string tolvas_origen = "";

            foreach (DataGridViewRow row in dtgTolvasOrigenSeleccionadas.Rows)
            {
                if (row.IsNewRow) continue; // Evita la fila vacía al final
                tolvas_origen += row.Cells["tolva"].Value.ToString() + ",";
            }

            // Quitar la última coma si existe
            if (tolvas_origen.EndsWith(","))
            {
                tolvas_origen = tolvas_origen.Substring(0, tolvas_origen.Length - 1);
            }

            string tolvas_destino = dtgTolvasDestinoSeleccionadas.Rows[0].Cells["tolva2"].Value.ToString();
            int cantidad = 0;
            int tiempo = 0;

            if (lblCantidad.Text == "TIEMPO (min.)")
            {
                tiempo = Convert.ToInt32(txtSetPoint.Text);
                cantidad = 0;
            }
            else
            {
                cantidad = Convert.ToInt32(txtSetPoint.Text);
                tiempo = 0;
            }

            string acms = "";

            acms = lblACMsInfo.Text;
            string result = Elizondo.DAL.TransferenciasDAL.GuardarTareaTransferencia(lote,referencia,idItem,item,tolvas_origen,tolvas_destino,cantidad,tiempo,acms);

            if (result.Length == 0)
            {
                //MessageBox.Show("Microingrediente agregado con éxito.", "Agregar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //Es para refrescar el grid de frmABCProductos
                HuboCambios = false;
                ActualizaGridFormaPadre = true;
                this.Close();
            }
            else
            {
                MessageBox.Show("Error al agregar tarea de transferencia: " + result, "agregar Microingrediente", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gpbTolvasOrigen_Enter(object sender, EventArgs e)
        {

        }

        private void btnCambiarLote_Click(object sender, EventArgs e)
        {
            string texto = lblLoteItem.Text;
            string letras = "";
            string numeros = "";

            foreach (char c in texto)
            {
                if (char.IsDigit(c))
                    numeros += c;
                else
                    letras += c;
            }

            lblLoteTexto.Text = letras;
            txtLoteNumero.Text = numeros;
            lblLoteTexto.Visible = true;
            txtLoteNumero.Visible = true;
            lblLoteItem.Visible = false;

            btnCambiarLote.Visible = false;
        }
    }
}
