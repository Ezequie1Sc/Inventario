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
    public partial class ListaDeDeseos : Form
    {
        public ListaDeDeseos()
        {
            InitializeComponent();
            DeseoRepositorio.iniciarDeseoRepositorio();
            VisualizarDeseos();


        }
        public ListaDeDeseos(Deseos deseos)
        {
            InitializeComponent();
            tbxIdDeseos.Texts = deseos.idDeseo.ToString();
            tbxProductoDe.Texts = deseos.productoDe.ToString();
            tbxMarcaDe.Texts = deseos.marca.ToString();


        }

        private void VisualizarDeseos()
        {
            dataGridView1.Rows.Clear();

            foreach (Deseos deseos in DeseoRepositorio.Deseos)
            {
                int rowindex = dataGridView1.Rows.Add();
                dataGridView1.Rows[rowindex].Cells[0].Value = deseos.idDeseo.ToString();
                dataGridView1.Rows[rowindex].Cells[1].Value = deseos.productoDe.ToString();
                dataGridView1.Rows[rowindex].Cells[2].Value = deseos.marca.ToString();


            }

        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btn_Limpiar_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint_2(object sender, PaintEventArgs e)
        {

        }

        private void lbl_NameProduct_Click(object sender, EventArgs e)
        {

        }

        private void lbl_DateLlegada_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btn_agregar_Click(object sender, EventArgs e)
        {
            string idPDeseo = tbxIdDeseos.Texts;
            string productoDese = tbxProductoDe.Texts;
            string marcaDe = tbxMarcaDe.Texts;

            Deseos nuevoDeseo = new Deseos(idPDeseo, productoDese, marcaDe);

            DeseoRepositorio.AñadirDeseo(nuevoDeseo);
            VisualizarDeseos();
        }

        private void btn_Eliminar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                string idDeseo = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();

                // Mostrar un mensaje de confirmación
                DialogResult result = MessageBox.Show("¿Estás seguro de que quieres eliminar este producto?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                // Verificar la respuesta del usuario
                if (result == DialogResult.Yes)
                {
                    DeseoRepositorio.EliminarDeseo(idDeseo);
                    VisualizarDeseos();
                }
            }
            else
            {
                MessageBox.Show("No has seleccionado ningún producto para eliminar o la lista de productos está vacía", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
