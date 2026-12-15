using System;
using Banco.CapaLogica;
using Banco.Entidades;

namespace Banco
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            Usuario usuario = null;

            try
            {
                // La pagina NO revisa la clave ni abre conexiones: se lo pide a la capa de logica
                usuario = Usuario_Logica.ValidarUsuario(txtusuario.Text, txtcontrasena.Text);
            }
            catch (Exception)
            {
                lblMensaje.Text = "No se pudo conectar con la base de datos. Intente de nuevo.";
                return;
            }

            if (usuario == null)
            {
                // Mensaje generico: no revela si fallo el correo o la clave
                lblMensaje.Text = "Correo o clave incorrectos.";
                return;
            }

            // Guardamos al usuario en SU sesion. Cada usuario conectado tiene su propia Session,
            // por eso dos personas no se mezclan (a diferencia de las variables static).
            Session.Clear();
            Session["IdUsuario"] = usuario.IdUsuario;
            Session["Nombre"] = usuario.NombreCompleto;
            Session["Rol"] = usuario.Rol;

            Response.Redirect("~/CapaPresentacion/Inicio.aspx");
        }
    }
}
