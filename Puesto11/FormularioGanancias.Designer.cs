namespace Puesto11
{
    partial class FormularioGanancias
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormularioGanancias));
            pnl_Ganacias = new Panel();
            chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            lbl_ganacia_dos = new Label();
            pictureBox3 = new PictureBox();
            lbl_Ayuda = new Label();
            lbl_Ganancia = new Label();
            lbl_Ganacias = new Label();
            pnl_Ganacias.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // pnl_Ganacias
            // 
            pnl_Ganacias.BackColor = Color.FromArgb(25, 25, 63);
            pnl_Ganacias.Controls.Add(chart1);
            pnl_Ganacias.Controls.Add(lbl_ganacia_dos);
            pnl_Ganacias.Controls.Add(pictureBox3);
            pnl_Ganacias.Controls.Add(lbl_Ayuda);
            pnl_Ganacias.Controls.Add(lbl_Ganancia);
            pnl_Ganacias.Controls.Add(lbl_Ganacias);
            pnl_Ganacias.Dock = DockStyle.Fill;
            pnl_Ganacias.Location = new Point(0, 0);
            pnl_Ganacias.Name = "pnl_Ganacias";
            pnl_Ganacias.Size = new Size(743, 364);
            pnl_Ganacias.TabIndex = 0;
            // 
            // chart1
            // 
            chartArea2.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chart1.Legends.Add(legend2);
            chart1.Location = new Point(63, 42);
            chart1.Name = "chart1";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chart1.Series.Add(series2);
            chart1.Size = new Size(279, 233);
            chart1.TabIndex = 22;
            chart1.Text = "chart1";
            chart1.Click += chart1_Click;
            // 
            // lbl_ganacia_dos
            // 
            lbl_ganacia_dos.AutoSize = true;
            lbl_ganacia_dos.Font = new Font("Century Gothic", 30F);
            lbl_ganacia_dos.ForeColor = Color.Aquamarine;
            lbl_ganacia_dos.Location = new Point(404, 121);
            lbl_ganacia_dos.Name = "lbl_ganacia_dos";
            lbl_ganacia_dos.Size = new Size(252, 49);
            lbl_ganacia_dos.TabIndex = 21;
            lbl_ganacia_dos.Text = "Ultimos dias";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(35, 308);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(61, 56);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 20;
            pictureBox3.TabStop = false;
            // 
            // lbl_Ayuda
            // 
            lbl_Ayuda.AutoSize = true;
            lbl_Ayuda.Font = new Font("Century Gothic", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_Ayuda.ForeColor = Color.Gainsboro;
            lbl_Ayuda.Location = new Point(102, 331);
            lbl_Ayuda.Name = "lbl_Ayuda";
            lbl_Ayuda.Size = new Size(588, 24);
            lbl_Ayuda.TabIndex = 19;
            lbl_Ayuda.Text = "\"Puedes ver los proveedores para aumentar tus gancias\"";
            // 
            // lbl_Ganancia
            // 
            lbl_Ganancia.AutoSize = true;
            lbl_Ganancia.Font = new Font("Century Gothic", 31F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_Ganancia.ForeColor = Color.Aquamarine;
            lbl_Ganancia.Location = new Point(468, 181);
            lbl_Ganancia.Name = "lbl_Ganancia";
            lbl_Ganancia.Size = new Size(125, 51);
            lbl_Ganancia.TabIndex = 18;
            lbl_Ganancia.Text = "$0,00";
            // 
            // lbl_Ganacias
            // 
            lbl_Ganacias.AutoSize = true;
            lbl_Ganacias.Font = new Font("Century Gothic", 30F);
            lbl_Ganacias.ForeColor = Color.Aquamarine;
            lbl_Ganacias.Location = new Point(362, 72);
            lbl_Ganacias.Name = "lbl_Ganacias";
            lbl_Ganacias.Size = new Size(350, 49);
            lbl_Ganacias.TabIndex = 17;
            lbl_Ganacias.Text = "Ganancia de tus";
            // 
            // FormularioGanancias
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(743, 364);
            Controls.Add(pnl_Ganacias);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormularioGanancias";
            Text = "Ganancia";
            pnl_Ganacias.ResumeLayout(false);
            pnl_Ganacias.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl_Ganacias;
        private Label lbl_Ganancia;
        private Label lbl_Ganacias;
        private PictureBox pictureBox3;
        private Label lbl_Ayuda;
        private Label lbl_ganacia_dos;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
    }
}