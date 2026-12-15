using Banco.CapaDatos;
using Banco.Entidades;

namespace Banco.CapaLogica
{
    // Reglas del negocio para los usuarios.
    // La presentacion llama a esta clase; esta clase llama a la capa de datos.
    public class Usuario_Logica
    {
        public const string ROL_ADMINISTRADOR = "Administrador";

        // Valida el login. Devuelve el usuario o null si los datos no son correctos.
        // Nunca dice si fallo el correo o la clave: para la pagina solo hay "correcto" o "incorrecto".
        public static Usuario ValidarUsuario(string correo, string clave)
        {
            // Regla: los dos campos son obligatorios
            if (correo.Trim() == "" || clave == "")
            {
                return null;
            }

            return Usuario_Datos.ValidarUsuario(correo.Trim(), clave);
        }

        // Regla: solo el rol Administrador puede entrar a las paginas de administracion
        public static bool EsAdministrador(string rol)
        {
            return rol == ROL_ADMINISTRADOR;
        }
    }
}
