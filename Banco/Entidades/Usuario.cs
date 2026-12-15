namespace Banco.Entidades
{
    // Usuario que inicio sesion (lo que devuelve sp_ValidarUsuario).
    // Las entidades solo guardan datos: no tienen metodos ni acceso a SQL.
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Correo { get; set; }
        public string NombreCompleto { get; set; }
        public string Rol { get; set; }
    }
}
