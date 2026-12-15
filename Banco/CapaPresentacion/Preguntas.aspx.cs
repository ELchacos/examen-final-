using System;
using System.Collections.Generic;
using Banco.CapaLogica;
using Banco.Entidades;

namespace Banco.CapaPresentacion
{
    // Pagina del examen. Solo muestra datos y responde a los botones:
    // no calcula la nota ni abre conexiones (eso lo hacen la logica y los datos).
    //
    // Lo que se guarda en la Session de cada usuario:
    //   Session["IdIntento"]  -> numero del intento que esta haciendo
    //   Session["Preguntas"]  -> lista de preguntas del examen
    //   Session["Indice"]     -> en que pregunta va (0 = la primera)
    public partial class Preguntas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Pagina protegida: sin sesion se regresa al login
            if (Session["IdUsuario"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            // Si no hay un examen en curso (por ejemplo, ya lo termino), vuelve al inicio
            if (Session["IdIntento"] == null)
            {
                Response.Redirect("Inicio.aspx");
                return;
            }

            if (!IsPostBack)
            {
                MostrarPregunta();
            }
        }

        // Muestra la pregunta en la que va el usuario
        private void MostrarPregunta()
        {
            List<Pregunta> preguntas = (List<Pregunta>)Session["Preguntas"];
            int indice = (int)Session["Indice"];
            int idIntento = (int)Session["IdIntento"];
            Pregunta actual = preguntas[indice];

            lblProgreso.Text = "Pregunta " + (indice + 1) + " de " + preguntas.Count;
            lblpregunta.Text = actual.Descripcion;
            lblMensaje.Text = "";

            try
            {
                // El RadioButtonList crea un boton por cada respuesta:
                // no importa si la pregunta tiene 2, 3 o 10 opciones
                rblRespuestas.DataSource = Examen_Logica.ObtenerRespuestas(actual.IdPregunta);
                rblRespuestas.DataTextField = "Descripcion";   // lo que se ve
                rblRespuestas.DataValueField = "IdRespuesta";  // el valor que se guarda
                rblRespuestas.DataBind();

                // Si ya habia respondido esta pregunta, se vuelve a marcar su respuesta
                int elegida = Examen_Logica.RespuestaElegida(idIntento, actual.IdPregunta);
                if (elegida > 0)
                {
                    rblRespuestas.SelectedValue = elegida.ToString();
                }
            }
            catch (Exception)
            {
                lblMensaje.Text = "No se pudieron cargar las respuestas. Intente de nuevo.";
            }

            // En la primera pregunta no se puede ir hacia atras
            btnAnterior.Enabled = indice > 0;

            if (indice == preguntas.Count - 1)
            {
                btnsiguiente.Text = "Finalizar examen";
            }
            else
            {
                btnsiguiente.Text = "Siguiente";
            }
        }

        // Guarda en la BD la respuesta marcada (si marco alguna).
        // Devuelve false si hubo un error.
        private bool GuardarSeleccion()
        {
            if (rblRespuestas.SelectedIndex < 0)
            {
                return true;   // no marco nada: no hay que guardar
            }

            List<Pregunta> preguntas = (List<Pregunta>)Session["Preguntas"];
            int indice = (int)Session["Indice"];
            int idIntento = (int)Session["IdIntento"];
            int idUsuario = (int)Session["IdUsuario"];
            int idPregunta = preguntas[indice].IdPregunta;
            int idRespuesta = int.Parse(rblRespuestas.SelectedValue);

            try
            {
                Examen_Logica.GuardarRespuesta(idIntento, idUsuario, idPregunta, idRespuesta);
                return true;
            }
            catch (Exception)
            {
                lblMensaje.Text = "No se pudo guardar la respuesta. Intente de nuevo.";
                return false;
            }
        }

        protected void btnsiguiente_Click(object sender, EventArgs e)
        {
            if (!GuardarSeleccion())
            {
                return;
            }

            List<Pregunta> preguntas = (List<Pregunta>)Session["Preguntas"];
            int indice = (int)Session["Indice"];

            if (indice < preguntas.Count - 1)
            {
                // Todavia hay preguntas: avanzar
                Session["Indice"] = indice + 1;
                MostrarPregunta();
                return;
            }

            // Era la ultima pregunta: finalizar el examen
            int idIntento = (int)Session["IdIntento"];
            int idUsuario = (int)Session["IdUsuario"];

            try
            {
                // La capa de logica calcula la nota y la guarda en el intento
                Examen_Logica.FinalizarIntento(idIntento, idUsuario);
            }
            catch (Exception)
            {
                lblMensaje.Text = "No se pudo finalizar el examen. Intente de nuevo.";
                return;
            }

            // El examen termino: se borra de la sesion para que no se pueda seguir respondiendo
            Session["IdIntento"] = null;
            Session["Preguntas"] = null;
            Session["Indice"] = null;

            Response.Redirect("Notafinal.aspx?id=" + idIntento);
        }

        protected void btnAnterior_Click(object sender, EventArgs e)
        {
            if (!GuardarSeleccion())
            {
                return;
            }

            int indice = (int)Session["Indice"];
            if (indice > 0)
            {
                Session["Indice"] = indice - 1;
            }
            MostrarPregunta();
        }
    }
}
