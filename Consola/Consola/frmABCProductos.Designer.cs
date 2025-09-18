namespace Consola
{
    partial class frmABCProductos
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
            this.gpbDesviadores = new System.Windows.Forms.GroupBox();
            this.btnCambiarHarina = new System.Windows.Forms.Button();
            this.dtvDesviadores = new System.Windows.Forms.DataGridView();
            this.btnAgregarD = new System.Windows.Forms.Button();
            this.btnEliminarD = new System.Windows.Forms.Button();
            this.gpbMicroingredientes = new System.Windows.Forms.GroupBox();
            this.dtvMicroingredientes = new System.Windows.Forms.DataGridView();
            this.btnEliminarMI = new System.Windows.Forms.Button();
            this.btnAgregarMI = new System.Windows.Forms.Button();
            this.btnModificarMI = new System.Windows.Forms.Button();
            this.gpbInfoGeneral = new System.Windows.Forms.GroupBox();
            this.lblNombreProducto = new System.Windows.Forms.Label();
            this.lblDescripcionProducto = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.btnGuardarProducto = new System.Windows.Forms.Button();
            this.gpbDesviadores.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtvDesviadores)).BeginInit();
            this.gpbMicroingredientes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtvMicroingredientes)).BeginInit();
            this.gpbInfoGeneral.SuspendLayout();
            this.SuspendLayout();
            // 
            // gpbDesviadores
            // 
            this.gpbDesviadores.BackColor = System.Drawing.Color.Transparent;
            this.gpbDesviadores.Controls.Add(this.btnCambiarHarina);
            this.gpbDesviadores.Controls.Add(this.dtvDesviadores);
            this.gpbDesviadores.Controls.Add(this.btnAgregarD);
            this.gpbDesviadores.Controls.Add(this.btnEliminarD);
            this.gpbDesviadores.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpbDesviadores.Location = new System.Drawing.Point(843, 141);
            this.gpbDesviadores.Name = "gpbDesviadores";
            this.gpbDesviadores.Size = new System.Drawing.Size(418, 538);
            this.gpbDesviadores.TabIndex = 25;
            this.gpbDesviadores.TabStop = false;
            this.gpbDesviadores.Text = "HARINA SECUNDARIA";
            // 
            // btnCambiarHarina
            // 
            this.btnCambiarHarina.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCambiarHarina.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCambiarHarina.ImageIndex = 5;
            this.btnCambiarHarina.Location = new System.Drawing.Point(150, 475);
            this.btnCambiarHarina.Name = "btnCambiarHarina";
            this.btnCambiarHarina.Size = new System.Drawing.Size(118, 43);
            this.btnCambiarHarina.TabIndex = 23;
            this.btnCambiarHarina.Text = "Cambiar";
            this.btnCambiarHarina.UseVisualStyleBackColor = true;
            this.btnCambiarHarina.Click += new System.EventHandler(this.btnCambiarHarina_Click);
            // 
            // dtvDesviadores
            // 
            this.dtvDesviadores.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.dtvDesviadores.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtvDesviadores.Location = new System.Drawing.Point(26, 47);
            this.dtvDesviadores.Name = "dtvDesviadores";
            this.dtvDesviadores.RowTemplate.Height = 28;
            this.dtvDesviadores.Size = new System.Drawing.Size(366, 409);
            this.dtvDesviadores.TabIndex = 1;
            // 
            // btnAgregarD
            // 
            this.btnAgregarD.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAgregarD.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarD.ImageIndex = 5;
            this.btnAgregarD.Location = new System.Drawing.Point(26, 474);
            this.btnAgregarD.Name = "btnAgregarD";
            this.btnAgregarD.Size = new System.Drawing.Size(118, 43);
            this.btnAgregarD.TabIndex = 22;
            this.btnAgregarD.Text = "Agregar";
            this.btnAgregarD.UseVisualStyleBackColor = true;
            this.btnAgregarD.Click += new System.EventHandler(this.btnAgregarD_Click);
            // 
            // btnEliminarD
            // 
            this.btnEliminarD.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEliminarD.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminarD.ImageIndex = 3;
            this.btnEliminarD.Location = new System.Drawing.Point(274, 474);
            this.btnEliminarD.Name = "btnEliminarD";
            this.btnEliminarD.Size = new System.Drawing.Size(118, 44);
            this.btnEliminarD.TabIndex = 21;
            this.btnEliminarD.Text = "Eliminar";
            this.btnEliminarD.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnEliminarD.UseVisualStyleBackColor = true;
            this.btnEliminarD.Click += new System.EventHandler(this.btnEliminarD_Click);
            // 
            // gpbMicroingredientes
            // 
            this.gpbMicroingredientes.BackColor = System.Drawing.Color.Transparent;
            this.gpbMicroingredientes.Controls.Add(this.dtvMicroingredientes);
            this.gpbMicroingredientes.Controls.Add(this.btnEliminarMI);
            this.gpbMicroingredientes.Controls.Add(this.btnAgregarMI);
            this.gpbMicroingredientes.Controls.Add(this.btnModificarMI);
            this.gpbMicroingredientes.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpbMicroingredientes.Location = new System.Drawing.Point(18, 141);
            this.gpbMicroingredientes.Name = "gpbMicroingredientes";
            this.gpbMicroingredientes.Size = new System.Drawing.Size(807, 538);
            this.gpbMicroingredientes.TabIndex = 24;
            this.gpbMicroingredientes.TabStop = false;
            this.gpbMicroingredientes.Text = "MICROINGREDIENTES";
            // 
            // dtvMicroingredientes
            // 
            this.dtvMicroingredientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtvMicroingredientes.Location = new System.Drawing.Point(21, 47);
            this.dtvMicroingredientes.Name = "dtvMicroingredientes";
            this.dtvMicroingredientes.RowTemplate.Height = 28;
            this.dtvMicroingredientes.Size = new System.Drawing.Size(755, 409);
            this.dtvMicroingredientes.TabIndex = 0;
            this.dtvMicroingredientes.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtvMicroingredientes_CellDoubleClick);
            // 
            // btnEliminarMI
            // 
            this.btnEliminarMI.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEliminarMI.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminarMI.ImageIndex = 3;
            this.btnEliminarMI.Location = new System.Drawing.Point(621, 475);
            this.btnEliminarMI.Name = "btnEliminarMI";
            this.btnEliminarMI.Size = new System.Drawing.Size(157, 44);
            this.btnEliminarMI.TabIndex = 18;
            this.btnEliminarMI.Text = "Eliminar";
            this.btnEliminarMI.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnEliminarMI.UseVisualStyleBackColor = true;
            this.btnEliminarMI.Click += new System.EventHandler(this.btnEliminarMI_Click);
            // 
            // btnAgregarMI
            // 
            this.btnAgregarMI.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAgregarMI.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarMI.ImageIndex = 5;
            this.btnAgregarMI.Location = new System.Drawing.Point(294, 476);
            this.btnAgregarMI.Name = "btnAgregarMI";
            this.btnAgregarMI.Size = new System.Drawing.Size(157, 43);
            this.btnAgregarMI.TabIndex = 19;
            this.btnAgregarMI.Text = "Agregar";
            this.btnAgregarMI.UseVisualStyleBackColor = true;
            this.btnAgregarMI.Click += new System.EventHandler(this.btnAgregarMI_Click);
            // 
            // btnModificarMI
            // 
            this.btnModificarMI.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnModificarMI.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModificarMI.ImageIndex = 4;
            this.btnModificarMI.Location = new System.Drawing.Point(458, 476);
            this.btnModificarMI.Name = "btnModificarMI";
            this.btnModificarMI.Size = new System.Drawing.Size(157, 43);
            this.btnModificarMI.TabIndex = 17;
            this.btnModificarMI.Text = "Modificar";
            this.btnModificarMI.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnModificarMI.UseVisualStyleBackColor = true;
            this.btnModificarMI.Click += new System.EventHandler(this.btnModificarMI_Click);
            // 
            // gpbInfoGeneral
            // 
            this.gpbInfoGeneral.BackColor = System.Drawing.Color.Transparent;
            this.gpbInfoGeneral.Controls.Add(this.lblNombreProducto);
            this.gpbInfoGeneral.Controls.Add(this.lblDescripcionProducto);
            this.gpbInfoGeneral.Controls.Add(this.txtNombre);
            this.gpbInfoGeneral.Controls.Add(this.txtDescripcion);
            this.gpbInfoGeneral.Controls.Add(this.btnGuardarProducto);
            this.gpbInfoGeneral.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpbInfoGeneral.Location = new System.Drawing.Point(18, 22);
            this.gpbInfoGeneral.Name = "gpbInfoGeneral";
            this.gpbInfoGeneral.Size = new System.Drawing.Size(1243, 100);
            this.gpbInfoGeneral.TabIndex = 23;
            this.gpbInfoGeneral.TabStop = false;
            this.gpbInfoGeneral.Text = "INFORMACIÓN GENERAL";
            // 
            // lblNombreProducto
            // 
            this.lblNombreProducto.AutoSize = true;
            this.lblNombreProducto.BackColor = System.Drawing.Color.Transparent;
            this.lblNombreProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreProducto.Location = new System.Drawing.Point(55, 45);
            this.lblNombreProducto.Name = "lblNombreProducto";
            this.lblNombreProducto.Size = new System.Drawing.Size(87, 25);
            this.lblNombreProducto.TabIndex = 8;
            this.lblNombreProducto.Text = "Nombre:";
            // 
            // lblDescripcionProducto
            // 
            this.lblDescripcionProducto.AutoSize = true;
            this.lblDescripcionProducto.BackColor = System.Drawing.Color.Transparent;
            this.lblDescripcionProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescripcionProducto.Location = new System.Drawing.Point(374, 49);
            this.lblDescripcionProducto.Name = "lblDescripcionProducto";
            this.lblDescripcionProducto.Size = new System.Drawing.Size(120, 25);
            this.lblDescripcionProducto.TabIndex = 9;
            this.lblDescripcionProducto.Text = "Descripción:";
            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNombre.Location = new System.Drawing.Point(148, 44);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(202, 30);
            this.txtNombre.TabIndex = 10;
            this.txtNombre.TextChanged += new System.EventHandler(this.txtNombre_TextChanged);
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescripcion.Location = new System.Drawing.Point(500, 44);
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(583, 30);
            this.txtDescripcion.TabIndex = 11;
            this.txtDescripcion.TextChanged += new System.EventHandler(this.txtDescripcion_TextChanged);
            // 
            // btnGuardarProducto
            // 
            this.btnGuardarProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardarProducto.Location = new System.Drawing.Point(1098, 41);
            this.btnGuardarProducto.Name = "btnGuardarProducto";
            this.btnGuardarProducto.Size = new System.Drawing.Size(119, 36);
            this.btnGuardarProducto.TabIndex = 16;
            this.btnGuardarProducto.Text = "Guardar";
            this.btnGuardarProducto.UseVisualStyleBackColor = true;
            this.btnGuardarProducto.Click += new System.EventHandler(this.btnGuardarProducto_Click);
            // 
            // frmABCProductos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1286, 694);
            this.Controls.Add(this.gpbDesviadores);
            this.Controls.Add(this.gpbMicroingredientes);
            this.Controls.Add(this.gpbInfoGeneral);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmABCProductos";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Productos";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmABCProductos_FormClosing);
            this.Load += new System.EventHandler(this.frmABCProductos_Load);
            this.gpbDesviadores.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtvDesviadores)).EndInit();
            this.gpbMicroingredientes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtvMicroingredientes)).EndInit();
            this.gpbInfoGeneral.ResumeLayout(false);
            this.gpbInfoGeneral.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dtvMicroingredientes;
        private System.Windows.Forms.Label lblNombreProducto;
        private System.Windows.Forms.Label lblDescripcionProducto;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Button btnGuardarProducto;
        private System.Windows.Forms.Button btnModificarMI;
        private System.Windows.Forms.Button btnEliminarMI;
        private System.Windows.Forms.Button btnAgregarMI;
        private System.Windows.Forms.Button btnEliminarD;
        private System.Windows.Forms.Button btnAgregarD;
        private System.Windows.Forms.GroupBox gpbInfoGeneral;
        private System.Windows.Forms.GroupBox gpbMicroingredientes;
        public System.Windows.Forms.DataGridView dtvDesviadores;
        public System.Windows.Forms.GroupBox gpbDesviadores;
        private System.Windows.Forms.Button btnCambiarHarina;
    }
}