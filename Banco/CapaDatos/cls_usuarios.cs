using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace Banco.CapaDatos
{
    public class cls_usuarios
    {

        public static string correo { get; set; }
        private static string nombre;

       
        public static string clave;
        
        public static string GetNombre()
        {
            return "Bienvenido, " + nombre;
        }

        public static void SetNombre(string value)
        {
            //if (string.IsNullOrWhiteSpace(value))
            //{
            //    throw new ArgumentException("El nombre no puede ser nulo o vacío.");
            //} else
            //{
                nombre = value;
            //}
            
        }


    }
}