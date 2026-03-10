namespace Puesto11
{
    partial class Formulario_Reporte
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
            panel1_Reporte = new Panel();
            btn_Agregar = new FontAwesome.Sharp.IconButton();
            panel1_Reporte.SuspendLayout();
            SuspendLayout();
            // 
            // panel1_Reporte
            // 
            panel1_Reporte.BackColor = Color.FromArgb(25, 25, 63);
            panel1_Reporte.Controls.Add(btn_Agregar);
            panel1_Reporte.Dock = DockStyle.Fill;
            panel1_Reporte.Location = new Point(0, 0);
            panel1_Reporte.Name = "panel1_Reporte";
            panel1_Reporte.Size = new Size(780, 364);
            panel1_Reporte.TabIndex = 0;
            // 
            // btn_Agregar
            // 
            btn_Agregar.FlatStyle = FlatStyle.Flat;
            btn_Agregar.Font = new Font("Century Gothic", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Agregar.ForeColor = Color.FromArgb(0, 192, 0);
            btn_Agregar.IconChar = FontAwesome.Sharp.IconChar.CheckCircle;
            btn_Agregar.IconColor = Color.Green;
            btn_Agregar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_Agregar.IconSize = 23;
            btn_Agregar.ImageAlign = ContentAlignment.MiddleLeft;
            btn_Agregar.Location = new Point(31, 295);
            btn_Agregar.Name = "btn_Agregar";
            btn_Agregar.Size = new Size(99, 36);
            btn_Agregar.TabIndex = 13;
            btn_Agregar.Text = "Agregar";
            btn_Agregar.UseVisualStyleBackColor = true;
            // 
            // Formulario_Reporte
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 364);
            Controls.Add(panel1_Reporte);
            Name = "Formulario_Reporte";
            Text = "Formulario_Reporte";
            panel1_Reporte.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1_Reporte;
        private FontAwesome.Sharp.IconButton btn_Agregar;
    }
}