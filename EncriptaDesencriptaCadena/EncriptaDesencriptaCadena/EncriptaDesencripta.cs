using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace EncriptaDesencriptaCadena
{
    public partial class EncriptaDesencripta : Form
    {
        public EncriptaDesencripta()
        {
            InitializeComponent();
        }

        private void EncriptaDesencripta_Load(object sender, EventArgs e)
        {

        }

        private void btnEncripta_Click(object sender, EventArgs e)
        {
            string originalConnStr = txtCadenaEncripta.Text;
            string key = txtLlave.Text;
            string encrypted = Encrypt(originalConnStr, key);
            txtResultadoEncripta.Text = encrypted;
        }

        // Encriptar texto plano
        public static string Encrypt(string plainText, string key)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(key.PadRight(32));
            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.Mode = CipherMode.ECB;
                aes.Padding = PaddingMode.PKCS7;

                ICryptoTransform encryptor = aes.CreateEncryptor();
                byte[] inputBytes = Encoding.UTF8.GetBytes(plainText);
                byte[] encrypted = encryptor.TransformFinalBlock(inputBytes, 0, inputBytes.Length);
                return Convert.ToBase64String(encrypted);
            }
        }

        // Desencriptar texto cifrado
        public static string Decrypt(string cipherText, string key)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(key.PadRight(32));
            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.Mode = CipherMode.ECB;
                aes.Padding = PaddingMode.PKCS7;

                ICryptoTransform decryptor = aes.CreateDecryptor();
                byte[] cipherBytes = Convert.FromBase64String(cipherText);
                byte[] decrypted = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
                return Encoding.UTF8.GetString(decrypted);
            }
        }

        private void btnDesencripta_Click(object sender, EventArgs e)
        {
            string originalConnStrEncrypted = txtCadenaDesencripta.Text;
            string key = txtLlave.Text;
            string Desencripta = Decrypt(originalConnStrEncrypted, key);
            txtResultadoDesencripta.Text = Desencripta;
        }
    }
}
