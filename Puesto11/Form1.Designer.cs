using System.Windows.Forms;
using FontAwesome.Sharp;

namespace Puesto11
{
    partial class Form1
        
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
       
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            fileSystemWatcher1 = new FileSystemWatcher();
            panelMenu = new Panel();
            btn_exit = new IconButton();
            btn_ventaas = new IconButton();
            btn_stock = new IconButton();
            btn_listadeDeseos = new IconButton();
            panel1 = new Panel();
            pic_Home = new PictureBox();
            fileSystemWatcher2 = new FileSystemWatcher();
            panel_titulo = new Panel();
            pictureBox2 = new PictureBox();
            picture_Minimizar = new PictureBox();
            picture_Cerrar = new PictureBox();
            label1 = new Label();
            icono_inicio = new IconPictureBox();
            lbl_Home = new Label();
            pnl_Shadow = new Panel();
            iconSplitButton1 = new IconSplitButton();
            Fecha_Hora = new System.Windows.Forms.Timer(components);
            lbl_hours = new Label();
            pnl_escritorio = new Panel();
            lbl_date = new Label();
            saldo = new IconPictureBox();
            productos = new IconPictureBox();
            truck = new IconPictureBox();
            pictureBox5 = new PictureBox();
            iconButton2 = new IconButton();
            iconButton1 = new IconButton();
            btn_Sari = new IconButton();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).BeginInit();
            panelMenu.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pic_Home).BeginInit();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher2).BeginInit();
            panel_titulo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picture_Minimizar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picture_Cerrar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)icono_inicio).BeginInit();
            pnl_escritorio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)saldo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)productos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)truck).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            SuspendLayout();
            // 
            // fileSystemWatcher1
            // 
            fileSystemWatcher1.EnableRaisingEvents = true;
            fileSystemWatcher1.SynchronizingObject = this;
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(31, 30, 68);
            panelMenu.Controls.Add(btn_exit);
            panelMenu.Controls.Add(btn_ventaas);
            panelMenu.Controls.Add(btn_stock);
            panelMenu.Controls.Add(btn_listadeDeseos);
            panelMenu.Controls.Add(panel1);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(220, 496);
            panelMenu.TabIndex = 0;
            panelMenu.Paint += panel1_Paint;
            // 
            // btn_exit
            // 
            btn_exit.Dock = DockStyle.Top;
            btn_exit.FlatAppearance.BorderSize = 0;
            btn_exit.FlatStyle = FlatStyle.Flat;
            btn_exit.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_exit.ForeColor = Color.Gainsboro;
            btn_exit.IconChar = IconChar.Gear;
            btn_exit.IconColor = Color.Gainsboro;
            btn_exit.IconFont = IconFont.Auto;
            btn_exit.IconSize = 32;
            btn_exit.ImageAlign = ContentAlignment.MiddleLeft;
            btn_exit.Location = new Point(0, 320);
            btn_exit.Name = "btn_exit";
            btn_exit.Size = new Size(220, 60);
            btn_exit.TabIndex = 6;
            btn_exit.Text = "Ajustes";
            btn_exit.TextAlign = ContentAlignment.MiddleLeft;
            btn_exit.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn_exit.UseVisualStyleBackColor = true;
            btn_exit.Click += btn_deseos_Click;
            // 
            // btn_ventaas
            // 
            btn_ventaas.Dock = DockStyle.Top;
            btn_ventaas.FlatAppearance.BorderSize = 0;
            btn_ventaas.FlatStyle = FlatStyle.Flat;
            btn_ventaas.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_ventaas.ForeColor = Color.Gainsboro;
            btn_ventaas.IconChar = IconChar.CalendarAlt;
            btn_ventaas.IconColor = Color.Gainsboro;
            btn_ventaas.IconFont = IconFont.Auto;
            btn_ventaas.IconSize = 32;
            btn_ventaas.ImageAlign = ContentAlignment.MiddleLeft;
            btn_ventaas.Location = new Point(0, 260);
            btn_ventaas.Name = "btn_ventaas";
            btn_ventaas.Size = new Size(220, 60);
            btn_ventaas.TabIndex = 4;
            btn_ventaas.Text = "Registro De Ventas";
            btn_ventaas.TextAlign = ContentAlignment.MiddleLeft;
            btn_ventaas.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn_ventaas.UseVisualStyleBackColor = true;
            btn_ventaas.Click += btn_cliente_Click;
            // 
            // btn_stock
            // 
            btn_stock.Dock = DockStyle.Top;
            btn_stock.FlatAppearance.BorderSize = 0;
            btn_stock.FlatStyle = FlatStyle.Flat;
            btn_stock.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_stock.ForeColor = Color.Gainsboro;
            btn_stock.IconChar = IconChar.Shop;
            btn_stock.IconColor = Color.Gainsboro;
            btn_stock.IconFont = IconFont.Auto;
            btn_stock.IconSize = 32;
            btn_stock.ImageAlign = ContentAlignment.MiddleLeft;
            btn_stock.Location = new Point(0, 200);
            btn_stock.Name = "btn_stock";
            btn_stock.Size = new Size(220, 60);
            btn_stock.TabIndex = 3;
            btn_stock.Text = "Productos";
            btn_stock.TextAlign = ContentAlignment.MiddleLeft;
            btn_stock.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn_stock.UseVisualStyleBackColor = true;
            btn_stock.Click += btn_productos_Click;
            // 
            // btn_listadeDeseos
            // 
            btn_listadeDeseos.Dock = DockStyle.Top;
            btn_listadeDeseos.FlatAppearance.BorderSize = 0;
            btn_listadeDeseos.FlatStyle = FlatStyle.Flat;
            btn_listadeDeseos.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_listadeDeseos.ForeColor = Color.Gainsboro;
            btn_listadeDeseos.IconChar = IconChar.ShoppingCart;
            btn_listadeDeseos.IconColor = Color.Gainsboro;
            btn_listadeDeseos.IconFont = IconFont.Auto;
            btn_listadeDeseos.IconSize = 32;
            btn_listadeDeseos.ImageAlign = ContentAlignment.MiddleLeft;
            btn_listadeDeseos.Location = new Point(0, 140);
            btn_listadeDeseos.Name = "btn_listadeDeseos";
            btn_listadeDeseos.Size = new Size(220, 60);
            btn_listadeDeseos.TabIndex = 0;
            btn_listadeDeseos.Text = "Lista de Deseos";
            btn_listadeDeseos.TextAlign = ContentAlignment.MiddleLeft;
            btn_listadeDeseos.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn_listadeDeseos.UseVisualStyleBackColor = true;
            btn_listadeDeseos.Click += iconButton1_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(pic_Home);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(220, 140);
            panel1.TabIndex = 1;
            panel1.Paint += panel1_Paint_1;
            // 
            // pic_Home
            // 
            pic_Home.Image = (Image)resources.GetObject("pic_Home.Image");
            pic_Home.Location = new Point(3, 3);
            pic_Home.Name = "pic_Home";
            pic_Home.Size = new Size(217, 180);
            pic_Home.SizeMode = PictureBoxSizeMode.Zoom;
            pic_Home.TabIndex = 0;
            pic_Home.TabStop = false;
            pic_Home.Click += pictureBox1_Click;
            // 
            // fileSystemWatcher2
            // 
            fileSystemWatcher2.EnableRaisingEvents = true;
            fileSystemWatcher2.SynchronizingObject = this;
            // 
            // panel_titulo
            // 
            panel_titulo.BackColor = Color.FromArgb(25, 25, 62);
            panel_titulo.Controls.Add(pictureBox2);
            panel_titulo.Controls.Add(picture_Minimizar);
            panel_titulo.Controls.Add(picture_Cerrar);
            panel_titulo.Controls.Add(label1);
            panel_titulo.Controls.Add(icono_inicio);
            panel_titulo.Controls.Add(lbl_Home);
            panel_titulo.Dock = DockStyle.Top;
            panel_titulo.Location = new Point(220, 0);
            panel_titulo.Name = "panel_titulo";
            panel_titulo.Size = new Size(759, 75);
            panel_titulo.TabIndex = 1;
            panel_titulo.Paint += panel_titulo_Paint;
            panel_titulo.MouseDown += panel_titulo_MouseDown;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(714, 27);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(33, 36);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // picture_Minimizar
            // 
            picture_Minimizar.BorderStyle = BorderStyle.FixedSingle;
            picture_Minimizar.Image = (Image)resources.GetObject("picture_Minimizar.Image");
            picture_Minimizar.Location = new Point(699, 0);
            picture_Minimizar.Name = "picture_Minimizar";
            picture_Minimizar.Size = new Size(24, 21);
            picture_Minimizar.SizeMode = PictureBoxSizeMode.Zoom;
            picture_Minimizar.TabIndex = 5;
            picture_Minimizar.TabStop = false;
            picture_Minimizar.Click += picture_Minimizar_Click;
            // 
            // picture_Cerrar
            // 
            picture_Cerrar.BorderStyle = BorderStyle.FixedSingle;
            picture_Cerrar.Image = (Image)resources.GetObject("picture_Cerrar.Image");
            picture_Cerrar.Location = new Point(728, 0);
            picture_Cerrar.Name = "picture_Cerrar";
            picture_Cerrar.Size = new Size(28, 21);
            picture_Cerrar.SizeMode = PictureBoxSizeMode.Zoom;
            picture_Cerrar.TabIndex = 4;
            picture_Cerrar.TabStop = false;
            picture_Cerrar.Click += picture_Cerrar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 32);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 3;
            // 
            // icono_inicio
            // 
            icono_inicio.BackColor = Color.FromArgb(25, 25, 62);
            icono_inicio.ForeColor = Color.MediumPurple;
            icono_inicio.IconChar = IconChar.HomeLgAlt;
            icono_inicio.IconColor = Color.MediumPurple;
            icono_inicio.IconFont = IconFont.Auto;
            icono_inicio.IconSize = 31;
            icono_inicio.Location = new Point(6, 24);
            icono_inicio.Name = "icono_inicio";
            icono_inicio.Size = new Size(32, 32);
            icono_inicio.TabIndex = 2;
            icono_inicio.TabStop = false;
            // 
            // lbl_Home
            // 
            lbl_Home.AutoSize = true;
            lbl_Home.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_Home.ForeColor = Color.Gainsboro;
            lbl_Home.Location = new Point(39, 32);
            lbl_Home.Name = "lbl_Home";
            lbl_Home.Size = new Size(42, 17);
            lbl_Home.TabIndex = 1;
            lbl_Home.Text = "Inicio";
            lbl_Home.Click += lbl_Home_Click_1;
            // 
            // pnl_Shadow
            // 
            pnl_Shadow.BackColor = Color.FromArgb(26, 24, 58);
            pnl_Shadow.Dock = DockStyle.Top;
            pnl_Shadow.Location = new Point(220, 75);
            pnl_Shadow.Name = "pnl_Shadow";
            pnl_Shadow.Size = new Size(759, 18);
            pnl_Shadow.TabIndex = 2;
            // 
            // iconSplitButton1
            // 
            iconSplitButton1.Flip = FlipOrientation.Normal;
            iconSplitButton1.IconChar = IconChar.None;
            iconSplitButton1.IconColor = Color.Black;
            iconSplitButton1.IconFont = IconFont.Auto;
            iconSplitButton1.IconSize = 48;
            iconSplitButton1.Name = "iconSplitButton1";
            iconSplitButton1.Rotation = 0D;
            iconSplitButton1.Size = new Size(23, 23);
            iconSplitButton1.Text = "iconSplitButton1";
            // 
            // Fecha_Hora
            // 
            Fecha_Hora.Enabled = true;
            Fecha_Hora.Tick += Fecha_Hora_Tick;
            // 
            // lbl_hours
            // 
            lbl_hours.AutoSize = true;
            lbl_hours.Font = new Font("Century Schoolbook", 60F);
            lbl_hours.ForeColor = Color.Gainsboro;
            lbl_hours.Location = new Point(354, 196);
            lbl_hours.Name = "lbl_hours";
            lbl_hours.Size = new Size(262, 95);
            lbl_hours.TabIndex = 4;
            lbl_hours.Text = "label1";
            lbl_hours.Click += lbl_hours_Click;
            // 
            // pnl_escritorio
            // 
            pnl_escritorio.BackColor = Color.FromArgb(34, 33, 74);
            pnl_escritorio.Controls.Add(lbl_date);
            pnl_escritorio.Controls.Add(saldo);
            pnl_escritorio.Controls.Add(productos);
            pnl_escritorio.Controls.Add(lbl_hours);
            pnl_escritorio.Controls.Add(truck);
            pnl_escritorio.Controls.Add(pictureBox5);
            pnl_escritorio.Controls.Add(iconButton2);
            pnl_escritorio.Controls.Add(iconButton1);
            pnl_escritorio.Controls.Add(btn_Sari);
            pnl_escritorio.Dock = DockStyle.Fill;
            pnl_escritorio.Location = new Point(220, 93);
            pnl_escritorio.Name = "pnl_escritorio";
            pnl_escritorio.Size = new Size(759, 403);
            pnl_escritorio.TabIndex = 3;
            // 
            // lbl_date
            // 
            lbl_date.AutoSize = true;
            lbl_date.Font = new Font("Century Gothic", 21F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_date.ForeColor = Color.DarkTurquoise;
            lbl_date.Location = new Point(363, 293);
            lbl_date.Name = "lbl_date";
            lbl_date.Size = new Size(99, 34);
            lbl_date.TabIndex = 5;
            lbl_date.Text = "label1";
            // 
            // saldo
            // 
            saldo.BackColor = Color.FromArgb(34, 33, 74);
            saldo.BorderStyle = BorderStyle.Fixed3D;
            saldo.ForeColor = Color.Peru;
            saldo.IconChar = IconChar.SackDollar;
            saldo.IconColor = Color.Peru;
            saldo.IconFont = IconFont.Auto;
            saldo.IconSize = 96;
            saldo.Location = new Point(651, 64);
            saldo.Name = "saldo";
            saldo.Size = new Size(96, 102);
            saldo.TabIndex = 40;
            saldo.TabStop = false;
            saldo.UseGdi = true;
            // 
            // productos
            // 
            productos.BackColor = Color.FromArgb(34, 33, 74);
            productos.BorderStyle = BorderStyle.Fixed3D;
            productos.ForeColor = Color.DarkGray;
            productos.IconChar = IconChar.Laptop;
            productos.IconColor = Color.DarkGray;
            productos.IconFont = IconFont.Auto;
            productos.IconSize = 96;
            productos.Location = new Point(501, 64);
            productos.Name = "productos";
            productos.Size = new Size(96, 102);
            productos.TabIndex = 39;
            productos.TabStop = false;
            productos.UseGdi = true;
            // 
            // truck
            // 
            truck.BackColor = Color.FromArgb(34, 33, 74);
            truck.BorderStyle = BorderStyle.Fixed3D;
            truck.ForeColor = Color.DimGray;
            truck.IconChar = IconChar.Truck;
            truck.IconColor = Color.DimGray;
            truck.IconFont = IconFont.Auto;
            truck.IconSize = 96;
            truck.Location = new Point(354, 64);
            truck.Name = "truck";
            truck.Size = new Size(96, 102);
            truck.TabIndex = 38;
            truck.TabStop = false;
            truck.UseGdi = true;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(12, 36);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(333, 342);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 35;
            pictureBox5.TabStop = false;
            // 
            // iconButton2
            // 
            iconButton2.BackColor = Color.FromArgb(0, 0, 64);
            iconButton2.FlatStyle = FlatStyle.Flat;
            iconButton2.Font = new Font("Century Gothic", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            iconButton2.ForeColor = Color.Gainsboro;
            iconButton2.IconChar = IconChar.None;
            iconButton2.IconColor = Color.Red;
            iconButton2.IconFont = IconFont.Auto;
            iconButton2.IconSize = 32;
            iconButton2.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton2.Location = new Point(651, 27);
            iconButton2.Name = "iconButton2";
            iconButton2.Size = new Size(96, 39);
            iconButton2.TabIndex = 37;
            iconButton2.Text = "Saldo";
            iconButton2.UseVisualStyleBackColor = false;
            // 
            // iconButton1
            // 
            iconButton1.BackColor = Color.FromArgb(0, 0, 64);
            iconButton1.FlatStyle = FlatStyle.Flat;
            iconButton1.Font = new Font("Century Gothic", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            iconButton1.ForeColor = Color.Gainsboro;
            iconButton1.IconChar = IconChar.None;
            iconButton1.IconColor = Color.Red;
            iconButton1.IconFont = IconFont.Auto;
            iconButton1.IconSize = 32;
            iconButton1.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton1.Location = new Point(501, 25);
            iconButton1.Name = "iconButton1";
            iconButton1.Size = new Size(96, 39);
            iconButton1.TabIndex = 36;
            iconButton1.Text = "Productos";
            iconButton1.UseVisualStyleBackColor = false;
            // 
            // btn_Sari
            // 
            btn_Sari.BackColor = Color.FromArgb(0, 0, 64);
            btn_Sari.FlatStyle = FlatStyle.Flat;
            btn_Sari.Font = new Font("Century Gothic", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Sari.ForeColor = Color.Gainsboro;
            btn_Sari.IconChar = IconChar.None;
            btn_Sari.IconColor = Color.Red;
            btn_Sari.IconFont = IconFont.Auto;
            btn_Sari.IconSize = 32;
            btn_Sari.ImageAlign = ContentAlignment.MiddleLeft;
            btn_Sari.Location = new Point(354, 25);
            btn_Sari.Name = "btn_Sari";
            btn_Sari.Size = new Size(96, 39);
            btn_Sari.TabIndex = 34;
            btn_Sari.Text = "Provedores";
            btn_Sari.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(979, 496);
            Controls.Add(pnl_escritorio);
            Controls.Add(pnl_Shadow);
            Controls.Add(panel_titulo);
            Controls.Add(panelMenu);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).EndInit();
            panelMenu.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pic_Home).EndInit();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher2).EndInit();
            panel_titulo.ResumeLayout(false);
            panel_titulo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)picture_Minimizar).EndInit();
            ((System.ComponentModel.ISupportInitialize)picture_Cerrar).EndInit();
            ((System.ComponentModel.ISupportInitialize)icono_inicio).EndInit();
            pnl_escritorio.ResumeLayout(false);
            pnl_escritorio.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)saldo).EndInit();
            ((System.ComponentModel.ISupportInitialize)productos).EndInit();
            ((System.ComponentModel.ISupportInitialize)truck).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ResumeLayout(false);
        }


        #endregion

        private FileSystemWatcher fileSystemWatcher1;
        private Panel panelMenu;
        private FontAwesome.Sharp.IconButton btn_listadeDeseos;
        private Panel panel1;
        private FontAwesome.Sharp.IconButton btn_exit; 
        private FontAwesome.Sharp.IconButton btn_ventaas;
        private FontAwesome.Sharp.IconButton btn_stock;
        private FileSystemWatcher fileSystemWatcher2;
        private PictureBox pic_Home;
        private Panel panel_titulo;
        private Label lbl_Home;
        private IconPictureBox icono_inicio;
        private Label label1;
        private Panel pnl_Shadow;
        private PictureBox picture_Cerrar;
        private PictureBox picture_Minimizar;
        private IconSplitButton iconSplitButton1;
        private System.Windows.Forms.Timer Fecha_Hora;
        private PictureBox pictureBox2;
        private Panel pnl_escritorio;
        private Label lbl_hours;
        private Label lbl_date;
        private IconPictureBox saldo;
        private IconPictureBox productos;
        private IconPictureBox truck;
        private PictureBox pictureBox5;
        private IconButton iconButton2;
        private IconButton iconButton1;
        private IconButton btn_Sari;
    }

}
