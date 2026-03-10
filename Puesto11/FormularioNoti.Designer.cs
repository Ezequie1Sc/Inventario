namespace Puesto11
{
    partial class FormularioNoti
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormularioNoti));
            pnl_noti = new Panel();
            pictureBox3 = new PictureBox();
            btn_CerrarLoggin = new PictureBox();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pnl_centro = new Panel();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            lbl_Pregunnta = new Label();
            btn_No = new FontAwesome.Sharp.IconButton();
            btn_Yes = new FontAwesome.Sharp.IconButton();
            pnl_noti.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btn_CerrarLoggin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            pnl_centro.SuspendLayout();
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
            pnl_noti.Size = new Size(303, 51);
            pnl_noti.TabIndex = 0;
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
            btn_CerrarLoggin.Location = new Point(264, 0);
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
            // pnl_centro
            // 
            pnl_centro.BackColor = Color.Gainsboro;
            pnl_centro.Controls.Add(pictureBox5);
            pnl_centro.Controls.Add(pictureBox4);
            pnl_centro.Controls.Add(lbl_Pregunnta);
            pnl_centro.Controls.Add(btn_No);
            pnl_centro.Controls.Add(btn_Yes);
            pnl_centro.Dock = DockStyle.Fill;
            pnl_centro.Location = new Point(0, 51);
            pnl_centro.Name = "pnl_centro";
            pnl_centro.Size = new Size(303, 192);
            pnl_centro.TabIndex = 1;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(12, 101);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(16, 16);
            pictureBox5.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox5.TabIndex = 4;
            pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(99, 6);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(103, 77);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 3;
            pictureBox4.TabStop = false;
            // 
            // lbl_Pregunnta
            // 
            lbl_Pregunnta.AutoSize = true;
            lbl_Pregunnta.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_Pregunnta.Location = new Point(25, 96);
            lbl_Pregunnta.Name = "lbl_Pregunnta";
            lbl_Pregunnta.Size = new Size(253, 21);
            lbl_Pregunnta.TabIndex = 2;
            lbl_Pregunnta.Text = "¿Estas Seguro que Deseas Salir?";
            // 
            // btn_No
            // 
            btn_No.FlatAppearance.BorderSize = 0;
            btn_No.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_No.IconChar = FontAwesome.Sharp.IconChar.XmarkCircle;
            btn_No.IconColor = Color.Red;
            btn_No.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_No.IconSize = 33;
            btn_No.ImageAlign = ContentAlignment.MiddleLeft;
            btn_No.Location = new Point(179, 131);
            btn_No.Name = "btn_No";
            btn_No.Size = new Size(99, 36);
            btn_No.TabIndex = 1;
            btn_No.Text = "NO";
            btn_No.UseVisualStyleBackColor = true;
            btn_No.Click += btn_No_Click;
            // 
            // btn_Yes
            // 
            btn_Yes.FlatAppearance.BorderSize = 0;
            btn_Yes.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Yes.IconChar = FontAwesome.Sharp.IconChar.CheckCircle;
            btn_Yes.IconColor = Color.Green;
            btn_Yes.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_Yes.IconSize = 33;
            btn_Yes.ImageAlign = ContentAlignment.MiddleLeft;
            btn_Yes.Location = new Point(25, 131);
            btn_Yes.Name = "btn_Yes";
            btn_Yes.Size = new Size(99, 36);
            btn_Yes.TabIndex = 0;
            btn_Yes.Text = "SI";
            btn_Yes.UseVisualStyleBackColor = true;
            btn_Yes.Click += btn_Yes_Click;
            // 
            // FormularioNoti
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(303, 243);
            Controls.Add(pnl_centro);
            Controls.Add(pnl_noti);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormularioNoti";
            StartPosition = FormStartPosition.CenterParent;
            Text = "FormularioNoti";
            Load += FormularioNoti_Load;
            pnl_noti.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)btn_CerrarLoggin).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            pnl_centro.ResumeLayout(false);
            pnl_centro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl_noti;
        private PictureBox btn_CerrarLoggin;
        private Panel pnl_centro;
        private PictureBox pictureBox3;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private FontAwesome.Sharp.IconButton btn_Yes;
        private Label lbl_Pregunnta;
        private FontAwesome.Sharp.IconButton btn_No;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
    }
}