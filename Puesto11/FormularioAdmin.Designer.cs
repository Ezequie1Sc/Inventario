namespace Puesto11
{
    partial class FormularioAdmin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormularioAdmin));
            pnl_ButtonAD = new Panel();
            iconbutton_Exit = new FontAwesome.Sharp.IconPictureBox();
            btn_AjustesAdmin = new FontAwesome.Sharp.IconButton();
            btn_ganaciasAd = new FontAwesome.Sharp.IconButton();
            btn_ProductoAd = new FontAwesome.Sharp.IconButton();
            btn_UsuariosAd = new FontAwesome.Sharp.IconButton();
            panel_picture = new Panel();
            pic_Home = new PictureBox();
            panel_Open = new Panel();
            DatePicker_Fecha = new RJDatePicker();
            pictureBox5 = new PictureBox();
            saldo = new FontAwesome.Sharp.IconPictureBox();
            btn_Sari = new FontAwesome.Sharp.IconButton();
            lbl_hours = new Label();
            productos = new FontAwesome.Sharp.IconPictureBox();
            iconButton1 = new FontAwesome.Sharp.IconButton();
            iconButton2 = new FontAwesome.Sharp.IconButton();
            truck = new FontAwesome.Sharp.IconPictureBox();
            panel_tituloAd = new Panel();
            pictureBox3 = new PictureBox();
            label1 = new Label();
            btn_InicioAd = new FontAwesome.Sharp.IconPictureBox();
            lbl_Home = new Label();
            pnl_ShadowAd = new Panel();
            pnl_ButtonAD.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconbutton_Exit).BeginInit();
            panel_picture.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pic_Home).BeginInit();
            panel_Open.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)saldo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)productos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)truck).BeginInit();
            panel_tituloAd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btn_InicioAd).BeginInit();
            SuspendLayout();
            // 
            // pnl_ButtonAD
            // 
            pnl_ButtonAD.BackColor = Color.FromArgb(25, 25, 80);
            pnl_ButtonAD.Controls.Add(iconbutton_Exit);
            pnl_ButtonAD.Controls.Add(btn_AjustesAdmin);
            pnl_ButtonAD.Controls.Add(btn_ganaciasAd);
            pnl_ButtonAD.Controls.Add(btn_ProductoAd);
            pnl_ButtonAD.Controls.Add(btn_UsuariosAd);
            pnl_ButtonAD.Controls.Add(panel_picture);
            pnl_ButtonAD.Dock = DockStyle.Left;
            pnl_ButtonAD.Location = new Point(0, 0);
            pnl_ButtonAD.Name = "pnl_ButtonAD";
            pnl_ButtonAD.Size = new Size(183, 496);
            pnl_ButtonAD.TabIndex = 0;
            pnl_ButtonAD.MouseDown += pnl_ButtonAD_MouseDown;
            // 
            // iconbutton_Exit
            // 
            iconbutton_Exit.BackColor = Color.FromArgb(25, 25, 80);
            iconbutton_Exit.ForeColor = Color.Red;
            iconbutton_Exit.IconChar = FontAwesome.Sharp.IconChar.PowerOff;
            iconbutton_Exit.IconColor = Color.Red;
            iconbutton_Exit.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconbutton_Exit.IconSize = 38;
            iconbutton_Exit.Location = new Point(0, 458);
            iconbutton_Exit.Name = "iconbutton_Exit";
            iconbutton_Exit.Size = new Size(39, 38);
            iconbutton_Exit.TabIndex = 10;
            iconbutton_Exit.TabStop = false;
            iconbutton_Exit.Click += iconbutton_Exit_Click;
            // 
            // btn_AjustesAdmin
            // 
            btn_AjustesAdmin.FlatAppearance.BorderSize = 0;
            btn_AjustesAdmin.FlatStyle = FlatStyle.Flat;
            btn_AjustesAdmin.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_AjustesAdmin.ForeColor = Color.Gainsboro;
            btn_AjustesAdmin.IconChar = FontAwesome.Sharp.IconChar.Gear;
            btn_AjustesAdmin.IconColor = Color.Gainsboro;
            btn_AjustesAdmin.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_AjustesAdmin.IconSize = 32;
            btn_AjustesAdmin.ImageAlign = ContentAlignment.MiddleLeft;
            btn_AjustesAdmin.Location = new Point(3, 293);
            btn_AjustesAdmin.Name = "btn_AjustesAdmin";
            btn_AjustesAdmin.Size = new Size(177, 56);
            btn_AjustesAdmin.TabIndex = 9;
            btn_AjustesAdmin.Text = "Ajustes";
            btn_AjustesAdmin.TextAlign = ContentAlignment.MiddleLeft;
            btn_AjustesAdmin.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn_AjustesAdmin.UseVisualStyleBackColor = true;
            btn_AjustesAdmin.Click += iconButton1_Click;
            // 
            // btn_ganaciasAd
            // 
            btn_ganaciasAd.FlatAppearance.BorderSize = 0;
            btn_ganaciasAd.FlatStyle = FlatStyle.Flat;
            btn_ganaciasAd.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_ganaciasAd.ForeColor = Color.Gainsboro;
            btn_ganaciasAd.IconChar = FontAwesome.Sharp.IconChar.MoneyBillTrendUp;
            btn_ganaciasAd.IconColor = Color.Gainsboro;
            btn_ganaciasAd.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_ganaciasAd.IconSize = 32;
            btn_ganaciasAd.ImageAlign = ContentAlignment.MiddleLeft;
            btn_ganaciasAd.Location = new Point(0, 187);
            btn_ganaciasAd.Name = "btn_ganaciasAd";
            btn_ganaciasAd.Size = new Size(177, 60);
            btn_ganaciasAd.TabIndex = 8;
            btn_ganaciasAd.Text = "Ganancias";
            btn_ganaciasAd.TextAlign = ContentAlignment.MiddleLeft;
            btn_ganaciasAd.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn_ganaciasAd.UseVisualStyleBackColor = true;
            btn_ganaciasAd.Click += btn_ganaciasAd_Click;
            // 
            // btn_ProductoAd
            // 
            btn_ProductoAd.FlatAppearance.BorderSize = 0;
            btn_ProductoAd.FlatStyle = FlatStyle.Flat;
            btn_ProductoAd.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_ProductoAd.ForeColor = Color.Gainsboro;
            btn_ProductoAd.IconChar = FontAwesome.Sharp.IconChar.ShoppingBasket;
            btn_ProductoAd.IconColor = Color.Gainsboro;
            btn_ProductoAd.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_ProductoAd.IconSize = 32;
            btn_ProductoAd.ImageAlign = ContentAlignment.MiddleLeft;
            btn_ProductoAd.Location = new Point(0, 238);
            btn_ProductoAd.Name = "btn_ProductoAd";
            btn_ProductoAd.Size = new Size(177, 60);
            btn_ProductoAd.TabIndex = 7;
            btn_ProductoAd.Text = "Productos";
            btn_ProductoAd.TextAlign = ContentAlignment.MiddleLeft;
            btn_ProductoAd.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn_ProductoAd.UseVisualStyleBackColor = true;
            btn_ProductoAd.Click += btn_ProductoAd_Click;
            // 
            // btn_UsuariosAd
            // 
            btn_UsuariosAd.FlatAppearance.BorderSize = 0;
            btn_UsuariosAd.FlatStyle = FlatStyle.Flat;
            btn_UsuariosAd.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_UsuariosAd.ForeColor = Color.Gainsboro;
            btn_UsuariosAd.IconChar = FontAwesome.Sharp.IconChar.UserShield;
            btn_UsuariosAd.IconColor = Color.Gainsboro;
            btn_UsuariosAd.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_UsuariosAd.IconSize = 32;
            btn_UsuariosAd.ImageAlign = ContentAlignment.MiddleLeft;
            btn_UsuariosAd.Location = new Point(3, 134);
            btn_UsuariosAd.Name = "btn_UsuariosAd";
            btn_UsuariosAd.Size = new Size(178, 60);
            btn_UsuariosAd.TabIndex = 6;
            btn_UsuariosAd.Text = "Usuarios";
            btn_UsuariosAd.TextAlign = ContentAlignment.MiddleLeft;
            btn_UsuariosAd.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn_UsuariosAd.UseVisualStyleBackColor = true;
            btn_UsuariosAd.Click += btn_Usuarios_Click;
            // 
            // panel_picture
            // 
            panel_picture.Controls.Add(pic_Home);
            panel_picture.Location = new Point(3, 4);
            panel_picture.Name = "panel_picture";
            panel_picture.Size = new Size(180, 107);
            panel_picture.TabIndex = 0;
            // 
            // pic_Home
            // 
            pic_Home.Image = (Image)resources.GetObject("pic_Home.Image");
            pic_Home.Location = new Point(6, 0);
            pic_Home.Name = "pic_Home";
            pic_Home.Size = new Size(168, 104);
            pic_Home.SizeMode = PictureBoxSizeMode.Zoom;
            pic_Home.TabIndex = 1;
            pic_Home.TabStop = false;
            // 
            // panel_Open
            // 
            panel_Open.BackColor = Color.FromArgb(25, 25, 80);
            panel_Open.Controls.Add(DatePicker_Fecha);
            panel_Open.Controls.Add(pictureBox5);
            panel_Open.Controls.Add(saldo);
            panel_Open.Controls.Add(btn_Sari);
            panel_Open.Controls.Add(lbl_hours);
            panel_Open.Controls.Add(productos);
            panel_Open.Controls.Add(iconButton1);
            panel_Open.Controls.Add(iconButton2);
            panel_Open.Controls.Add(truck);
            panel_Open.Dock = DockStyle.Fill;
            panel_Open.Location = new Point(183, 93);
            panel_Open.Name = "panel_Open";
            panel_Open.Size = new Size(796, 403);
            panel_Open.TabIndex = 4;
            panel_Open.MouseDown += panel_Open_MouseDown;
            // 
            // DatePicker_Fecha
            // 
            DatePicker_Fecha.BorderColor = Color.DarkMagenta;
            DatePicker_Fecha.BorderSize = 0;
            DatePicker_Fecha.Font = new Font("Segoe UI", 9.5F);
            DatePicker_Fecha.Location = new Point(461, 270);
            DatePicker_Fecha.MinimumSize = new Size(0, 35);
            DatePicker_Fecha.Name = "DatePicker_Fecha";
            DatePicker_Fecha.Size = new Size(199, 35);
            DatePicker_Fecha.SkinColor = Color.MediumSlateBlue;
            DatePicker_Fecha.TabIndex = 50;
            DatePicker_Fecha.TextColor = Color.Indigo;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(26, 28);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(333, 342);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 44;
            pictureBox5.TabStop = false;
            // 
            // saldo
            // 
            saldo.BackColor = Color.FromArgb(34, 33, 74);
            saldo.BorderStyle = BorderStyle.Fixed3D;
            saldo.ForeColor = Color.Peru;
            saldo.IconChar = FontAwesome.Sharp.IconChar.SackDollar;
            saldo.IconColor = Color.Peru;
            saldo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            saldo.IconSize = 96;
            saldo.Location = new Point(665, 56);
            saldo.Name = "saldo";
            saldo.Size = new Size(96, 102);
            saldo.TabIndex = 49;
            saldo.TabStop = false;
            saldo.UseGdi = true;
            // 
            // btn_Sari
            // 
            btn_Sari.BackColor = Color.FromArgb(0, 0, 64);
            btn_Sari.FlatStyle = FlatStyle.Flat;
            btn_Sari.Font = new Font("Century Gothic", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Sari.ForeColor = Color.Gainsboro;
            btn_Sari.IconChar = FontAwesome.Sharp.IconChar.None;
            btn_Sari.IconColor = Color.Red;
            btn_Sari.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_Sari.IconSize = 32;
            btn_Sari.ImageAlign = ContentAlignment.MiddleLeft;
            btn_Sari.Location = new Point(368, 17);
            btn_Sari.Name = "btn_Sari";
            btn_Sari.Size = new Size(96, 39);
            btn_Sari.TabIndex = 43;
            btn_Sari.Text = "Provedores";
            btn_Sari.UseVisualStyleBackColor = false;
            // 
            // lbl_hours
            // 
            lbl_hours.AutoSize = true;
            lbl_hours.Font = new Font("Century Schoolbook", 31F);
            lbl_hours.ForeColor = Color.Gainsboro;
            lbl_hours.Location = new Point(365, 206);
            lbl_hours.Name = "lbl_hours";
            lbl_hours.Size = new Size(407, 50);
            lbl_hours.TabIndex = 41;
            lbl_hours.Text = "Eres Administrador";
            // 
            // productos
            // 
            productos.BackColor = Color.FromArgb(34, 33, 74);
            productos.BorderStyle = BorderStyle.Fixed3D;
            productos.ForeColor = Color.DarkGray;
            productos.IconChar = FontAwesome.Sharp.IconChar.Laptop;
            productos.IconColor = Color.DarkGray;
            productos.IconFont = FontAwesome.Sharp.IconFont.Auto;
            productos.IconSize = 96;
            productos.Location = new Point(515, 56);
            productos.Name = "productos";
            productos.Size = new Size(96, 102);
            productos.TabIndex = 48;
            productos.TabStop = false;
            productos.UseGdi = true;
            // 
            // iconButton1
            // 
            iconButton1.BackColor = Color.FromArgb(0, 0, 64);
            iconButton1.FlatStyle = FlatStyle.Flat;
            iconButton1.Font = new Font("Century Gothic", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            iconButton1.ForeColor = Color.Gainsboro;
            iconButton1.IconChar = FontAwesome.Sharp.IconChar.None;
            iconButton1.IconColor = Color.Red;
            iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton1.IconSize = 32;
            iconButton1.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton1.Location = new Point(515, 17);
            iconButton1.Name = "iconButton1";
            iconButton1.Size = new Size(96, 39);
            iconButton1.TabIndex = 45;
            iconButton1.Text = "Productos";
            iconButton1.UseVisualStyleBackColor = false;
            // 
            // iconButton2
            // 
            iconButton2.BackColor = Color.FromArgb(0, 0, 64);
            iconButton2.FlatStyle = FlatStyle.Flat;
            iconButton2.Font = new Font("Century Gothic", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            iconButton2.ForeColor = Color.Gainsboro;
            iconButton2.IconChar = FontAwesome.Sharp.IconChar.None;
            iconButton2.IconColor = Color.Red;
            iconButton2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton2.IconSize = 32;
            iconButton2.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton2.Location = new Point(665, 19);
            iconButton2.Name = "iconButton2";
            iconButton2.Size = new Size(96, 39);
            iconButton2.TabIndex = 46;
            iconButton2.Text = "Saldo";
            iconButton2.UseVisualStyleBackColor = false;
            // 
            // truck
            // 
            truck.BackColor = Color.FromArgb(34, 33, 74);
            truck.BorderStyle = BorderStyle.Fixed3D;
            truck.ForeColor = Color.DimGray;
            truck.IconChar = FontAwesome.Sharp.IconChar.Truck;
            truck.IconColor = Color.DimGray;
            truck.IconFont = FontAwesome.Sharp.IconFont.Auto;
            truck.IconSize = 96;
            truck.Location = new Point(368, 56);
            truck.Name = "truck";
            truck.Size = new Size(96, 102);
            truck.TabIndex = 47;
            truck.TabStop = false;
            truck.UseGdi = true;
            // 
            // panel_tituloAd
            // 
            panel_tituloAd.BackColor = Color.FromArgb(25, 25, 100);
            panel_tituloAd.Controls.Add(pictureBox3);
            panel_tituloAd.Controls.Add(label1);
            panel_tituloAd.Controls.Add(btn_InicioAd);
            panel_tituloAd.Controls.Add(lbl_Home);
            panel_tituloAd.Dock = DockStyle.Top;
            panel_tituloAd.Location = new Point(183, 0);
            panel_tituloAd.Name = "panel_tituloAd";
            panel_tituloAd.Size = new Size(796, 75);
            panel_tituloAd.TabIndex = 2;
            panel_tituloAd.MouseDown += panel_tituloAd_MouseDown;
            // 
            // pictureBox3
            // 
            pictureBox3.BorderStyle = BorderStyle.FixedSingle;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(756, 0);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(28, 21);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 8;
            pictureBox3.TabStop = false;
            pictureBox3.Click += pictureBox3_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 32);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 3;
            // 
            // btn_InicioAd
            // 
            btn_InicioAd.BackColor = Color.FromArgb(25, 25, 100);
            btn_InicioAd.ForeColor = Color.MediumPurple;
            btn_InicioAd.IconChar = FontAwesome.Sharp.IconChar.HomeLgAlt;
            btn_InicioAd.IconColor = Color.MediumPurple;
            btn_InicioAd.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_InicioAd.IconSize = 31;
            btn_InicioAd.Location = new Point(6, 24);
            btn_InicioAd.Name = "btn_InicioAd";
            btn_InicioAd.Size = new Size(32, 32);
            btn_InicioAd.TabIndex = 2;
            btn_InicioAd.TabStop = false;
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
            // 
            // pnl_ShadowAd
            // 
            pnl_ShadowAd.BackColor = Color.FromArgb(26, 24, 83);
            pnl_ShadowAd.Dock = DockStyle.Top;
            pnl_ShadowAd.Location = new Point(183, 75);
            pnl_ShadowAd.Name = "pnl_ShadowAd";
            pnl_ShadowAd.Size = new Size(796, 18);
            pnl_ShadowAd.TabIndex = 3;
            // 
            // FormularioAdmin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(25, 25, 62);
            ClientSize = new Size(979, 496);
            Controls.Add(panel_Open);
            Controls.Add(pnl_ShadowAd);
            Controls.Add(panel_tituloAd);
            Controls.Add(pnl_ButtonAD);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormularioAdmin";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Administrador";
            Load += FormularioAdmin_Load;
            pnl_ButtonAD.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)iconbutton_Exit).EndInit();
            panel_picture.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pic_Home).EndInit();
            panel_Open.ResumeLayout(false);
            panel_Open.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)saldo).EndInit();
            ((System.ComponentModel.ISupportInitialize)productos).EndInit();
            ((System.ComponentModel.ISupportInitialize)truck).EndInit();
            panel_tituloAd.ResumeLayout(false);
            panel_tituloAd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)btn_InicioAd).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl_ButtonAD;
        private Panel panel_tituloAd;
        private Label label1;
        private FontAwesome.Sharp.IconPictureBox btn_InicioAd;
        private Label lbl_Home;
        private Panel pnl_ShadowAd;
        private PictureBox pictureBox3;
        private Panel panel_picture;
        private PictureBox pic_Home;
        private FontAwesome.Sharp.IconButton btn_ProductoAd;
        private FontAwesome.Sharp.IconButton btn_UsuariosAd;
        private FontAwesome.Sharp.IconButton btn_ganaciasAd;
        private FontAwesome.Sharp.IconButton btn_AjustesAdmin;
        private Panel panel_Open;
        private FontAwesome.Sharp.IconPictureBox iconbutton_Exit;
        private PictureBox pictureBox5;
        private FontAwesome.Sharp.IconPictureBox saldo;
        private FontAwesome.Sharp.IconButton btn_Sari;
        private Label lbl_hours;
        private FontAwesome.Sharp.IconPictureBox productos;
        private FontAwesome.Sharp.IconButton iconButton1;
        private FontAwesome.Sharp.IconButton iconButton2;
        private FontAwesome.Sharp.IconPictureBox truck;
        private RJDatePicker DatePicker_Fecha;
    }
}