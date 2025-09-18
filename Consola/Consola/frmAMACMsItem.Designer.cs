namespace Consola
{
    partial class frmAMACMsItem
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
            this.txtACM = new System.Windows.Forms.TextBox();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.cbbUnidades = new System.Windows.Forms.ComboBox();
            this.lblUnidad = new System.Windows.Forms.Label();
            this.txtDosis = new System.Windows.Forms.TextBox();
            this.lblDosis = new System.Windows.Forms.Label();
            this.cbbACMs = new System.Windows.Forms.ComboBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtACM
            // 
            this.txtACM.Location = new System.Drawing.Point(137, 23);
            this.txtACM.Name = "txtACM";
            this.txtACM.ReadOnly = true;
            this.txtACM.Size = new System.Drawing.Size(384, 26);
            this.txtACM.TabIndex = 37;
            // 
            // btnCancelar
            // 
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.Location = new System.Drawing.Point(286, 117);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(119, 33);
            this.btnCancelar.TabIndex = 36;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.Location = new System.Drawing.Point(147, 117);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(119, 33);
            this.btnGuardar.TabIndex = 35;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // cbbUnidades
            // 
            this.cbbUnidades.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbUnidades.FormattingEnabled = true;
            this.cbbUnidades.Location = new System.Drawing.Point(346, 58);
            this.cbbUnidades.Name = "cbbUnidades";
            this.cbbUnidades.Size = new System.Drawing.Size(175, 28);
            this.cbbUnidades.TabIndex = 34;
            this.cbbUnidades.SelectedIndexChanged += new System.EventHandler(this.cbbUnidades_SelectedIndexChanged);
            // 
            // lblUnidad
            // 
            this.lblUnidad.AutoSize = true;
            this.lblUnidad.BackColor = System.Drawing.Color.Transparent;
            this.lblUnidad.Location = new System.Drawing.Point(278, 61);
            this.lblUnidad.Name = "lblUnidad";
            this.lblUnidad.Size = new System.Drawing.Size(64, 20);
            this.lblUnidad.TabIndex = 33;
            this.lblUnidad.Text = "Unidad:";
            // 
            // txtDosis
            // 
            this.txtDosis.Location = new System.Drawing.Point(137, 58);
            this.txtDosis.Name = "txtDosis";
            this.txtDosis.Size = new System.Drawing.Size(106, 26);
            this.txtDosis.TabIndex = 32;
            this.txtDosis.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtDosis.TextChanged += new System.EventHandler(this.txtDosis_TextChanged);
            this.txtDosis.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDosis_KeyPress);
            // 
            // lblDosis
            // 
            this.lblDosis.AutoSize = true;
            this.lblDosis.BackColor = System.Drawing.Color.Transparent;
            this.lblDosis.Location = new System.Drawing.Point(29, 62);
            this.lblDosis.Name = "lblDosis";
            this.lblDosis.Size = new System.Drawing.Size(102, 20);
            this.lblDosis.TabIndex = 31;
            this.lblDosis.Text = "Dosis diluida:";
            // 
            // cbbACMs
            // 
            this.cbbACMs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbACMs.FormattingEnabled = true;
            this.cbbACMs.Location = new System.Drawing.Point(137, 22);
            this.cbbACMs.Name = "cbbACMs";
            this.cbbACMs.Size = new System.Drawing.Size(387, 28);
            this.cbbACMs.TabIndex = 30;
            this.cbbACMs.SelectedIndexChanged += new System.EventHandler(this.cbbACMs_SelectedIndexChanged);
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.BackColor = System.Drawing.Color.Transparent;
            this.lblNombre.Location = new System.Drawing.Point(62, 26);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(69, 20);
            this.lblNombre.TabIndex = 29;
            this.lblNombre.Text = "Nombre:";
            // 
            // frmAMACMsItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(554, 162);
            this.Controls.Add(this.txtACM);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.cbbUnidades);
            this.Controls.Add(this.lblUnidad);
            this.Controls.Add(this.txtDosis);
            this.Controls.Add(this.lblDosis);
            this.Controls.Add(this.cbbACMs);
            this.Controls.Add(this.lblNombre);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAMACMsItem";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmAMACMsItem_FormClosing);
            this.Load += new System.EventHandler(this.frmAMACMsItem_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtACM;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.ComboBox cbbUnidades;
        private System.Windows.Forms.Label lblUnidad;
        private System.Windows.Forms.TextBox txtDosis;
        private System.Windows.Forms.Label lblDosis;
        private System.Windows.Forms.ComboBox cbbACMs;
        private System.Windows.Forms.Label lblNombre;
    }
}