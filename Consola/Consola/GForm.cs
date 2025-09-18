using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Consola
{
    public class GForm : System.Windows.Forms.Form
    {
        // declara dos colores para degradado linear
        private Color cLeft;
        private Color cRight;

        // propiedad para el color inicial del degradado
        public Color BeginColor
        {
            get
            {
                return cLeft;
            }
            set
            {
                cLeft = value;
            }
        }

        // propiedad para el color final del degradado
        public Color EndColor
        {
            get
            {
                return cRight;
            }
            set
            {
                cRight = value;
            }
        }

        public GForm()
        {
            // Colores por defecto
            cLeft = Color.LightBlue;
            cRight = Color.FromArgb(70, 130, 180);
        }

        protected override void OnPaint(System.Windows.Forms.PaintEventArgs e)
        {
            // declara linear gradient brush para llenar el fondo del form
            LinearGradientBrush GBrush = new LinearGradientBrush(new Point(0, 0), new Point(0, this.Height), cLeft, cRight);
            Rectangle rect = new Rectangle(0, 0, this.Width, this.Height);

            // llena con degradado 
            e.Graphics.FillRectangle(GBrush, rect);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // GForm
            // 
            this.ClientSize = new System.Drawing.Size(292, 266);
            this.Name = "GForm";
            this.Load += new System.EventHandler(this.GForm_Load);
            this.ResumeLayout(false);

        }

        private void GForm_Load(object sender, EventArgs e)
        {

        }
    }
}
