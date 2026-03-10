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
    public partial class FormularioWelcome : Form
    {
        public FormularioWelcome()
        {
            InitializeComponent();
        }
        int cont = 0; //controlar tiempo
        private void pnl_arriba_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (this.Opacity < 1) this.Opacity += 0.05;
            barra_Pro.Value += 1;
            barra_Pro.Text = barra_Pro.Value.ToString();
            if (barra_Pro.Value == 100)
            {
                timer1.Stop();
                timer2.Start();
            }



        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            Opacity -= 0.1;
            if (Opacity == 0)
            {
                timer2.Stop();
                this.Close();
            }
        }

        private void FormularioWelcome_Load(object sender, EventArgs e)
        {
            this.Opacity = 0.0;
            lbl_Username.Text = "";
            barra_Pro.Value = 0;
            barra_Pro.Minimum = 0;
            barra_Pro.Maximum = 100;
            timer1.Start();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lbl_Welcome_Click(object sender, EventArgs e)
        {

        }

        private void btn_CerrarLoggin_Click(object sender, EventArgs e)
        {

        }

        private void barra_Pro_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
