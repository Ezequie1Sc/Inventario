using Newtonsoft.Json;
using Puesto11;
using Regitro_De_Empleado;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Puesto11
{
    public partial class Prodcutos : Form
    {
        public Producto Producto { get; private set; }

        public Prodcutos(Producto producto)
        {
            InitializeComponent();
            tbxIDPersonalizado.Texts = producto.IdProducto.ToString();
            tbxNombreProducto.Texts = producto.Nombre.ToString();
            tbx_Descripcion.Texts = producto.Descripcion.ToString();
            tbxExistencia.Texts = producto.EnExistencia.ToString();
            tbxPrecio.Texts = producto.Precio.ToString();
        }

        public Prodcutos()
        {
            InitializeComponent();
            ProductoRepositorio.InicializarRepositorio();
            VisualizarProductos();
        }


        private void VisualizarProductos()
        {
            // Limpiar el DataGridView
            dataGridView1.Rows.Clear();

            foreach (Producto producto in ProductoRepositorio.Productos)
            {
                int rowIndex = dataGridView1.Rows.Add();
                dataGridView1.Rows[rowIndex].Cells[0].Value = producto.IdProducto.ToString();
                dataGridView1.Rows[rowIndex].Cells[1].Value = producto.Nombre;
                dataGridView1.Rows[rowIndex].Cells[2].Value = producto.Descripcion;
                dataGridView1.Rows[rowIndex].Cells[3].Value = producto.EnExistencia.ToString();
                dataGridView1.Rows[rowIndex].Cells[4].Value = producto.Precio.ToString("F2");
            }
        }

        private void btn_Agregar_Click(object sender, EventArgs e)
        {
            if (!ValidarProducto(out string errorMsg))
            {
                MessageBox.Show(errorMsg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string idProducto = tbxIDPersonalizado.Texts;
            string nombre = tbxNombreProducto.Texts;
            string descripcion = tbx_Descripcion.Texts;
            double EnExistencias = double.Parse(tbxExistencia.Texts);
            double precio = double.Parse(tbxPrecio.Texts);

            // Crear el objeto Producto
            Producto nuevoProducto = new Producto(idProducto, nombre, descripcion, EnExistencias, precio);

            // Agregar el producto al repositorio
            ProductoRepositorio.AgregarProducto(nuevoProducto);

            // Enviar datos al servidor
            ProductoRepositorio.ConectarYEnviarDatos();

            // Actualizar la visualización en el DataGridView
            VisualizarProductos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                string idProductoModificar = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
                string nombreProductoModificar = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                string descripcionProductoModificar = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
                double existenciaProductoModificar = Convert.ToDouble(dataGridView1.SelectedRows[0].Cells[3].Value);
                double precioProductoModificar = Convert.ToDouble(dataGridView1.SelectedRows[0].Cells[4].Value);

                tbxIDPersonalizado.Texts = idProductoModificar;
                tbxNombreProducto.Texts = nombreProductoModificar;
                tbx_Descripcion.Texts = descripcionProductoModificar;
                tbxExistencia.Texts = existenciaProductoModificar.ToString();
                tbxPrecio.Texts = precioProductoModificar.ToString();

                Producto productoModificado = new Producto(idProductoModificar, nombreProductoModificar, descripcionProductoModificar, existenciaProductoModificar, precioProductoModificar);
                ProductoRepositorio.ActualizarProducto(idProductoModificar, productoModificado);

           

                VisualizarProductos();
            }
            else
            {
                MessageBox.Show("No has seleccionado ningún producto para editar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Eliminar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                string idProducto = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();

                DialogResult resultado = MessageBox.Show("¿Estás seguro de que quieres eliminar este producto?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    ProductoRepositorio.EliminarProducto(idProducto);

                    // Enviar datos al servidor
                    ProductoRepositorio.ConectarYEnviarDatos();

                    VisualizarProductos();
                }
            }
            else
            {
                MessageBox.Show("No has seleccionado ningún producto para eliminar o la lista de productos está vacía", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarProducto(out string errorMsg)
        {
            errorMsg = string.Empty;
            if (string.IsNullOrEmpty(tbxIDPersonalizado.Texts))
            {
                errorMsg += "El ID no puede estar vacío" + Environment.NewLine;
            }
            if (string.IsNullOrEmpty(tbxNombreProducto.Texts))
            {
                errorMsg += "El nombre no puede estar vacío" + Environment.NewLine;
            }
            if (string.IsNullOrEmpty(tbx_Descripcion.Texts))
            {
                errorMsg += "La descripción no puede estar vacía" + Environment.NewLine;
            }

            if (!double.TryParse(tbxExistencia.Texts, out double existencia) || existencia <= 0)
            {
                errorMsg += "La existencia debe ser un número válido y mayor que 0" + Environment.NewLine;
            }

            if (!double.TryParse(tbxPrecio.Texts, out double precio) || precio <= 0)
            {
                errorMsg += "El precio debe ser un número válido y mayor que 0" + Environment.NewLine;
            }

            return errorMsg == string.Empty;
        }

        private void btn_Limpiar_Click_1(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            tbxIDPersonalizado.Text = "";
            tbxNombreProducto.Text = "";
            tbx_Descripcion.Text = "";
            tbxExistencia.Text = "";
            tbxPrecio.Text = "";
        }

        private void vScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {
            // Puedes agregar funcionalidad si es necesario
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Puedes agregar funcionalidad si es necesario
        }

        private void txtArea_Cantidad_TextChanged(object sender, EventArgs e)
        {
            // Puedes agregar funcionalidad si es necesario
        }

        private void rjTextBox3__TextChanged(object sender, EventArgs e)
        {
            // Puedes agregar funcionalidad si es necesario
        }

        private void btn_Limpiar_Click(object sender, EventArgs e)
        {
            // Puedes agregar funcionalidad si es necesario
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Puedes agregar funcionalidad si es necesario
        }

        private void lbl_Cabtidad_Click(object sender, EventArgs e)
        {
            // Puedes agregar funcionalidad si es necesario
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
            // Puedes agregar funcionalidad si es necesario
        }

        private void tbxExistencia__TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_Guardar_Click(object sender, EventArgs e)
        {
            // Puedes agregar funcionalidad si es necesario
        }
    }
}
