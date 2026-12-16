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

namespace Mi_Catalogo
{
    public partial class frmPrincipal : Form
    {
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

        private void Cargar()
        {
            try
            {
                ArticuloBusiness art_business = new ArticuloBusiness();
                dgvArticulos.DataSource = art_business.Listar();
                OcultarColumnas();
            }
            catch (Exception ex)
            {

                MessageBox.Show("No se pudieron cargar articulos en la vista:\n " + ex.ToString());
            }
        }
    }
}
