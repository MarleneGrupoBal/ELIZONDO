using System.Configuration;
using System.Data.SqlClient;
using System.Security;
using Microsoft.Win32;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Data;
using System.Collections.Generic;

namespace Elizondo.DAL
{
    public static class ConexionSQL
    {
        public static SqlConnection ObtenerConexion()
        {
            string cadena = "Data Source=DESKTOP-HVE0B8N\\SQLEXPRESS2014;Initial Catalog=Elizondo;Integrated Security=SSPI"; //ObtenerCadenaConexion();
            return new SqlConnection(cadena);
        }

        private static string ObtenerCadenaConexion()
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Elizondo"))
            {
                if (key == null)
                    throw new Exception("No se encontró la cadena en el Registry.");

                byte[] encrypted = (byte[])key.GetValue("CadenaConexion");
                if (encrypted == null)
                    throw new Exception("Valor CadenaConexion no encontrado.");

                byte[] decrypted = ProtectedData.Unprotect(encrypted, null, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(decrypted);
            }
        }

        /// <summary>
        /// Ejecuta un stored procedure dependiendo del tipo y devuelve un DataTable con los resultados.
        /// </summary>
        public static DataTable ObtenerDetalle(int id)
        {
            string storedProcedure;

            // Mapeo de tipos a procedimientos almacenados
            switch (id)
            {
                case 1: //Producto
                    storedProcedure = "sp_Recupera_Productos";
                    break;
                case 2: //Microingrediente
                    storedProcedure = "sp_Recupera_Microingredientes";
                    break;
                case 3: //Item
                    storedProcedure = "sp_Recupera_Items";
                    break;
                case 4: //ACM
                    storedProcedure = "sp_Recupera_ACMs";
                    break;
                case 5: //Empaque
                    storedProcedure = "sp_Recupera_Empaques";
                    break;
                case 6: //Subproducto
                    storedProcedure = "sp_Recupera_Subproductos";
                    break;
                case 7: //Empaque Subproducto
                    storedProcedure = "sp_Recupera_Empaques_Subproductos";
                    break;
                default:
                    throw new ArgumentException("No válido: " + id);
            }

            using (SqlConnection conn = ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(storedProcedure, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                //Cuando se requieran enviar parámetros
                //cmd.Parameters.AddWithValue("@id", id);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                return dt;
            }
        }

        public static DataTable ObtenerProducto(int idProducto)
        {
            using (SqlConnection conn = ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_ObtenerProducto", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_producto", idProducto);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable ObtenerMicroingredientes(int idProducto)
        {
            using (SqlConnection conn = ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_ObtenerMicroingredientesPorProducto", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_producto", idProducto);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable ObtenerDesviadores(int idProducto)
        {
            using (SqlConnection conn = ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_ObtenerDesviadoresPorProducto", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_producto", idProducto);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        #region ABCProductos

        public static int GuardarProducto(string nombre, string descripcion)
        {
            int idProducto = 0;
            using (SqlConnection conn = ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Insertar_Producto", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@descripcion", descripcion);
                SqlParameter outputId = new SqlParameter("@id_producto", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outputId);

                conn.Open();
                cmd.ExecuteNonQuery();
                idProducto = Convert.ToInt32(outputId.Value);
            }
            return idProducto;
        }

        public static String GuardarMicroingredientePorProducto(int idProducto, int idMicroingrediente, float dosis, int idUnidad)
        {
            try
            {
                using (SqlConnection conn = ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand("sp_Insertar_Microingrediente_Por_Producto", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@id_producto", idProducto);
                    cmd.Parameters.AddWithValue("@id_microingrediente", idMicroingrediente);
                    cmd.Parameters.AddWithValue("@dosis", dosis);
                    cmd.Parameters.AddWithValue("@id_unidad", idUnidad);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return "";
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public static String ModificarMicroingredientePorProducto(int idProductoMicroingrediente, float dosis, int idUnidad)
        {
            try
            {
                using (SqlConnection conn = ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand("sp_Modificar_Microingrediente_Por_Producto", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@id_producto_microingrediente", idProductoMicroingrediente);
                    cmd.Parameters.AddWithValue("@dosis", dosis);
                    cmd.Parameters.AddWithValue("@id_unidad", idUnidad);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return "";
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public static String ModificarProducto(int id_producto, string nombre, string descripcion)
        {
            try
            {
                using (SqlConnection conn = ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand("sp_Modificar_Producto", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@descripcion", descripcion);
                    cmd.Parameters.AddWithValue("@id_producto", id_producto);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return "";
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public static void EliminaProducto(int id_producto)
        {
            using (SqlConnection conn = ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Eliminar_Producto", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_producto", id_producto);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void EliminaMicroingredienteProducto(int id_producto_microingrediente)
        {
            using (SqlConnection conn = ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Eliminar_Microingrediente_Producto", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_microingrediente_producto", id_producto_microingrediente);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void EliminaDesviadorProducto(int id_producto_desviador)
        {
            using (SqlConnection conn = ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Eliminar_Desviador_Producto", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_producto_desviador", id_producto_desviador);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static DataTable RecuperaMicroingredientesCombo(int idProducto)
        {
            using (SqlConnection conn = ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("sp_Recupera_Microingredientes_Disponibles", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_producto", idProducto);

                    DataTable dt = new DataTable();

                    try
                    {
                        conn.Open();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                    catch (SqlException sqlEx)
                    {
                        // Puedes loggear el error o relanzarlo para que lo maneje la capa superior (UI o lógica de negocio)
                        throw new ApplicationException("Error al recuperar microingredientes disponibles desde la base de datos.", sqlEx);
                    }

                    return dt;
                }
            }
        }

        public static DataTable RecuperaHarinasSecundariasCombo()
        {
            using (SqlConnection conn = ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("sp_ObtenerHarinasSinHarina1", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    DataTable dt = new DataTable();

                    try
                    {
                        conn.Open();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                    catch (SqlException sqlEx)
                    {
                        // Puedes loggear el error o relanzarlo para que lo maneje la capa superior (UI o lógica de negocio)
                        throw new ApplicationException("Error al recuperar microingredientes disponibles desde la base de datos.", sqlEx);
                    }

                    return dt;
                }
            }
        }

        public static DataTable RecuperaDesviadoresCombo(int idProducto, int idHarina)
        {
            using (SqlConnection conn = ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("sp_Recupera_Desviadores_por_Harina", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_producto", idProducto);
                    cmd.Parameters.AddWithValue("@id_harina", idHarina);

                    DataTable dt = new DataTable();

                    try
                    {
                        conn.Open();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                    catch (SqlException sqlEx)
                    {
                        // Puedes loggear el error o relanzarlo para que lo maneje la capa superior (UI o lógica de negocio)
                        throw new ApplicationException("Error al recuperar desviadores disponibles desde la base de datos.", sqlEx);
                    }

                    return dt;
                }
            }
        }

        public static DataTable RecuperaHaciaQueDesviadorCombo(int idHarina)
        {
            using (SqlConnection conn = ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("sp_Recupera_Hacia_que_Desviador", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_harina", idHarina);

                    DataTable dt = new DataTable();

                    try
                    {
                        conn.Open();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                    catch (SqlException sqlEx)
                    {
                        // Puedes loggear el error o relanzarlo para que lo maneje la capa superior (UI o lógica de negocio)
                        throw new ApplicationException("Error al recuperar harinas disponibles desde la base de datos.", sqlEx);
                    }

                    return dt;
                }
            }
        }

        public static DataTable RecuperaUnidadesCombo()
        {
            using (SqlConnection conn = ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("sp_Recupera_Unidades_Combo", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    DataTable dt = new DataTable();

                    try
                    {
                        conn.Open();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                    catch (SqlException sqlEx)
                    {
                        // Puedes loggear el error o relanzarlo para que lo maneje la capa superior (UI o lógica de negocio)
                        throw new ApplicationException("Error al recuperar unidades desde la base de datos.", sqlEx);
                    }

                    return dt;
                }
            }
        }

        public static DataTable ObtenerProductoMicroingrediente(int idProductoMicroingrediente) 
        {
            using (SqlConnection conn = ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Recupera_Producto_Microingrediente", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_producto_microingrediente", idProductoMicroingrediente);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }        
        }

        public static void EliminarDesviadoresPorProducto(int idProducto)
        {
            using (SqlConnection conn = ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("sp_EliminarDesviadoresPorProducto", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_producto", idProducto);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static DataTable RecuperaDesviadoresDisponibles(int idProducto, int idHarina)
        {
            using (SqlConnection conn = ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("sp_Recupera_Desviadores_Disponibles", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_producto", idProducto);
                    cmd.Parameters.AddWithValue("@id_harina", idHarina);

                    DataTable dt = new DataTable();

                    try
                    {
                        conn.Open();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                    catch (SqlException sqlEx)
                    {
                        // Puedes loggear el error o relanzarlo para que lo maneje la capa superior (UI o lógica de negocio)
                        throw new ApplicationException("Error al recuperar desviadores disponibles desde la base de datos.", sqlEx);
                    }

                    return dt;
                }
            }
        }

        public static String GuardaHarinaSecundariaProducto(int idProducto, int idParametro, int idHarinaSecundaria)
        {
            try
            {
                using (SqlConnection conn = ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand("sp_Inserta_Desviador_Seleccionado", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@id_producto", idProducto);  
                    cmd.Parameters.AddWithValue("@id_parametro", idParametro);
                    cmd.Parameters.AddWithValue("@id_harina_secundaria", idHarinaSecundaria);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return "";
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public static String CambiaHarinaDesviador(int id_producto_desviador, string HarinaSecundaria)
        {
            try
            {
                using (SqlConnection conn = ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand("sp_Cambia_Harina_Desviador", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_producto_desviador", id_producto_desviador);
                    cmd.Parameters.AddWithValue("@harina_secundaria", HarinaSecundaria);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return "";
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        #endregion
    }

    public class MicroingredienteDAL
    {
        public static DataTable ObtenerMotores()
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Recupera_Motores", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static int GuardarMicroingrediente(string nombre, string descripcion, int idMotor)
        {
            int idMicroingrediente = 0;
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Insertar en tabla Microingrediente
                        using (SqlCommand cmd = new SqlCommand("sp_Inserta_Microingrediente", conn, tran))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@nombre", nombre);
                            cmd.Parameters.AddWithValue("@descripcion", descripcion);
                            SqlParameter outputId = new SqlParameter("@id_microingrediente", SqlDbType.Int) { Direction = ParameterDirection.Output }; // [cite: 48, 50, 51]
                            cmd.Parameters.Add(outputId);
                            cmd.ExecuteNonQuery();
                            idMicroingrediente = Convert.ToInt32(outputId.Value); // [cite: 128]
                        }

                        // 2. Insertar en tabla Microingrediente_Motor
                        using (SqlCommand cmdMotor = new SqlCommand("sp_Inserta_Microingrediente_Motor", conn, tran))
                        {
                            cmdMotor.CommandType = CommandType.StoredProcedure;
                            cmdMotor.Parameters.AddWithValue("@id_microingrediente", idMicroingrediente);
                            cmdMotor.Parameters.AddWithValue("@id_motor", idMotor);
                            cmdMotor.ExecuteNonQuery();
                        }
                        
                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw; // Re-lanza la excepción
                    }
                }
            }
            return idMicroingrediente;
        }

        public static void ActualizarMicroingrediente(int idMicroingrediente, string nombre, string descripcion, int idMotor) // [cite: 164]
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                         // 1. Actualizar tabla Microingrediente
                        using (SqlCommand cmd = new SqlCommand("sp_Modifica_Microingrediente", conn, tran)) // [cite: 97]
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@id_microingrediente", idMicroingrediente);
                            cmd.Parameters.AddWithValue("@nombre", nombre);
                            cmd.Parameters.AddWithValue("@descripcion", descripcion);
                            cmd.ExecuteNonQuery();
                        }
                        
                        // 2. Actualizar tabla Microingrediente_Motor
                        using (SqlCommand cmdMotor = new SqlCommand("sp_Modifica_Microingrediente_Motor", conn, tran))
                        {
                            cmdMotor.CommandType = CommandType.StoredProcedure;
                            cmdMotor.Parameters.AddWithValue("@id_microingrediente", idMicroingrediente);
                            cmdMotor.Parameters.AddWithValue("@id_motor", idMotor);
                            cmdMotor.ExecuteNonQuery();
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        public static DataTable RecuperarInfoMicroingrediente(int idMicroingrediente) // [cite: 161]
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Recupera_Microingrediente_Por_Id", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_microingrediente", idMicroingrediente);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable ObtenerFrecuencias(int idMicroingrediente) // [cite: 162]
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Recupera_Frecuencias_Por_Microingrediente", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_microingrediente", idMicroingrediente);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static void GuardarFrecuencia(int idMicroingrediente, double frecuencia, double dosificacion) // [cite: 135]
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Inserta_Frecuencia", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_microingrediente", idMicroingrediente);
                cmd.Parameters.AddWithValue("@frecuencia", frecuencia);
                cmd.Parameters.AddWithValue("@dosificacion_g_min", dosificacion);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void ActualizarFrecuencia(int idFrecuencia, double frecuencia, double dosificacion) // [cite: 152]
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Modifica_Frecuencia", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_frecuencia_peso", idFrecuencia);
                cmd.Parameters.AddWithValue("@frecuencia", frecuencia);
                cmd.Parameters.AddWithValue("@dosificacion_g_min", dosificacion);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void EliminarFrecuencia(int idFrecuencia)
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Elimina_Frecuencia", conn)) // [cite: 98]
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_frecuencia_peso", idFrecuencia);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void EliminaMicroingrediente(int idMicroingrediente)
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Eliminar_Microingrediente", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_microingrediente", idMicroingrediente);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }

    public class ItemDAL
    {
        public static void EliminaACMItem(int id_item_acm)
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Eliminar_Item_ACM", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_item_acm", id_item_acm);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static String ModificarACMPorItem(int idItemACM, float dosis, int idUnidad)
        {
            try
            {
                using (SqlConnection conn = ConexionSQL.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand("sp_Modificar_ACM_Por_Item", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@id_item_acm", idItemACM);
                    cmd.Parameters.AddWithValue("@dosis_diluida", dosis);
                    cmd.Parameters.AddWithValue("@id_unidad", idUnidad);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return "";
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public static String GuardarACMPorItem(int idItem, int idACM, float dosis, int idUnidad)
        {
            try
            {
                using (SqlConnection conn = ConexionSQL.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand("sp_Insertar_ACM_Por_Item", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@id_item", idItem);
                    cmd.Parameters.AddWithValue("@id_acm", idACM);
                    cmd.Parameters.AddWithValue("@dosis_diluida", dosis);
                    cmd.Parameters.AddWithValue("@id_unidad", idUnidad);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return "";
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public static DataTable ObtenerItemACM(int idItemACM)
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Recupera_Item_ACM", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_item_acm", idItemACM);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable RecuperaACMsCombo(int idItem)
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("sp_Recupera_ACMs_Disponibles", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_item", idItem);

                    DataTable dt = new DataTable();

                    try
                    {
                        conn.Open();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                    catch (SqlException sqlEx)
                    {
                        // Puedes loggear el error o relanzarlo para que lo maneje la capa superior (UI o lógica de negocio)
                        throw new ApplicationException("Error al recuperar microingredientes disponibles desde la base de datos.", sqlEx);
                    }

                    return dt;
                }
            }
        }

        public static void EliminaProductoItem(int id_item_producto)
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Eliminar_Producto_item", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_item_producto", id_item_producto);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static String ModificarProductoPorItem(int idItemProducto, float porcentaje)
        {
            try
            {
                using (SqlConnection conn = ConexionSQL.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand("sp_Modificar_Producto_Por_Item", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@id_item_producto", idItemProducto);
                    cmd.Parameters.AddWithValue("@porcentaje", porcentaje);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return "";
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public static String GuardarProductoPorItem(int idItem, int idProducto, float porcentaje)
        {
            try
            {
                using (SqlConnection conn = ConexionSQL.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand("sp_Insertar_Producto_Por_Item", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@id_item", idItem);
                    cmd.Parameters.AddWithValue("@id_producto", idProducto);
                    cmd.Parameters.AddWithValue("@porcentaje", porcentaje);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return "";
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public static DataTable ObtenerItemProducto(int idItemProducto)
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Recupera_Item_Producto", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_item_producto", idItemProducto);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable RecuperaProductosCombo(int idItem)
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("sp_Recupera_Productos_Disponibles", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_item", idItem);

                    DataTable dt = new DataTable();

                    try
                    {
                        conn.Open();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                    catch (SqlException sqlEx)
                    {
                        // Puedes loggear el error o relanzarlo para que lo maneje la capa superior (UI o lógica de negocio)
                        throw new ApplicationException("Error al recuperar microingredientes disponibles desde la base de datos.", sqlEx);
                    }

                    return dt;
                }
            }
        }

        public static String ModificarItem(int id_item, string nombre, string descripcion)
        {
            try
            {
                using (SqlConnection conn = ConexionSQL.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand("sp_Modificar_Item", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@descripcion", descripcion);
                    cmd.Parameters.AddWithValue("@id_item", id_item);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return "";
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public static int GuardarItem(string nombre, string descripcion)
        {
            int idItem = 0;
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Insertar_Item", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@descripcion", descripcion);
                SqlParameter outputId = new SqlParameter("@id_item", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outputId);

                conn.Open();
                cmd.ExecuteNonQuery();
                idItem = Convert.ToInt32(outputId.Value);
            }
            return idItem;
        }

        public static DataTable ObtenerItem(int idItem)
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_ObtenerItem", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_item", idItem);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable ObtenerProductos(int idItem)
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_ObtenerProductosPorItem", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_item", idItem);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable ObtenerACMs(int idItem)
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_ObtenerACMsPorItem", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_item", idItem);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static void EliminaItem(int idItem)
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Eliminar_Item", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_item", idItem);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }

    public class ACMDAL
    {
        public static int Insertar(string nombre, string codigo, string descripcion)
        {
            using (SqlConnection cn = ConexionSQL.ObtenerConexion())
            using (var cmd = new SqlCommand("dbo.sp_Inserta_ACM", cn) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@codigo", codigo);
                cmd.Parameters.AddWithValue("@descripcion", (object)descripcion ?? DBNull.Value);
                cn.Open();
                var id = (int)cmd.ExecuteScalar();
                return id;
            }
        }

        public static void Actualizar(int idAcm, string nombre, string codigo, string descripcion)
        {
            using (SqlConnection cn = ConexionSQL.ObtenerConexion())
            using (var cmd = new SqlCommand("dbo.sp_Modifica_ACM", cn) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddWithValue("@id_acm", idAcm);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@codigo", codigo);
                cmd.Parameters.AddWithValue("@descripcion", (object)descripcion ?? DBNull.Value);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void EliminaACM(int idACM)
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Eliminar_ACM", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_acm", idACM);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }

    public class EmpaqueDAL
    {
        public class ItemDTO
        {
            public int IdItem { get; set; }
            public string Nombre { get; set; }
        }

        public static List<ItemDTO> ObtenerItems()
        {
            var lista = new List<ItemDTO>();

            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Recupera_Items_Combo_Empaque", conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new ItemDTO
                        {
                            IdItem = reader.GetInt32(0),
                            Nombre = reader.GetString(1)
                        });
                    }
                }
            }

            return lista;
        }

        public static int InsertarEmpaque(string sku, string nombre, int id_queu, SqlConnection conn, SqlTransaction trans)
        {
            SqlCommand cmd = new SqlCommand("sp_InsertarEmpaque", conn, trans);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@sku", sku);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@id_queu", id_queu);

            SqlParameter output = new SqlParameter("@id_empaque", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(output);

            cmd.ExecuteNonQuery();
            return (int)output.Value;
        }

        public static void ActualizarEmpaque(int id, string sku, string nombre, int id_queu, SqlConnection conn, SqlTransaction trans)
        {
            SqlCommand cmd = new SqlCommand("sp_ActualizarEmpaque", conn, trans);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@id_empaque", id);
            cmd.Parameters.AddWithValue("@sku", sku);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@id_queu", id_queu);

            cmd.ExecuteNonQuery();
        }

        public static void EliminarEmpaqueItems(int idEmpaque, SqlConnection conn, SqlTransaction trans)
        {
            SqlCommand cmd = new SqlCommand("sp_EliminarEmpaqueItems", conn, trans);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id_empaque", idEmpaque);
            cmd.ExecuteNonQuery();
        }

        public static void InsertarEmpaqueItem(int idEmpaque, int idItem, SqlConnection conn, SqlTransaction trans)
        {
            SqlCommand cmd = new SqlCommand("sp_InsertarEmpaqueItem", conn, trans);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id_empaque", idEmpaque);
            cmd.Parameters.AddWithValue("@id_item", idItem);
            cmd.ExecuteNonQuery();
        }

        public static void EliminaEmpaque(int idEmpaque)
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Eliminar_Empaque", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_empaque", idEmpaque);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void GuardarEmpaqueConTodo(int? idEmpaque, string sku, string nombre, int idQueu, DataTable items)
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Guarda_Empaque_ConItems", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@id_empaque", idEmpaque.HasValue ? (object)idEmpaque.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@sku", sku);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@id_queu", idQueu);

                SqlParameter tvp = cmd.Parameters.AddWithValue("@items", items);
                tvp.SqlDbType = SqlDbType.Structured;
                tvp.TypeName = "dbo.ItemIDList";

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static DataTable ObtenerQueues()
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            {
                string query = "sp_Recupera_Queu";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public static List<int> ObtenerItemsPorEmpaque(int idEmpaque)
        {
            var lista = new List<int>();

            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Recupera_Items_por_Empaque", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_empaque", idEmpaque);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(reader.GetInt32(0));
                    }
                }
            }

            return lista;
        }

        public static DataRow ObtenerEmpaquePorId(int idEmpaque)
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            {
                string query = "SELECT sku, nombre, id_queu FROM Empaque WHERE id_empaque = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", idEmpaque);
                    conn.Open();

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        if (dt.Rows.Count > 0)
                            return dt.Rows[0];
                        else
                            return null;
                    }
                }
            }
        }

        public static List<int> ObtenerTolvasPorEmpaqueSubproducto(int idEmpaqueSubproducto)
        {
            var lista = new List<int>();

            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Recupera_Tolvas_por_Empaque_Subproducto", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_empaque_subproducto", idEmpaqueSubproducto);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(reader.GetInt32(0));
                    }
                }
            }

            return lista;
        }
    }

    public class SubproductoDAL
    {
        public static int Insertar(string codigo, string descripcion)
        {
            using (SqlConnection cn = ConexionSQL.ObtenerConexion())
            using (var cmd = new SqlCommand("dbo.sp_Inserta_Subproducto", cn) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddWithValue("@codigo", codigo);
                cmd.Parameters.AddWithValue("@descripcion", (object)descripcion ?? DBNull.Value);
                cn.Open();
                var id = (int)cmd.ExecuteScalar();
                return id;
            }
        }

        public static void Actualizar(int idSubproducto, string codigo, string descripcion)
        {
            using (SqlConnection cn = ConexionSQL.ObtenerConexion())
            using (var cmd = new SqlCommand("dbo.sp_Modifica_Subproducto", cn) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddWithValue("@id_subproducto", idSubproducto);
                cmd.Parameters.AddWithValue("@codigo", codigo);
                cmd.Parameters.AddWithValue("@descripcion", (object)descripcion ?? DBNull.Value);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void EliminaSubproducto(int idSubproducto)
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Eliminar_Subproducto", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_subproducto", idSubproducto);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }

    public class EmpaqueSubproductoDAL
    {
        public class TolvaDTO
        {
            public int IdTolva { get; set; }
            public string Nombre { get; set; }
        }

        public static List<TolvaDTO> ObtenerTolvas()
        {
            var lista = new List<TolvaDTO>();

            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Recupera_Tolvas_CheckList", conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new TolvaDTO
                        {
                            IdTolva = reader.GetInt32(0),
                            Nombre = reader.GetString(1)
                        });
                    }
                }
            }

            return lista;
        }

        public static DataTable RecuperaSubproductoCombo()
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Recupera_Subproductos_Combo", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static List<int> ObtenerTolvasPorEmpaqueSubproducto(int idEmpaqueSubproducto)
        {
            var lista = new List<int>();

            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Recupera_Tolvas_por_Empaque_Subproducto", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_empaque_subproducto", idEmpaqueSubproducto);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(reader.GetInt32(0));
                    }
                }
            }

            return lista;
        }

        public static void EliminaEmpaqueSubproducto(int idEmpaqueSubproducto)
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Eliminar_Empaque_Subproducto", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_empaque_subproducto", idEmpaqueSubproducto);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void GuardarEmpaqueSubproductoConTodo(int? idEmpaqueSubproducto, string sku, string nombre, int idSubproducto, DataTable tolvas)
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Guarda_EmpaqueSubproducto_ConSubproductoYTolvas", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@id_empaque_subproducto", idEmpaqueSubproducto.HasValue ? (object)idEmpaqueSubproducto.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@sku", sku);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@id_subproducto", idSubproducto);

                SqlParameter tvp = cmd.Parameters.AddWithValue("@tolvas", tolvas);
                tvp.SqlDbType = SqlDbType.Structured;
                tvp.TypeName = "dbo.TolvaIDList";

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }

    public class TransferenciasDAL
    {
        public static DataTable ObtenerItems()
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Recupera_Items_Combo", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable ObtenerItemsCombo(int idItem)
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Recupera_Items_Transferencias", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                //Cuando se requieran enviar parámetros
                cmd.Parameters.AddWithValue("@id_item", idItem);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                return dt;
            }
        }

        public static DataTable ObtenerTolvasOrigenDisponibles(int idItem)
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Recupera_Tolvas_Origen_Disponibles", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                //Cuando se requieran enviar parámetros
                cmd.Parameters.AddWithValue("@id_item", idItem);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                return dt;
            }
        }

        public static DataTable ObtenerTolvasDestinoDisponibles(string Lote)
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Recupera_Tolvas_Destino_Disponibles", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                //Cuando se requieran enviar parámetros
                cmd.Parameters.AddWithValue("@lote", Lote);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                return dt;
            }
        }

        public static string RecuperaLoteFormateado(string item)
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (var cmd = new SqlCommand("sp_RecuperaLoteFormateado", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // @item (ajusta el tipo si tu columna no es INT)
                cmd.Parameters.Add("@item", SqlDbType.Char).Value = item;

                // @lote_out (salida)
                var pOut = cmd.Parameters.Add("@lote_out", SqlDbType.VarChar, 20);
                pOut.Direction = ParameterDirection.Output;

                conn.Open();
                cmd.ExecuteNonQuery();

                // Lee el valor de salida
                object val = pOut.Value;
                return (val == DBNull.Value || val == null) ? null : Convert.ToString(val);
            }
        }

        public static String GuardarTareaTransferencia(double lote,string referencia,int idItem,string item, string tolvas_origen,string tolvas_destino, int cantidad,int tiempo,string acms)
        {
            try
            {
                using (SqlConnection conn = ConexionSQL.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand("sp_Inserta_Tarea_Transferencia", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@lote", lote);
                    cmd.Parameters.AddWithValue("@referencia", referencia);
                    cmd.Parameters.AddWithValue("@id_item", idItem);
                    cmd.Parameters.AddWithValue("@item", item);
                    cmd.Parameters.AddWithValue("@tolvas_origen", tolvas_origen);
                    cmd.Parameters.AddWithValue("@tolvas_destino", tolvas_destino);
                    cmd.Parameters.AddWithValue("@cantidad", cantidad);
                    cmd.Parameters.AddWithValue("@tiempo", tiempo);
                    cmd.Parameters.AddWithValue("@acms", acms);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return "";
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public static DataTable ObtenerTareaActiva()
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Recupera_Tarea_Activa", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable ObtenerTareasEspera()
        {
            using (SqlConnection conn = ConexionSQL.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("sp_Recupera_Tareas_Espera", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
