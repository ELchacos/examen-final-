using Banco.CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Banco.CapaLogica;

namespace Banco.CapaPresentacion
{
    public partial class Preguntas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                Cls_Preguntas.indice = 0;
                mostrarPreguntas();
            }
        }



        private void mostrarPreguntas()
        {
          
            try
            {
                

                List<Cls_Preguntas> preguntas = CapaLogica.Examen_Logica.ObtenerPreguntas();
                if (CapaLogica.Examen_Logica.preguntasExamen.Count > 0)
                {
                    lblpregunta.Text = preguntas[0].Descripcion;
                    List<Cls_Respuetas> respuestas = CapaLogica.Examen_Logica.ObtenerRespuestas(preguntas[Cls_Preguntas.indice].id);

                    if (preguntas.Count == 1)
                    {
                        btnsiguiente.Text = "Finalizar Examen";
                    } else
                    {
                        btnsiguiente.Text = "Siguiente";
                    }

                    if (Cls_Respuetas.cantidad <= 2)
                    {
                        RadioButton3.Visible = false;
                        RadioButton4.Visible = false;
                        RadioButton1.Text = respuestas[0].Descripcion;
                        RadioButton2.Text = respuestas[1].Descripcion;
                        RadioButton3.Text = string.Empty;
                        RadioButton4.Text = string.Empty;   
                    }
                    else
                    {
                        RadioButton1.Visible = true;
                        RadioButton2.Visible = true;
                        RadioButton3.Visible = true;
                        RadioButton4.Visible = true;
                        RadioButton1.Text = respuestas[0].Descripcion;
                        RadioButton2.Text = respuestas[1].Descripcion;
                        RadioButton3.Text = respuestas[2].Descripcion;
                        RadioButton4.Text = respuestas[3].Descripcion;
                    }

                }
            }
            catch (Exception)
            {

                
            }
           
        }

        protected void btnsiguiente_Click(object sender, EventArgs e)
        {
            try
            {

                if (Cls_Preguntas.indice <= Cls_Preguntas.Cantidad - 1)
                {
                    if (RadioButton1.Checked)
                    {
                        if (CapaLogica.Examen_Logica.ObtenerRespuestas(Examen_Logica.preguntasExamen[Cls_Preguntas.indice].id)[0].correcta)
                        {
                            Cls_Respuetas.puntosObtenidos+=10;
                        }
                    }
                    else if (RadioButton2.Checked)
                    {
                        if (CapaLogica.Examen_Logica.ObtenerRespuestas(Examen_Logica.preguntasExamen[Cls_Preguntas.indice].id)[1].correcta)
                        {
                            Cls_Respuetas.puntosObtenidos+=10;
                        }
                    }
                    else if (RadioButton3.Checked)
                    {
                        if (CapaLogica.Examen_Logica.ObtenerRespuestas(Examen_Logica.preguntasExamen[Cls_Preguntas.indice].id)[2].correcta)
                        {
                            Cls_Respuetas.puntosObtenidos+=10;
                        }
                    }
                    else if (RadioButton4.Checked)
                    {
                        if (CapaLogica.Examen_Logica.ObtenerRespuestas(Examen_Logica.preguntasExamen[Cls_Preguntas.indice].id)[3].correcta)
                        {
                            Cls_Respuetas.puntosObtenidos+=10;
                        }
                    }

                    Cls_Preguntas.indice++;

                    if (Cls_Preguntas.indice == Examen_Logica.preguntasExamen.Count-1)
                    {
                        btnsiguiente.Text = "Finalizar Examen";
                    }
                    else
                    {
                        btnsiguiente.Text = "Siguiente";

                    }
                    lblpregunta.Text = Examen_Logica.preguntasExamen[Cls_Preguntas.indice].Descripcion;
                    List<Cls_Respuetas> respuestas = Examen_Logica.ObtenerRespuestas(Examen_Logica.preguntasExamen[Cls_Preguntas.indice].id);

                    if (Cls_Respuetas.cantidad <= 2)
                    {
                        RadioButton3.Visible = false;
                        RadioButton4.Visible = false;
                        RadioButton1.Text = respuestas[0].Descripcion;
                        RadioButton2.Text = respuestas[1].Descripcion;
                        RadioButton3.Text = string.Empty;
                        RadioButton4.Text = string.Empty;
                    }
                    else
                    {
                        RadioButton1.Visible = true;
                        RadioButton2.Visible = true;
                        RadioButton3.Visible = true;
                        RadioButton4.Visible = true;
                        RadioButton1.Text = respuestas[0].Descripcion;
                        RadioButton2.Text = respuestas[1].Descripcion;
                        RadioButton3.Text = respuestas[2].Descripcion;
                        RadioButton4.Text = respuestas[3].Descripcion;
                    }
                }
                else
                {
                  //  Cls_Preguntas.indice = Cls_Preguntas.Cantidad - 1;
                  Response.Redirect("Notafinal.aspx");
                }
            }
            catch (Exception)
            {

                
            }

        }

        protected void btnAnterior_Click(object sender, EventArgs e)
        {
            try
            {

               if (Cls_Preguntas.indice > 0)
                {
                    Cls_Preguntas.indice--;
                    if (Cls_Preguntas.indice == Examen_Logica.preguntasExamen.Count - 1)
                    {
                        btnsiguiente.Text = "Finalizar Examen";
                    }
                    else
                    {
                        btnsiguiente.Text = "Siguiente";

                    }

                }
                else
                {
                    Cls_Preguntas.indice = 0;
                    Cls_Respuetas.puntosObtenidos = 0;
                }
                

                lblpregunta.Text = CapaLogica.Examen_Logica.preguntasExamen[Cls_Preguntas.indice].Descripcion;
                List<Cls_Respuetas> respuestas = CapaLogica.Examen_Logica.ObtenerRespuestas(CapaLogica.Examen_Logica.preguntasExamen[Cls_Preguntas.indice].id);

                if (Cls_Respuetas.cantidad <= 2)
                {
                    RadioButton3.Visible = false;
                    RadioButton4.Visible = false;
                    RadioButton1.Text = respuestas[0].Descripcion;
                    RadioButton2.Text = respuestas[1].Descripcion;
                    RadioButton3.Text = string.Empty;
                    RadioButton4.Text = string.Empty;
                }
                else
                {
                    RadioButton1.Visible = true;
                    RadioButton2.Visible = true;
                    RadioButton3.Visible = true;
                    RadioButton4.Visible = true;
                    RadioButton1.Text = respuestas[0].Descripcion;
                    RadioButton2.Text = respuestas[1].Descripcion;
                    RadioButton3.Text = respuestas[2].Descripcion;
                    RadioButton4.Text = respuestas[3].Descripcion;
                }

            }
            catch (Exception)
            {


            }
        }
    }
}