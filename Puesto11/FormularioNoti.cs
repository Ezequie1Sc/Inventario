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
    public partial class FormularioNoti : Form
    {
        public FormularioNoti()
        {
            InitializeComponent();
        }

        private void btn_CerrarLoggin_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void btn_Yes_Click(object sender, EventArgs e)
        {

            this.Hide();
            FormularioLoggin loginForm = new FormularioLoggin();
            loginForm.ShowDialog();
        }

        private void btn_No_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pnl_noti_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FormularioNoti_Load(object sender, EventArgs e)
        {

        }
    }
}
