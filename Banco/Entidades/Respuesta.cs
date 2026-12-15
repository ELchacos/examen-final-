namespace Banco.Entidades
{
    // Una fila de la tabla Respuesta (una opcion de una pregunta)
    public class Respuesta
    {
        public int IdRespuesta { get; set; }
        public int IdPregunta { get; set; }
        public string Descripcion { get; set; }
        public bool Correcta { get; set; }
    }
}
