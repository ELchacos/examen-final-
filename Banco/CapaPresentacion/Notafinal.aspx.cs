using System;
using System.Collections.Generic;
using Banco.CapaLogica;
using Banco.Entidades;

namespace Banco.CapaPresentacion
{
    // Muestra el resultado de un intento: Notafinal.aspx?id=NUMERO_DEL_INTENTO
    // La nota ya viene calculada y guardada por la capa de logica; aqui solo se muestra.
    public partial class Notafinal : System.Web.UI.Page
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
                MostrarResultado();
            }
        }

        private void MostrarResultado()
        {
            pnlResultado.Visible = false;

            // El numero del intento viene en la direccion (?id=5)
            int idIntento;
            if (!int.TryParse(Request.QueryString["id"], out idIntento))
            {
                lblMensaje.Text = "No se indicó qué examen mostrar.";
                return;
            }

            int idUsuario = (int)Session["IdUsuario"];
            string rol = Session["Rol"].ToString();

            try
            {
                Intento intento = Examen_Logica.ObtenerIntento(idIntento);

                // Un estudiante no puede ver el resultado de otro cambiando el numero en la direccion
                if (!Examen_Logica.PuedeVerIntento(intento, idUsuario, rol))
                {
                    lblMensaje.Text = "No tiene permiso para ver este resultado.";
                    return;
                }

                List<DetalleResultado> detalle = Examen_Logica.ObtenerDetalle(idIntento);
                int aciertos = Examen_Logica.ContarAciertos(detalle);

                lblNombre.Text = intento.NombreCompleto + " - " + intento.FechaInicio.ToString("dd/MM/yyyy HH:mm");
                lblNotaFinal.Text = intento.Nota.ToString("0.##");
                lblEstado.Text = "Resultado: " + intento.Estado;
                lblAciertos.Text = "Aciertos: " + aciertos + " de " + detalle.Count;

                gvFalladas.DataSource = Examen_Logica.PreguntasFalladas(detalle);
                gvFalladas.DataBind();

                pnlResultado.Visible = true;
            }
            catch (Exception)
            {
                lblMensaje.Text = "No se pudo cargar el resultado. Intente de nuevo.";
            }
        }

        protected void btnHistorial_Click(object sender, EventArgs e)
        {
            Response.Redirect("Historial.aspx");
        }

        protected void btnInicio_Click(object sender, EventArgs e)
        {
            Response.Redirect("Inicio.aspx");
        }
    }
}
