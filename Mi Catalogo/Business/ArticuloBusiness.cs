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


            try
            {
                datos.establecerConsulta("Select A.Id Id, Codigo, Nombre, A.Descripcion Detalles, M.Descripcion NombreMarca, C.Descripcion NombreDescripcion, ImagenUrl, Precio From ARTICULOS A, MARCAS M, CATEGORIAS C Where A.IdMarca = M.Id AND A.IdCategoria = C.Id");
                datos.ejecutarLectura();

                //se lee registro del articulo y se lo guarda en una variable auxiliar instanciada por cada registro
                //y se la añade a lista
                while (datos.Lector.Read())
                {
                    Articulo aux = new Articulo();
                    aux.Id = (int)datos.Lector["Id"];
                    aux.Codigo = (string)datos.Lector["Codigo"];
                    aux.Nombre = (string)datos.Lector["Nombre"];
                    aux.Descripcion = (string)datos.Lector["Detalles"];
                    aux.Marca = new Marca();
                    aux.Marca.Descripcion = (string)datos.Lector["NombreMarca"];
                    aux.Categoria = new Categoria();
                    aux.Categoria.Descripcion = (string)datos.Lector["NombreDescripcion"];
                    if (!(datos.Lector["ImagenUrl"] is DBNull))
                        aux.ImagenUrl = (string)datos.Lector["ImagenUrl"];
                    aux.Precio = (decimal)datos.Lector["Precio"];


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
