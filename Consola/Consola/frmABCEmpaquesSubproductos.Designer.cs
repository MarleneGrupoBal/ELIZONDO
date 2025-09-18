namespace Consola
{
    partial class frmABCEmpaquesSubproductos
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
            this.lblTolva = new System.Windows.Forms.Label();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.cbbSubproductos = new System.Windows.Forms.ComboBox();
            this.flpTolvas = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSubproducto = new System.Windows.Forms.Label();
            this.lblNombreProducto = new System.Windows.Forms.Label();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.lblDescripcionProducto = new System.Windows.Forms.Label();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.txtSKU = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblTolva
            // 
            this.lblTolva.AutoSize = true;
            this.lblTolva.BackColor = System.Drawing.Color.Transparent;
            this.lblTolva.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTolva.Location = new System.Drawing.Point(207, 238);
            this.lblTolva.Name = "lblTolva";
            this.lblTolva.Size = new System.Drawing.Size(94, 25);
            this.lblTolva.TabIndex = 63;
            this.lblTolva.Text = "TOLVAS";
            // 
            // btnCancelar
            // 
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.Location = new System.Drawing.Point(306, 577);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(119, 33);
            this.btnCancelar.TabIndex = 62;
            this.btnCancelar.Text = "Cerrar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // cbbSubproductos
            // 
            this.cbbSubproductos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbSubproductos.FormattingEnabled = true;
            this.cbbSubproductos.Location = new System.Drawing.Point(160, 179);
            this.cbbSubproductos.Name = "cbbSubproductos";
            this.cbbSubproductos.Size = new System.Drawing.Size(325, 28);
            this.cbbSubproductos.TabIndex = 18;
            this.cbbSubproductos.SelectedIndexChanged += new System.EventHandler(this.cbbSubproductos_SelectedIndexChanged);
            // 
            // flpTolvas
            // 
            this.flpTolvas.AutoScroll = true;
            this.flpTolvas.BackColor = System.Drawing.Color.Transparent;
            this.flpTolvas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpTolvas.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpTolvas.Location = new System.Drawing.Point(29, 277);
            this.flpTolvas.Name = "flpTolvas";
            this.flpTolvas.Size = new System.Drawing.Size(456, 277);
            this.flpTolvas.TabIndex = 61;
            this.flpTolvas.WrapContents = false;
            // 
            // lblSubproducto
            // 
            this.lblSubproducto.AutoSize = true;
            this.lblSubproducto.BackColor = System.Drawing.Color.Transparent;
            this.lblSubproducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubproducto.Location = new System.Drawing.Point(24, 182);
            this.lblSubproducto.Name = "lblSubproducto";
            this.lblSubproducto.Size = new System.Drawing.Size(130, 25);
            this.lblSubproducto.TabIndex = 17;
            this.lblSubproducto.Text = "Subproducto:";
            // 
            // lblNombreProducto
            // 
            this.lblNombreProducto.AutoSize = true;
            this.lblNombreProducto.BackColor = System.Drawing.Color.Transparent;
            this.lblNombreProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreProducto.Location = new System.Drawing.Point(94, 34);
            this.lblNombreProducto.Name = "lblNombreProducto";
            this.lblNombreProducto.Size = new System.Drawing.Size(60, 25);
            this.lblNombreProducto.TabIndex = 8;
            this.lblNombreProducto.Text = "SKU:";
            // 
            // btnGuardar
            // 
            this.btnGuardar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.Location = new System.Drawing.Point(91, 574);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(119, 36);
            this.btnGuardar.TabIndex = 16;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // lblDescripcionProducto
            // 
            this.lblDescripcionProducto.AutoSize = true;
            this.lblDescripcionProducto.BackColor = System.Drawing.Color.Transparent;
            this.lblDescripcionProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescripcionProducto.Location = new System.Drawing.Point(33, 73);
            this.lblDescripcionProducto.Name = "lblDescripcionProducto";
            this.lblDescripcionProducto.Size = new System.Drawing.Size(120, 25);
            this.lblDescripcionProducto.TabIndex = 9;
            this.lblDescripcionProducto.Text = "Descripción:";
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescripcion.Location = new System.Drawing.Point(159, 73);
            this.txtDescripcion.Multiline = true;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(326, 92);
            this.txtDescripcion.TabIndex = 11;
            this.txtDescripcion.TextChanged += new System.EventHandler(this.txtDescripcion_TextChanged);
            // 
            // txtSKU
            // 
            this.txtSKU.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSKU.Location = new System.Drawing.Point(159, 31);
            this.txtSKU.Name = "txtSKU";
            this.txtSKU.Size = new System.Drawing.Size(326, 30);
            this.txtSKU.TabIndex = 10;
            this.txtSKU.TextChanged += new System.EventHandler(this.txtSKU_TextChanged);
            // 
            // frmABCEmpaquesSubproductos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(525, 631);
            this.Controls.Add(this.lblTolva);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.cbbSubproductos);
            this.Controls.Add(this.flpTolvas);
            this.Controls.Add(this.lblSubproducto);
            this.Controls.Add(this.lblNombreProducto);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.lblDescripcionProducto);
            this.Controls.Add(this.txtDescripcion);
            this.Controls.Add(this.txtSKU);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmABCEmpaquesSubproductos";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmABCEmpaquesSubproductos_FormClosing);
            this.Load += new System.EventHandler(this.frmABCEmpaquesSubproductos_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbbSubproductos;
        private System.Windows.Forms.Label lblSubproducto;
        private System.Windows.Forms.Label lblNombreProducto;
        private System.Windows.Forms.Label lblDescripcionProducto;
        private System.Windows.Forms.TextBox txtSKU;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.FlowLayoutPanel flpTolvas;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Label lblTolva;
    }
}