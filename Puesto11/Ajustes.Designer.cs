namespace Puesto11
{
    partial class Ajustes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Ajustes));
            pnl_ajustes = new Panel();
            btn_changepassword = new FontAwesome.Sharp.IconButton();
            pictureBox1 = new PictureBox();
            btn_cerrar = new FontAwesome.Sharp.IconButton();
            pnl_ajustes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pnl_ajustes
            // 
            pnl_ajustes.BackColor = Color.FromArgb(34, 33, 62);
            pnl_ajustes.Controls.Add(btn_changepassword);
            pnl_ajustes.Controls.Add(pictureBox1);
            pnl_ajustes.Controls.Add(btn_cerrar);
            pnl_ajustes.Dock = DockStyle.Fill;
            pnl_ajustes.Location = new Point(0, 0);
            pnl_ajustes.Name = "pnl_ajustes";
            pnl_ajustes.Size = new Size(759, 403);
            pnl_ajustes.TabIndex = 0;
            // 
            // btn_changepassword
            // 
            btn_changepassword.FlatStyle = FlatStyle.Flat;
            btn_changepassword.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_changepassword.ForeColor = Color.LightGray;
            btn_changepassword.IconChar = FontAwesome.Sharp.IconChar.Key;
            btn_changepassword.IconColor = Color.DimGray;
            btn_changepassword.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_changepassword.IconSize = 32;
            btn_changepassword.ImageAlign = ContentAlignment.MiddleLeft;
            btn_changepassword.Location = new Point(565, 350);
            btn_changepassword.Name = "btn_changepassword";
            btn_changepassword.Size = new Size(182, 41);
            btn_changepassword.TabIndex = 3;
            btn_changepassword.Text = "Cambiar Contraseña";
            btn_changepassword.TextAlign = ContentAlignment.MiddleRight;
            btn_changepassword.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(169, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(386, 397);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // btn_cerrar
            // 
            btn_cerrar.FlatStyle = FlatStyle.Flat;
            btn_cerrar.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_cerrar.ForeColor = Color.Gainsboro;
            btn_cerrar.IconChar = FontAwesome.Sharp.IconChar.DoorOpen;
            btn_cerrar.IconColor = Color.Red;
            btn_cerrar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_cerrar.IconSize = 32;
            btn_cerrar.ImageAlign = ContentAlignment.MiddleLeft;
            btn_cerrar.Location = new Point(12, 352);
            btn_cerrar.Name = "btn_cerrar";
            btn_cerrar.Size = new Size(124, 39);
            btn_cerrar.TabIndex = 0;
            btn_cerrar.Text = "Cerrar Sesion";
            btn_cerrar.TextAlign = ContentAlignment.MiddleRight;
            btn_cerrar.UseVisualStyleBackColor = true;
            btn_cerrar.Click += btn_cerrar_Click;
            // 
            // Ajustes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(759, 403);
            Controls.Add(pnl_ajustes);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Ajustes";
            Text = "Ajustes";
            pnl_ajustes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl_ajustes;
        private FontAwesome.Sharp.IconButton btn_cerrar;
        private PictureBox pictureBox1;
        private FontAwesome.Sharp.IconButton btn_changepassword;
    }
}