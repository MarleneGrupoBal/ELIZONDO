namespace Consola
{
    partial class frmABCMicroingredientes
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
            this.gpbFrecuencias = new System.Windows.Forms.GroupBox();
            this.dtgFrecuencias = new System.Windows.Forms.DataGridView();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.gpbInfoGeneral = new System.Windows.Forms.GroupBox();
            this.cbbMotores = new System.Windows.Forms.ComboBox();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.gpbFrecuencias.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgFrecuencias)).BeginInit();
            this.gpbInfoGeneral.SuspendLayout();
            this.SuspendLayout();
            // 
            // gpbFrecuencias
            // 
            this.gpbFrecuencias.BackColor = System.Drawing.Color.Transparent;
            this.gpbFrecuencias.Controls.Add(this.dtgFrecuencias);
            this.gpbFrecuencias.Controls.Add(this.btnEliminar);
            this.gpbFrecuencias.Controls.Add(this.btnAgregar);
            this.gpbFrecuencias.Controls.Add(this.btnModificar);
            this.gpbFrecuencias.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpbFrecuencias.Location = new System.Drawing.Point(45, 238);
            this.gpbFrecuencias.Name = "gpbFrecuencias";
            this.gpbFrecuencias.Size = new System.Drawing.Size(531, 450);
            this.gpbFrecuencias.TabIndex = 25;
            this.gpbFrecuencias.TabStop = false;
            this.gpbFrecuencias.Text = "FRECUENCIAS";
            // 
            // dtgFrecuencias
            // 
            this.dtgFrecuencias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgFrecuencias.Location = new System.Drawing.Point(21, 41);
            this.dtgFrecuencias.Name = "dtgFrecuencias";
            this.dtgFrecuencias.RowTemplate.Height = 28;
            this.dtgFrecuencias.Size = new System.Drawing.Size(487, 333);
            this.dtgFrecuencias.TabIndex = 0;
            // 
            // btnEliminar
            // 
            this.btnEliminar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEliminar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminar.ImageIndex = 3;
            this.btnEliminar.Location = new System.Drawing.Point(350, 387);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(157, 44);
            this.btnEliminar.TabIndex = 18;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnAgregar
            // 
            this.btnAgregar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAgregar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregar.ImageIndex = 5;
            this.btnAgregar.Location = new System.Drawing.Point(18, 388);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(157, 43);
            this.btnAgregar.TabIndex = 19;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnModificar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModificar.ImageIndex = 4;
            this.btnModificar.Location = new System.Drawing.Point(185, 388);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(157, 43);
            this.btnModificar.TabIndex = 17;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // gpbInfoGeneral
            // 
            this.gpbInfoGeneral.BackColor = System.Drawing.Color.Transparent;
            this.gpbInfoGeneral.Controls.Add(this.cbbMotores);
            this.gpbInfoGeneral.Controls.Add(this.lblCodigo);
            this.gpbInfoGeneral.Controls.Add(this.lblNombre);
            this.gpbInfoGeneral.Controls.Add(this.lblDescripcion);
            this.gpbInfoGeneral.Controls.Add(this.txtNombre);
            this.gpbInfoGeneral.Controls.Add(this.txtDescripcion);
            this.gpbInfoGeneral.Controls.Add(this.btnGuardar);
            this.gpbInfoGeneral.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpbInfoGeneral.Location = new System.Drawing.Point(45, 26);
            this.gpbInfoGeneral.Name = "gpbInfoGeneral";
            this.gpbInfoGeneral.Size = new System.Drawing.Size(531, 187);
            this.gpbInfoGeneral.TabIndex = 26;
            this.gpbInfoGeneral.TabStop = false;
            this.gpbInfoGeneral.Text = "INFORMACIÓN GENERAL";
            // 
            // cbbMotores
            // 
            this.cbbMotores.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbMotores.FormattingEnabled = true;
            this.cbbMotores.Location = new System.Drawing.Point(149, 133);
            this.cbbMotores.Name = "cbbMotores";
            this.cbbMotores.Size = new System.Drawing.Size(190, 33);
            this.cbbMotores.TabIndex = 18;
            this.cbbMotores.SelectedIndexChanged += new System.EventHandler(this.cbbMotores_SelectedIndexChanged);
            // 
            // lblCodigo
            // 
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.BackColor = System.Drawing.Color.Transparent;
            this.lblCodigo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodigo.Location = new System.Drawing.Point(61, 133);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Size = new System.Drawing.Size(81, 25);
            this.lblCodigo.TabIndex = 17;
            this.lblCodigo.Text = "Código:";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.BackColor = System.Drawing.Color.Transparent;
            this.lblNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.Location = new System.Drawing.Point(55, 45);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(87, 25);
            this.lblNombre.TabIndex = 8;
            this.lblNombre.Text = "Nombre:";
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.BackColor = System.Drawing.Color.Transparent;
            this.lblDescripcion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescripcion.Location = new System.Drawing.Point(22, 86);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(120, 25);
            this.lblDescripcion.TabIndex = 9;
            this.lblDescripcion.Text = "Descripcion:";
            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNombre.Location = new System.Drawing.Point(148, 44);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(326, 30);
            this.txtNombre.TabIndex = 10;
            this.txtNombre.TextChanged += new System.EventHandler(this.txtNombre_TextChanged);
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescripcion.Location = new System.Drawing.Point(148, 86);
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(326, 30);
            this.txtDescripcion.TabIndex = 11;
            this.txtDescripcion.TextChanged += new System.EventHandler(this.txtDescripcion_TextChanged);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.Location = new System.Drawing.Point(355, 133);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(119, 36);
            this.btnGuardar.TabIndex = 16;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // frmABCMicroingredientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(620, 707);
            this.Controls.Add(this.gpbInfoGeneral);
            this.Controls.Add(this.gpbFrecuencias);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmABCMicroingredientes";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Microingrediente";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmABCMicroingredientes_FormClosing);
            this.Load += new System.EventHandler(this.frmABCMicroingredientes_Load);
            this.gpbFrecuencias.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgFrecuencias)).EndInit();
            this.gpbInfoGeneral.ResumeLayout(false);
            this.gpbInfoGeneral.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gpbFrecuencias;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.GroupBox gpbInfoGeneral;
        private System.Windows.Forms.ComboBox cbbMotores;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Button btnGuardar;
        public System.Windows.Forms.DataGridView dtgFrecuencias;

    }
}