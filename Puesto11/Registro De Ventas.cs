using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Windows.Forms.DataVisualization.Charting;


namespace Puesto11
{
    public partial class RegistroDeVentas : Form
    {
        
        public RegistroDeVentas()
        {
            InitializeComponent(); 
            VentaRepositorio.InicializarRepositorioVentas();
             ConfigurarChart();
            VisualizarVentas();
           

        }
        private void VisualizarVentas()
        {
            VentaRepositorio.InicializarRepositorioVentas();
            if (VentaRepositorio.Ventas != null)
            {
                dataGridView1.Rows.Clear();
                foreach (Ventas venta in VentaRepositorio.Ventas)
                {
                    int rowIndex = dataGridView1.Rows.Add();
                    dataGridView1.Rows[rowIndex].Cells[0].Value = venta.IdVenta.ToString();
                    dataGridView1.Rows[rowIndex].Cells[1].Value = venta.producto.ToString();
                    dataGridView1.Rows[rowIndex].Cells[2].Value = venta.cantidad.ToString();
                    dataGridView1.Rows[rowIndex].Cells[3].Value = venta.fecha.ToString();
                    dataGridView1.Rows[rowIndex].Cells[4].Value = venta.pago.ToString();
                    dataGridView1.Rows[rowIndex].Cells[5].Value = venta.total.ToString();
                }
                CalcularTotalDinero();
                ActualizarChart();
            }
            else
            {
                MessageBox.Show("El repositorio de ventas no está inicializado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CalcularTotalDinero()
        {
            double totalDinero = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[5].Value != null)
                {
                    totalDinero += Convert.ToDouble(row.Cells[5].Value);
                }
            }

            lblTotalDinero.Text = $"{totalDinero:C2}";
        }

        private void ConfigurarChart()
        {
            // Limpiar cualquier serie existente y área de gráfico
            chartVentas.Series.Clear();
            chartVentas.ChartAreas.Clear();

            // Crear y configurar una nueva área de gráfico
            ChartArea chartArea = new ChartArea();
            chartVentas.ChartAreas.Add(chartArea);

            // Crear y configurar una nueva serie de datos
            Series series = new Series("Ventas")
            {
                ChartType = SeriesChartType.Column,
                XValueType = ChartValueType.String,
                YValueType = ChartValueType.Double
            };
            chartVentas.Series.Add(series);

            // Opcional: configurar ejes, títulos, etc.
            chartVentas.Titles.Clear();
            chartVentas.Titles.Add("Ventas Totales por Producto");
        }

        private void ActualizarChart()
        {
            if (!chartVentas.Series.Any(s => s.Name == "Ventas"))
            {
                ConfigurarChart();
            }

            // Obtiene la serie "Ventas" y limpia los puntos actuales
            Series series = chartVentas.Series["Ventas"];
            series.Points.Clear();

            // Añade puntos de datos al gráfico basados en las ventas
            foreach (Ventas venta in VentaRepositorio.Ventas)
            {
                series.Points.AddXY(venta.producto, venta.total);
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }


        private void date_Ventas_ValueChanged(object sender, EventArgs e)
        {

        }

        private void rjcomboBox_Productos_OnSelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void rjTextBox1__TextChanged(object sender, EventArgs e)
        {

        }
        
        private void btn_guardar_Click(object sender, EventArgs e)
        {
            VentasForm ventasForm = new VentasForm();
            DialogResult = ventasForm.ShowDialog();
            if (DialogResult == DialogResult.OK)
            {
                VentaRepositorio.añadirVenta(ventasForm.Ventas);
                VisualizarVentas();
            }
        }

        private void box_AreaVentas_Enter(object sender, EventArgs e)
        {

        }

        private void lbl_Cantidad_Click(object sender, EventArgs e)
        {

        }

        private void lbl_SelecPago_Click(object sender, EventArgs e)
        {

        }

        private void formMessageBox1_Load(object sender, EventArgs e)
        {

        }

        private void btn_Limpiar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("¿Estás seguro de que deseas eliminar esta venta?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    string idventasEliminar = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
                    VentaRepositorio.EliminarVentas(idventasEliminar);
                    VisualizarVentas();
                }
            }
            else
            {
                MessageBox.Show("NO has seleccionado una Venta", "ERROR!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                string idventasModificado = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
                string producTosventasModificado = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                double cantidadventasModificado = Convert.ToDouble(dataGridView1.SelectedRows[0].Cells[2].Value);
                DateTime fechaventasModificado = DateTime.Parse(dataGridView1.SelectedRows[0].Cells[3].Value.ToString());
                string pagoventasModificado = dataGridView1.SelectedRows[0].Cells[4].Value.ToString();
                double totaldventasModificado = Convert.ToDouble(dataGridView1.SelectedRows[0].Cells[5].Value);

                Ventas ventasModificado = new Ventas(idventasModificado, producTosventasModificado,fechaventasModificado,cantidadventasModificado, pagoventasModificado, totaldventasModificado);
                VentasForm ventasForm = new VentasForm(ventasModificado);
               DialogResult= ventasForm.ShowDialog();
                if (DialogResult==DialogResult.OK)
                {
                    VentaRepositorio.actualizarVentas(idventasModificado,ventasForm.Ventas);
                    VisualizarVentas();
                }


            }
            else
            {
                MessageBox.Show("NO has selecionado nada", "ERROR!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
