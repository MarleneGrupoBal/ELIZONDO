namespace Transferencias
{
    partial class frmTareasTransferencias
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
            this.lblTransferencias = new System.Windows.Forms.Label();
            this.dtgTransferenciaActiva = new System.Windows.Forms.DataGridView();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.dtgTransferenciasEspera = new System.Windows.Forms.DataGridView();
            this.btnModificarTransferencia = new System.Windows.Forms.Button();
            this.btnFinalizarTarea = new System.Windows.Forms.Button();
            this.btnPausarTransferencia = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTransferenciaActiva)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTransferenciasEspera)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTransferencias
            // 
            this.lblTransferencias.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTransferencias.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTransferencias.ForeColor = System.Drawing.Color.Black;
            this.lblTransferencias.Location = new System.Drawing.Point(23, 23);
            this.lblTransferencias.Name = "lblTransferencias";
            this.lblTransferencias.Size = new System.Drawing.Size(1240, 32);
            this.lblTransferencias.TabIndex = 24;
            this.lblTransferencias.Text = "TAREAS TRANSFERENCIAS";
            this.lblTransferencias.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtgTransferenciaActiva
            // 
            this.dtgTransferenciaActiva.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtgTransferenciaActiva.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgTransferenciaActiva.Location = new System.Drawing.Point(23, 71);
            this.dtgTransferenciaActiva.Name = "dtgTransferenciaActiva";
            this.dtgTransferenciaActiva.RowTemplate.Height = 28;
            this.dtgTransferenciaActiva.Size = new System.Drawing.Size(1240, 110);
            this.dtgTransferenciaActiva.TabIndex = 23;
            // 
            // btnEliminar
            // 
            this.btnEliminar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnEliminar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminar.ImageIndex = 3;
            this.btnEliminar.Location = new System.Drawing.Point(349, 619);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(157, 44);
            this.btnEliminar.TabIndex = 21;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnAgregar
            // 
            this.btnAgregar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAgregar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregar.ImageIndex = 5;
            this.btnAgregar.Location = new System.Drawing.Point(22, 620);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(157, 43);
            this.btnAgregar.TabIndex = 22;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnModificar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModificar.ImageIndex = 4;
            this.btnModificar.Location = new System.Drawing.Point(186, 620);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(157, 43);
            this.btnModificar.TabIndex = 20;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnModificar.UseVisualStyleBackColor = true;
            // 
            // dtgTransferenciasEspera
            // 
            this.dtgTransferenciasEspera.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtgTransferenciasEspera.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgTransferenciasEspera.Location = new System.Drawing.Point(23, 251);
            this.dtgTransferenciasEspera.Name = "dtgTransferenciasEspera";
            this.dtgTransferenciasEspera.RowTemplate.Height = 28;
            this.dtgTransferenciasEspera.Size = new System.Drawing.Size(1240, 362);
            this.dtgTransferenciasEspera.TabIndex = 0;
            // 
            // btnModificarTransferencia
            // 
            this.btnModificarTransferencia.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModificarTransferencia.ImageIndex = 3;
            this.btnModificarTransferencia.Location = new System.Drawing.Point(400, 187);
            this.btnModificarTransferencia.Name = "btnModificarTransferencia";
            this.btnModificarTransferencia.Size = new System.Drawing.Size(212, 44);
            this.btnModificarTransferencia.TabIndex = 26;
            this.btnModificarTransferencia.Text = "Modificar Transferencia";
            this.btnModificarTransferencia.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnModificarTransferencia.UseVisualStyleBackColor = true;
            // 
            // btnFinalizarTarea
            // 
            this.btnFinalizarTarea.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFinalizarTarea.ImageIndex = 5;
            this.btnFinalizarTarea.Location = new System.Drawing.Point(23, 188);
            this.btnFinalizarTarea.Name = "btnFinalizarTarea";
            this.btnFinalizarTarea.Size = new System.Drawing.Size(157, 43);
            this.btnFinalizarTarea.TabIndex = 27;
            this.btnFinalizarTarea.Text = "Finalizar Tarea";
            this.btnFinalizarTarea.UseVisualStyleBackColor = true;
            // 
            // btnPausarTransferencia
            // 
            this.btnPausarTransferencia.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPausarTransferencia.ImageIndex = 4;
            this.btnPausarTransferencia.Location = new System.Drawing.Point(188, 188);
            this.btnPausarTransferencia.Name = "btnPausarTransferencia";
            this.btnPausarTransferencia.Size = new System.Drawing.Size(205, 43);
            this.btnPausarTransferencia.TabIndex = 25;
            this.btnPausarTransferencia.Text = "Pausar Transferencia";
            this.btnPausarTransferencia.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnPausarTransferencia.UseVisualStyleBackColor = true;
            // 
            // frmTareasTransferencias
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(1311, 684);
            this.Controls.Add(this.btnModificarTransferencia);
            this.Controls.Add(this.btnFinalizarTarea);
            this.Controls.Add(this.btnPausarTransferencia);
            this.Controls.Add(this.lblTransferencias);
            this.Controls.Add(this.dtgTransferenciaActiva);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.dtgTransferenciasEspera);
            this.Name = "frmTareasTransferencias";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Transferencias Harinas";
            this.Load += new System.EventHandler(this.frmTareasTransferencias_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgTransferenciaActiva)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTransferenciasEspera)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dtgTransferenciasEspera;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.DataGridView dtgTransferenciaActiva;
        private System.Windows.Forms.Label lblTransferencias;
        private System.Windows.Forms.Button btnModificarTransferencia;
        private System.Windows.Forms.Button btnFinalizarTarea;
        private System.Windows.Forms.Button btnPausarTransferencia;
    }
}