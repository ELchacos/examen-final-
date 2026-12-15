using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Banco.Entidades;

namespace Banco.CapaDatos
{
    // Acceso a la base de datos para el examen.
    // Cada metodo llama a UN procedimiento almacenado con parametros.
    // Aqui NO hay reglas del negocio (eso esta en la capa de logica).
    public class Examen_Datos
    {
        // Crea un intento nuevo y devuelve su numero (IdIntento)
        public static int IniciarIntento(int idUsuario)
        {
            int idIntento = 0;

            using (SqlConnection Conn = DBconn.obtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_IniciarIntento", Conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.Add(new SqlParameter("@IdUsuario", idUsuario));

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        idIntento = (int)reader["IdIntento"];
                    }
                }
            }

            return idIntento;
        }

        // Preguntas que forman el examen
        public static List<Pregunta> ListarPreguntasExamen()
        {
            List<Pregunta> lista = new List<Pregunta>();   // lista nueva en cada llamada (no static)

            using (SqlConnection Conn = DBconn.obtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_ListarPreguntasExamen", Conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Pregunta p = new Pregunta();
                        p.IdPregunta = (int)reader["IdPregunta"];      // se lee por NOMBRE de columna,
                        p.Descripcion = reader["Descripcion"].ToString(); // no por posicion
                        lista.Add(p);
                    }
                }
            }

            return lista;
        }

        // Opciones de una pregunta (sin decir cual es la correcta)
        public static List<Respuesta> RespuestasPorPregunta(int idPregunta)
        {
            List<Respuesta> lista = new List<Respuesta>();

            using (SqlConnection Conn = DBconn.obtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_RespuestasPorPregunta", Conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.Add(new SqlParameter("@IdPregunta", idPregunta));

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Respuesta r = new Respuesta();
                        r.IdRespuesta = (int)reader["IdRespuesta"];
                        r.IdPregunta = idPregunta;
                        r.Descripcion = reader["Descripcion"].ToString();
                        lista.Add(r);
                    }
                }
            }

            return lista;
        }

        // Guarda o cambia la respuesta elegida. Devuelve las filas afectadas (1 = se guardo)
        public static int GuardarRespuesta(int idIntento, int idUsuario, int idPregunta, int idRespuesta)
        {
            int retorno = 0;

            using (SqlConnection Conn = DBconn.obtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_GuardarRespuesta", Conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.Add(new SqlParameter("@IdIntento", idIntento));
                cmd.Parameters.Add(new SqlParameter("@IdUsuario", idUsuario));
                cmd.Parameters.Add(new SqlParameter("@IdPregunta", idPregunta));
                cmd.Parameters.Add(new SqlParameter("@IdRespuesta", idRespuesta));

                retorno = cmd.ExecuteNonQuery();
            }

            return retorno;
        }

        // Que respuesta habia elegido en esa pregunta. Devuelve 0 si todavia no respondio
        public static int RespuestaElegida(int idIntento, int idPregunta)
        {
            int idRespuesta = 0;

            using (SqlConnection Conn = DBconn.obtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_RespuestaElegida", Conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.Add(new SqlParameter("@IdIntento", idIntento));
                cmd.Parameters.Add(new SqlParameter("@IdPregunta", idPregunta));

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        idRespuesta = (int)reader["IdRespuesta"];
                    }
                }
            }

            return idRespuesta;
        }

        // Una fila por pregunta: que eligio, cual era la correcta y si acerto
        public static List<DetalleResultado> DetalleResultado(int idIntento)
        {
            List<DetalleResultado> lista = new List<DetalleResultado>();

            using (SqlConnection Conn = DBconn.obtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_DetalleResultado", Conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.Add(new SqlParameter("@IdIntento", idIntento));

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DetalleResultado d = new DetalleResultado();
                        d.IdPregunta = (int)reader["IdPregunta"];
                        d.Pregunta = reader["Pregunta"].ToString();

                        // Si no respondio esa pregunta, Elegida viene en null (DBNull)
                        if (reader["Elegida"] == DBNull.Value)
                            d.Elegida = "Sin responder";
                        else
                            d.Elegida = reader["Elegida"].ToString();

                        d.Correcta = reader["Correcta"].ToString();
                        d.Acerto = (int)reader["Acerto"] == 1;
                        lista.Add(d);
                    }
                }
            }

            return lista;
        }

        // Guarda la nota y cierra el intento. Devuelve 1 si se cerro, 0 si ya estaba cerrado
        public static int FinalizarIntento(int idIntento, int idUsuario, decimal nota, bool aprobado)
        {
            int retorno = 0;

            using (SqlConnection Conn = DBconn.obtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_FinalizarIntento", Conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.Add(new SqlParameter("@IdIntento", idIntento));
                cmd.Parameters.Add(new SqlParameter("@IdUsuario", idUsuario));
                cmd.Parameters.Add(new SqlParameter("@Nota", nota));
                cmd.Parameters.Add(new SqlParameter("@Aprobado", aprobado));

                retorno = cmd.ExecuteNonQuery();
            }

            return retorno;
        }

        // Datos generales de un intento. Devuelve null si no existe
        public static Intento ObtenerIntento(int idIntento)
        {
            Intento intento = null;

            using (SqlConnection Conn = DBconn.obtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_ObtenerIntento", Conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.Add(new SqlParameter("@IdIntento", idIntento));

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        intento = new Intento();
                        intento.IdIntento = (int)reader["IdIntento"];
                        intento.IdUsuario = (int)reader["IdUsuario"];
                        intento.NombreCompleto = reader["NombreCompleto"].ToString();
                        intento.FechaInicio = (DateTime)reader["FechaInicio"];
                        intento.Finalizado = (bool)reader["Finalizado"];

                        // Nota y Aprobado vienen en null si el intento no se termino
                        if (reader["Nota"] != DBNull.Value)
                            intento.Nota = (decimal)reader["Nota"];
                        if (reader["Aprobado"] != DBNull.Value)
                            intento.Aprobado = (bool)reader["Aprobado"];
                    }
                }
            }

            return intento;
        }

        // Intentos de un solo usuario
        public static List<Intento> HistorialUsuario(int idUsuario)
        {
            List<Intento> lista = new List<Intento>();

            using (SqlConnection Conn = DBconn.obtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_HistorialUsuario", Conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.Add(new SqlParameter("@IdUsuario", idUsuario));

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Intento intento = new Intento();
                        intento.IdIntento = (int)reader["IdIntento"];
                        intento.IdUsuario = idUsuario;
                        intento.FechaInicio = (DateTime)reader["FechaInicio"];
                        intento.Finalizado = (bool)reader["Finalizado"];
                        if (reader["Nota"] != DBNull.Value)
                            intento.Nota = (decimal)reader["Nota"];
                        if (reader["Aprobado"] != DBNull.Value)
                            intento.Aprobado = (bool)reader["Aprobado"];
                        lista.Add(intento);
                    }
                }
            }

            return lista;
        }

        // Intentos de todos los usuarios (para el administrador)
        public static List<Intento> HistorialTodos()
        {
            List<Intento> lista = new List<Intento>();

            using (SqlConnection Conn = DBconn.obtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_HistorialTodos", Conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Intento intento = new Intento();
                        intento.IdIntento = (int)reader["IdIntento"];
                        intento.Correo = reader["Correo"].ToString();
                        intento.NombreCompleto = reader["NombreCompleto"].ToString();
                        intento.FechaInicio = (DateTime)reader["FechaInicio"];
                        intento.Finalizado = (bool)reader["Finalizado"];
                        if (reader["Nota"] != DBNull.Value)
                            intento.Nota = (decimal)reader["Nota"];
                        if (reader["Aprobado"] != DBNull.Value)
                            intento.Aprobado = (bool)reader["Aprobado"];
                        lista.Add(intento);
                    }
                }
            }

            return lista;
        }
    }
}
