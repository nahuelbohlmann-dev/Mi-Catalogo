using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Datos
{
    public class AccesoDatos
    {
        private SqlConnection conexion;
        private SqlCommand comando;
        private SqlDataReader lector;

        //solo leerlo desde afuera
        public SqlDataReader Lector
        {
            get { return lector; }
        }

        //Constructor
        //El objeto con esta clase debe nacer (asociacion por composicion) con atributos instanciados.
        public AccesoDatos()
        {
            //se instancia
            conexion = new SqlConnection();
            //se establece conexion con la DB
            conexion.ConnectionString = "server=.\\SQLEXPRESS; database=CATALOGO_DB; integrated security=true";
            //se instancia
            comando = new SqlCommand();
        }


        //Metodos para establecer consulta, ejecutar lectura, ejecutar accion

        public void establecerConsulta(string consulta)
        {
            //consulta de tipo texto
            comando.CommandType = System.Data.CommandType.Text;
            //se almacena consulta
            comando.CommandText = consulta;
        }

        //tanto en lectura como en accion contra la DB, se abre la conexion
        public void ejecutarLectura()
        {
            comando.Connection = conexion;

            try
            {
                conexion.Open();
                //se ejecuta lectura
                lector = comando.ExecuteReader();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en conexion o lectura contra la base de datos:\n " + ex.ToString());                
            }

        }

        public void ejecutarAccion()
        {
            comando.Connection = conexion;

            try
            {
                conexion.Open();
                //se ejecuta accion, no consulta
                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en conexion o ejecucion de accion contra base de datos:\n " + ex.ToString());
            }
        }

        //para cerrar la conexion con la DB
        public void CerrarConexion()
        {
            //para cerrar el lector primero se debe evaluar si esta null
            if(lector != null)
            {
                lector.Close();
            }
            conexion.Close();
        }
    }

}