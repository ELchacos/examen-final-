using System;
using System.Collections.Generic;
using Banco.CapaDatos;
using Banco.Entidades;

namespace Banco.CapaLogica
{
    // Reglas del negocio del examen: calificar, decidir si aprueba y quien puede ver un resultado.
    // NO hay variables static que guarden datos de un usuario: cada usuario guarda lo suyo
    // en su propia Session y en la base de datos.
    public class Examen_Logica
    {
        public const decimal NOTA_MINIMA = 70;

        public static int IniciarIntento(int idUsuario)
        {
            return Examen_Datos.IniciarIntento(idUsuario);
        }

        public static List<Pregunta> ObtenerPreguntas()
        {
            return Examen_Datos.ListarPreguntasExamen();
        }

        public static List<Respuesta> ObtenerRespuestas(int idPregunta)
        {
            return Examen_Datos.RespuestasPorPregunta(idPregunta);
        }

        public static int RespuestaElegida(int idIntento, int idPregunta)
        {
            return Examen_Datos.RespuestaElegida(idIntento, idPregunta);
        }

        // Devuelve true si la respuesta se guardo
        public static bool GuardarRespuesta(int idIntento, int idUsuario, int idPregunta, int idRespuesta)
        {
            return Examen_Datos.GuardarRespuesta(idIntento, idUsuario, idPregunta, idRespuesta) > 0;
        }

        // Regla de la nota: escala de 0 a 100
        //   nota = aciertos * 100 / total de preguntas
        // Ejemplo: 15 aciertos de 20 -> 15 * 100 / 20 = 75
        public static decimal CalcularNota(int aciertos, int totalPreguntas)
        {
            if (totalPreguntas == 0)
            {
                return 0;
            }

            decimal nota = (decimal)aciertos * 100 / totalPreguntas;
            return Math.Round(nota, 2);
        }

        // Regla de aprobacion: se aprueba con 70 o mas
        public static bool EstaAprobado(decimal nota)
        {
            return nota >= NOTA_MINIMA;
        }

        // Cuenta cuantas preguntas acerto
        public static int ContarAciertos(List<DetalleResultado> detalle)
        {
            int aciertos = 0;
            for (int i = 0; i < detalle.Count; i++)
            {
                if (detalle[i].Acerto)
                {
                    aciertos++;
                }
            }
            return aciertos;
        }

        // Solo las preguntas que fallo (o que dejo sin responder)
        public static List<DetalleResultado> PreguntasFalladas(List<DetalleResultado> detalle)
        {
            List<DetalleResultado> falladas = new List<DetalleResultado>();
            for (int i = 0; i < detalle.Count; i++)
            {
                if (!detalle[i].Acerto)
                {
                    falladas.Add(detalle[i]);
                }
            }
            return falladas;
        }

        public static List<DetalleResultado> ObtenerDetalle(int idIntento)
        {
            return Examen_Datos.DetalleResultado(idIntento);
        }

        // Califica el intento y lo cierra.
        // La nota se calcula con lo que esta GUARDADO en la base de datos (IntentoDetalle),
        // no con clics ni puntos acumulados: por eso no se puede "sumar puntos" repitiendo acciones.
        public static void FinalizarIntento(int idIntento, int idUsuario)
        {
            List<DetalleResultado> detalle = Examen_Datos.DetalleResultado(idIntento);
            int aciertos = ContarAciertos(detalle);
            decimal nota = CalcularNota(aciertos, detalle.Count);
            bool aprobado = EstaAprobado(nota);

            // Si el intento ya estaba cerrado, el procedimiento no cambia nada
            Examen_Datos.FinalizarIntento(idIntento, idUsuario, nota, aprobado);
        }

        // Datos generales de un intento, con su texto de estado
        public static Intento ObtenerIntento(int idIntento)
        {
            Intento intento = Examen_Datos.ObtenerIntento(idIntento);
            if (intento != null)
            {
                intento.Estado = TextoEstado(intento);
            }
            return intento;
        }

        // Reglas para ver un resultado:
        //  - el administrador ve todos
        //  - el estudiante solo ve los suyos, y solo si ya los termino
        //    (si no, podria ver las respuestas correctas a mitad del examen)
        public static bool PuedeVerIntento(Intento intento, int idUsuario, string rol)
        {
            if (intento == null)
            {
                return false;
            }
            if (Usuario_Logica.EsAdministrador(rol))
            {
                return true;
            }
            return intento.IdUsuario == idUsuario && intento.Finalizado;
        }

        // Historial: el administrador ve todos, el estudiante solo los suyos
        public static List<Intento> Historial(int idUsuario, string rol)
        {
            List<Intento> lista;
            if (Usuario_Logica.EsAdministrador(rol))
            {
                lista = Examen_Datos.HistorialTodos();
            }
            else
            {
                lista = Examen_Datos.HistorialUsuario(idUsuario);
            }

            for (int i = 0; i < lista.Count; i++)
            {
                lista[i].Estado = TextoEstado(lista[i]);
            }
            return lista;
        }

        private static string TextoEstado(Intento intento)
        {
            if (!intento.Finalizado)
            {
                return "Sin terminar";
            }
            if (intento.Aprobado)
            {
                return "Aprobado";
            }
            return "Reprobado";
        }
    }
}
