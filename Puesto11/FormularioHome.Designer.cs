namespace Puesto11
{
    partial class FormularioHome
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormularioHome));
            panel1 = new Panel();
            saldo = new FontAwesome.Sharp.IconPictureBox();
            productos = new FontAwesome.Sharp.IconPictureBox();
            truck = new FontAwesome.Sharp.IconPictureBox();
            pictureBox5 = new PictureBox();
            iconButton2 = new FontAwesome.Sharp.IconButton();
            iconButton1 = new FontAwesome.Sharp.IconButton();
            btn_Sari = new FontAwesome.Sharp.IconButton();
            lbl_date = new Label();
            lbl_hours = new Label();
            hours_Date = new System.Windows.Forms.Timer(components);
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)saldo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)productos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)truck).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(25, 25, 63);
            panel1.Controls.Add(saldo);
            panel1.Controls.Add(productos);
            panel1.Controls.Add(truck);
            panel1.Controls.Add(pictureBox5);
            panel1.Controls.Add(iconButton2);
            panel1.Controls.Add(iconButton1);
            panel1.Controls.Add(btn_Sari);
            panel1.Controls.Add(lbl_date);
            panel1.Controls.Add(lbl_hours);
            panel1.Dock = DockStyle.Fill;
            panel1.Font = new Font("Segoe UI", 8F);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(743, 364);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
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
            saldo.Location = new Point(639, 40);
            saldo.Name = "saldo";
            saldo.Size = new Size(96, 102);
            saldo.TabIndex = 31;
            saldo.TabStop = false;
            saldo.UseGdi = true;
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
            productos.Location = new Point(489, 40);
            productos.Name = "productos";
            productos.Size = new Size(96, 102);
            productos.TabIndex = 30;
            productos.TabStop = false;
            productos.UseGdi = true;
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
            truck.Location = new Point(342, 40);
            truck.Name = "truck";
            truck.Size = new Size(96, 102);
            truck.TabIndex = 29;
            truck.TabStop = false;
            truck.UseGdi = true;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(0, 12);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(333, 342);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 26;
            pictureBox5.TabStop = false;
            pictureBox5.Click += pictureBox5_Click;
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
            iconButton2.Location = new Point(639, 3);
            iconButton2.Name = "iconButton2";
            iconButton2.Size = new Size(96, 39);
            iconButton2.TabIndex = 28;
            iconButton2.Text = "Saldo";
            iconButton2.UseVisualStyleBackColor = false;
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
            iconButton1.Location = new Point(489, 1);
            iconButton1.Name = "iconButton1";
            iconButton1.Size = new Size(96, 39);
            iconButton1.TabIndex = 27;
            iconButton1.Text = "Productos";
            iconButton1.UseVisualStyleBackColor = false;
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
            btn_Sari.Location = new Point(342, 1);
            btn_Sari.Name = "btn_Sari";
            btn_Sari.Size = new Size(96, 39);
            btn_Sari.TabIndex = 25;
            btn_Sari.Text = "Provedores";
            btn_Sari.UseVisualStyleBackColor = false;
            btn_Sari.Click += btn_Sari_Click;
            // 
            // lbl_date
            // 
            lbl_date.AutoSize = true;
            lbl_date.Font = new Font("Century Gothic", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_date.ForeColor = Color.DarkTurquoise;
            lbl_date.Location = new Point(342, 274);
            lbl_date.Name = "lbl_date";
            lbl_date.Size = new Size(96, 33);
            lbl_date.TabIndex = 1;
            lbl_date.Text = "label1";
            // 
            // lbl_hours
            // 
            lbl_hours.AutoSize = true;
            lbl_hours.Font = new Font("Century Gothic", 62F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_hours.ForeColor = Color.Gainsboro;
            lbl_hours.Location = new Point(339, 162);
            lbl_hours.Name = "lbl_hours";
            lbl_hours.Size = new Size(290, 99);
            lbl_hours.TabIndex = 0;
            lbl_hours.Text = "label1";
            lbl_hours.Click += lbl_hours_Click;
            // 
            // hours_Date
            // 
            hours_Date.Enabled = true;
            hours_Date.Tick += hours_Date_Tick;
            // 
            // FormularioHome
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(743, 364);
            Controls.Add(panel1);
            Name = "FormularioHome";
            Text = "FormularioHome";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)saldo).EndInit();
            ((System.ComponentModel.ISupportInitialize)productos).EndInit();
            ((System.ComponentModel.ISupportInitialize)truck).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lbl_hours;
        private Label lbl_date;
        private System.Windows.Forms.Timer hours_Date;
        private FontAwesome.Sharp.IconPictureBox saldo;
        private FontAwesome.Sharp.IconPictureBox productos;
        private FontAwesome.Sharp.IconPictureBox truck;
        private PictureBox pictureBox5;
        private FontAwesome.Sharp.IconButton iconButton2;
        private FontAwesome.Sharp.IconButton iconButton1;
        private FontAwesome.Sharp.IconButton btn_Sari;
    }
}