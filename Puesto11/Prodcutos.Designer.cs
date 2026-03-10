namespace Puesto11
{
    partial class Prodcutos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Prodcutos));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            panel1 = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            btn_Eliminar = new FontAwesome.Sharp.IconButton();
            btn_Agregar = new FontAwesome.Sharp.IconButton();
            btnEditar = new FontAwesome.Sharp.IconButton();
            groupBox1 = new GroupBox();
            tbx_Descripcion = new RJTextBox();
            label3 = new Label();
            tbxIDPersonalizado = new RJTextBox();
            label2 = new Label();
            label1 = new Label();
            pictureBox5 = new PictureBox();
            tbxPrecio = new RJTextBox();
            tbxNombreProducto = new RJTextBox();
            lblp_precio = new Label();
            lbl_Cabtidad = new Label();
            tbxExistencia = new RJTextBox();
            dataGridView1 = new DataGridView();
            ColumnProductos = new DataGridViewTextBoxColumn();
            ColumnNombre = new DataGridViewTextBoxColumn();
            ColumnDescripcion = new DataGridViewTextBoxColumn();
            ColumnCantidad = new DataGridViewTextBoxColumn();
            ColumnPrecio = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(25, 25, 63);
            panel1.Controls.Add(flowLayoutPanel1);
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(dataGridView1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(764, 364);
            panel1.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(btn_Eliminar);
            flowLayoutPanel1.Controls.Add(btn_Agregar);
            flowLayoutPanel1.Controls.Add(btnEditar);
            flowLayoutPanel1.Location = new Point(641, 162);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(111, 132);
            flowLayoutPanel1.TabIndex = 30;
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
            btn_Eliminar.Location = new Point(3, 3);
            btn_Eliminar.Name = "btn_Eliminar";
            btn_Eliminar.RightToLeft = RightToLeft.No;
            btn_Eliminar.Size = new Size(108, 39);
            btn_Eliminar.TabIndex = 23;
            btn_Eliminar.Text = "Eliminar";
            btn_Eliminar.UseVisualStyleBackColor = true;
            btn_Eliminar.Click += btn_Eliminar_Click;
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
            btn_Agregar.Location = new Point(3, 48);
            btn_Agregar.Name = "btn_Agregar";
            btn_Agregar.Size = new Size(103, 36);
            btn_Agregar.TabIndex = 12;
            btn_Agregar.Text = "Agregar";
            btn_Agregar.UseVisualStyleBackColor = true;
            btn_Agregar.Click += btn_Agregar_Click;
            // 
            // btnEditar
            // 
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.Font = new Font("Century Gothic", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEditar.ForeColor = Color.DarkOrchid;
            btnEditar.IconChar = FontAwesome.Sharp.IconChar.UserEdit;
            btnEditar.IconColor = Color.Indigo;
            btnEditar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnEditar.IconSize = 23;
            btnEditar.ImageAlign = ContentAlignment.MiddleLeft;
            btnEditar.Location = new Point(3, 90);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(103, 36);
            btnEditar.TabIndex = 24;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(tbx_Descripcion);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(tbxIDPersonalizado);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(pictureBox5);
            groupBox1.Controls.Add(tbxPrecio);
            groupBox1.Controls.Add(tbxNombreProducto);
            groupBox1.Controls.Add(lblp_precio);
            groupBox1.Controls.Add(lbl_Cabtidad);
            groupBox1.Controls.Add(tbxExistencia);
            groupBox1.ForeColor = Color.WhiteSmoke;
            groupBox1.Location = new Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(749, 133);
            groupBox1.TabIndex = 29;
            groupBox1.TabStop = false;
            groupBox1.Text = "Agregar Productos";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // tbx_Descripcion
            // 
            tbx_Descripcion.BackColor = Color.FromArgb(25, 25, 63);
            tbx_Descripcion.BorderColor = Color.MediumSlateBlue;
            tbx_Descripcion.BorderFocusColor = Color.Purple;
            tbx_Descripcion.BorderSize = 2;
            tbx_Descripcion.Font = new Font("Segoe UI", 9.5F);
            tbx_Descripcion.ForeColor = Color.AliceBlue;
            tbx_Descripcion.Location = new Point(91, 90);
            tbx_Descripcion.Margin = new Padding(4);
            tbx_Descripcion.Multiline = false;
            tbx_Descripcion.Name = "tbx_Descripcion";
            tbx_Descripcion.Padding = new Padding(7);
            tbx_Descripcion.PasswordChar = false;
            tbx_Descripcion.Size = new Size(409, 32);
            tbx_Descripcion.TabIndex = 33;
            tbx_Descripcion.Texts = "";
            tbx_Descripcion.UnderlinedStyle = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Maiandra GD", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.MediumSlateBlue;
            label3.Location = new Point(8, 94);
            label3.Name = "label3";
            label3.Size = new Size(87, 18);
            label3.TabIndex = 31;
            label3.Text = "Descripcion:";
            // 
            // tbxIDPersonalizado
            // 
            tbxIDPersonalizado.BackColor = Color.FromArgb(25, 25, 63);
            tbxIDPersonalizado.BorderColor = Color.MediumSlateBlue;
            tbxIDPersonalizado.BorderFocusColor = Color.Purple;
            tbxIDPersonalizado.BorderSize = 2;
            tbxIDPersonalizado.Font = new Font("Segoe UI", 9.5F);
            tbxIDPersonalizado.ForeColor = Color.AliceBlue;
            tbxIDPersonalizado.Location = new Point(123, 50);
            tbxIDPersonalizado.Margin = new Padding(4);
            tbxIDPersonalizado.Multiline = false;
            tbxIDPersonalizado.Name = "tbxIDPersonalizado";
            tbxIDPersonalizado.Padding = new Padding(7);
            tbxIDPersonalizado.PasswordChar = false;
            tbxIDPersonalizado.Size = new Size(207, 32);
            tbxIDPersonalizado.TabIndex = 32;
            tbxIDPersonalizado.Texts = "";
            tbxIDPersonalizado.UnderlinedStyle = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Maiandra GD", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.MediumSlateBlue;
            label2.Location = new Point(6, 64);
            label2.Name = "label2";
            label2.Size = new Size(119, 18);
            label2.TabIndex = 29;
            label2.Text = "ID Personalizada:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Maiandra GD", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.MediumSlateBlue;
            label1.Location = new Point(9, 23);
            label1.Name = "label1";
            label1.Size = new Size(156, 18);
            label1.TabIndex = 23;
            label1.Text = "Nombre Del Producto:";
            label1.Click += label1_Click;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(727, 10);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(16, 16);
            pictureBox5.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox5.TabIndex = 12;
            pictureBox5.TabStop = false;
            // 
            // tbxPrecio
            // 
            tbxPrecio.BackColor = Color.FromArgb(25, 25, 63);
            tbxPrecio.BorderColor = Color.MediumSlateBlue;
            tbxPrecio.BorderFocusColor = Color.Purple;
            tbxPrecio.BorderSize = 2;
            tbxPrecio.Font = new Font("Segoe UI", 9.5F);
            tbxPrecio.ForeColor = Color.AliceBlue;
            tbxPrecio.Location = new Point(437, 50);
            tbxPrecio.Margin = new Padding(4);
            tbxPrecio.Multiline = false;
            tbxPrecio.Name = "tbxPrecio";
            tbxPrecio.Padding = new Padding(7);
            tbxPrecio.PasswordChar = false;
            tbxPrecio.Size = new Size(228, 32);
            tbxPrecio.TabIndex = 28;
            tbxPrecio.Texts = "";
            tbxPrecio.UnderlinedStyle = true;
            tbxPrecio._TextChanged += rjTextBox3__TextChanged;
            // 
            // tbxNombreProducto
            // 
            tbxNombreProducto.BackColor = Color.FromArgb(25, 25, 63);
            tbxNombreProducto.BorderColor = Color.MediumSlateBlue;
            tbxNombreProducto.BorderFocusColor = Color.Purple;
            tbxNombreProducto.BorderSize = 2;
            tbxNombreProducto.Font = new Font("Segoe UI", 9.5F);
            tbxNombreProducto.ForeColor = Color.AliceBlue;
            tbxNombreProducto.Location = new Point(170, 9);
            tbxNombreProducto.Margin = new Padding(4);
            tbxNombreProducto.Multiline = false;
            tbxNombreProducto.Name = "tbxNombreProducto";
            tbxNombreProducto.Padding = new Padding(7);
            tbxNombreProducto.PasswordChar = false;
            tbxNombreProducto.Size = new Size(160, 32);
            tbxNombreProducto.TabIndex = 25;
            tbxNombreProducto.Texts = "";
            tbxNombreProducto.UnderlinedStyle = true;
            // 
            // lblp_precio
            // 
            lblp_precio.AutoSize = true;
            lblp_precio.Font = new Font("Maiandra GD", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblp_precio.ForeColor = Color.MediumSlateBlue;
            lblp_precio.Location = new Point(378, 64);
            lblp_precio.Name = "lblp_precio";
            lblp_precio.Size = new Size(52, 18);
            lblp_precio.TabIndex = 27;
            lblp_precio.Text = "Precio:";
            // 
            // lbl_Cabtidad
            // 
            lbl_Cabtidad.AutoSize = true;
            lbl_Cabtidad.Font = new Font("Maiandra GD", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_Cabtidad.ForeColor = Color.MediumSlateBlue;
            lbl_Cabtidad.Location = new Point(358, 22);
            lbl_Cabtidad.Name = "lbl_Cabtidad";
            lbl_Cabtidad.Size = new Size(72, 18);
            lbl_Cabtidad.TabIndex = 24;
            lbl_Cabtidad.Text = "Cantidad:";
            lbl_Cabtidad.Click += lbl_Cabtidad_Click;
            // 
            // tbxExistencia
            // 
            tbxExistencia.BackColor = Color.FromArgb(25, 25, 63);
            tbxExistencia.BorderColor = Color.MediumSlateBlue;
            tbxExistencia.BorderFocusColor = Color.Purple;
            tbxExistencia.BorderSize = 2;
            tbxExistencia.Font = new Font("Segoe UI", 9.5F);
            tbxExistencia.ForeColor = Color.AliceBlue;
            tbxExistencia.Location = new Point(437, 10);
            tbxExistencia.Margin = new Padding(4);
            tbxExistencia.Multiline = false;
            tbxExistencia.Name = "tbxExistencia";
            tbxExistencia.Padding = new Padding(7);
            tbxExistencia.PasswordChar = false;
            tbxExistencia.Size = new Size(228, 32);
            tbxExistencia.TabIndex = 26;
            tbxExistencia.Texts = "";
            tbxExistencia.UnderlinedStyle = true;
            tbxExistencia._TextChanged += tbxExistencia__TextChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.FromArgb(25, 25, 63);
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.Indigo;
            dataGridViewCellStyle1.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ColumnProductos, ColumnNombre, ColumnDescripcion, ColumnCantidad, ColumnPrecio });
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.SlateBlue;
            dataGridView1.Location = new Point(3, 145);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.DarkSlateBlue;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.SlateBlue;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(34, 33, 74);
            dataGridViewCellStyle3.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.SlateBlue;
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(635, 219);
            dataGridView1.TabIndex = 21;
            // 
            // ColumnProductos
            // 
            ColumnProductos.HeaderText = "ID";
            ColumnProductos.Name = "ColumnProductos";
            ColumnProductos.ReadOnly = true;
            ColumnProductos.Width = 60;
            // 
            // ColumnNombre
            // 
            ColumnNombre.HeaderText = "Nombre";
            ColumnNombre.Name = "ColumnNombre";
            ColumnNombre.ReadOnly = true;
            ColumnNombre.Width = 150;
            // 
            // ColumnDescripcion
            // 
            ColumnDescripcion.HeaderText = "Descripcion";
            ColumnDescripcion.Name = "ColumnDescripcion";
            ColumnDescripcion.Width = 155;
            // 
            // ColumnCantidad
            // 
            ColumnCantidad.HeaderText = "En Existencia";
            ColumnCantidad.Name = "ColumnCantidad";
            ColumnCantidad.ReadOnly = true;
            // 
            // ColumnPrecio
            // 
            ColumnPrecio.HeaderText = "Precio";
            ColumnPrecio.Name = "ColumnPrecio";
            ColumnPrecio.ReadOnly = true;
            ColumnPrecio.Width = 120;
            // 
            // Prodcutos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(764, 364);
            Controls.Add(panel1);
            Name = "Prodcutos";
            Text = "Prodcutos";
            panel1.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox5;
        private RJTextBox tbxPrecio;
        private Label lblp_precio;
        private RJTextBox tbxExistencia;
        private RJTextBox tbxNombreProducto;
        private Label label1;
        private Label lbl_Cabtidad;
        private GroupBox groupBox1;
        private Label label2;
        private RJTextBox tbxIDpersonalizado;
        private Label label3;
        private RJTextBox tbxIDPersonalizado;
        private RJTextBox tbx_Descripcion;
        private FontAwesome.Sharp.IconButton btnEditar;
        private FontAwesome.Sharp.IconButton btn_Eliminar;
        private FontAwesome.Sharp.IconButton btn_Agregar;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn ColumnProductos;
        private DataGridViewTextBoxColumn ColumnNombre;
        private DataGridViewTextBoxColumn ColumnDescripcion;
        private DataGridViewTextBoxColumn ColumnCantidad;
        private DataGridViewTextBoxColumn ColumnPrecio;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}