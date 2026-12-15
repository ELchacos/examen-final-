namespace Banco.Entidades
{
    // Una fila de sp_DetalleResultado: como le fue al usuario en UNA pregunta
    public class DetalleResultado
    {
        public int IdPregunta { get; set; }
        public string Pregunta { get; set; }
        public string Elegida { get; set; }    // lo que respondio ("Sin responder" si no eligio)
        public string Correcta { get; set; }   // la respuesta correcta
        public bool Acerto { get; set; }
    }
}
