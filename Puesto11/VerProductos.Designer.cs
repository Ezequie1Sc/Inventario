namespace Puesto11
{
    partial class VerProductos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VerProductos));
            panel1 = new Panel();
            label1 = new Label();
            btn_CerrarLoggin = new PictureBox();
            panel2 = new Panel();
            btn_guardar = new FontAwesome.Sharp.IconButton();
            checkedListBox2 = new CheckedListBox();
            checkedListBox1 = new CheckedListBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btn_CerrarLoggin).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(25, 25, 62);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btn_CerrarLoggin);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(386, 58);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Gill Sans MT Ext Condensed Bold", 32F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Gainsboro;
            label1.Location = new Point(75, 4);
            label1.Name = "label1";
            label1.Size = new Size(231, 54);
            label1.TabIndex = 14;
            label1.Text = "Productos Disponibles";
            // 
            // btn_CerrarLoggin
            // 
            btn_CerrarLoggin.BorderStyle = BorderStyle.FixedSingle;
            btn_CerrarLoggin.Image = (Image)resources.GetObject("btn_CerrarLoggin.Image");
            btn_CerrarLoggin.Location = new Point(354, 0);
            btn_CerrarLoggin.Name = "btn_CerrarLoggin";
            btn_CerrarLoggin.Size = new Size(29, 31);
            btn_CerrarLoggin.SizeMode = PictureBoxSizeMode.Zoom;
            btn_CerrarLoggin.TabIndex = 13;
            btn_CerrarLoggin.TabStop = false;
            btn_CerrarLoggin.Click += btn_CerrarLoggin_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Purple;
            panel2.Controls.Add(btn_guardar);
            panel2.Controls.Add(checkedListBox2);
            panel2.Controls.Add(checkedListBox1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 58);
            panel2.Name = "panel2";
            panel2.Size = new Size(386, 343);
            panel2.TabIndex = 1;
            // 
            // btn_guardar
            // 
            btn_guardar.FlatStyle = FlatStyle.Flat;
            btn_guardar.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_guardar.ForeColor = Color.Gainsboro;
            btn_guardar.IconChar = FontAwesome.Sharp.IconChar.Save;
            btn_guardar.IconColor = Color.Red;
            btn_guardar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_guardar.IconSize = 32;
            btn_guardar.ImageAlign = ContentAlignment.MiddleLeft;
            btn_guardar.Location = new Point(272, 292);
            btn_guardar.Name = "btn_guardar";
            btn_guardar.Size = new Size(102, 39);
            btn_guardar.TabIndex = 2;
            btn_guardar.Text = "Guardar";
            btn_guardar.TextAlign = ContentAlignment.MiddleRight;
            btn_guardar.UseVisualStyleBackColor = true;
            // 
            // checkedListBox2
            // 
            checkedListBox2.BackColor = Color.Purple;
            checkedListBox2.FormattingEnabled = true;
            checkedListBox2.Items.AddRange(new object[] { "Bermuda", "Jeans", "Camisas", "Falda", "Sudaderas", "Calcetas", "Short", "Ropa Interior" });
            checkedListBox2.Location = new Point(212, 111);
            checkedListBox2.Name = "checkedListBox2";
            checkedListBox2.Size = new Size(162, 148);
            checkedListBox2.TabIndex = 1;
            // 
            // checkedListBox1
            // 
            checkedListBox1.BackColor = Color.FromArgb(192, 0, 192);
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Items.AddRange(new object[] { "Muñecos Tipo Funkos", "LLaveros", "Peluches ", "Figuras de Accion", "Stickers " });
            checkedListBox1.Location = new Point(12, 24);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(168, 94);
            checkedListBox1.TabIndex = 0;
            // 
            // VerProductos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(386, 401);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "VerProductos";
            StartPosition = FormStartPosition.CenterParent;
            Text = "VerProductos";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btn_CerrarLoggin).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private CheckedListBox checkedListBox2;
        private CheckedListBox checkedListBox1;
        private FontAwesome.Sharp.IconButton btn_guardar;
        private PictureBox btn_CerrarLoggin;
        private Label label1;
    }
}