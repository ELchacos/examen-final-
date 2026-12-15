using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Banco.CapaPresentacion
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btniniciar_Click(object sender, EventArgs e)
        {
            if (CapaLogica.Usuarios_Logica.validausuario(txtusuario.Text, txtcontrasena.Text) == 1)
            {
                Response.Redirect("inicio.aspx");
            }
            else
            {
               CapaLogica.JavaScriptHelper.MostrarAlerta(this, "Usuario o contraseña incorrectos.");
            }
        }
    }
}