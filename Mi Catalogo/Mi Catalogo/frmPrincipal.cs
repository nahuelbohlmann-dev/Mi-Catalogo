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
            Cargar();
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

        private void Cargar()
        {
            try
            {
                ArticuloBusiness art_business = new ArticuloBusiness();
                lista_art = art_business.Listar();
                dgvArticulos.DataSource = art_business.Listar();
                OcultarColumnas();
                CargarImagen(lista_art[0].ImagenUrl);
            }
            catch (Exception ex)
            {

                MessageBox.Show("No se pudieron cargar articulos en la vista:\n " + ex.ToString());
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
    }
}
