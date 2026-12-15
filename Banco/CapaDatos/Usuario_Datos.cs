using System.Data;
using System.Data.SqlClient;
using Banco.Entidades;

namespace Banco.CapaDatos
{
    // Acceso a la base de datos para los usuarios.
    // Solo llama procedimientos almacenados y siempre con parametros (@...).
    public class Usuario_Datos
    {
        // Devuelve el usuario si el correo y la clave son correctos, o null si no.
        // La clave se compara cifrada dentro de sp_ValidarUsuario (HASHBYTES).
        public static Usuario ValidarUsuario(string correo, string clave)
        {
            Usuario usuario = null;

            // "using" cierra la conexion automaticamente al terminar, aunque haya un error
            using (SqlConnection Conn = DBconn.obtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_ValidarUsuario", Conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.Add(new SqlParameter("@Correo", correo));
                cmd.Parameters.Add(new SqlParameter("@Clave", clave));

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        usuario = new Usuario();
                        usuario.IdUsuario = (int)reader["IdUsuario"];
                        usuario.Correo = reader["Correo"].ToString();
                        usuario.NombreCompleto = reader["NombreCompleto"].ToString();
                        usuario.Rol = reader["Rol"].ToString();
                    }
                }
            }

            return usuario;
        }
    }
}
