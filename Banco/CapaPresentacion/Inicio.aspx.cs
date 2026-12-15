using System;
using System.Collections.Generic;
using Banco.CapaLogica;
using Banco.Entidades;

namespace Banco.CapaPresentacion
{
    public partial class Inicio : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Pagina protegida: sin sesion se regresa al login
            if (Session["IdUsuario"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            lblnombre.Text = "Bienvenido, " + Session["Nombre"].ToString() + " (" + Session["Rol"].ToString() + ")";
        }

        protected void btnIniciar_Click(object sender, EventArgs e)
        {
            int idUsuario = (int)Session["IdUsuario"];
            List<Pregunta> preguntas;
            int idIntento;

            try
            {
                preguntas = Examen_Logica.ObtenerPreguntas();
                if (preguntas.Count == 0)
                {
                    lblMensaje.Text = "Todavía no hay preguntas para el examen.";
                    return;
                }
                idIntento = Examen_Logica.IniciarIntento(idUsuario);
            }
            catch (Exception)
            {
                lblMensaje.Text = "No se pudo iniciar el examen. Revise la conexión con la base de datos.";
                return;
            }

            // Todo lo del examen de ESTE usuario se guarda en SU Session
            Session["IdIntento"] = idIntento;
            Session["Preguntas"] = preguntas;
            Session["Indice"] = 0;

            Response.Redirect("Preguntas.aspx");
        }

        protected void btnHistorial_Click(object sender, EventArgs e)
        {
            Response.Redirect("Historial.aspx");
        }

        protected void btnSalir_Click(object sender, EventArgs e)
        {
            // Cerrar sesion: se borra todo lo guardado y se termina la sesion
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Login.aspx");
        }
    }
}
