using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Puesto11
{
    public partial class Proveedores : Form
    {


        public Proveedores()
        {
            InitializeComponent();
        }


        private void btn_Sari_Click(object sender, EventArgs e)
        {
            this.Hide();
            VentasForm ver = new VentasForm();
            ver.ShowDialog();
            this.Close();
            this.Hide();

        }

        private void btn_ropaMa_Click(object sender, EventArgs e)
        {
            this.Hide();
            VerProductos ver = new VerProductos();
            ver.ShowDialog();
            this.Close();
            this.Hide();
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            this.Hide();
            VerProductos ver = new VerProductos();
            ver.ShowDialog();
            this.Close();
            this.Hide();
        }

        private void FormularioProveedores_Load(object sender, EventArgs e)
        {

        }
    }
}
