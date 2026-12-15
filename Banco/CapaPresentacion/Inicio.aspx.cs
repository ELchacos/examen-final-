using Banco.CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Banco.CapaPresentacion
{
    public partial class Inicio : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblnombre.Text = CapaDatos.cls_usuarios.GetNombre();
        }

        protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
        {
            cls_usuarios.SetNombre("");
            cls_usuarios.correo = "";
            cls_usuarios.clave = "";

            Response.Redirect("WebForm1.aspx");
        }
    }
}