namespace Puesto11
{
    partial class ListaDeDeseos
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            panel1 = new Panel();
            label2 = new Label();
            DatePicker_Fecha = new RJDatePicker();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel2 = new Panel();
            tbxIdDeseos = new RJTextBox();
            label1 = new Label();
            panel4 = new Panel();
            label3 = new Label();
            tbxProductoDe = new RJTextBox();
            panel7 = new Panel();
            tbxMarcaDe = new RJTextBox();
            label5 = new Label();
            btn_Eliminar = new FontAwesome.Sharp.IconButton();
            dataGridView1 = new DataGridView();
            ColumnNombre = new DataGridViewTextBoxColumn();
            ColumnPago = new DataGridViewTextBoxColumn();
            ColumnMarca = new DataGridViewTextBoxColumn();
            btn_agregar = new FontAwesome.Sharp.IconButton();
            panel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(25, 25, 63);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(DatePicker_Fecha);
            panel1.Controls.Add(flowLayoutPanel1);
            panel1.Controls.Add(btn_Eliminar);
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(btn_agregar);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(743, 364);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint_2;
            // 
            // label2
            // 
            label2.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(393, 66);
            label2.Name = "label2";
            label2.Size = new Size(224, 28);
            label2.TabIndex = 32;
            label2.Text = "Agregue El Producto Que Desea:";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // DatePicker_Fecha
            // 
            DatePicker_Fecha.BorderColor = Color.DarkMagenta;
            DatePicker_Fecha.BorderSize = 0;
            DatePicker_Fecha.Font = new Font("Segoe UI", 9.5F);
            DatePicker_Fecha.Location = new Point(541, 12);
            DatePicker_Fecha.MinimumSize = new Size(0, 35);
            DatePicker_Fecha.Name = "DatePicker_Fecha";
            DatePicker_Fecha.Size = new Size(199, 35);
            DatePicker_Fecha.SkinColor = Color.MediumSlateBlue;
            DatePicker_Fecha.TabIndex = 31;
            DatePicker_Fecha.TextColor = Color.Indigo;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(panel2);
            flowLayoutPanel1.Controls.Add(panel4);
            flowLayoutPanel1.Controls.Add(panel7);
            flowLayoutPanel1.Location = new Point(393, 97);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(338, 149);
            flowLayoutPanel1.TabIndex = 30;
            // 
            // panel2
            // 
            panel2.Controls.Add(tbxIdDeseos);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(322, 42);
            panel2.TabIndex = 0;
            // 
            // tbxIdDeseos
            // 
            tbxIdDeseos.BackColor = Color.FromArgb(25, 25, 63);
            tbxIdDeseos.BorderColor = Color.MediumSlateBlue;
            tbxIdDeseos.BorderFocusColor = Color.HotPink;
            tbxIdDeseos.BorderSize = 2;
            tbxIdDeseos.Font = new Font("Segoe UI", 9.5F);
            tbxIdDeseos.ForeColor = Color.DimGray;
            tbxIdDeseos.Location = new Point(107, 4);
            tbxIdDeseos.Margin = new Padding(4);
            tbxIdDeseos.Multiline = false;
            tbxIdDeseos.Name = "tbxIdDeseos";
            tbxIdDeseos.Padding = new Padding(7);
            tbxIdDeseos.PasswordChar = false;
            tbxIdDeseos.Size = new Size(211, 32);
            tbxIdDeseos.TabIndex = 1;
            tbxIdDeseos.Texts = "";
            tbxIdDeseos.UnderlinedStyle = false;
            // 
            // label1
            // 
            label1.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(3, 4);
            label1.Name = "label1";
            label1.Size = new Size(100, 28);
            label1.TabIndex = 0;
            label1.Text = "ID Deseo:";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel4
            // 
            panel4.Controls.Add(label3);
            panel4.Controls.Add(tbxProductoDe);
            panel4.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            panel4.ForeColor = Color.White;
            panel4.Location = new Point(3, 51);
            panel4.Name = "panel4";
            panel4.Size = new Size(322, 42);
            panel4.TabIndex = 3;
            // 
            // label3
            // 
            label3.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(3, 0);
            label3.Name = "label3";
            label3.Size = new Size(97, 38);
            label3.TabIndex = 0;
            label3.Text = "Producto:";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tbxProductoDe
            // 
            tbxProductoDe.BackColor = Color.FromArgb(25, 25, 63);
            tbxProductoDe.BorderColor = Color.MediumSlateBlue;
            tbxProductoDe.BorderFocusColor = Color.HotPink;
            tbxProductoDe.BorderSize = 2;
            tbxProductoDe.Font = new Font("Segoe UI", 9.5F);
            tbxProductoDe.ForeColor = Color.DimGray;
            tbxProductoDe.Location = new Point(107, 6);
            tbxProductoDe.Margin = new Padding(4);
            tbxProductoDe.Multiline = false;
            tbxProductoDe.Name = "tbxProductoDe";
            tbxProductoDe.Padding = new Padding(7);
            tbxProductoDe.PasswordChar = false;
            tbxProductoDe.Size = new Size(211, 32);
            tbxProductoDe.TabIndex = 1;
            tbxProductoDe.Texts = "";
            tbxProductoDe.UnderlinedStyle = false;
            // 
            // panel7
            // 
            panel7.Controls.Add(tbxMarcaDe);
            panel7.Controls.Add(label5);
            panel7.Location = new Point(3, 99);
            panel7.Name = "panel7";
            panel7.Size = new Size(322, 42);
            panel7.TabIndex = 6;
            // 
            // tbxMarcaDe
            // 
            tbxMarcaDe.BackColor = Color.FromArgb(25, 25, 63);
            tbxMarcaDe.BorderColor = Color.MediumSlateBlue;
            tbxMarcaDe.BorderFocusColor = Color.HotPink;
            tbxMarcaDe.BorderSize = 2;
            tbxMarcaDe.Font = new Font("Segoe UI", 9.5F);
            tbxMarcaDe.ForeColor = Color.DimGray;
            tbxMarcaDe.Location = new Point(107, 6);
            tbxMarcaDe.Margin = new Padding(4);
            tbxMarcaDe.Multiline = false;
            tbxMarcaDe.Name = "tbxMarcaDe";
            tbxMarcaDe.Padding = new Padding(7);
            tbxMarcaDe.PasswordChar = false;
            tbxMarcaDe.Size = new Size(215, 32);
            tbxMarcaDe.TabIndex = 1;
            tbxMarcaDe.Texts = "";
            tbxMarcaDe.UnderlinedStyle = false;
            // 
            // label5
            // 
            label5.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(7, 6);
            label5.Name = "label5";
            label5.Size = new Size(100, 28);
            label5.TabIndex = 0;
            label5.Text = "Marca:";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btn_Eliminar
            // 
            btn_Eliminar.FlatStyle = FlatStyle.Flat;
            btn_Eliminar.Font = new Font("Century Gothic", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Eliminar.ForeColor = Color.Red;
            btn_Eliminar.IconChar = FontAwesome.Sharp.IconChar.TrashCan;
            btn_Eliminar.IconColor = Color.Red;
            btn_Eliminar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_Eliminar.IconSize = 23;
            btn_Eliminar.ImageAlign = ContentAlignment.MiddleLeft;
            btn_Eliminar.Location = new Point(207, 317);
            btn_Eliminar.Name = "btn_Eliminar";
            btn_Eliminar.RightToLeft = RightToLeft.No;
            btn_Eliminar.Size = new Size(102, 34);
            btn_Eliminar.TabIndex = 28;
            btn_Eliminar.Text = "Eliminar";
            btn_Eliminar.UseVisualStyleBackColor = true;
            btn_Eliminar.Click += btn_Eliminar_Click;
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
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ColumnNombre, ColumnPago, ColumnMarca });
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
            dataGridView1.Location = new Point(6, 17);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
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
            dataGridView1.Size = new Size(381, 290);
            dataGridView1.TabIndex = 26;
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
            ColumnPago.HeaderText = "Nombre del Producto";
            ColumnPago.Name = "ColumnPago";
            ColumnPago.ReadOnly = true;
            ColumnPago.Width = 130;
            // 
            // ColumnMarca
            // 
            ColumnMarca.HeaderText = "Marca";
            ColumnMarca.Name = "ColumnMarca";
            ColumnMarca.ReadOnly = true;
            ColumnMarca.Width = 130;
            // 
            // btn_agregar
            // 
            btn_agregar.FlatStyle = FlatStyle.Flat;
            btn_agregar.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_agregar.ForeColor = Color.DarkGreen;
            btn_agregar.IconChar = FontAwesome.Sharp.IconChar.CirclePlus;
            btn_agregar.IconColor = Color.Lime;
            btn_agregar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_agregar.IconSize = 32;
            btn_agregar.ImageAlign = ContentAlignment.MiddleLeft;
            btn_agregar.Location = new Point(50, 313);
            btn_agregar.Name = "btn_agregar";
            btn_agregar.Size = new Size(111, 35);
            btn_agregar.TabIndex = 27;
            btn_agregar.Text = "Agregar";
            btn_agregar.TextAlign = ContentAlignment.MiddleRight;
            btn_agregar.UseVisualStyleBackColor = true;
            btn_agregar.Click += btn_agregar_Click;
            // 
            // ListaDeDeseos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(743, 364);
            Controls.Add(panel1);
            Name = "ListaDeDeseos";
            Text = "ListaDeDeseos";
            panel1.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel7.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private FontAwesome.Sharp.IconButton btn_Eliminar;
        private DataGridView dataGridView1;
        private FontAwesome.Sharp.IconButton btn_agregar;
        private DataGridViewTextBoxColumn ColumnNombre;
        private DataGridViewTextBoxColumn ColumnPago;
        private DataGridViewTextBoxColumn ColumnMarca;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel2;
        private RJTextBox tbxIdDeseos;
        private Label label1;
        private Panel panel4;
        private Label label3;
        private RJTextBox tbxProductoDe;
        private Panel panel7;
        private RJTextBox tbxMarcaDe;
        private Label label5;
        private RJDatePicker DatePicker_Fecha;
        private Label label2;
    }
}