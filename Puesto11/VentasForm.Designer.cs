namespace Puesto11
{
    partial class VentasForm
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
            btn_Aceptar = new FontAwesome.Sharp.IconButton();
            panel7 = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel1 = new Panel();
            tbxIdVentas = new RJTextBox();
            label1 = new Label();
            panel2 = new Panel();
            comboBox1_Producto = new RJComboBox();
            panel4 = new Panel();
            label3 = new Label();
            tbxCantidad = new RJTextBox();
            panel3 = new Panel();
            DatePicker_Fecha = new RJDatePicker();
            panel5 = new Panel();
            comboBox2_Pago = new RJComboBox();
            panel6 = new Panel();
            tbxTotal = new RJTextBox();
            label5 = new Label();
            flowLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            SuspendLayout();
            // 
            // btn_Aceptar
            // 
            btn_Aceptar.FlatStyle = FlatStyle.Flat;
            btn_Aceptar.Font = new Font("Century Gothic", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Aceptar.ForeColor = Color.Green;
            btn_Aceptar.IconChar = FontAwesome.Sharp.IconChar.CheckCircle;
            btn_Aceptar.IconColor = Color.Green;
            btn_Aceptar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_Aceptar.IconSize = 23;
            btn_Aceptar.ImageAlign = ContentAlignment.MiddleLeft;
            btn_Aceptar.Location = new Point(220, 348);
            btn_Aceptar.Name = "btn_Aceptar";
            btn_Aceptar.Size = new Size(131, 36);
            btn_Aceptar.TabIndex = 17;
            btn_Aceptar.Text = "Agregar";
            btn_Aceptar.UseVisualStyleBackColor = true;
            btn_Aceptar.Click += btn_Aceptar_Click;
            // 
            // panel7
            // 
            panel7.Location = new Point(1, 3);
            panel7.Name = "panel7";
            panel7.Size = new Size(361, 39);
            panel7.TabIndex = 16;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(panel1);
            flowLayoutPanel1.Controls.Add(panel2);
            flowLayoutPanel1.Controls.Add(panel4);
            flowLayoutPanel1.Controls.Add(panel3);
            flowLayoutPanel1.Controls.Add(panel5);
            flowLayoutPanel1.Controls.Add(panel6);
            flowLayoutPanel1.Location = new Point(13, 48);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(338, 294);
            flowLayoutPanel1.TabIndex = 15;
            // 
            // panel1
            // 
            panel1.Controls.Add(tbxIdVentas);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(322, 42);
            panel1.TabIndex = 0;
            // 
            // tbxIdVentas
            // 
            tbxIdVentas.BackColor = Color.FromArgb(25, 25, 63);
            tbxIdVentas.BorderColor = Color.MediumSlateBlue;
            tbxIdVentas.BorderFocusColor = Color.HotPink;
            tbxIdVentas.BorderSize = 2;
            tbxIdVentas.Font = new Font("Segoe UI", 9.5F);
            tbxIdVentas.ForeColor = Color.DimGray;
            tbxIdVentas.Location = new Point(107, 4);
            tbxIdVentas.Margin = new Padding(4);
            tbxIdVentas.Multiline = false;
            tbxIdVentas.Name = "tbxIdVentas";
            tbxIdVentas.Padding = new Padding(7);
            tbxIdVentas.PasswordChar = false;
            tbxIdVentas.Size = new Size(211, 32);
            tbxIdVentas.TabIndex = 1;
            tbxIdVentas.Texts = "";
            tbxIdVentas.UnderlinedStyle = false;
            // 
            // label1
            // 
            label1.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(3, 4);
            label1.Name = "label1";
            label1.Size = new Size(100, 28);
            label1.TabIndex = 0;
            label1.Text = "ID Venta:";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel2
            // 
            panel2.Controls.Add(comboBox1_Producto);
            panel2.Location = new Point(3, 51);
            panel2.Name = "panel2";
            panel2.Size = new Size(322, 42);
            panel2.TabIndex = 1;
            // 
            // comboBox1_Producto
            // 
            comboBox1_Producto.BackColor = Color.MediumSlateBlue;
            comboBox1_Producto.BorderColor = Color.MediumSlateBlue;
            comboBox1_Producto.BorderSize = 1;
            comboBox1_Producto.DropDownStyle = ComboBoxStyle.DropDown;
            comboBox1_Producto.Font = new Font("Segoe UI", 10F);
            comboBox1_Producto.ForeColor = Color.Indigo;
            comboBox1_Producto.IconColor = Color.Blue;
            comboBox1_Producto.Items.AddRange(new object[] { "ajs", "asas", "asas", "asasaqqw" });
            comboBox1_Producto.ListBackColor = Color.DarkSlateBlue;
            comboBox1_Producto.ListTextColor = Color.White;
            comboBox1_Producto.Location = new Point(3, 3);
            comboBox1_Producto.MinimumSize = new Size(200, 30);
            comboBox1_Producto.Name = "comboBox1_Producto";
            comboBox1_Producto.Padding = new Padding(1);
            comboBox1_Producto.Size = new Size(316, 30);
            comboBox1_Producto.TabIndex = 3;
            comboBox1_Producto.Texts = "PRODUCTO";
            // 
            // panel4
            // 
            panel4.Controls.Add(label3);
            panel4.Controls.Add(tbxCantidad);
            panel4.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            panel4.ForeColor = Color.White;
            panel4.Location = new Point(3, 99);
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
            label3.Text = "Cantidad:";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tbxCantidad
            // 
            tbxCantidad.BackColor = Color.FromArgb(25, 25, 63);
            tbxCantidad.BorderColor = Color.MediumSlateBlue;
            tbxCantidad.BorderFocusColor = Color.HotPink;
            tbxCantidad.BorderSize = 2;
            tbxCantidad.Font = new Font("Segoe UI", 9.5F);
            tbxCantidad.ForeColor = Color.DimGray;
            tbxCantidad.Location = new Point(107, 6);
            tbxCantidad.Margin = new Padding(4);
            tbxCantidad.Multiline = false;
            tbxCantidad.Name = "tbxCantidad";
            tbxCantidad.Padding = new Padding(7);
            tbxCantidad.PasswordChar = false;
            tbxCantidad.Size = new Size(211, 32);
            tbxCantidad.TabIndex = 1;
            tbxCantidad.Texts = "";
            tbxCantidad.UnderlinedStyle = false;
            // 
            // panel3
            // 
            panel3.Controls.Add(DatePicker_Fecha);
            panel3.Location = new Point(3, 147);
            panel3.Name = "panel3";
            panel3.Size = new Size(322, 42);
            panel3.TabIndex = 2;
            // 
            // DatePicker_Fecha
            // 
            DatePicker_Fecha.BorderColor = Color.DarkMagenta;
            DatePicker_Fecha.BorderSize = 0;
            DatePicker_Fecha.Font = new Font("Segoe UI", 9.5F);
            DatePicker_Fecha.Location = new Point(4, 4);
            DatePicker_Fecha.MinimumSize = new Size(0, 35);
            DatePicker_Fecha.Name = "DatePicker_Fecha";
            DatePicker_Fecha.Size = new Size(315, 35);
            DatePicker_Fecha.SkinColor = Color.MediumSlateBlue;
            DatePicker_Fecha.TabIndex = 19;
            DatePicker_Fecha.TextColor = Color.Indigo;
            // 
            // panel5
            // 
            panel5.Controls.Add(comboBox2_Pago);
            panel5.Location = new Point(3, 195);
            panel5.Name = "panel5";
            panel5.Size = new Size(322, 42);
            panel5.TabIndex = 4;
            // 
            // comboBox2_Pago
            // 
            comboBox2_Pago.BackColor = Color.MediumSlateBlue;
            comboBox2_Pago.BorderColor = Color.MediumSlateBlue;
            comboBox2_Pago.BorderSize = 1;
            comboBox2_Pago.DropDownStyle = ComboBoxStyle.DropDown;
            comboBox2_Pago.Font = new Font("Segoe UI", 10F);
            comboBox2_Pago.ForeColor = Color.Indigo;
            comboBox2_Pago.IconColor = Color.Blue;
            comboBox2_Pago.Items.AddRange(new object[] { "Transferencia", "Efectivo" });
            comboBox2_Pago.ListBackColor = Color.DarkSlateBlue;
            comboBox2_Pago.ListTextColor = Color.White;
            comboBox2_Pago.Location = new Point(-3, 9);
            comboBox2_Pago.MinimumSize = new Size(200, 30);
            comboBox2_Pago.Name = "comboBox2_Pago";
            comboBox2_Pago.Padding = new Padding(1);
            comboBox2_Pago.Size = new Size(316, 30);
            comboBox2_Pago.TabIndex = 2;
            comboBox2_Pago.Texts = "PAGO";
            // 
            // panel6
            // 
            panel6.Controls.Add(tbxTotal);
            panel6.Controls.Add(label5);
            panel6.Location = new Point(3, 243);
            panel6.Name = "panel6";
            panel6.Size = new Size(322, 42);
            panel6.TabIndex = 6;
            // 
            // tbxTotal
            // 
            tbxTotal.BackColor = Color.FromArgb(25, 25, 63);
            tbxTotal.BorderColor = Color.MediumSlateBlue;
            tbxTotal.BorderFocusColor = Color.HotPink;
            tbxTotal.BorderSize = 2;
            tbxTotal.Font = new Font("Segoe UI", 9.5F);
            tbxTotal.ForeColor = Color.DimGray;
            tbxTotal.Location = new Point(102, 6);
            tbxTotal.Margin = new Padding(4);
            tbxTotal.Multiline = false;
            tbxTotal.Name = "tbxTotal";
            tbxTotal.Padding = new Padding(7);
            tbxTotal.PasswordChar = false;
            tbxTotal.Size = new Size(211, 32);
            tbxTotal.TabIndex = 1;
            tbxTotal.Texts = "";
            tbxTotal.UnderlinedStyle = false;
            // 
            // label5
            // 
            label5.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(7, 6);
            label5.Name = "label5";
            label5.Size = new Size(100, 28);
            label5.TabIndex = 0;
            label5.Text = "TOTAL:";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // VentasForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(25, 25, 63);
            ClientSize = new Size(353, 387);
            Controls.Add(btn_Aceptar);
            Controls.Add(panel7);
            Controls.Add(flowLayoutPanel1);
            Name = "VentasForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "VentasForm";
            flowLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel6.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private FontAwesome.Sharp.IconButton btn_Aceptar;
        private Panel panel7;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel1;
        private RJTextBox tbxIdVentas;
        private Label label1;
        private Panel panel2;
        private Panel panel4;
        private Panel panel3;
        private RJTextBox tbxCantidad;
        private Label label3;
        private Panel panel5;
        private RJTextBox tbxTotal;
        private Label label5;
        private Panel panel6;
        private RJDatePicker DatePicker_Fecha;
        private RJComboBox comboBox2_Pago;
        private RJComboBox comboBox1_Producto;
    }
}