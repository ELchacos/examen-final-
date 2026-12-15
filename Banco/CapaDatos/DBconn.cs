using System.Configuration;
using System.Data.SqlClient;

namespace Banco.CapaDatos
{
    // Abre la conexion con la base de datos usando la cadena "conexion" del Web.config.
    // Esta clase esta en la capa de datos porque es la unica capa que habla con SQL Server.
    public class DBconn
    {
        public static SqlConnection obtenerConexion()
        {
            string s = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conexion = new SqlConnection(s);
            conexion.Open();
            return conexion;
        }
    }
}
