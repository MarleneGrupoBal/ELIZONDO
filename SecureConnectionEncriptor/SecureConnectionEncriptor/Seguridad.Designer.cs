namespace SecureConnectionEncriptor
{
    partial class Seguridad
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
            this.txtOriginal = new System.Windows.Forms.TextBox();
            this.txtEncriptado = new System.Windows.Forms.TextBox();
            this.txtDesencriptado = new System.Windows.Forms.TextBox();
            this.lblOriginal = new System.Windows.Forms.Label();
            this.lblEncriptado = new System.Windows.Forms.Label();
            this.lblDesencriptado = new System.Windows.Forms.Label();
            this.btnEncriptar = new System.Windows.Forms.Button();
            this.btnDesencriptar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtOriginal
            // 
            this.txtOriginal.Location = new System.Drawing.Point(63, 56);
            this.txtOriginal.Multiline = true;
            this.txtOriginal.Name = "txtOriginal";
            this.txtOriginal.Size = new System.Drawing.Size(266, 166);
            this.txtOriginal.TabIndex = 5;
            // 
            // txtEncriptado
            // 
            this.txtEncriptado.Location = new System.Drawing.Point(389, 56);
            this.txtEncriptado.Multiline = true;
            this.txtEncriptado.Name = "txtEncriptado";
            this.txtEncriptado.Size = new System.Drawing.Size(266, 166);
            this.txtEncriptado.TabIndex = 6;
            // 
            // txtDesencriptado
            // 
            this.txtDesencriptado.Location = new System.Drawing.Point(723, 56);
            this.txtDesencriptado.Multiline = true;
            this.txtDesencriptado.Name = "txtDesencriptado";
            this.txtDesencriptado.Size = new System.Drawing.Size(266, 166);
            this.txtDesencriptado.TabIndex = 7;
            // 
            // lblOriginal
            // 
            this.lblOriginal.AutoSize = true;
            this.lblOriginal.Location = new System.Drawing.Point(161, 24);
            this.lblOriginal.Name = "lblOriginal";
            this.lblOriginal.Size = new System.Drawing.Size(62, 20);
            this.lblOriginal.TabIndex = 8;
            this.lblOriginal.Text = "Original";
            // 
            // lblEncriptado
            // 
            this.lblEncriptado.AutoSize = true;
            this.lblEncriptado.Location = new System.Drawing.Point(481, 24);
            this.lblEncriptado.Name = "lblEncriptado";
            this.lblEncriptado.Size = new System.Drawing.Size(86, 20);
            this.lblEncriptado.TabIndex = 9;
            this.lblEncriptado.Text = "Encriptado";
            // 
            // lblDesencriptado
            // 
            this.lblDesencriptado.AutoSize = true;
            this.lblDesencriptado.Location = new System.Drawing.Point(808, 24);
            this.lblDesencriptado.Name = "lblDesencriptado";
            this.lblDesencriptado.Size = new System.Drawing.Size(113, 20);
            this.lblDesencriptado.TabIndex = 10;
            this.lblDesencriptado.Text = "Desencriptado";
            // 
            // btnEncriptar
            // 
            this.btnEncriptar.Location = new System.Drawing.Point(227, 244);
            this.btnEncriptar.Name = "btnEncriptar";
            this.btnEncriptar.Size = new System.Drawing.Size(266, 40);
            this.btnEncriptar.TabIndex = 11;
            this.btnEncriptar.Text = "ENCRIPTAR";
            this.btnEncriptar.UseVisualStyleBackColor = true;
            this.btnEncriptar.Click += new System.EventHandler(this.btnEncriptar_Click);
            // 
            // btnDesencriptar
            // 
            this.btnDesencriptar.Location = new System.Drawing.Point(556, 244);
            this.btnDesencriptar.Name = "btnDesencriptar";
            this.btnDesencriptar.Size = new System.Drawing.Size(266, 40);
            this.btnDesencriptar.TabIndex = 12;
            this.btnDesencriptar.Text = "DESENCRIPTAR";
            this.btnDesencriptar.UseVisualStyleBackColor = true;
            this.btnDesencriptar.Click += new System.EventHandler(this.btnDesencriptar_Click);
            // 
            // Seguridad
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 312);
            this.Controls.Add(this.btnEncriptar);
            this.Controls.Add(this.btnDesencriptar);
            this.Controls.Add(this.lblDesencriptado);
            this.Controls.Add(this.lblEncriptado);
            this.Controls.Add(this.lblOriginal);
            this.Controls.Add(this.txtDesencriptado);
            this.Controls.Add(this.txtOriginal);
            this.Controls.Add(this.txtEncriptado);
            this.Name = "Seguridad";
            this.ShowIcon = false;
            this.Text = "SEGURIDAD";
            this.Load += new System.EventHandler(this.Seguridad_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtOriginal;
        private System.Windows.Forms.TextBox txtEncriptado;
        private System.Windows.Forms.TextBox txtDesencriptado;
        private System.Windows.Forms.Label lblOriginal;
        private System.Windows.Forms.Label lblEncriptado;
        private System.Windows.Forms.Label lblDesencriptado;
        private System.Windows.Forms.Button btnEncriptar;
        private System.Windows.Forms.Button btnDesencriptar;
    }
}

