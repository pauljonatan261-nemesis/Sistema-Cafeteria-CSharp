using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace FormCRUDB
{
    public class Conexion
    {
        // Lee la cadena "CafeteriaDB" configurada en el App.config
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["CafeteriaDB"].ConnectionString;

        public static SqlConnection ObtenerConexion()
        {
            SqlConnection conn = new SqlConnection(cadenaConexion);
            conn.StateChange += (sender, e) =>
            {
                if (e.CurrentState == ConnectionState.Open)
                {
                    PropagarContextoUsuario((SqlConnection)sender);
                }
            };
            return conn;
        }

        private static void PropagarContextoUsuario(SqlConnection connAbierta)
        {
            using (SqlCommand cmd = new SqlCommand("sp_set_session_context", connAbierta))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@key", "IdUsuario");
                cmd.Parameters.AddWithValue("@value",
                    SesionActual.EstaAutenticado ? (object)SesionActual.IdUsuario : DBNull.Value);
                cmd.Parameters.AddWithValue("@read_only", false);
                cmd.ExecuteNonQuery();
            }
        }
    }
}