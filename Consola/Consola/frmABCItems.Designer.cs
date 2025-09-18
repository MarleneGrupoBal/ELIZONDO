namespace Consola
{
    partial class frmABCItems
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
            this.gpbACMs = new System.Windows.Forms.GroupBox();
            this.btnModificarACM = new System.Windows.Forms.Button();
            this.dtgACMs = new System.Windows.Forms.DataGridView();
            this.btnAgregarACM = new System.Windows.Forms.Button();
            this.btnEliminarACM = new System.Windows.Forms.Button();
            this.gpbProductos = new System.Windows.Forms.GroupBox();
            this.lblTotalInfo = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.dtgProductos = new System.Windows.Forms.DataGridView();
            this.btnEliminarProducto = new System.Windows.Forms.Button();
            this.btnAgregarProducto = new System.Windows.Forms.Button();
            this.btnModificarProducto = new System.Windows.Forms.Button();
            this.gpbInfoGeneral = new System.Windows.Forms.GroupBox();
            this.lblNombreProducto = new System.Windows.Forms.Label();
            this.lblDescripcionProducto = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.btnGuardarItem = new System.Windows.Forms.Button();
            this.gpbACMs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgACMs)).BeginInit();
            this.gpbProductos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgProductos)).BeginInit();
            this.gpbInfoGeneral.SuspendLayout();
            this.SuspendLayout();
            // 
            // gpbACMs
            // 
            this.gpbACMs.BackColor = System.Drawing.Color.Transparent;
            this.gpbACMs.Controls.Add(this.btnModificarACM);
            this.gpbACMs.Controls.Add(this.dtgACMs);
            this.gpbACMs.Controls.Add(this.btnAgregarACM);
            this.gpbACMs.Controls.Add(this.btnEliminarACM);
            this.gpbACMs.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpbACMs.Location = new System.Drawing.Point(632, 249);
            this.gpbACMs.Name = "gpbACMs";
            this.gpbACMs.Size = new System.Drawing.Size(512, 538);
            this.gpbACMs.TabIndex = 28;
            this.gpbACMs.TabStop = false;
            this.gpbACMs.Text = "ACMs";
            this.gpbACMs.Visible = false;
            // 
            // btnModificarACM
            // 
            this.btnModificarACM.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnModificarACM.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModificarACM.ImageIndex = 5;
            this.btnModificarACM.Location = new System.Drawing.Point(178, 475);
            this.btnModificarACM.Name = "btnModificarACM";
            this.btnModificarACM.Size = new System.Drawing.Size(154, 43);
            this.btnModificarACM.TabIndex = 23;
            this.btnModificarACM.Text = "Modificar";
            this.btnModificarACM.UseVisualStyleBackColor = true;
            this.btnModificarACM.Click += new System.EventHandler(this.btnModificarACM_Click);
            // 
            // dtgACMs
            // 
            this.dtgACMs.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.dtgACMs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgACMs.Location = new System.Drawing.Point(26, 47);
            this.dtgACMs.Name = "dtgACMs";
            this.dtgACMs.RowTemplate.Height = 28;
            this.dtgACMs.Size = new System.Drawing.Size(460, 409);
            this.dtgACMs.TabIndex = 1;
            this.dtgACMs.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgACMs_CellDoubleClick);
            // 
            // btnAgregarACM
            // 
            this.btnAgregarACM.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAgregarACM.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarACM.ImageIndex = 5;
            this.btnAgregarACM.Location = new System.Drawing.Point(26, 476);
            this.btnAgregarACM.Name = "btnAgregarACM";
            this.btnAgregarACM.Size = new System.Drawing.Size(146, 43);
            this.btnAgregarACM.TabIndex = 22;
            this.btnAgregarACM.Text = "Agregar";
            this.btnAgregarACM.UseVisualStyleBackColor = true;
            this.btnAgregarACM.Click += new System.EventHandler(this.btnAgregarACM_Click);
            // 
            // btnEliminarACM
            // 
            this.btnEliminarACM.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEliminarACM.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminarACM.ImageIndex = 3;
            this.btnEliminarACM.Location = new System.Drawing.Point(338, 474);
            this.btnEliminarACM.Name = "btnEliminarACM";
            this.btnEliminarACM.Size = new System.Drawing.Size(148, 44);
            this.btnEliminarACM.TabIndex = 21;
            this.btnEliminarACM.Text = "Eliminar";
            this.btnEliminarACM.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnEliminarACM.UseVisualStyleBackColor = true;
            this.btnEliminarACM.Click += new System.EventHandler(this.btnEliminarACM_Click);
            // 
            // gpbProductos
            // 
            this.gpbProductos.BackColor = System.Drawing.Color.Transparent;
            this.gpbProductos.Controls.Add(this.lblTotalInfo);
            this.gpbProductos.Controls.Add(this.lblTotal);
            this.gpbProductos.Controls.Add(this.dtgProductos);
            this.gpbProductos.Controls.Add(this.btnEliminarProducto);
            this.gpbProductos.Controls.Add(this.btnAgregarProducto);
            this.gpbProductos.Controls.Add(this.btnModificarProducto);
            this.gpbProductos.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpbProductos.Location = new System.Drawing.Point(21, 234);
            this.gpbProductos.Name = "gpbProductos";
            this.gpbProductos.Size = new System.Drawing.Size(524, 438);
            this.gpbProductos.TabIndex = 27;
            this.gpbProductos.TabStop = false;
            this.gpbProductos.Text = "PRODUCTOS";
            // 
            // lblTotalInfo
            // 
            this.lblTotalInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalInfo.Location = new System.Drawing.Point(397, 27);
            this.lblTotalInfo.Name = "lblTotalInfo";
            this.lblTotalInfo.Size = new System.Drawing.Size(83, 25);
            this.lblTotalInfo.TabIndex = 21;
            this.lblTotalInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(325, 26);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(80, 29);
            this.lblTotal.TabIndex = 20;
            this.lblTotal.Text = "Total:";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtgProductos
            // 
            this.dtgProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgProductos.Location = new System.Drawing.Point(28, 62);
            this.dtgProductos.Name = "dtgProductos";
            this.dtgProductos.RowTemplate.Height = 28;
            this.dtgProductos.Size = new System.Drawing.Size(472, 299);
            this.dtgProductos.TabIndex = 0;
            this.dtgProductos.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgProductos_CellDoubleClick);
            // 
            // btnEliminarProducto
            // 
            this.btnEliminarProducto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEliminarProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminarProducto.ImageIndex = 3;
            this.btnEliminarProducto.Location = new System.Drawing.Point(343, 376);
            this.btnEliminarProducto.Name = "btnEliminarProducto";
            this.btnEliminarProducto.Size = new System.Drawing.Size(157, 44);
            this.btnEliminarProducto.TabIndex = 18;
            this.btnEliminarProducto.Text = "Eliminar";
            this.btnEliminarProducto.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnEliminarProducto.UseVisualStyleBackColor = true;
            this.btnEliminarProducto.Click += new System.EventHandler(this.btnEliminarProducto_Click);
            // 
            // btnAgregarProducto
            // 
            this.btnAgregarProducto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAgregarProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarProducto.ImageIndex = 5;
            this.btnAgregarProducto.Location = new System.Drawing.Point(26, 376);
            this.btnAgregarProducto.Name = "btnAgregarProducto";
            this.btnAgregarProducto.Size = new System.Drawing.Size(157, 43);
            this.btnAgregarProducto.TabIndex = 19;
            this.btnAgregarProducto.Text = "Agregar";
            this.btnAgregarProducto.UseVisualStyleBackColor = true;
            this.btnAgregarProducto.Click += new System.EventHandler(this.btnAgregarProducto_Click);
            // 
            // btnModificarProducto
            // 
            this.btnModificarProducto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnModificarProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModificarProducto.ImageIndex = 4;
            this.btnModificarProducto.Location = new System.Drawing.Point(190, 376);
            this.btnModificarProducto.Name = "btnModificarProducto";
            this.btnModificarProducto.Size = new System.Drawing.Size(146, 43);
            this.btnModificarProducto.TabIndex = 17;
            this.btnModificarProducto.Text = "Modificar";
            this.btnModificarProducto.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnModificarProducto.UseVisualStyleBackColor = true;
            this.btnModificarProducto.Click += new System.EventHandler(this.btnModificarProducto_Click);
            // 
            // gpbInfoGeneral
            // 
            this.gpbInfoGeneral.BackColor = System.Drawing.Color.Transparent;
            this.gpbInfoGeneral.Controls.Add(this.lblNombreProducto);
            this.gpbInfoGeneral.Controls.Add(this.lblDescripcionProducto);
            this.gpbInfoGeneral.Controls.Add(this.txtNombre);
            this.gpbInfoGeneral.Controls.Add(this.txtDescripcion);
            this.gpbInfoGeneral.Controls.Add(this.btnGuardarItem);
            this.gpbInfoGeneral.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpbInfoGeneral.Location = new System.Drawing.Point(21, 23);
            this.gpbInfoGeneral.Name = "gpbInfoGeneral";
            this.gpbInfoGeneral.Size = new System.Drawing.Size(524, 193);
            this.gpbInfoGeneral.TabIndex = 26;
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
            this.lblDescripcionProducto.Location = new System.Drawing.Point(21, 93);
            this.lblDescripcionProducto.Name = "lblDescripcionProducto";
            this.lblDescripcionProducto.Size = new System.Drawing.Size(120, 25);
            this.lblDescripcionProducto.TabIndex = 9;
            this.lblDescripcionProducto.Text = "Descripción:";
            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNombre.Location = new System.Drawing.Point(148, 44);
            this.txtNombre.MaxLength = 50;
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(202, 30);
            this.txtNombre.TabIndex = 10;
            this.txtNombre.TextChanged += new System.EventHandler(this.txtNombre_TextChanged);
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescripcion.Location = new System.Drawing.Point(148, 93);
            this.txtDescripcion.MaxLength = 100;
            this.txtDescripcion.Multiline = true;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(352, 82);
            this.txtDescripcion.TabIndex = 11;
            this.txtDescripcion.TextChanged += new System.EventHandler(this.txtDescripcion_TextChanged);
            // 
            // btnGuardarItem
            // 
            this.btnGuardarItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardarItem.Location = new System.Drawing.Point(369, 41);
            this.btnGuardarItem.Name = "btnGuardarItem";
            this.btnGuardarItem.Size = new System.Drawing.Size(131, 36);
            this.btnGuardarItem.TabIndex = 16;
            this.btnGuardarItem.Text = "Guardar";
            this.btnGuardarItem.UseVisualStyleBackColor = true;
            this.btnGuardarItem.Click += new System.EventHandler(this.btnGuardarItem_Click);
            // 
            // frmABCItems
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(569, 689);
            this.Controls.Add(this.gpbACMs);
            this.Controls.Add(this.gpbProductos);
            this.Controls.Add(this.gpbInfoGeneral);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmABCItems";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmABCItems_FormClosing);
            this.Load += new System.EventHandler(this.frmABCItems_Load);
            this.gpbACMs.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgACMs)).EndInit();
            this.gpbProductos.ResumeLayout(false);
            this.gpbProductos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgProductos)).EndInit();
            this.gpbInfoGeneral.ResumeLayout(false);
            this.gpbInfoGeneral.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.GroupBox gpbACMs;
        private System.Windows.Forms.Button btnModificarACM;
        public System.Windows.Forms.DataGridView dtgACMs;
        private System.Windows.Forms.Button btnAgregarACM;
        private System.Windows.Forms.Button btnEliminarACM;
        private System.Windows.Forms.GroupBox gpbProductos;
        private System.Windows.Forms.DataGridView dtgProductos;
        private System.Windows.Forms.Button btnEliminarProducto;
        private System.Windows.Forms.Button btnAgregarProducto;
        private System.Windows.Forms.Button btnModificarProducto;
        private System.Windows.Forms.GroupBox gpbInfoGeneral;
        private System.Windows.Forms.Label lblNombreProducto;
        private System.Windows.Forms.Label lblDescripcionProducto;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Button btnGuardarItem;
        private System.Windows.Forms.Label lblTotalInfo;
        private System.Windows.Forms.Label lblTotal;

    }
}