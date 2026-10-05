using System;
using System.Data.SqlClient;

namespace RecaudaciónImpuestosVehiculos.Controlador
{
    public class ConeccionSQL : IDisposable
    {
        private SqlConnection conexion;
        private string connectionString;

        public ConeccionSQL()
        {
            connectionString = SecretManager.ObtenerConnectionString();
            conexion = new SqlConnection(connectionString);
        }

        public static bool HayConexionInternet()
        {
            try
            {
                using (var cliente = new System.Net.Http.HttpClient())
                {
                    cliente.Timeout = TimeSpan.FromSeconds(5);
                    var respuesta = cliente.GetAsync("https://www.google.com").GetAwaiter().GetResult();
                    return respuesta.IsSuccessStatusCode;
                }
            }
            catch
            {
                return false;
            }
        }

        public SqlConnection AbrirConexion()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    throw new InvalidOperationException("No se encontró la cadena de conexión en secrets.json.");
                }

                if (conexion == null)
                {
                    conexion = new SqlConnection(connectionString);
                }

                if (conexion.State != System.Data.ConnectionState.Open)
                {
                    conexion.Open();
                }

                return conexion;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al abrir la conexión: " + ex.Message);
            }
        }

        public void CerrarConexion()
        {
            try
            {
                if (conexion != null && conexion.State == System.Data.ConnectionState.Open)
                    conexion.Close();
            }
            catch
            {
            }
            finally
            {
                if (conexion != null)
                {
                    conexion.Dispose();
                }
            }
        }

        public void Dispose()
        {
            CerrarConexion();
            GC.SuppressFinalize(this);
        }
    }
}
