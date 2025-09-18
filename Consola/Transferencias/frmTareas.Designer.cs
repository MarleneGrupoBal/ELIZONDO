namespace Transferencias
{
    partial class frmTareas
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
            this.lblItems = new System.Windows.Forms.Label();
            this.cbbItems = new System.Windows.Forms.ComboBox();
            this.lblProductosInfo = new System.Windows.Forms.Label();
            this.lblProductos = new System.Windows.Forms.Label();
            this.lblACMsInfo = new System.Windows.Forms.Label();
            this.lblACMs = new System.Windows.Forms.Label();
            this.dtgTolvasOrigenDisp = new System.Windows.Forms.DataGridView();
            this.dtgTolvasOrigenSeleccionadas = new System.Windows.Forms.DataGridView();
            this.lblTolvasDisponibles = new System.Windows.Forms.Label();
            this.lblTolvasDestinoDisponibles = new System.Windows.Forms.Label();
            this.dtgTolvasDestinoDisp = new System.Windows.Forms.DataGridView();
            this.lblTolvasOrigenSeleccionadas = new System.Windows.Forms.Label();
            this.lblTolvas = new System.Windows.Forms.Label();
            this.gpbTolvasOrigen = new System.Windows.Forms.GroupBox();
            this.btnClearTolvasOrigenSeleccionadas = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.txtSetPoint = new System.Windows.Forms.TextBox();
            this.btnAsignarOrigen = new System.Windows.Forms.Button();
            this.txtLoteNumero = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dtgTolvasDestinoSeleccionadas = new System.Windows.Forms.DataGridView();
            this.tolva2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.producto2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnClearTolvaDestinoSeleccionada = new System.Windows.Forms.Button();
            this.btnAsignarDestino = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.lblGuardar = new System.Windows.Forms.Label();
            this.lblSalir = new System.Windows.Forms.Label();
            this.lblLote = new System.Windows.Forms.Label();
            this.lblLoteItem = new System.Windows.Forms.Label();
            this.lblLoteTexto = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtReferencia = new System.Windows.Forms.TextBox();
            this.btnCambiarLote = new System.Windows.Forms.Button();
            this.id_producto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tolva = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.producto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTolvasOrigenDisp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTolvasOrigenSeleccionadas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTolvasDestinoDisp)).BeginInit();
            this.gpbTolvasOrigen.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTolvasDestinoSeleccionadas)).BeginInit();
            this.SuspendLayout();
            // 
            // lblItems
            // 
            this.lblItems.AutoSize = true;
            this.lblItems.BackColor = System.Drawing.Color.Transparent;
            this.lblItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItems.Location = new System.Drawing.Point(115, 20);
            this.lblItems.Name = "lblItems";
            this.lblItems.Size = new System.Drawing.Size(80, 25);
            this.lblItems.TabIndex = 0;
            this.lblItems.Text = "ITEMS:";
            // 
            // cbbItems
            // 
            this.cbbItems.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbbItems.FormattingEnabled = true;
            this.cbbItems.Location = new System.Drawing.Point(200, 16);
            this.cbbItems.Name = "cbbItems";
            this.cbbItems.Size = new System.Drawing.Size(215, 33);
            this.cbbItems.TabIndex = 1;
            this.cbbItems.SelectedIndexChanged += new System.EventHandler(this.cbbItems_SelectedIndexChanged);
            // 
            // lblProductosInfo
            // 
            this.lblProductosInfo.AutoSize = true;
            this.lblProductosInfo.BackColor = System.Drawing.Color.Navy;
            this.lblProductosInfo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblProductosInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductosInfo.ForeColor = System.Drawing.Color.White;
            this.lblProductosInfo.Location = new System.Drawing.Point(562, 18);
            this.lblProductosInfo.MaximumSize = new System.Drawing.Size(700, 0);
            this.lblProductosInfo.Name = "lblProductosInfo";
            this.lblProductosInfo.Size = new System.Drawing.Size(2, 27);
            this.lblProductosInfo.TabIndex = 2;
            // 
            // lblProductos
            // 
            this.lblProductos.AutoSize = true;
            this.lblProductos.BackColor = System.Drawing.Color.Transparent;
            this.lblProductos.Location = new System.Drawing.Point(445, 22);
            this.lblProductos.Name = "lblProductos";
            this.lblProductos.Size = new System.Drawing.Size(114, 20);
            this.lblProductos.TabIndex = 3;
            this.lblProductos.Text = "PRODUCTOS:";
            // 
            // lblACMsInfo
            // 
            this.lblACMsInfo.AutoSize = true;
            this.lblACMsInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblACMsInfo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblACMsInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblACMsInfo.ForeColor = System.Drawing.Color.White;
            this.lblACMsInfo.Location = new System.Drawing.Point(1087, 454);
            this.lblACMsInfo.Name = "lblACMsInfo";
            this.lblACMsInfo.Size = new System.Drawing.Size(2, 27);
            this.lblACMsInfo.TabIndex = 4;
            this.lblACMsInfo.Visible = false;
            // 
            // lblACMs
            // 
            this.lblACMs.AutoSize = true;
            this.lblACMs.BackColor = System.Drawing.Color.Transparent;
            this.lblACMs.Location = new System.Drawing.Point(1025, 457);
            this.lblACMs.Name = "lblACMs";
            this.lblACMs.Size = new System.Drawing.Size(56, 20);
            this.lblACMs.TabIndex = 5;
            this.lblACMs.Text = "ACMs:";
            this.lblACMs.Visible = false;
            // 
            // dtgTolvasOrigenDisp
            // 
            this.dtgTolvasOrigenDisp.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgTolvasOrigenDisp.Location = new System.Drawing.Point(36, 58);
            this.dtgTolvasOrigenDisp.Name = "dtgTolvasOrigenDisp";
            this.dtgTolvasOrigenDisp.RowTemplate.Height = 28;
            this.dtgTolvasOrigenDisp.Size = new System.Drawing.Size(395, 211);
            this.dtgTolvasOrigenDisp.TabIndex = 6;
            // 
            // dtgTolvasOrigenSeleccionadas
            // 
            this.dtgTolvasOrigenSeleccionadas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgTolvasOrigenSeleccionadas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id_producto,
            this.tolva,
            this.producto});
            this.dtgTolvasOrigenSeleccionadas.Location = new System.Drawing.Point(523, 58);
            this.dtgTolvasOrigenSeleccionadas.Name = "dtgTolvasOrigenSeleccionadas";
            this.dtgTolvasOrigenSeleccionadas.RowTemplate.Height = 28;
            this.dtgTolvasOrigenSeleccionadas.Size = new System.Drawing.Size(397, 211);
            this.dtgTolvasOrigenSeleccionadas.TabIndex = 7;
            // 
            // lblTolvasDisponibles
            // 
            this.lblTolvasDisponibles.AutoSize = true;
            this.lblTolvasDisponibles.BackColor = System.Drawing.Color.Transparent;
            this.lblTolvasDisponibles.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTolvasDisponibles.Location = new System.Drawing.Point(170, 30);
            this.lblTolvasDisponibles.Name = "lblTolvasDisponibles";
            this.lblTolvasDisponibles.Size = new System.Drawing.Size(117, 20);
            this.lblTolvasDisponibles.TabIndex = 8;
            this.lblTolvasDisponibles.Text = "DISPONIBLES";
            // 
            // lblTolvasDestinoDisponibles
            // 
            this.lblTolvasDestinoDisponibles.AutoSize = true;
            this.lblTolvasDestinoDisponibles.BackColor = System.Drawing.Color.Transparent;
            this.lblTolvasDestinoDisponibles.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTolvasDestinoDisponibles.Location = new System.Drawing.Point(166, 40);
            this.lblTolvasDestinoDisponibles.Name = "lblTolvasDestinoDisponibles";
            this.lblTolvasDestinoDisponibles.Size = new System.Drawing.Size(117, 20);
            this.lblTolvasDestinoDisponibles.TabIndex = 10;
            this.lblTolvasDestinoDisponibles.Text = "DISPONIBLES";
            // 
            // dtgTolvasDestinoDisp
            // 
            this.dtgTolvasDestinoDisp.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgTolvasDestinoDisp.Location = new System.Drawing.Point(42, 71);
            this.dtgTolvasDestinoDisp.Name = "dtgTolvasDestinoDisp";
            this.dtgTolvasDestinoDisp.RowTemplate.Height = 28;
            this.dtgTolvasDestinoDisp.Size = new System.Drawing.Size(395, 203);
            this.dtgTolvasDestinoDisp.TabIndex = 9;
            // 
            // lblTolvasOrigenSeleccionadas
            // 
            this.lblTolvasOrigenSeleccionadas.AutoSize = true;
            this.lblTolvasOrigenSeleccionadas.BackColor = System.Drawing.Color.Transparent;
            this.lblTolvasOrigenSeleccionadas.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTolvasOrigenSeleccionadas.Location = new System.Drawing.Point(646, 29);
            this.lblTolvasOrigenSeleccionadas.Name = "lblTolvasOrigenSeleccionadas";
            this.lblTolvasOrigenSeleccionadas.Size = new System.Drawing.Size(146, 20);
            this.lblTolvasOrigenSeleccionadas.TabIndex = 11;
            this.lblTolvasOrigenSeleccionadas.Text = "SELECCIONADAS";
            // 
            // lblTolvas
            // 
            this.lblTolvas.AutoSize = true;
            this.lblTolvas.BackColor = System.Drawing.Color.Transparent;
            this.lblTolvas.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTolvas.Location = new System.Drawing.Point(635, 42);
            this.lblTolvas.Name = "lblTolvas";
            this.lblTolvas.Size = new System.Drawing.Size(146, 20);
            this.lblTolvas.TabIndex = 12;
            this.lblTolvas.Text = "SELECCIONADAS";
            // 
            // gpbTolvasOrigen
            // 
            this.gpbTolvasOrigen.BackColor = System.Drawing.Color.Transparent;
            this.gpbTolvasOrigen.Controls.Add(this.btnClearTolvasOrigenSeleccionadas);
            this.gpbTolvasOrigen.Controls.Add(this.panel1);
            this.gpbTolvasOrigen.Controls.Add(this.btnAsignarOrigen);
            this.gpbTolvasOrigen.Controls.Add(this.dtgTolvasOrigenDisp);
            this.gpbTolvasOrigen.Controls.Add(this.dtgTolvasOrigenSeleccionadas);
            this.gpbTolvasOrigen.Controls.Add(this.lblTolvasDisponibles);
            this.gpbTolvasOrigen.Controls.Add(this.lblTolvasOrigenSeleccionadas);
            this.gpbTolvasOrigen.Location = new System.Drawing.Point(53, 134);
            this.gpbTolvasOrigen.Name = "gpbTolvasOrigen";
            this.gpbTolvasOrigen.Size = new System.Drawing.Size(1238, 287);
            this.gpbTolvasOrigen.TabIndex = 14;
            this.gpbTolvasOrigen.TabStop = false;
            this.gpbTolvasOrigen.Text = "TOLVAS ORIGEN";
            this.gpbTolvasOrigen.Enter += new System.EventHandler(this.gpbTolvasOrigen_Enter);
            // 
            // btnClearTolvasOrigenSeleccionadas
            // 
            this.btnClearTolvasOrigenSeleccionadas.BackgroundImage = global::Transferencias.Properties.Resources.Clear_icon;
            this.btnClearTolvasOrigenSeleccionadas.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClearTolvasOrigenSeleccionadas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearTolvasOrigenSeleccionadas.Location = new System.Drawing.Point(882, 20);
            this.btnClearTolvasOrigenSeleccionadas.Name = "btnClearTolvasOrigenSeleccionadas";
            this.btnClearTolvasOrigenSeleccionadas.Size = new System.Drawing.Size(39, 32);
            this.btnClearTolvasOrigenSeleccionadas.TabIndex = 17;
            this.btnClearTolvasOrigenSeleccionadas.UseVisualStyleBackColor = true;
            this.btnClearTolvasOrigenSeleccionadas.Click += new System.EventHandler(this.btnClearTolvasOrigenSeleccionadas_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.lblCantidad);
            this.panel1.Controls.Add(this.txtSetPoint);
            this.panel1.Location = new System.Drawing.Point(983, 58);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(214, 211);
            this.panel1.TabIndex = 16;
            // 
            // lblCantidad
            // 
            this.lblCantidad.BackColor = System.Drawing.Color.Transparent;
            this.lblCantidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantidad.Location = new System.Drawing.Point(17, 56);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(186, 33);
            this.lblCantidad.TabIndex = 16;
            this.lblCantidad.Text = "CANTIDAD (Kg.)";
            this.lblCantidad.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtSetPoint
            // 
            this.txtSetPoint.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSetPoint.Location = new System.Drawing.Point(35, 92);
            this.txtSetPoint.MaxLength = 10;
            this.txtSetPoint.Name = "txtSetPoint";
            this.txtSetPoint.Size = new System.Drawing.Size(145, 35);
            this.txtSetPoint.TabIndex = 17;
            this.txtSetPoint.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtSetPoint.TextChanged += new System.EventHandler(this.txtSetPoint_TextChanged);
            this.txtSetPoint.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSetPoint_KeyPress);
            // 
            // btnAsignarOrigen
            // 
            this.btnAsignarOrigen.AutoSize = true;
            this.btnAsignarOrigen.BackgroundImage = global::Transferencias.Properties.Resources.Actions_go_next_icon;
            this.btnAsignarOrigen.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAsignarOrigen.Location = new System.Drawing.Point(443, 127);
            this.btnAsignarOrigen.Name = "btnAsignarOrigen";
            this.btnAsignarOrigen.Size = new System.Drawing.Size(70, 70);
            this.btnAsignarOrigen.TabIndex = 12;
            this.btnAsignarOrigen.UseVisualStyleBackColor = true;
            this.btnAsignarOrigen.Click += new System.EventHandler(this.btnAsignarOrigen_Click);
            // 
            // txtLoteNumero
            // 
            this.txtLoteNumero.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLoteNumero.Location = new System.Drawing.Point(1132, 47);
            this.txtLoteNumero.MaxLength = 8;
            this.txtLoteNumero.Name = "txtLoteNumero";
            this.txtLoteNumero.Size = new System.Drawing.Size(138, 41);
            this.txtLoteNumero.TabIndex = 22;
            this.txtLoteNumero.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtLoteNumero_KeyPress);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.dtgTolvasDestinoSeleccionadas);
            this.groupBox1.Controls.Add(this.btnClearTolvaDestinoSeleccionada);
            this.groupBox1.Controls.Add(this.btnAsignarDestino);
            this.groupBox1.Controls.Add(this.lblTolvasDestinoDisponibles);
            this.groupBox1.Controls.Add(this.dtgTolvasDestinoDisp);
            this.groupBox1.Controls.Add(this.lblTolvas);
            this.groupBox1.Location = new System.Drawing.Point(47, 437);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(963, 291);
            this.groupBox1.TabIndex = 15;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "TOLVAS DESTINO";
            // 
            // dtgTolvasDestinoSeleccionadas
            // 
            this.dtgTolvasDestinoSeleccionadas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgTolvasDestinoSeleccionadas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tolva2,
            this.producto2});
            this.dtgTolvasDestinoSeleccionadas.Location = new System.Drawing.Point(529, 71);
            this.dtgTolvasDestinoSeleccionadas.Name = "dtgTolvasDestinoSeleccionadas";
            this.dtgTolvasDestinoSeleccionadas.RowTemplate.Height = 28;
            this.dtgTolvasDestinoSeleccionadas.Size = new System.Drawing.Size(397, 203);
            this.dtgTolvasDestinoSeleccionadas.TabIndex = 19;
            // 
            // tolva2
            // 
            this.tolva2.HeaderText = "Tolva";
            this.tolva2.Name = "tolva2";
            // 
            // producto2
            // 
            this.producto2.HeaderText = "Producto";
            this.producto2.Name = "producto2";
            // 
            // btnClearTolvaDestinoSeleccionada
            // 
            this.btnClearTolvaDestinoSeleccionada.BackgroundImage = global::Transferencias.Properties.Resources.Clear_icon;
            this.btnClearTolvaDestinoSeleccionada.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClearTolvaDestinoSeleccionada.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearTolvaDestinoSeleccionada.Location = new System.Drawing.Point(888, 30);
            this.btnClearTolvaDestinoSeleccionada.Name = "btnClearTolvaDestinoSeleccionada";
            this.btnClearTolvaDestinoSeleccionada.Size = new System.Drawing.Size(39, 32);
            this.btnClearTolvaDestinoSeleccionada.TabIndex = 18;
            this.btnClearTolvaDestinoSeleccionada.UseVisualStyleBackColor = true;
            this.btnClearTolvaDestinoSeleccionada.Click += new System.EventHandler(this.btnClearTolvaDestinoSeleccionada_Click);
            // 
            // btnAsignarDestino
            // 
            this.btnAsignarDestino.BackgroundImage = global::Transferencias.Properties.Resources.Actions_go_next_icon;
            this.btnAsignarDestino.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAsignarDestino.Location = new System.Drawing.Point(449, 139);
            this.btnAsignarDestino.Name = "btnAsignarDestino";
            this.btnAsignarDestino.Size = new System.Drawing.Size(70, 70);
            this.btnAsignarDestino.TabIndex = 14;
            this.btnAsignarDestino.UseVisualStyleBackColor = true;
            this.btnAsignarDestino.Click += new System.EventHandler(this.btnAsignarDestino_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackgroundImage = global::Transferencias.Properties.Resources.next_icon;
            this.btnGuardar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardar.Location = new System.Drawing.Point(1172, 496);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(87, 83);
            this.btnGuardar.TabIndex = 16;
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackgroundImage = global::Transferencias.Properties.Resources.cross_icon;
            this.btnSalir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSalir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSalir.Location = new System.Drawing.Point(1172, 601);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(87, 83);
            this.btnSalir.TabIndex = 17;
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // lblGuardar
            // 
            this.lblGuardar.AutoSize = true;
            this.lblGuardar.BackColor = System.Drawing.Color.Transparent;
            this.lblGuardar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGuardar.Location = new System.Drawing.Point(1067, 524);
            this.lblGuardar.Name = "lblGuardar";
            this.lblGuardar.Size = new System.Drawing.Size(95, 29);
            this.lblGuardar.TabIndex = 18;
            this.lblGuardar.Text = "CREAR";
            // 
            // lblSalir
            // 
            this.lblSalir.AutoSize = true;
            this.lblSalir.BackColor = System.Drawing.Color.Transparent;
            this.lblSalir.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSalir.Location = new System.Drawing.Point(1081, 627);
            this.lblSalir.Name = "lblSalir";
            this.lblSalir.Size = new System.Drawing.Size(80, 29);
            this.lblSalir.TabIndex = 19;
            this.lblSalir.Text = "SALIR";
            // 
            // lblLote
            // 
            this.lblLote.AutoSize = true;
            this.lblLote.BackColor = System.Drawing.Color.Transparent;
            this.lblLote.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblLote.Location = new System.Drawing.Point(959, 52);
            this.lblLote.Name = "lblLote";
            this.lblLote.Size = new System.Drawing.Size(105, 36);
            this.lblLote.TabIndex = 20;
            this.lblLote.Text = "LOTE:";
            // 
            // lblLoteItem
            // 
            this.lblLoteItem.BackColor = System.Drawing.Color.Transparent;
            this.lblLoteItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoteItem.ForeColor = System.Drawing.Color.Green;
            this.lblLoteItem.Location = new System.Drawing.Point(1064, 47);
            this.lblLoteItem.Name = "lblLoteItem";
            this.lblLoteItem.Size = new System.Drawing.Size(220, 46);
            this.lblLoteItem.TabIndex = 21;
            this.lblLoteItem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblLoteTexto
            // 
            this.lblLoteTexto.BackColor = System.Drawing.Color.Transparent;
            this.lblLoteTexto.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoteTexto.ForeColor = System.Drawing.Color.Green;
            this.lblLoteTexto.Location = new System.Drawing.Point(1070, 47);
            this.lblLoteTexto.Name = "lblLoteTexto";
            this.lblLoteTexto.Size = new System.Drawing.Size(69, 46);
            this.lblLoteTexto.TabIndex = 23;
            this.lblLoteTexto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(51, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(143, 25);
            this.label1.TabIndex = 24;
            this.label1.Text = "REFERENCIA:";
            // 
            // txtReferencia
            // 
            this.txtReferencia.Location = new System.Drawing.Point(200, 59);
            this.txtReferencia.MaxLength = 500;
            this.txtReferencia.Multiline = true;
            this.txtReferencia.Name = "txtReferencia";
            this.txtReferencia.Size = new System.Drawing.Size(728, 69);
            this.txtReferencia.TabIndex = 25;
            // 
            // btnCambiarLote
            // 
            this.btnCambiarLote.BackColor = System.Drawing.Color.Yellow;
            this.btnCambiarLote.FlatAppearance.BorderSize = 2;
            this.btnCambiarLote.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCambiarLote.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCambiarLote.ImageIndex = 5;
            this.btnCambiarLote.Location = new System.Drawing.Point(965, 91);
            this.btnCambiarLote.Name = "btnCambiarLote";
            this.btnCambiarLote.Size = new System.Drawing.Size(270, 37);
            this.btnCambiarLote.TabIndex = 26;
            this.btnCambiarLote.Text = "Cambiar Lote Manualmente";
            this.btnCambiarLote.UseVisualStyleBackColor = false;
            this.btnCambiarLote.Visible = false;
            this.btnCambiarLote.Click += new System.EventHandler(this.btnCambiarLote_Click);
            // 
            // id_producto
            // 
            this.id_producto.HeaderText = "id_producto";
            this.id_producto.Name = "id_producto";
            this.id_producto.Visible = false;
            // 
            // tolva
            // 
            this.tolva.HeaderText = "Tolva";
            this.tolva.Name = "tolva";
            // 
            // producto
            // 
            this.producto.HeaderText = "Producto";
            this.producto.Name = "producto";
            // 
            // frmTareas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1303, 735);
            this.Controls.Add(this.btnCambiarLote);
            this.Controls.Add(this.txtReferencia);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblLoteTexto);
            this.Controls.Add(this.txtLoteNumero);
            this.Controls.Add(this.lblLoteItem);
            this.Controls.Add(this.lblLote);
            this.Controls.Add(this.lblSalir);
            this.Controls.Add(this.lblGuardar);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.gpbTolvasOrigen);
            this.Controls.Add(this.lblACMs);
            this.Controls.Add(this.lblACMsInfo);
            this.Controls.Add(this.lblProductos);
            this.Controls.Add(this.lblProductosInfo);
            this.Controls.Add(this.cbbItems);
            this.Controls.Add(this.lblItems);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmTareas";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tareas Transferencias";
            this.Load += new System.EventHandler(this.frmTareas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgTolvasOrigenDisp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTolvasOrigenSeleccionadas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTolvasDestinoDisp)).EndInit();
            this.gpbTolvasOrigen.ResumeLayout(false);
            this.gpbTolvasOrigen.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTolvasDestinoSeleccionadas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblItems;
        private System.Windows.Forms.ComboBox cbbItems;
        private System.Windows.Forms.Label lblProductosInfo;
        private System.Windows.Forms.Label lblProductos;
        private System.Windows.Forms.Label lblACMsInfo;
        private System.Windows.Forms.Label lblACMs;
        private System.Windows.Forms.DataGridView dtgTolvasOrigenDisp;
        private System.Windows.Forms.DataGridView dtgTolvasOrigenSeleccionadas;
        private System.Windows.Forms.Label lblTolvasDisponibles;
        private System.Windows.Forms.Label lblTolvasDestinoDisponibles;
        private System.Windows.Forms.DataGridView dtgTolvasDestinoDisp;
        private System.Windows.Forms.Label lblTolvasOrigenSeleccionadas;
        private System.Windows.Forms.Label lblTolvas;
        private System.Windows.Forms.GroupBox gpbTolvasOrigen;
        private System.Windows.Forms.Button btnAsignarOrigen;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnAsignarDestino;
        private System.Windows.Forms.TextBox txtSetPoint;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label lblGuardar;
        private System.Windows.Forms.Label lblSalir;
        private System.Windows.Forms.Label lblLote;
        private System.Windows.Forms.Label lblLoteItem;
        private System.Windows.Forms.Button btnClearTolvasOrigenSeleccionadas;
        private System.Windows.Forms.Button btnClearTolvaDestinoSeleccionada;
        private System.Windows.Forms.DataGridView dtgTolvasDestinoSeleccionadas;
        private System.Windows.Forms.TextBox txtLoteNumero;
        private System.Windows.Forms.Label lblLoteTexto;
        private System.Windows.Forms.DataGridViewTextBoxColumn tolva2;
        private System.Windows.Forms.DataGridViewTextBoxColumn producto2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtReferencia;
        private System.Windows.Forms.Button btnCambiarLote;
        private System.Windows.Forms.DataGridViewTextBoxColumn id_producto;
        private System.Windows.Forms.DataGridViewTextBoxColumn tolva;
        private System.Windows.Forms.DataGridViewTextBoxColumn producto;
    }
}

