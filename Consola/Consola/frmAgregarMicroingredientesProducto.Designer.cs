namespace Consola
{
    partial class frmAgregarMicroingredientesProducto
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnCancelar = new System.Windows.Forms.Button();
            this.txtMicroingrediente = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.comUnidades = new System.Windows.Forms.ComboBox();
            this.lblUnidad = new System.Windows.Forms.Label();
            this.txtDosis = new System.Windows.Forms.TextBox();
            this.lblDosis = new System.Windows.Forms.Label();
            this.comMicroingredientes = new System.Windows.Forms.ComboBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnCancelar
            // 
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.Location = new System.Drawing.Point(284, 107);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(119, 33);
            this.btnCancelar.TabIndex = 18;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // txtMicroingrediente
            // 
            this.txtMicroingrediente.Location = new System.Drawing.Point(93, 21);
            this.txtMicroingrediente.Name = "txtMicroingrediente";
            this.txtMicroingrediente.ReadOnly = true;
            this.txtMicroingrediente.Size = new System.Drawing.Size(435, 26);
            this.txtMicroingrediente.TabIndex = 19;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.Location = new System.Drawing.Point(149, 107);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(119, 33);
            this.btnGuardar.TabIndex = 17;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // comUnidades
            // 
            this.comUnidades.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comUnidades.FormattingEnabled = true;
            this.comUnidades.Location = new System.Drawing.Point(350, 56);
            this.comUnidades.Name = "comUnidades";
            this.comUnidades.Size = new System.Drawing.Size(175, 28);
            this.comUnidades.TabIndex = 5;
            this.comUnidades.SelectedIndexChanged += new System.EventHandler(this.comUnidades_SelectedIndexChanged);
            // 
            // lblUnidad
            // 
            this.lblUnidad.AutoSize = true;
            this.lblUnidad.BackColor = System.Drawing.Color.Transparent;
            this.lblUnidad.Location = new System.Drawing.Point(282, 59);
            this.lblUnidad.Name = "lblUnidad";
            this.lblUnidad.Size = new System.Drawing.Size(64, 20);
            this.lblUnidad.TabIndex = 4;
            this.lblUnidad.Text = "Unidad:";
            // 
            // txtDosis
            // 
            this.txtDosis.Location = new System.Drawing.Point(92, 58);
            this.txtDosis.Name = "txtDosis";
            this.txtDosis.Size = new System.Drawing.Size(106, 26);
            this.txtDosis.TabIndex = 3;
            this.txtDosis.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtDosis.TextChanged += new System.EventHandler(this.txtDosis_TextChanged);
            this.txtDosis.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDosis_KeyPress);
            // 
            // lblDosis
            // 
            this.lblDosis.AutoSize = true;
            this.lblDosis.BackColor = System.Drawing.Color.Transparent;
            this.lblDosis.Location = new System.Drawing.Point(33, 60);
            this.lblDosis.Name = "lblDosis";
            this.lblDosis.Size = new System.Drawing.Size(53, 20);
            this.lblDosis.TabIndex = 2;
            this.lblDosis.Text = "Dosis:";
            // 
            // comMicroingredientes
            // 
            this.comMicroingredientes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comMicroingredientes.FormattingEnabled = true;
            this.comMicroingredientes.Location = new System.Drawing.Point(92, 20);
            this.comMicroingredientes.Name = "comMicroingredientes";
            this.comMicroingredientes.Size = new System.Drawing.Size(436, 28);
            this.comMicroingredientes.TabIndex = 1;
            this.comMicroingredientes.SelectedIndexChanged += new System.EventHandler(this.comMicroingredientes_SelectedIndexChanged);
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.BackColor = System.Drawing.Color.Transparent;
            this.lblNombre.Location = new System.Drawing.Point(17, 23);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(69, 20);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre:";
            // 
            // frmAgregarMicroingredientesProducto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(553, 152);
            this.Controls.Add(this.txtMicroingrediente);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.comUnidades);
            this.Controls.Add(this.lblUnidad);
            this.Controls.Add(this.txtDosis);
            this.Controls.Add(this.lblDosis);
            this.Controls.Add(this.comMicroingredientes);
            this.Controls.Add(this.lblNombre);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAgregarMicroingredientesProducto";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Agregar Microingredientes";
            this.TopMost = true;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmAgregarMicroingredientesProducto_FormClosing);
            this.Load += new System.EventHandler(this.frmAgregarMicroingredientesProducto_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.ComboBox comMicroingredientes;
        private System.Windows.Forms.Label lblDosis;
        private System.Windows.Forms.TextBox txtDosis;
        private System.Windows.Forms.Label lblUnidad;
        private System.Windows.Forms.ComboBox comUnidades;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.TextBox txtMicroingrediente;
    }
}