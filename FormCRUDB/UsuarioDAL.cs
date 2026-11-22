using System;
using System.Data.SqlClient;

namespace FormCRUDB
{
    public class UsuarioDAL
    {
        public static bool ValidarLogin(string nombreUsuario, string passwordPlano)
        {
            using (SqlConnection conn = Conexion.ObtenerConexion())
            {
                string sql = @"SELECT Id_usuario, Nombre_completo, Nombre_usuario, Password_hash, Rol, Activo
                               FROM Usuarios
                               WHERE Nombre_usuario = @Usuario";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Usuario", nombreUsuario.Trim());
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        bool activo = Convert.ToBoolean(reader["Activo"]);
                        if (!activo)
                            return false;

                        string hashAlmacenado = reader["Password_hash"].ToString();
                        if (!SeguridadHelper.VerificarPassword(passwordPlano, hashAlmacenado))
                            return false;

                        SesionActual.IniciarSesion(
                            Convert.ToInt32(reader["Id_usuario"]),
                            reader["Nombre_completo"].ToString(),
                            reader["Nombre_usuario"].ToString(),
                            reader["Rol"].ToString()
                        );

                        return true;
                    }
                }
            }
        }

        // Método auxiliar opcional por si deseas crear nuevos empleados desde administración
        public static bool RegistrarUsuario(string nombreCompleto, string nombreUsuario, string passwordPlano, string rol)
        {
            using (SqlConnection conn = Conexion.ObtenerConexion())
            {
                conn.Open();

                int nuevoId = 1;
                using (SqlCommand cmdId = new SqlCommand("SELECT ISNULL(MAX(Id_usuario), 0) + 1 FROM Usuarios", conn))
                {
                    nuevoId = Convert.ToInt32(cmdId.ExecuteScalar());
                }

                string hashSeguro = SeguridadHelper.GenerarHashPassword(passwordPlano);
                string sql = @"INSERT INTO Usuarios (Id_usuario, Nombre_completo, Nombre_usuario, Password_hash, Rol, Activo)
                               VALUES (@Id, @NombreCompleto, @Usuario, @Hash, @Rol, 1)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", nuevoId);
                    cmd.Parameters.AddWithValue("@NombreCompleto", nombreCompleto.Trim());
                    cmd.Parameters.AddWithValue("@Usuario", nombreUsuario.Trim());
                    cmd.Parameters.AddWithValue("@Hash", hashSeguro);
                    cmd.Parameters.AddWithValue("@Rol", rol);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}