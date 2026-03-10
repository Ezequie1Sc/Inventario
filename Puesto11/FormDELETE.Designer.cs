namespace Puesto11
{
    partial class FormDELETE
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDELETE));
            pnl_noti = new Panel();
            pictureBox3 = new PictureBox();
            btn_CerrarLoggin = new PictureBox();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            panel1 = new Panel();
            label1 = new Label();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            lbl_Pregunnta = new Label();
            btn_NoDele = new FontAwesome.Sharp.IconButton();
            btn_YesDele = new FontAwesome.Sharp.IconButton();
            pnl_noti.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btn_CerrarLoggin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // pnl_noti
            // 
            pnl_noti.BackColor = Color.SlateBlue;
            pnl_noti.Controls.Add(pictureBox3);
            pnl_noti.Controls.Add(btn_CerrarLoggin);
            pnl_noti.Controls.Add(pictureBox1);
            pnl_noti.Controls.Add(pictureBox2);
            pnl_noti.Dock = DockStyle.Top;
            pnl_noti.Location = new Point(0, 0);
            pnl_noti.Name = "pnl_noti";
            pnl_noti.Size = new Size(307, 51);
            pnl_noti.TabIndex = 1;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(73, 4);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(29, 29);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 15;
            pictureBox3.TabStop = false;
            // 
            // btn_CerrarLoggin
            // 
            btn_CerrarLoggin.BorderStyle = BorderStyle.FixedSingle;
            btn_CerrarLoggin.Image = (Image)resources.GetObject("btn_CerrarLoggin.Image");
            btn_CerrarLoggin.Location = new Point(268, 0);
            btn_CerrarLoggin.Name = "btn_CerrarLoggin";
            btn_CerrarLoggin.Size = new Size(36, 33);
            btn_CerrarLoggin.SizeMode = PictureBoxSizeMode.Zoom;
            btn_CerrarLoggin.TabIndex = 12;
            btn_CerrarLoggin.TabStop = false;
            btn_CerrarLoggin.Click += btn_CerrarLoggin_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(38, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(29, 29);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(3, 4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(29, 29);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 14;
            pictureBox2.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.GhostWhite;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox5);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(lbl_Pregunnta);
            panel1.Controls.Add(btn_NoDele);
            panel1.Controls.Add(btn_YesDele);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 51);
            panel1.Name = "panel1";
            panel1.Size = new Size(307, 227);
            panel1.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(82, 125);
            label1.Name = "label1";
            label1.Size = new Size(133, 21);
            label1.TabIndex = 10;
            label1.Text = " a este usuiario?";
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(60, 128);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(16, 16);
            pictureBox5.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox5.TabIndex = 9;
            pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(102, 26);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(103, 77);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 8;
            pictureBox4.TabStop = false;
            pictureBox4.Click += pictureBox4_Click;
            // 
            // lbl_Pregunnta
            // 
            lbl_Pregunnta.AutoSize = true;
            lbl_Pregunnta.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_Pregunnta.Location = new Point(12, 104);
            lbl_Pregunnta.Name = "lbl_Pregunnta";
            lbl_Pregunnta.Size = new Size(289, 21);
            lbl_Pregunnta.TabIndex = 7;
            lbl_Pregunnta.Text = "¿Estas Seguro que deseas ELIMINAR";
            // 
            // btn_NoDele
            // 
            btn_NoDele.FlatAppearance.BorderSize = 0;
            btn_NoDele.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_NoDele.IconChar = FontAwesome.Sharp.IconChar.XmarkCircle;
            btn_NoDele.IconColor = Color.Red;
            btn_NoDele.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_NoDele.IconSize = 33;
            btn_NoDele.ImageAlign = ContentAlignment.MiddleLeft;
            btn_NoDele.Location = new Point(187, 158);
            btn_NoDele.Name = "btn_NoDele";
            btn_NoDele.Size = new Size(99, 36);
            btn_NoDele.TabIndex = 6;
            btn_NoDele.Text = "NO";
            btn_NoDele.UseVisualStyleBackColor = true;
            // 
            // btn_YesDele
            // 
            btn_YesDele.FlatAppearance.BorderSize = 0;
            btn_YesDele.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_YesDele.IconChar = FontAwesome.Sharp.IconChar.CheckCircle;
            btn_YesDele.IconColor = Color.Green;
            btn_YesDele.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_YesDele.IconSize = 33;
            btn_YesDele.ImageAlign = ContentAlignment.MiddleLeft;
            btn_YesDele.Location = new Point(33, 158);
            btn_YesDele.Name = "btn_YesDele";
            btn_YesDele.Size = new Size(99, 36);
            btn_YesDele.TabIndex = 5;
            btn_YesDele.Text = "SI";
            btn_YesDele.UseVisualStyleBackColor = true;
            btn_YesDele.Click += btn_YesDele_Click;
            // 
            // FormDELETE
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(307, 278);
            Controls.Add(panel1);
            Controls.Add(pnl_noti);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormDELETE";
            Text = "FormDELETE";
            pnl_noti.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)btn_CerrarLoggin).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl_noti;
        private PictureBox pictureBox3;
        private PictureBox btn_CerrarLoggin;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Panel panel1;
        private PictureBox pictureBox5;
        private PictureBox pictureBox4;
        private Label lbl_Pregunnta;
        private FontAwesome.Sharp.IconButton btn_NoDele;
        private FontAwesome.Sharp.IconButton btn_YesDele;
        private Label label1;
    }
}