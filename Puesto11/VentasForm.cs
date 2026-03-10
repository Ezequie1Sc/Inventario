using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms;

namespace Puesto11
{
    public partial class VentasForm : Form
    {
        public Ventas Ventas { get; private set; }

        public VentasForm()
        {
            InitializeComponent();
           
           
        }
        public VentasForm(Ventas ventas)
        {
            InitializeComponent();
            VentaRepositorio.InicializarRepositorioVentas();
            tbxIdVentas.Texts = ventas.IdVenta;
            comboBox1_Producto.SelectedItem = ventas.producto;
            tbxCantidad.Texts = ventas.cantidad.ToString();
            DatePicker_Fecha.Value = ventas.fecha;
            comboBox2_Pago.SelectedItem=ventas.pago;
            tbxTotal.Texts = ventas.total.ToString();   






        }

        private void btn_Aceptar_Click(object sender, EventArgs e)
        {
            bool ventasValidado = validarVentas(out string errorMsg);
            string productoSeleccionado =comboBox1_Producto.SelectedItem.ToString();
            string pagoSeleccionado =comboBox2_Pago.SelectedItem.ToString();

            DateTime fechaVenta = DatePicker_Fecha.Value;

            if (ventasValidado)
            {
              Ventas = new Ventas(tbxIdVentas.Texts,productoSeleccionado, fechaVenta, Convert.ToDouble(tbxCantidad.Texts), pagoSeleccionado, Convert.ToDouble(tbxTotal.Texts));
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show(errorMsg, "ERROR!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.Cancel;
            }
        }

        private bool validarVentas(out String errorMsg)
        {
            errorMsg = String.Empty;
            if(String.IsNullOrEmpty(tbxIdVentas.Texts))
            {
                errorMsg += "No puede ser Vacio"+Environment.NewLine;
            }
           bool cantidadOK=double.TryParse(tbxCantidad.Texts,out double cantidad);
            if(cantidadOK)
            {
                if (cantidad ==0)
                {
                    errorMsg+="Digite un numero valido" + Environment.NewLine;
                }
                
            }
            bool TotalOK = double.TryParse(tbxTotal.Texts, out double total);
            if (TotalOK)
            {
                if (total == 0)
                {
                    errorMsg += "Digite un numero valido" + Environment.NewLine;
                }
            }

            return errorMsg== String.Empty;
        }
    }
}
