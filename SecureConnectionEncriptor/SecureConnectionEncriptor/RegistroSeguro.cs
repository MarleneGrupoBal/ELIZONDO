using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using Microsoft.Win32;

public class RegistroSeguro
{
    private static readonly string RutaRegistro = @"HKEY_CURRENT_USER\Software\SecureApp";
    private static readonly string ClaveNombre = "LlaveSecreta";

    public static void GuardarClave(string clave)
    {
        byte[] datos = Encoding.UTF8.GetBytes(clave);
        byte[] cifrado = ProtectedData.Protect(datos, null, DataProtectionScope.CurrentUser);
        Registry.SetValue(RutaRegistro, ClaveNombre, Convert.ToBase64String(cifrado));
    }

    public static string ObtenerClave()
    {
        string base64 = (string)Registry.GetValue(RutaRegistro, ClaveNombre, null);
        if (base64 == null) return null;

        byte[] cifrado = Convert.FromBase64String(base64);
        byte[] plano = ProtectedData.Unprotect(cifrado, null, DataProtectionScope.CurrentUser);
        return Encoding.UTF8.GetString(plano);
    }

    public static void AsegurarClaveInicial()
    {
        if (ObtenerClave() == null)
        {
            GuardarClave("MiClavePorDefecto_123!");
        }
    }
}
