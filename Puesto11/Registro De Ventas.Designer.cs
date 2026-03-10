namespace Puesto11
{
    partial class RegistroDeVentas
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            panel1 = new Panel();
            lblTotalDinero = new Label();
            saldo = new FontAwesome.Sharp.IconPictureBox();
            iconButton2 = new FontAwesome.Sharp.IconButton();
            chartVentas = new System.Windows.Forms.DataVisualization.Charting.Chart();
            btn_Limpiar = new FontAwesome.Sharp.IconButton();
            dataGridView1 = new DataGridView();
            ColumnNombre = new DataGridViewTextBoxColumn();
            ColumnPago = new DataGridViewTextBoxColumn();
            ColumnCantidad = new DataGridViewTextBoxColumn();
            Columnfecha = new DataGridViewTextBoxColumn();
            ColumnPagoDos = new DataGridViewTextBoxColumn();
            ColumnTotal = new DataGridViewTextBoxColumn();
            btn_guardar = new FontAwesome.Sharp.IconButton();
            btnEditar = new FontAwesome.Sharp.IconButton();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)saldo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartVentas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(25, 25, 63);
            panel1.Controls.Add(lblTotalDinero);
            panel1.Controls.Add(saldo);
            panel1.Controls.Add(iconButton2);
            panel1.Controls.Add(chartVentas);
            panel1.Controls.Add(btn_Limpiar);
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(btn_guardar);
            panel1.Controls.Add(btnEditar);
            panel1.Dock = DockStyle.Fill;
            panel1.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(743, 391);
            panel1.TabIndex = 0;
            // 
            // lblTotalDinero
            // 
            lblTotalDinero.AutoSize = true;
            lblTotalDinero.Font = new Font("Maiandra GD", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalDinero.ForeColor = Color.MediumSlateBlue;
            lblTotalDinero.Location = new Point(632, 321);
            lblTotalDinero.Name = "lblTotalDinero";
            lblTotalDinero.Size = new Size(94, 18);
            lblTotalDinero.TabIndex = 34;
            lblTotalDinero.Text = "Cantidad$$$";
            // 
            // saldo
            // 
            saldo.BackColor = Color.FromArgb(34, 33, 74);
            saldo.BorderStyle = BorderStyle.Fixed3D;
            saldo.ForeColor = Color.Peru;
            saldo.IconChar = FontAwesome.Sharp.IconChar.SackDollar;
            saldo.IconColor = Color.Peru;
            saldo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            saldo.IconSize = 62;
            saldo.Location = new Point(562, 300);
            saldo.Name = "saldo";
            saldo.Size = new Size(64, 62);
            saldo.TabIndex = 33;
            saldo.TabStop = false;
            saldo.UseGdi = true;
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
            iconButton2.Location = new Point(562, 280);
            iconButton2.Name = "iconButton2";
            iconButton2.Size = new Size(63, 29);
            iconButton2.TabIndex = 32;
            iconButton2.Text = "Saldo";
            iconButton2.UseVisualStyleBackColor = false;
            // 
            // chartVentas
            // 
            chartVentas.BackColor = Color.FromArgb(25, 25, 80);
            chartVentas.BackgroundImageLayout = ImageLayout.None;
            chartVentas.BorderlineColor = Color.FromArgb(25, 25, 80);
            chartArea1.Name = "ChartArea1";
            chartVentas.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartVentas.Legends.Add(legend1);
            chartVentas.Location = new Point(3, 267);
            chartVentas.Name = "chartVentas";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartVentas.Series.Add(series1);
            chartVentas.Size = new Size(210, 121);
            chartVentas.TabIndex = 27;
            chartVentas.Text = "chart1";
            // 
            // btn_Limpiar
            // 
            btn_Limpiar.FlatStyle = FlatStyle.Flat;
            btn_Limpiar.Font = new Font("Century Gothic", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Limpiar.ForeColor = Color.Red;
            btn_Limpiar.IconChar = FontAwesome.Sharp.IconChar.TrashCan;
            btn_Limpiar.IconColor = Color.Red;
            btn_Limpiar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_Limpiar.IconSize = 23;
            btn_Limpiar.ImageAlign = ContentAlignment.MiddleLeft;
            btn_Limpiar.Location = new Point(454, 305);
            btn_Limpiar.Name = "btn_Limpiar";
            btn_Limpiar.RightToLeft = RightToLeft.No;
            btn_Limpiar.Size = new Size(102, 34);
            btn_Limpiar.TabIndex = 16;
            btn_Limpiar.Text = "Eliminar";
            btn_Limpiar.UseVisualStyleBackColor = true;
            btn_Limpiar.Click += btn_Limpiar_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.FromArgb(25, 25, 80);
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.Indigo;
            dataGridViewCellStyle1.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.MidnightBlue;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ColumnNombre, ColumnPago, ColumnCantidad, Columnfecha, ColumnPagoDos, ColumnTotal });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(25, 25, 80);
            dataGridViewCellStyle2.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.SlateBlue;
            dataGridView1.Location = new Point(3, 3);
            dataGridView1.Name = "dataGridView1";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.Indigo;
            dataGridViewCellStyle3.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.MidnightBlue;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(25, 25, 80);
            dataGridViewCellStyle4.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dataGridViewCellStyle4.SelectionBackColor = Color.SlateBlue;
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridView1.Size = new Size(737, 258);
            dataGridView1.TabIndex = 0;
            // 
            // ColumnNombre
            // 
            ColumnNombre.HeaderText = "ID ";
            ColumnNombre.Name = "ColumnNombre";
            ColumnNombre.ReadOnly = true;
            ColumnNombre.Width = 80;
            // 
            // ColumnPago
            // 
            ColumnPago.HeaderText = "Producto";
            ColumnPago.Name = "ColumnPago";
            ColumnPago.ReadOnly = true;
            ColumnPago.Width = 130;
            // 
            // ColumnCantidad
            // 
            ColumnCantidad.HeaderText = "Cantidad";
            ColumnCantidad.Name = "ColumnCantidad";
            ColumnCantidad.ReadOnly = true;
            ColumnCantidad.Width = 80;
            // 
            // Columnfecha
            // 
            Columnfecha.HeaderText = "Fecha";
            Columnfecha.Name = "Columnfecha";
            Columnfecha.ReadOnly = true;
            Columnfecha.Width = 180;
            // 
            // ColumnPagoDos
            // 
            ColumnPagoDos.HeaderText = "Tipo De Pago";
            ColumnPagoDos.Name = "ColumnPagoDos";
            ColumnPagoDos.Width = 120;
            // 
            // ColumnTotal
            // 
            ColumnTotal.HeaderText = "TOTAL";
            ColumnTotal.Name = "ColumnTotal";
            ColumnTotal.Width = 80;
            // 
            // btn_guardar
            // 
            btn_guardar.FlatStyle = FlatStyle.Flat;
            btn_guardar.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_guardar.ForeColor = Color.DarkGreen;
            btn_guardar.IconChar = FontAwesome.Sharp.IconChar.CirclePlus;
            btn_guardar.IconColor = Color.Lime;
            btn_guardar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_guardar.IconSize = 32;
            btn_guardar.ImageAlign = ContentAlignment.MiddleLeft;
            btn_guardar.Location = new Point(227, 302);
            btn_guardar.Name = "btn_guardar";
            btn_guardar.Size = new Size(111, 35);
            btn_guardar.TabIndex = 5;
            btn_guardar.Text = "Agregar";
            btn_guardar.TextAlign = ContentAlignment.MiddleRight;
            btn_guardar.UseVisualStyleBackColor = true;
            btn_guardar.Click += btn_guardar_Click;
            // 
            // btnEditar
            // 
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.Font = new Font("Century Gothic", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEditar.ForeColor = Color.DarkOrchid;
            btnEditar.IconChar = FontAwesome.Sharp.IconChar.PenToSquare;
            btnEditar.IconColor = Color.Indigo;
            btnEditar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnEditar.IconSize = 23;
            btnEditar.ImageAlign = ContentAlignment.MiddleLeft;
            btnEditar.Location = new Point(344, 302);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(104, 36);
            btnEditar.TabIndex = 25;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // RegistroDeVentas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(743, 391);
            Controls.Add(panel1);
            Name = "RegistroDeVentas";
            Text = "Registro De Ventas";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)saldo).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartVentas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private DataGridView dataGridView1;
        private FontAwesome.Sharp.IconButton btn_Limpiar;
        private FontAwesome.Sharp.IconButton btnEditar;
        private FontAwesome.Sharp.IconButton btn_guardar;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartVentas;
        private FontAwesome.Sharp.IconPictureBox saldo;
        private FontAwesome.Sharp.IconButton iconButton2;
        private Label lblTotalDinero;
        private DataGridViewTextBoxColumn ColumnNombre;
        private DataGridViewTextBoxColumn ColumnPago;
        private DataGridViewTextBoxColumn ColumnCantidad;
        private DataGridViewTextBoxColumn Columnfecha;
        private DataGridViewTextBoxColumn ColumnPagoDos;
        private DataGridViewTextBoxColumn ColumnTotal;
    }
}