using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Puesto11
{
    public partial class FormularioAdmin : Form
    {
        private IconButton currenBtn;
        private Panel leftBorderBtn;
        private Form currentChildForm;

        public FormularioAdmin()
        {
            InitializeComponent();
            leftBorderBtn = new Panel();
            leftBorderBtn.Size = new Size(7, 60);
            pnl_ButtonAD.Controls.Add(leftBorderBtn);
            //para la pantalla 
            this.Text = String.Empty;
            this.ControlBox = false;
            this.DoubleBuffered = true;
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
        }

        private struct RGBcolor()
        {
            public static Color color1 = Color.FromArgb(172, 126, 241);
            public static Color color = Color.FromArgb(249, 118, 176);
            public static Color color3 = Color.FromArgb(253, 138, 114);
            public static Color color4 = Color.FromArgb(95, 77, 221);
            public static Color color5 = Color.FromArgb(249, 88, 155);
            public static Color color6 = Color.FromArgb(24, 161, 251);
        }

        private void ActivaButton(object senderBtn, Color color)
        {
            if (senderBtn != null)
            {
                DisableButton();
                //boton
                currenBtn = (IconButton)senderBtn;
                currenBtn.BackColor = Color.FromArgb(37, 36, 81);
                currenBtn.ForeColor = color;
                currenBtn.TextAlign = ContentAlignment.MiddleCenter;
                currenBtn.IconColor = color;
                currenBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
                currenBtn.ImageAlign = ContentAlignment.MiddleRight;
                //Border boton izquierda
                leftBorderBtn.BackColor = color;
                leftBorderBtn.Location = new Point(0, currenBtn.Location.Y);
                leftBorderBtn.Visible = true;
                leftBorderBtn.BringToFront();
                //Icon De Home
                btn_InicioAd.IconChar = currenBtn.IconChar;
                btn_InicioAd.IconColor = color;

            }
        }
        private void DisableButton()
        {
            if (currenBtn != null)
            {

                currenBtn.BackColor = Color.FromArgb(31, 30, 68);
                currenBtn.ForeColor = Color.Gainsboro;
                currenBtn.TextAlign = ContentAlignment.MiddleLeft;
                currenBtn.IconColor = Color.Gainsboro;
                currenBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
                currenBtn.ImageAlign = ContentAlignment.MiddleLeft;
            }

        }
        private void openChilForm(Form childForm)
        {

            if (childForm != null)
            {
                currentChildForm = childForm;
                childForm.TopLevel = false;
                childForm.FormBorderStyle = FormBorderStyle.None;
                childForm.Dock = DockStyle.Fill;
                panel_Open.Controls.Add(childForm);
                panel_Open.Tag = childForm;
                childForm.BringToFront();
                childForm.Show();
                lbl_Home.Text = childForm.Text;
            }

        }
        private void btn_listadeDeseos_Click(object sender, EventArgs e)
        {

        }

        private void FormularioAdmin_Load(object sender, EventArgs e)
        {

        }

        private void btn_Usuarios_Click(object sender, EventArgs e)
        {
            ActivaButton(sender, RGBcolor.color3);
            openChilForm(new Form2());
        }

        private void btn_ReportesAd_Click(object sender, EventArgs e)
        {
            ActivaButton(sender, RGBcolor.color);
        }

        private void btn_ProductoAd_Click(object sender, EventArgs e)
        {
            ActivaButton(sender, RGBcolor.color4);
            openChilForm(new Prodcutos());
        }

        private void btn_ganaciasAd_Click(object sender, EventArgs e)
        {
            ActivaButton(sender, RGBcolor.color5);
            openChilForm(new FormularioGanancias());
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            ActivaButton(sender, RGBcolor.color1);
            openChilForm(new Ajustes());

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]

        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        private void panel_Open_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void panel_tituloAd_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void pnl_ButtonAD_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void iconbutton_Exit_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormularioNoti noti = new FormularioNoti();
            noti.ShowDialog();
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void lbl_hours_Click(object sender, EventArgs e)
        {

        }
    }
}
