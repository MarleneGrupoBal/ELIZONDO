namespace EncriptaDesencriptaCadena
{
    partial class EncriptaDesencripta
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
            this.txtLlave = new System.Windows.Forms.TextBox();
            this.lblLlave = new System.Windows.Forms.Label();
            this.lblCadenaEncripta = new System.Windows.Forms.Label();
            this.txtCadenaEncripta = new System.Windows.Forms.TextBox();
            this.gpbEncripta = new System.Windows.Forms.GroupBox();
            this.lblResultadoEncripta = new System.Windows.Forms.Label();
            this.btnEncripta = new System.Windows.Forms.Button();
            this.txtResultadoEncripta = new System.Windows.Forms.TextBox();
            this.gpbDesencripta = new System.Windows.Forms.GroupBox();
            this.lblResultadoDesencripta = new System.Windows.Forms.Label();
            this.btnDesencripta = new System.Windows.Forms.Button();
            this.txtCadenaDesencripta = new System.Windows.Forms.TextBox();
            this.txtResultadoDesencripta = new System.Windows.Forms.TextBox();
            this.lblCadenaDesencripta = new System.Windows.Forms.Label();
            this.gpbEncripta.SuspendLayout();
            this.gpbDesencripta.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtLlave
            // 
            this.txtLlave.Location = new System.Drawing.Point(171, 35);
            this.txtLlave.Name = "txtLlave";
            this.txtLlave.Size = new System.Drawing.Size(280, 26);
            this.txtLlave.TabIndex = 0;
            // 
            // lblLlave
            // 
            this.lblLlave.AutoSize = true;
            this.lblLlave.Location = new System.Drawing.Point(25, 38);
            this.lblLlave.Name = "lblLlave";
            this.lblLlave.Size = new System.Drawing.Size(140, 20);
            this.lblLlave.TabIndex = 1;
            this.lblLlave.Text = "LLAVE PRIVADA:";
            // 
            // lblCadenaEncripta
            // 
            this.lblCadenaEncripta.AutoSize = true;
            this.lblCadenaEncripta.Location = new System.Drawing.Point(46, 43);
            this.lblCadenaEncripta.Name = "lblCadenaEncripta";
            this.lblCadenaEncripta.Size = new System.Drawing.Size(69, 20);
            this.lblCadenaEncripta.TabIndex = 2;
            this.lblCadenaEncripta.Text = "Cadena:";
            // 
            // txtCadenaEncripta
            // 
            this.txtCadenaEncripta.Location = new System.Drawing.Point(121, 43);
            this.txtCadenaEncripta.Name = "txtCadenaEncripta";
            this.txtCadenaEncripta.Size = new System.Drawing.Size(266, 26);
            this.txtCadenaEncripta.TabIndex = 3;
            // 
            // gpbEncripta
            // 
            this.gpbEncripta.Controls.Add(this.lblResultadoEncripta);
            this.gpbEncripta.Controls.Add(this.btnEncripta);
            this.gpbEncripta.Controls.Add(this.txtResultadoEncripta);
            this.gpbEncripta.Controls.Add(this.txtCadenaEncripta);
            this.gpbEncripta.Controls.Add(this.lblCadenaEncripta);
            this.gpbEncripta.Location = new System.Drawing.Point(29, 91);
            this.gpbEncripta.Name = "gpbEncripta";
            this.gpbEncripta.Size = new System.Drawing.Size(422, 339);
            this.gpbEncripta.TabIndex = 4;
            this.gpbEncripta.TabStop = false;
            this.gpbEncripta.Text = "Encripta";
            // 
            // lblResultadoEncripta
            // 
            this.lblResultadoEncripta.AutoSize = true;
            this.lblResultadoEncripta.Location = new System.Drawing.Point(29, 89);
            this.lblResultadoEncripta.Name = "lblResultadoEncripta";
            this.lblResultadoEncripta.Size = new System.Drawing.Size(86, 20);
            this.lblResultadoEncripta.TabIndex = 7;
            this.lblResultadoEncripta.Text = "Resultado:";
            // 
            // btnEncripta
            // 
            this.btnEncripta.Location = new System.Drawing.Point(121, 271);
            this.btnEncripta.Name = "btnEncripta";
            this.btnEncripta.Size = new System.Drawing.Size(266, 40);
            this.btnEncripta.TabIndex = 5;
            this.btnEncripta.Text = "ENCRIPTA";
            this.btnEncripta.UseVisualStyleBackColor = true;
            this.btnEncripta.Click += new System.EventHandler(this.btnEncripta_Click);
            // 
            // txtResultadoEncripta
            // 
            this.txtResultadoEncripta.Location = new System.Drawing.Point(121, 87);
            this.txtResultadoEncripta.Multiline = true;
            this.txtResultadoEncripta.Name = "txtResultadoEncripta";
            this.txtResultadoEncripta.Size = new System.Drawing.Size(266, 166);
            this.txtResultadoEncripta.TabIndex = 4;
            // 
            // gpbDesencripta
            // 
            this.gpbDesencripta.Controls.Add(this.lblResultadoDesencripta);
            this.gpbDesencripta.Controls.Add(this.btnDesencripta);
            this.gpbDesencripta.Controls.Add(this.txtCadenaDesencripta);
            this.gpbDesencripta.Controls.Add(this.txtResultadoDesencripta);
            this.gpbDesencripta.Controls.Add(this.lblCadenaDesencripta);
            this.gpbDesencripta.Location = new System.Drawing.Point(499, 91);
            this.gpbDesencripta.Name = "gpbDesencripta";
            this.gpbDesencripta.Size = new System.Drawing.Size(422, 339);
            this.gpbDesencripta.TabIndex = 5;
            this.gpbDesencripta.TabStop = false;
            this.gpbDesencripta.Text = "Desencripta";
            // 
            // lblResultadoDesencripta
            // 
            this.lblResultadoDesencripta.AutoSize = true;
            this.lblResultadoDesencripta.Location = new System.Drawing.Point(35, 230);
            this.lblResultadoDesencripta.Name = "lblResultadoDesencripta";
            this.lblResultadoDesencripta.Size = new System.Drawing.Size(86, 20);
            this.lblResultadoDesencripta.TabIndex = 6;
            this.lblResultadoDesencripta.Text = "Resultado:";
            // 
            // btnDesencripta
            // 
            this.btnDesencripta.Location = new System.Drawing.Point(134, 271);
            this.btnDesencripta.Name = "btnDesencripta";
            this.btnDesencripta.Size = new System.Drawing.Size(266, 40);
            this.btnDesencripta.TabIndex = 5;
            this.btnDesencripta.Text = "DESENCRIPTA";
            this.btnDesencripta.UseVisualStyleBackColor = true;
            this.btnDesencripta.Click += new System.EventHandler(this.btnDesencripta_Click);
            // 
            // txtCadenaDesencripta
            // 
            this.txtCadenaDesencripta.Location = new System.Drawing.Point(134, 40);
            this.txtCadenaDesencripta.Multiline = true;
            this.txtCadenaDesencripta.Name = "txtCadenaDesencripta";
            this.txtCadenaDesencripta.Size = new System.Drawing.Size(266, 166);
            this.txtCadenaDesencripta.TabIndex = 4;
            // 
            // txtResultadoDesencripta
            // 
            this.txtResultadoDesencripta.Location = new System.Drawing.Point(134, 227);
            this.txtResultadoDesencripta.Name = "txtResultadoDesencripta";
            this.txtResultadoDesencripta.Size = new System.Drawing.Size(266, 26);
            this.txtResultadoDesencripta.TabIndex = 3;
            // 
            // lblCadenaDesencripta
            // 
            this.lblCadenaDesencripta.AutoSize = true;
            this.lblCadenaDesencripta.Location = new System.Drawing.Point(52, 43);
            this.lblCadenaDesencripta.Name = "lblCadenaDesencripta";
            this.lblCadenaDesencripta.Size = new System.Drawing.Size(69, 20);
            this.lblCadenaDesencripta.TabIndex = 2;
            this.lblCadenaDesencripta.Text = "Cadena:";
            // 
            // EncriptaDesencripta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(953, 459);
            this.Controls.Add(this.gpbDesencripta);
            this.Controls.Add(this.gpbEncripta);
            this.Controls.Add(this.lblLlave);
            this.Controls.Add(this.txtLlave);
            this.MaximizeBox = false;
            this.Name = "EncriptaDesencripta";
            this.ShowIcon = false;
            this.Text = "Encripta / Desencripta";
            this.Load += new System.EventHandler(this.EncriptaDesencripta_Load);
            this.gpbEncripta.ResumeLayout(false);
            this.gpbEncripta.PerformLayout();
            this.gpbDesencripta.ResumeLayout(false);
            this.gpbDesencripta.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtLlave;
        private System.Windows.Forms.Label lblLlave;
        private System.Windows.Forms.Label lblCadenaEncripta;
        private System.Windows.Forms.TextBox txtCadenaEncripta;
        private System.Windows.Forms.GroupBox gpbEncripta;
        private System.Windows.Forms.Button btnEncripta;
        private System.Windows.Forms.TextBox txtResultadoEncripta;
        private System.Windows.Forms.GroupBox gpbDesencripta;
        private System.Windows.Forms.Button btnDesencripta;
        private System.Windows.Forms.TextBox txtCadenaDesencripta;
        private System.Windows.Forms.TextBox txtResultadoDesencripta;
        private System.Windows.Forms.Label lblCadenaDesencripta;
        private System.Windows.Forms.Label lblResultadoEncripta;
        private System.Windows.Forms.Label lblResultadoDesencripta;
    }
}

