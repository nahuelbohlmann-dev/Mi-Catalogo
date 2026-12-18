using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Business;
using Dominio;

namespace Mi_Catalogo
{
    public partial class frmPrincipal : Form
    {
        private List<Articulo> lista_art;
        private List<Categoria> lista_cat;
        private List<Marca> lista_mar;
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void OcultarColumnas()
        {
            //cuando cree el filtro para poder filtrar la vista por Articulos (todos), Articulos por Categoria, Articulos por Marcas, probablemente mas filtros todavia, voy a tener que reutilizar este metodo, para no estar creando uno para cada uno
            dgvArticulos.Columns["Id"].Visible = false;
            dgvArticulos.Columns["ImagenUrl"].Visible = false;
            dgvArticulos.Columns["Descripcion"].Visible = false;
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            cbVista.Items.Add("Articulos");
            cbVista.Items.Add("Categorias");
            cbVista.Items.Add("Marcas");
            cbVista.SelectedIndex = 0; //para obligar que comience con el primer con el item
            Cargar(1);
        }

        //se pasa la url de la imagen
        private void CargarImagen(string imagen)
        {
            try
            {
                pbxArticulo.Load(imagen);
            }
            catch (Exception)
            {
                pbxArticulo.Load("https://static.thenounproject.com/png/1077596-200.png");
            }
        }

        private void Cargar(int tipo)
        {
            switch(tipo)
            {
                case 1: //mostrar vista de articulos
                    ArticuloBusiness art_business = new ArticuloBusiness();

                    try
                    {
                        lista_art = art_business.Listar();
                        dgvArticulos.DataSource = art_business.Listar();
                        OcultarColumnas();
                        CargarImagen(lista_art[0].ImagenUrl);

                        //cambiar visibilidad de datagridviews
                        dgvArticulos.Visible = true;
                        dgvCategorias.Visible = false;
                        dgvMarcas.Visible = false;

                        //cambiar visibilidad de pictureboxs
                        pbxArticulo.Visible = true;
                        //pbxMarca.Visible = false;
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show("No se pudieron cargar articulos en la vista:\n " + ex.ToString());
                    }
                    break;
                case 2: //mostrar vista de categorias
                    CategoriaBusiness cat_business = new CategoriaBusiness();

                    try
                    {
                        lista_cat = cat_business.Listar();
                        dgvCategorias.DataSource = lista_cat;
                        OcultarColumnas();

                        //cambiar visibilidad de datagridviews
                        dgvCategorias.Visible = true;
                        dgvArticulos.Visible = false;
                        dgvMarcas.Visible = false;

                        //cambiar visibilidad de pictureboxs
                        pbxArticulo.Visible = false;
                        //pbxMarca.Visible = false;
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show("No se pudieron cargar categorias en la vista:\n " + ex.ToString());
                    }
                    break;
                case 3: //mostrar vista de marcas
                    MarcaBusiness mar_business = new MarcaBusiness();

                    try
                    {
                        lista_mar = mar_business.Listar();
                        dgvMarcas.DataSource = lista_mar;
                        //CargarImagen(lista_mar[0].ImagenUrl);
                        OcultarColumnas();

                        //cambiar visibilidad de datagridviews
                        dgvMarcas.Visible = true;
                        dgvArticulos.Visible = false;
                        dgvCategorias.Visible = false;

                        //cambiar visibilidad de pictureboxs
                        //pbxMarca.Visible = true;
                        pbxArticulo.Visible = false;

                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show("No se pudieron cargar marcas en la vista:\n " + ex.ToString());
                    }
                    break;
            }
        }

        private void dgvArticulos_SelectionChanged(object sender, EventArgs e)
        {
            if(dgvArticulos.CurrentRow != null)
            {
                Articulo seleccionado = (Articulo)dgvArticulos.CurrentRow.DataBoundItem;
                CargarImagen(seleccionado.ImagenUrl);
            }
        }

        private void cbVista_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch(cbVista.SelectedItem)
            {
                case "Articulos":
                    Cargar(1);
                    break;
                case "Categorias":
                    Cargar(2);
                    break;
                case "Marcas":
                    Cargar(3);
                    break;
            }
        }
    }
}
