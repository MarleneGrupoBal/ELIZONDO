namespace Consola
{
    partial class frmConsola
    {
        /// <summary>
        /// Variable del diseñador requerida.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén utilizando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben eliminar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido del método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmConsola));
            this.ttConsola = new System.Windows.Forms.ToolTip(this.components);
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnExpandir = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnColapsar = new System.Windows.Forms.Button();
            this.pnlConsola = new System.Windows.Forms.Panel();
            this.splConsola = new System.Windows.Forms.Splitter();
            this.dtvDetalle = new System.Windows.Forms.DataGridView();
            this.trvCategorias = new System.Windows.Forms.TreeView();
            this.lblDetalles = new System.Windows.Forms.Label();
            this.pcbLogo = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblBy = new System.Windows.Forms.Label();
            this.mnsConsola = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.rolesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.usuariosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bitácoraToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.ayudaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSalir = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlConsola.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtvDetalle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.mnsConsola.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnSalir
            // 
            this.btnSalir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSalir.ImageIndex = 2;
            this.btnSalir.Location = new System.Drawing.Point(1059, 660);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(157, 45);
            this.btnSalir.TabIndex = 10;
            this.btnSalir.Text = "SALIR";
            this.btnSalir.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.ttConsola.SetToolTip(this.btnSalir, "Cierra el sistema");
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnExpandir
            // 
            this.btnExpandir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnExpandir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExpandir.Location = new System.Drawing.Point(9, 660);
            this.btnExpandir.Name = "btnExpandir";
            this.btnExpandir.Size = new System.Drawing.Size(50, 42);
            this.btnExpandir.TabIndex = 5;
            this.ttConsola.SetToolTip(this.btnExpandir, "Expande todos los nodos del árbol");
            this.btnExpandir.UseVisualStyleBackColor = true;
            this.btnExpandir.Click += new System.EventHandler(this.btnExpandir_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnModificar.ImageIndex = 4;
            this.btnModificar.Location = new System.Drawing.Point(733, 661);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(157, 43);
            this.btnModificar.TabIndex = 2;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.ttConsola.SetToolTip(this.btnModificar, "Modifica el registro seleccionado");
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEliminar.ImageIndex = 3;
            this.btnEliminar.Location = new System.Drawing.Point(896, 660);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(157, 44);
            this.btnEliminar.TabIndex = 7;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.ttConsola.SetToolTip(this.btnEliminar, "Elimina el registro seleccionado");
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnAgregar
            // 
            this.btnAgregar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAgregar.ImageIndex = 5;
            this.btnAgregar.Location = new System.Drawing.Point(568, 661);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(157, 43);
            this.btnAgregar.TabIndex = 8;
            this.btnAgregar.Text = "Agregar";
            this.ttConsola.SetToolTip(this.btnAgregar, "Agregar nuevo registro, dependiendo de \r\nla categoría seleccionada (Producto, \r\nM" +
        "icroingrediente, Subproducto, Item, \r\nACM, Empaque o Empaque Subproducto)");
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // btnColapsar
            // 
            this.btnColapsar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnColapsar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnColapsar.ImageIndex = 0;
            this.btnColapsar.Location = new System.Drawing.Point(65, 660);
            this.btnColapsar.Name = "btnColapsar";
            this.btnColapsar.Size = new System.Drawing.Size(49, 42);
            this.btnColapsar.TabIndex = 4;
            this.ttConsola.SetToolTip(this.btnColapsar, "Cierra todos los nodos del árbol");
            this.btnColapsar.UseVisualStyleBackColor = true;
            this.btnColapsar.Click += new System.EventHandler(this.btnColapsar_Click);
            // 
            // pnlConsola
            // 
            this.pnlConsola.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlConsola.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlConsola.Controls.Add(this.splConsola);
            this.pnlConsola.Controls.Add(this.dtvDetalle);
            this.pnlConsola.Controls.Add(this.trvCategorias);
            this.pnlConsola.Location = new System.Drawing.Point(0, 150);
            this.pnlConsola.Name = "pnlConsola";
            this.pnlConsola.Size = new System.Drawing.Size(1216, 498);
            this.pnlConsola.TabIndex = 11;
            // 
            // splConsola
            // 
            this.splConsola.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.splConsola.Location = new System.Drawing.Point(341, 0);
            this.splConsola.Name = "splConsola";
            this.splConsola.Size = new System.Drawing.Size(7, 494);
            this.splConsola.TabIndex = 1;
            this.splConsola.TabStop = false;
            // 
            // dtvDetalle
            // 
            this.dtvDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtvDetalle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtvDetalle.Location = new System.Drawing.Point(341, 0);
            this.dtvDetalle.Name = "dtvDetalle";
            this.dtvDetalle.RowTemplate.Height = 28;
            this.dtvDetalle.Size = new System.Drawing.Size(871, 494);
            this.dtvDetalle.TabIndex = 6;
            this.dtvDetalle.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtvDetalle_CellDoubleClick);
            // 
            // trvCategorias
            // 
            this.trvCategorias.Dock = System.Windows.Forms.DockStyle.Left;
            this.trvCategorias.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.trvCategorias.Location = new System.Drawing.Point(0, 0);
            this.trvCategorias.Name = "trvCategorias";
            this.trvCategorias.Size = new System.Drawing.Size(341, 494);
            this.trvCategorias.TabIndex = 0;
            this.trvCategorias.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.trvCategorias_AfterSelect);
            // 
            // lblDetalles
            // 
            this.lblDetalles.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDetalles.AutoSize = true;
            this.lblDetalles.BackColor = System.Drawing.Color.Transparent;
            this.lblDetalles.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetalles.ForeColor = System.Drawing.Color.Navy;
            this.lblDetalles.Location = new System.Drawing.Point(660, 88);
            this.lblDetalles.Name = "lblDetalles";
            this.lblDetalles.Size = new System.Drawing.Size(0, 46);
            this.lblDetalles.TabIndex = 9;
            // 
            // pcbLogo
            // 
            this.pcbLogo.BackColor = System.Drawing.Color.Transparent;
            this.pcbLogo.Image = global::Consola.Properties.Resources.HarinasElizondo;
            this.pcbLogo.Location = new System.Drawing.Point(2, 36);
            this.pcbLogo.Name = "pcbLogo";
            this.pcbLogo.Size = new System.Drawing.Size(341, 110);
            this.pcbLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbLogo.TabIndex = 1;
            this.pcbLogo.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::Consola.Properties.Resources.ASTEC_PHOTO1;
            this.pictureBox1.Location = new System.Drawing.Point(1009, 67);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(208, 76);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            // 
            // lblBy
            // 
            this.lblBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBy.AutoSize = true;
            this.lblBy.BackColor = System.Drawing.Color.Transparent;
            this.lblBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBy.ForeColor = System.Drawing.Color.Navy;
            this.lblBy.Location = new System.Drawing.Point(969, 90);
            this.lblBy.Name = "lblBy";
            this.lblBy.Size = new System.Drawing.Size(37, 25);
            this.lblBy.TabIndex = 13;
            this.lblBy.Text = "By";
            // 
            // mnsConsola
            // 
            this.mnsConsola.BackColor = System.Drawing.Color.Transparent;
            this.mnsConsola.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1});
            this.mnsConsola.Location = new System.Drawing.Point(0, 0);
            this.mnsConsola.Name = "mnsConsola";
            this.mnsConsola.Size = new System.Drawing.Size(1228, 33);
            this.mnsConsola.TabIndex = 14;
            this.mnsConsola.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.rolesToolStripMenuItem,
            this.usuariosToolStripMenuItem,
            this.bitácoraToolStripMenuItem,
            this.toolStripSeparator1,
            this.toolStripMenuItem2,
            this.ayudaToolStripMenuItem,
            this.mnuSalir});
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(143, 29);
            this.toolStripMenuItem1.Text = "&Administración";
            // 
            // rolesToolStripMenuItem
            // 
            this.rolesToolStripMenuItem.Name = "rolesToolStripMenuItem";
            this.rolesToolStripMenuItem.Size = new System.Drawing.Size(269, 30);
            this.rolesToolStripMenuItem.Text = "&Roles";
            // 
            // usuariosToolStripMenuItem
            // 
            this.usuariosToolStripMenuItem.Name = "usuariosToolStripMenuItem";
            this.usuariosToolStripMenuItem.Size = new System.Drawing.Size(269, 30);
            this.usuariosToolStripMenuItem.Text = "&Usuarios";
            // 
            // bitácoraToolStripMenuItem
            // 
            this.bitácoraToolStripMenuItem.Name = "bitácoraToolStripMenuItem";
            this.bitácoraToolStripMenuItem.Size = new System.Drawing.Size(269, 30);
            this.bitácoraToolStripMenuItem.Text = "&Bitácora de Eventos";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(266, 6);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(269, 30);
            this.toolStripMenuItem2.Text = "&Cambiar de Contraseña";
            // 
            // ayudaToolStripMenuItem
            // 
            this.ayudaToolStripMenuItem.Name = "ayudaToolStripMenuItem";
            this.ayudaToolStripMenuItem.Size = new System.Drawing.Size(269, 30);
            this.ayudaToolStripMenuItem.Text = "A&yuda";
            // 
            // mnuSalir
            // 
            this.mnuSalir.Name = "mnuSalir";
            this.mnuSalir.Size = new System.Drawing.Size(269, 30);
            this.mnuSalir.Text = "&Salir";
            this.mnuSalir.Click += new System.EventHandler(this.mnuSalir_Click);
            // 
            // frmConsola
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1228, 712);
            this.Controls.Add(this.lblBy);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.pnlConsola);
            this.Controls.Add(this.lblDetalles);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnExpandir);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.btnColapsar);
            this.Controls.Add(this.pcbLogo);
            this.Controls.Add(this.mnsConsola);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.mnsConsola;
            this.MinimumSize = new System.Drawing.Size(1024, 768);
            this.Name = "frmConsola";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Consola";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmConsola_FormClosing);
            this.Load += new System.EventHandler(this.Consola_Load);
            this.pnlConsola.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtvDetalle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.mnsConsola.ResumeLayout(false);
            this.mnsConsola.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TreeView trvCategorias;
        private System.Windows.Forms.PictureBox pcbLogo;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnColapsar;
        private System.Windows.Forms.ToolTip ttConsola;
        private System.Windows.Forms.Button btnExpandir;
        private System.Windows.Forms.DataGridView dtvDetalle;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Label lblDetalles;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Panel pnlConsola;
        private System.Windows.Forms.Splitter splConsola;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblBy;
        private System.Windows.Forms.MenuStrip mnsConsola;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem rolesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem usuariosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ayudaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnuSalir;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem bitácoraToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    }
}

