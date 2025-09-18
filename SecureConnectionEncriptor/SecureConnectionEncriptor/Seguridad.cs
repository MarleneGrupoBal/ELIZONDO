using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SecureConnectionEncriptor
{
    public partial class Seguridad : Form
    {
        public Seguridad()
        {
            InitializeComponent();
        }

        private void Seguridad_Load(object sender, EventArgs e)
        {
            RegistroSeguro.AsegurarClaveInicial();
        }

        private void btnEncriptar_Click(object sender, EventArgs e)
        {
            string texto = txtOriginal.Text;
            string clave = RegistroSeguro.ObtenerClave();

            string cifrado = CryptoHelper.Encriptar(texto, clave);
            txtEncriptado.Text = cifrado;
        }

        private void btnDesencriptar_Click(object sender, EventArgs e)
        {
            string cifrado = txtEncriptado.Text;
            string clave = RegistroSeguro.ObtenerClave();

            try
            {
                string descifrado = CryptoHelper.Desencriptar(cifrado, clave);
                txtDesencriptado.Text = descifrado;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al desencriptar: " + ex.Message);
            }
        }
    }
}
