using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio;
using Datos;
using System.Net;
using System.Data.SqlClient;

namespace Business
{
    public class ArticuloBusiness
    {
        public List<Articulo> Listar()
        {
            List<Articulo> lista = new List<Articulo>();
            AccesoDatos datos = new AccesoDatos();
            SqlDataReader lector = datos.Lector;

            datos.establecerConsulta("Select A.Id, Codigo, Nombre, A.Descripcion, M.Descripcion, C.Descripcion, ImagenUrl, Precio From ARTICULOS A, MARCAS M, CATEGORIAS C Where A.IdMarca = M.Id AND A.IdCategoria = C.Id");
            datos.ejecutarLectura();

            try
            {
                //se lee registro del articulo y se lo guarda en una variable auxiliar instanciada por cada registro
                //y se la añade a lista
                while (lector.Read())
                {
                    Articulo aux = new Articulo();
                    aux.Id = (int)lector["A.Id"];
                    aux.Codigo = (int)lector["Codigo"];
                    aux.Nombre = (string)lector["Nombre"];
                    aux.Descripcion = (string)lector["A.Descripcion"];
                    aux.Marca = new Marca();
                    aux.Marca.Descripcion = (string)lector["M.Descripcion"];
                    aux.Categoria = new Categoria();
                    aux.Categoria.Descripcion = (string)lector["C.Descripcion"];
                    aux.ImagenUrl = (string)lector["ImagenUrl"];
                    aux.Precio = (int)lector["Precio"];


                    //añado elemento
                    lista.Add(aux);
                }

                return lista;

            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                //se cierra la conexion, tanto si funciono como no
                datos.CerrarConexion();
            }
        }



    }
}
