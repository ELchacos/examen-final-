using Banco.Capa_Logica;
using Banco.CapaDatos;
using Banco.CapaPresentacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using Banco.CapaLogica;

namespace Banco.CapaLogica
{
    public class Examen_Logica
    {
        public static List<Cls_Preguntas> preguntasExamen = new List<Cls_Preguntas>();
        


        public static List<Cls_Preguntas> ObtenerPreguntas()
        {
            int retorno = 0;
            

            SqlConnection Conn = new SqlConnection();
            
            try
            {

                using (Conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("Preguntas", Conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    retorno = cmd.ExecuteNonQuery();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Cls_Preguntas Cls_Preguntas = new Cls_Preguntas();  
                            Cls_Preguntas.id = reader.GetInt32(0);
                            Cls_Preguntas.Descripcion = reader.GetString(1);
                            preguntasExamen.Add(Cls_Preguntas);
                        }

                    }
                    Cls_Preguntas.Cantidad = preguntasExamen.Count;
                }
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                return preguntasExamen;
            }
            finally
            {
                Conn.Close();
                Conn.Dispose();
            }

            return preguntasExamen;
        }


        public static List<Cls_Respuetas> ObtenerRespuestas(int codigoPregunta)
        {
            int retorno = 0;

            List<Cls_Respuetas> respuestasExamen = new List<Cls_Respuetas>();
            SqlConnection Conn = new SqlConnection();

            try
            {

                using (Conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("Respuestas", Conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    cmd.Parameters.Add(new SqlParameter("@codigopregunta", codigoPregunta));
                    retorno = cmd.ExecuteNonQuery();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Cls_Respuetas Cls_Respuetas = new Cls_Respuetas();
                            Cls_Respuetas.codigopregunta = reader.GetInt32(0);
                            Cls_Respuetas.id = reader.GetInt32(2);
                            Cls_Respuetas.Descripcion = reader.GetString(3);
                            Cls_Respuetas.correcta = reader.GetBoolean(5);
                            respuestasExamen.Add(Cls_Respuetas);
                        }

                    }
                    Cls_Respuetas.cantidad = respuestasExamen.Count;
                }
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                return respuestasExamen;
            }
            finally
            {
                Conn.Close();
                Conn.Dispose();
            }

            return respuestasExamen;
        }

    }
}