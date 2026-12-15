using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Banco
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Unnamed1_Click(object sender, EventArgs e)
        {
            if (CapaLogica.Usuarios_Logica.validausuario(txtusuario.Text, txtcontrasena.Text) == 1)
            {
                Response.Redirect("CapaPresentacion/inicio.aspx");
            }
            else
            {
                CapaLogica.JavaScriptHelper.MostrarAlerta(this, "Usuario o contraseña incorrectos.");
            }
        }
    }
}