using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Banco.CapaLogica;
using Banco.CapaDatos;

namespace Banco.CapaPresentacion
{
    public partial class Notafinal : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblNotaFinal.Text = "Su nota final es: " + Cls_Respuetas.CalcularPorcentaje(Cls_Respuetas.puntosObtenidos).ToString();
        }
    }
}