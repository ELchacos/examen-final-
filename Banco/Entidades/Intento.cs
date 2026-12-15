using System;

namespace Banco.Entidades
{
    // Una fila de la tabla Intento: una vez que un usuario hizo el examen
    public class Intento
    {
        public int IdIntento { get; set; }
        public int IdUsuario { get; set; }
        public string Correo { get; set; }
        public string NombreCompleto { get; set; }
        public DateTime FechaInicio { get; set; }
        public decimal Nota { get; set; }
        public bool Aprobado { get; set; }
        public bool Finalizado { get; set; }

        // Texto para mostrar en pantalla: "Aprobado", "Reprobado" o "Sin terminar"
        public string Estado { get; set; }
    }
}
