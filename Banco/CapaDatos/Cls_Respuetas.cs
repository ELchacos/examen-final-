using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.ApplicationServices;

namespace Banco.CapaDatos
{
    public class Cls_Respuetas
    {
        public int id { get; set; }
        public string Descripcion { get; set; }
        public int codigopregunta { get; set; }
        public bool correcta { get; set; }
        public static int cantidad { get; set; }

        public static int puntosObtenidos { get; set; } = 0;


        public Cls_Respuetas()
        {
            puntosObtenidos = 0;
        }
        public static void ResetPuntos()
        {
            puntosObtenidos = 0;
        }

        // calcular los puntos obtenidos en porcetanje para 100 puntos
        public static float CalcularPorcentaje(int puntos)
        {
            int nota = 0;
            if (puntos >= 0 && puntos <= 100)
            {
                nota = (puntos * 100) / Cls_Preguntas.Cantidad;
            }


            return nota;
        }
    }

}

