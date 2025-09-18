using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Security.Cryptography;

public class CryptoHelper
{
    public static string Encriptar(string textoPlano, string Clave)
    {
        byte[] datos = Encoding.UTF8.GetBytes(textoPlano);
        byte[] key = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(Clave));
        byte[] iv = new byte[16]; // IV en ceros (para simplicidad)


        using (Aes aes = Aes.Create())
        {
            aes.Key = key;
            aes.IV = iv;

            using (MemoryStream ms = new MemoryStream())
            using (CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
            {
                cs.Write(datos, 0, datos.Length);
                cs.FlushFinalBlock();
                return Convert.ToBase64String(ms.ToArray());
            }
        }
    }


    public static string Desencriptar(string textoCifrado, string clave)
    {
        byte[] key = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(clave));
        byte[] iv = new byte[16];

        using (Aes aes = Aes.Create())
        {
            aes.Key = key;
            aes.IV = iv;

            using (MemoryStream ms = new MemoryStream(Convert.FromBase64String(textoCifrado)))
            using (var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read))
            using (var sr = new StreamReader(cs))
            {
                return sr.ReadToEnd();
            }
        }
    }
}
