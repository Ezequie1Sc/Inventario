using Microsoft.VisualBasic;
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
    public partial class FormularioHome : Form
    {
        public FormularioHome()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void hours_Date_Tick(object sender, EventArgs e)
        {
            lbl_hours.Text = DateTime.Now.ToString("HH:mm:ss");
            lbl_date.Text = DateTime.Now.ToLongDateString();
        }

        private void lbl_hours_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void btn_Sari_Click(object sender, EventArgs e)
        {
            
        }
    }
}
