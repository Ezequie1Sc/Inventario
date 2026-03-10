using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Drawing.Text;
using System.Diagnostics.Eventing.Reader;
using Regitro_De_Empleado; //para la pantalla 


namespace Puesto11
{
    public partial class FormularioLoggin : Form

    {
        public static List<Empleado> Empleados { get; private set; }



        public FormularioLoggin()
        {
            InitializeComponent();
        }
        public FormularioLoggin(Empleado empleado)
        {
            InitializeComponent();
            rjTextBox1_Usuario.Texts = empleado.Email;
            rjTextBox1_password.Texts= empleado.password;

        }
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);
        

        private void label1_Click(object sender, EventArgs e)
        {

        }
       

        private void FormularioLoggin_Load(object sender, EventArgs e)
        {

        }

        private void picture_Cerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void picture_Minimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btn_Acceder_Click(object sender, EventArgs e)
        //hago que cuando ya no lo use lo boore de manera mas sencilla 
        {
           String email= rjTextBox1_Usuario.Texts;
            String password=rjTextBox1_password.Texts;

            if (ValidarAdmin(email,password))
            {
                // Si las credenciales son de administrador, mostramos el formulario de bienvenida para el administrador.
                this.Hide();
                FormularioWelcome welcomeAdmin = new FormularioWelcome();
                welcomeAdmin.ShowDialog();
                FormularioAdmin admin = new FormularioAdmin();
                admin.ShowDialog();
                this.Close();
            }
            else if (ValidarCredenciales(email,password))
            {
                // Si las credenciales son de un usuario normal, mostramos el formulario de bienvenida para el usuario normal.
                this.Hide();
                FormularioWelcome welcome = new FormularioWelcome();
                welcome.ShowDialog();
                Form1 emp = new Form1();
                emp.ShowDialog();
                this.Close();
            }
            else
            {
                // Si las credenciales son inválidas, mostramos un mensaje de error.
                MessageBox.Show("Usuario o contraseña incorrectos", "Error de inicio de sesión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private bool ValidarCredenciales(string usuario, string contraseña)
        {
     
        Dictionary<string, string> usuarios = new Dictionary<string, string>()
{
                 {"Katia Jaqueline", "Katia123"},
   };

            return usuarios.ContainsKey(usuario) && usuarios[usuario] == contraseña;


        }
        private bool ValidarAdmin(string usuario, string contraseña)
        {

            return usuario == "Ezequiel" && contraseña == "E";
        }


        private void picture_User_Click(object sender, EventArgs e)
        {

        }
        //hago que se borre lo que esta escrito al momento de que el usuario digite 
      
       



        private void label1_Click_1(object sender, EventArgs e)
        {

        }
        //PARA QUE SE PUEDA MOVER LA PANTALLA 
        private void FormularioLoggin_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void pnl_izquierda_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void txtBox_password_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        //METODO PARA VER CONTRASEÑA
        private void check_visible_CheckedChanged(object sender, EventArgs e)
        {
            if (check_visible.Checked)
            {
                rjTextBox1_password.PasswordChar = false;
            }
            else
            {
                rjTextBox1_password.PasswordChar = true;
            }
        }

        private void txtBox_Usuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }



        private void rjTextBox1__TextChanged(object sender, EventArgs e)
        {

        }

        private void rjTextBox1_Usuario_Enter(object sender, EventArgs e)
        {
            if (rjTextBox1_Usuario.Texts == "USUARIO")
            {
                rjTextBox1_Usuario.Texts = "";
                rjTextBox1_Usuario.ForeColor = Color.LightGray;
            }
        }

        private void rjTextBox1_Usuario_Leave(object sender, EventArgs e)
        {
            if (rjTextBox1_Usuario.Texts == "")
            {
                rjTextBox1_Usuario.Texts = "USUARIO";
                rjTextBox1_Usuario.ForeColor = Color.DimGray;
            }
        }

        private void rjTextBox1_password_Enter(object sender, EventArgs e)
        {
            if (rjTextBox1_password.Texts == "CONTRASEÑA")
            {
                rjTextBox1_password.Texts = "";
                rjTextBox1_password.ForeColor = Color.LightGray;
                rjTextBox1_password.PasswordChar = true;

            }
        }

        private void rjTextBox1_password__TextChanged(object sender, EventArgs e)
        {

        }

        private void rjTextBox1_password_Leave(object sender, EventArgs e)
        {
            if (rjTextBox1_password.Texts == "")
            {
                rjTextBox1_password.Texts = "CONTRASEÑA";
                rjTextBox1_password.ForeColor = Color.DimGray;
                rjTextBox1_password.PasswordChar = false;
            }
        }

        private void rjTextBox1_Usuario__TextChanged(object sender, EventArgs e)
        {

        }
    }
}
