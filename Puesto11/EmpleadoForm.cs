using Regitro_De_Empleado;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Puesto11
{
    public partial class EmpleadoForm : Form
    {
        public Empleado Empleado{  get; private set; }
        public EmpleadoForm()
        {
            InitializeComponent();
        }
        public EmpleadoForm(Empleado empleado)
        {
            InitializeComponent();
            tbxIdEmpleado.Texts = empleado.Id;
            tbxNombre.Texts = empleado.Nombre;
            tbxApellido1.Texts = empleado.apellido1;
            tbxApellido2.Texts = empleado.password;
            tbxEdad.Texts = empleado.Edad.ToString();
            tbxEmail.Texts = empleado.Email;
        }

        private void btn_Aceptar_Click(object sender, EventArgs e)
        {
            bool empeladoValidado = ValidarEmpleado(out string errorMsg);
            if (empeladoValidado)
            {
                Empleado = new Empleado(tbxIdEmpleado.Texts, tbxNombre.Texts, tbxApellido1.Texts, tbxApellido2.Texts, Convert.ToDouble(tbxEdad.Texts), tbxEmail.Texts);
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show(errorMsg,"Error!",MessageBoxButtons.OK,MessageBoxIcon.Error);
                this.DialogResult= DialogResult.Cancel;
            }
        }
        private bool ValidarEmpleado(out string errorMsg)
        {
            errorMsg = string.Empty;
            if(string.IsNullOrEmpty(tbxIdEmpleado.Texts)) {
                errorMsg += " NO PUEDE SER VACIO" + Environment.NewLine;
            }
            if (string.IsNullOrEmpty(tbxNombre.Texts))
            {

                errorMsg += "NO PUEDE SER VACIO" + Environment.NewLine;
            }
            if (string.IsNullOrEmpty(tbxApellido1.Texts))
            {

                errorMsg += "NO PUEDE SER VACIO" + Environment.NewLine;
            }
            if (string.IsNullOrEmpty(tbxApellido2.Texts))
            {
                errorMsg += "NO PUEDE SER VACIO" + Environment.NewLine;
            }

            bool edadOK = double.TryParse(tbxEdad.Texts, out double edad);
            if(edadOK)
            {
                if (edad < 16)
                {
                    errorMsg += "La edad Maxima debe ser 16 años"+Environment.NewLine;
                }
            }
            else
            {
                errorMsg += "La edad del empleado debe ser un numero valido"+Environment.NewLine;
            }

            if (string.IsNullOrEmpty(tbxEmail.Texts))
            {

                errorMsg += " NO PUEDE SER VACIO" + Environment.NewLine;
            }
            try
            {
                new MailAddress(tbxEmail.Texts);
            }catch(Exception ex)
            {
                errorMsg+="EL correo debo ser un formato correcto"+ Environment.NewLine;
            }
            return errorMsg == string.Empty;
        }
    }
}
