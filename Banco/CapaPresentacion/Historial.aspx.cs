using System;
using Banco.CapaLogica;

namespace Banco.CapaPresentacion
{
    // Historial de intentos: el estudiante ve los suyos y el administrador ve todos
    public partial class Historial : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IdUsuario"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                int idUsuario = (int)Session["IdUsuario"];
                string rol = Session["Rol"].ToString();
                bool esAdmin = Usuario_Logica.EsAdministrador(rol);

                if (esAdmin)
                {
                    lblSubtitulo.Text = "Intentos de todos los estudiantes";
                }
                else
                {
                    lblSubtitulo.Text = "Tus intentos";
                }

                // La columna "Estudiante" (posicion 1) solo tiene sentido para el administrador
                gvHistorial.Columns[1].Visible = esAdmin;

                try
                {
                    gvHistorial.DataSource = Examen_Logica.Historial(idUsuario, rol);
                    gvHistorial.DataBind();
                }
                catch (Exception)
                {
                    lblMensaje.Text = "No se pudo cargar el historial. Intente de nuevo.";
                }
            }
        }

        protected void btnInicio_Click(object sender, EventArgs e)
        {
            Response.Redirect("Inicio.aspx");
        }
    }
}
