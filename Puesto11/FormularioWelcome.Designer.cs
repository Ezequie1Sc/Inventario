namespace Puesto11
{
    partial class FormularioWelcome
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormularioWelcome));
            btn_CerrarLoggin = new PictureBox();
            btn_MinimizarLoggin = new PictureBox();
            pnl_arriba = new Panel();
            lbl_Username = new Label();
            label3 = new Label();
            pictureBox3 = new PictureBox();
            label1 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            timer2 = new System.Windows.Forms.Timer(components);
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            barra_Pro = new CircularProgressBar_NET5.CircularProgressBar();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)btn_CerrarLoggin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btn_MinimizarLoggin).BeginInit();
            pnl_arriba.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // btn_CerrarLoggin
            // 
            btn_CerrarLoggin.BorderStyle = BorderStyle.FixedSingle;
            btn_CerrarLoggin.Image = (Image)resources.GetObject("btn_CerrarLoggin.Image");
            btn_CerrarLoggin.Location = new Point(914, 3);
            btn_CerrarLoggin.Name = "btn_CerrarLoggin";
            btn_CerrarLoggin.Size = new Size(43, 33);
            btn_CerrarLoggin.SizeMode = PictureBoxSizeMode.Zoom;
            btn_CerrarLoggin.TabIndex = 12;
            btn_CerrarLoggin.TabStop = false;
            btn_CerrarLoggin.Click += btn_CerrarLoggin_Click;
            // 
            // btn_MinimizarLoggin
            // 
            btn_MinimizarLoggin.BackColor = Color.FromArgb(34, 33, 62);
            btn_MinimizarLoggin.BorderStyle = BorderStyle.FixedSingle;
            btn_MinimizarLoggin.Image = (Image)resources.GetObject("btn_MinimizarLoggin.Image");
            btn_MinimizarLoggin.Location = new Point(865, 3);
            btn_MinimizarLoggin.Name = "btn_MinimizarLoggin";
            btn_MinimizarLoggin.Size = new Size(43, 33);
            btn_MinimizarLoggin.SizeMode = PictureBoxSizeMode.Zoom;
            btn_MinimizarLoggin.TabIndex = 13;
            btn_MinimizarLoggin.TabStop = false;
            // 
            // pnl_arriba
            // 
            pnl_arriba.BackColor = Color.FromArgb(34, 33, 62);
            pnl_arriba.Controls.Add(lbl_Username);
            pnl_arriba.Controls.Add(label3);
            pnl_arriba.Controls.Add(btn_MinimizarLoggin);
            pnl_arriba.Controls.Add(btn_CerrarLoggin);
            pnl_arriba.Dock = DockStyle.Top;
            pnl_arriba.Location = new Point(0, 0);
            pnl_arriba.Name = "pnl_arriba";
            pnl_arriba.Size = new Size(567, 100);
            pnl_arriba.TabIndex = 0;
            pnl_arriba.Paint += pnl_arriba_Paint;
            // 
            // lbl_Username
            // 
            lbl_Username.AutoSize = true;
            lbl_Username.Font = new Font("Century Gothic", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_Username.ForeColor = Color.Aquamarine;
            lbl_Username.Location = new Point(289, 56);
            lbl_Username.Name = "lbl_Username";
            lbl_Username.Size = new Size(61, 33);
            lbl_Username.TabIndex = 17;
            lbl_Username.Text = "aqs";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 32F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Aquamarine;
            label3.Location = new Point(3, 19);
            label3.Name = "label3";
            label3.Size = new Size(256, 52);
            label3.TabIndex = 16;
            label3.Text = "Bienvenido";
            label3.Click += label3_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(0, 359);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(61, 56);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 16;
            pictureBox3.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Gainsboro;
            label1.Location = new Point(67, 381);
            label1.Name = "label1";
            label1.Size = new Size(493, 24);
            label1.TabIndex = 14;
            label1.Text = "\"No olvides actualizar el registro del día de hoy\"";
            label1.Click += label1_Click;
            // 
            // timer1
            // 
            timer1.Interval = 30;
            timer1.Tick += timer1_Tick;
            // 
            // timer2
            // 
            timer2.Interval = 30;
            timer2.Tick += timer2_Tick;
            // 
            // barra_Pro
            // 
            barra_Pro.AnimationFunction = WinFormAnimation_NET5.KnownAnimationFunctions.Linear;
            barra_Pro.AnimationSpeed = 500;
            barra_Pro.BackColor = Color.Transparent;
            barra_Pro.Font = new Font("Segoe UI", 40F, FontStyle.Bold);
            barra_Pro.ForeColor = Color.FromArgb(64, 64, 64);
            barra_Pro.InnerColor = Color.FromArgb(224, 224, 224);
            barra_Pro.InnerMargin = 2;
            barra_Pro.InnerWidth = -1;
            barra_Pro.Location = new Point(179, 169);
            barra_Pro.MarqueeAnimationSpeed = 2000;
            barra_Pro.Name = "barra_Pro";
            barra_Pro.OuterColor = Color.Gray;
            barra_Pro.OuterMargin = -25;
            barra_Pro.OuterWidth = 26;
            barra_Pro.ProgressColor = Color.FromArgb(0, 100, 182);
            barra_Pro.ProgressWidth = 25;
            barra_Pro.SecondaryFont = new Font("Segoe UI", 18F);
            barra_Pro.Size = new Size(189, 175);
            barra_Pro.StartAngle = 270;
            barra_Pro.Style = ProgressBarStyle.Marquee;
            barra_Pro.SubscriptColor = Color.FromArgb(166, 166, 166);
            barra_Pro.SubscriptMargin = new Padding(10, -35, 0, 0);
            barra_Pro.SubscriptText = "";
            barra_Pro.SuperscriptColor = Color.FromArgb(166, 166, 166);
            barra_Pro.SuperscriptMargin = new Padding(10, 35, 0, 0);
            barra_Pro.SuperscriptText = "%";
            barra_Pro.TabIndex = 5;
            barra_Pro.Text = "0";
            barra_Pro.TextMargin = new Padding(8, 8, 0, 0);
            barra_Pro.Value = 68;
            barra_Pro.Click += barra_Pro_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Britannic Bold", 30F);
            label2.ForeColor = Color.Aquamarine;
            label2.Location = new Point(3, 122);
            label2.Name = "label2";
            label2.Size = new Size(558, 44);
            label2.TabIndex = 15;
            label2.Text = "Conectando Con el Servidor....";
            // 
            // FormularioWelcome
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(25, 25, 63);
            ClientSize = new Size(567, 445);
            Controls.Add(pictureBox3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(barra_Pro);
            Controls.Add(pnl_arriba);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormularioWelcome";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormularioWelcome";
            Load += FormularioWelcome_Load;
            ((System.ComponentModel.ISupportInitialize)btn_CerrarLoggin).EndInit();
            ((System.ComponentModel.ISupportInitialize)btn_MinimizarLoggin).EndInit();
            pnl_arriba.ResumeLayout(false);
            pnl_arriba.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox btn_CerrarLoggin;
        private PictureBox btn_MinimizarLoggin;
        private Panel pnl_arriba;
        private Label label1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private CircularProgressBar_NET5.CircularProgressBar barra_Pro;
        private Label label2;
        private PictureBox pictureBox3;
        private Label label3;
        private Label lbl_Username;
    }
}