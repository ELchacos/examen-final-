using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Banco.CapaDatos
{
    public class Cls_Preguntas
    {
        public  int id { get; set; }
        public string Descripcion { get; set; }
        public  static int indice { get; set; }
        public  static int Cantidad { get; set; }

        public static float notaXPreguntas { get;  set; }
        



    }
}