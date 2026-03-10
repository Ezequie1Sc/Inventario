namespace Puesto11
{
    partial class FormularioLoggin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormularioLoggin));
            pnl_izquierda = new Panel();
            pictureBox1 = new PictureBox();
            iconSplitButton1 = new FontAwesome.Sharp.IconSplitButton();
            contextMenuStrip1 = new ContextMenuStrip(components);
            lbl_LineaPass = new Label();
            lbl_IniciarSesion = new Label();
            btn_Acceder = new FontAwesome.Sharp.IconButton();
            linkLabel1 = new LinkLabel();
            btn_MinimizarLoggin = new PictureBox();
            btn_CerrarLoggin = new PictureBox();
            picture_User = new FontAwesome.Sharp.IconPictureBox();
            check_visible = new CheckBox();
            label1 = new Label();
            rjTextBox1_Usuario = new RJTextBox();
            rjTextBox1_password = new RJTextBox();
            pnl_izquierda.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btn_MinimizarLoggin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btn_CerrarLoggin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picture_User).BeginInit();
            SuspendLayout();
            // 
            // pnl_izquierda
            // 
            pnl_izquierda.BackColor = Color.FromArgb(25, 25, 62);
            pnl_izquierda.Controls.Add(pictureBox1);
            pnl_izquierda.Dock = DockStyle.Left;
            pnl_izquierda.Location = new Point(0, 0);
            pnl_izquierda.Name = "pnl_izquierda";
            pnl_izquierda.Size = new Size(250, 330);
            pnl_izquierda.TabIndex = 0;
            pnl_izquierda.MouseDown += pnl_izquierda_MouseDown;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 34);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(244, 154);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click_1;
            // 
            // iconSplitButton1
            // 
            iconSplitButton1.Flip = FontAwesome.Sharp.FlipOrientation.Normal;
            iconSplitButton1.IconChar = FontAwesome.Sharp.IconChar.None;
            iconSplitButton1.IconColor = Color.Black;
            iconSplitButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconSplitButton1.IconSize = 48;
            iconSplitButton1.Name = "iconSplitButton1";
            iconSplitButton1.Rotation = 0D;
            iconSplitButton1.Size = new Size(23, 23);
            iconSplitButton1.Text = "iconSplitButton1";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // lbl_LineaPass
            // 
            lbl_LineaPass.AutoSize = true;
            lbl_LineaPass.ForeColor = Color.DimGray;
            lbl_LineaPass.Location = new Point(268, 162);
            lbl_LineaPass.Name = "lbl_LineaPass";
            lbl_LineaPass.Size = new Size(472, 15);
            lbl_LineaPass.TabIndex = 5;
            lbl_LineaPass.Text = "_____________________________________________________________________________________________";
            // 
            // lbl_IniciarSesion
            // 
            lbl_IniciarSesion.AutoSize = true;
            lbl_IniciarSesion.Font = new Font("Century Gothic", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_IniciarSesion.ForeColor = Color.Gainsboro;
            lbl_IniciarSesion.Location = new Point(440, 22);
            lbl_IniciarSesion.Name = "lbl_IniciarSesion";
            lbl_IniciarSesion.Size = new Size(162, 24);
            lbl_IniciarSesion.TabIndex = 0;
            lbl_IniciarSesion.Text = "INICIAR SESIÓN";
            // 
            // btn_Acceder
            // 
            btn_Acceder.BackColor = Color.FromArgb(25, 25, 62);
            btn_Acceder.FlatAppearance.BorderSize = 0;
            btn_Acceder.FlatAppearance.MouseDownBackColor = Color.FromArgb(28, 28, 28);
            btn_Acceder.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 64, 64);
            btn_Acceder.FlatStyle = FlatStyle.Flat;
            btn_Acceder.Flip = FontAwesome.Sharp.FlipOrientation.Horizontal;
            btn_Acceder.Font = new Font("Century Gothic", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Acceder.ForeColor = Color.LightGray;
            btn_Acceder.IconChar = FontAwesome.Sharp.IconChar.Shop;
            btn_Acceder.IconColor = Color.Gainsboro;
            btn_Acceder.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btn_Acceder.IconSize = 42;
            btn_Acceder.Location = new Point(317, 225);
            btn_Acceder.Name = "btn_Acceder";
            btn_Acceder.Size = new Size(397, 40);
            btn_Acceder.TabIndex = 3;
            btn_Acceder.Text = "ENTRAR";
            btn_Acceder.TextImageRelation = TextImageRelation.TextBeforeImage;
            btn_Acceder.UseVisualStyleBackColor = false;
            btn_Acceder.Click += btn_Acceder_Click;
            // 
            // linkLabel1
            // 
            linkLabel1.ActiveLinkColor = Color.FromArgb(0, 122, 204);
            linkLabel1.AutoSize = true;
            linkLabel1.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            linkLabel1.LinkColor = Color.DimGray;
            linkLabel1.Location = new Point(398, 280);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(204, 17);
            linkLabel1.TabIndex = 0;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "¿Has olvidado tu contraseña?";
            // 
            // btn_MinimizarLoggin
            // 
            btn_MinimizarLoggin.BackColor = Color.FromArgb(34, 33, 74);
            btn_MinimizarLoggin.BorderStyle = BorderStyle.FixedSingle;
            btn_MinimizarLoggin.Image = (Image)resources.GetObject("btn_MinimizarLoggin.Image");
            btn_MinimizarLoggin.Location = new Point(687, 0);
            btn_MinimizarLoggin.Name = "btn_MinimizarLoggin";
            btn_MinimizarLoggin.Size = new Size(43, 33);
            btn_MinimizarLoggin.SizeMode = PictureBoxSizeMode.Zoom;
            btn_MinimizarLoggin.TabIndex = 10;
            btn_MinimizarLoggin.TabStop = false;
            btn_MinimizarLoggin.Click += picture_Minimizar_Click;
            // 
            // btn_CerrarLoggin
            // 
            btn_CerrarLoggin.BorderStyle = BorderStyle.FixedSingle;
            btn_CerrarLoggin.Image = (Image)resources.GetObject("btn_CerrarLoggin.Image");
            btn_CerrarLoggin.Location = new Point(736, 0);
            btn_CerrarLoggin.Name = "btn_CerrarLoggin";
            btn_CerrarLoggin.Size = new Size(43, 33);
            btn_CerrarLoggin.SizeMode = PictureBoxSizeMode.Zoom;
            btn_CerrarLoggin.TabIndex = 11;
            btn_CerrarLoggin.TabStop = false;
            btn_CerrarLoggin.Click += picture_Cerrar_Click;
            // 
            // picture_User
            // 
            picture_User.BackColor = Color.FromArgb(34, 33, 74);
            picture_User.ForeColor = Color.Gainsboro;
            picture_User.IconChar = FontAwesome.Sharp.IconChar.FileClipboard;
            picture_User.IconColor = Color.Gainsboro;
            picture_User.IconFont = FontAwesome.Sharp.IconFont.Auto;
            picture_User.IconSize = 31;
            picture_User.Location = new Point(413, 14);
            picture_User.Name = "picture_User";
            picture_User.Size = new Size(31, 32);
            picture_User.SizeMode = PictureBoxSizeMode.Zoom;
            picture_User.TabIndex = 1;
            picture_User.TabStop = false;
            picture_User.Click += picture_User_Click;
            // 
            // check_visible
            // 
            check_visible.AutoSize = true;
            check_visible.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            check_visible.ForeColor = Color.DarkGray;
            check_visible.Location = new Point(627, 189);
            check_visible.Name = "check_visible";
            check_visible.Size = new Size(128, 21);
            check_visible.TabIndex = 12;
            check_visible.Text = "Ver Contraseña";
            check_visible.UseVisualStyleBackColor = true;
            check_visible.CheckedChanged += check_visible_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.DimGray;
            label1.Location = new Point(268, 98);
            label1.Name = "label1";
            label1.Size = new Size(472, 15);
            label1.TabIndex = 13;
            label1.Text = "_____________________________________________________________________________________________";
            // 
            // rjTextBox1_Usuario
            // 
            rjTextBox1_Usuario.BackColor = Color.FromArgb(34, 33, 74);
            rjTextBox1_Usuario.BorderColor = Color.MediumSlateBlue;
            rjTextBox1_Usuario.BorderFocusColor = Color.Purple;
            rjTextBox1_Usuario.BorderSize = 2;
            rjTextBox1_Usuario.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rjTextBox1_Usuario.ForeColor = Color.DimGray;
            rjTextBox1_Usuario.Location = new Point(268, 81);
            rjTextBox1_Usuario.Margin = new Padding(4);
            rjTextBox1_Usuario.Multiline = false;
            rjTextBox1_Usuario.Name = "rjTextBox1_Usuario";
            rjTextBox1_Usuario.Padding = new Padding(7);
            rjTextBox1_Usuario.PasswordChar = false;
            rjTextBox1_Usuario.Size = new Size(472, 36);
            rjTextBox1_Usuario.TabIndex = 14;
            rjTextBox1_Usuario.Texts = "USUARIO";
            rjTextBox1_Usuario.UnderlinedStyle = true;
            rjTextBox1_Usuario._TextChanged += rjTextBox1_Usuario__TextChanged;
            rjTextBox1_Usuario.Enter += rjTextBox1_Usuario_Enter;
            rjTextBox1_Usuario.Leave += rjTextBox1_Usuario_Leave;
            // 
            // rjTextBox1_password
            // 
            rjTextBox1_password.BackColor = Color.FromArgb(34, 33, 74);
            rjTextBox1_password.BorderColor = Color.MediumSlateBlue;
            rjTextBox1_password.BorderFocusColor = Color.Purple;
            rjTextBox1_password.BorderSize = 2;
            rjTextBox1_password.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rjTextBox1_password.ForeColor = Color.DimGray;
            rjTextBox1_password.Location = new Point(268, 141);
            rjTextBox1_password.Margin = new Padding(4);
            rjTextBox1_password.Multiline = false;
            rjTextBox1_password.Name = "rjTextBox1_password";
            rjTextBox1_password.Padding = new Padding(7);
            rjTextBox1_password.PasswordChar = false;
            rjTextBox1_password.Size = new Size(472, 36);
            rjTextBox1_password.TabIndex = 15;
            rjTextBox1_password.Texts = "CONTRASEÑA";
            rjTextBox1_password.UnderlinedStyle = true;
            rjTextBox1_password._TextChanged += rjTextBox1_password__TextChanged;
            rjTextBox1_password.Enter += rjTextBox1_password_Enter;
            rjTextBox1_password.Leave += rjTextBox1_password_Leave;
            // 
            // FormularioLoggin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(34, 33, 74);
            ClientSize = new Size(780, 330);
            Controls.Add(rjTextBox1_password);
            Controls.Add(rjTextBox1_Usuario);
            Controls.Add(label1);
            Controls.Add(check_visible);
            Controls.Add(picture_User);
            Controls.Add(btn_CerrarLoggin);
            Controls.Add(btn_MinimizarLoggin);
            Controls.Add(linkLabel1);
            Controls.Add(btn_Acceder);
            Controls.Add(lbl_IniciarSesion);
            Controls.Add(lbl_LineaPass);
            Controls.Add(pnl_izquierda);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormularioLoggin";
            Opacity = 0.9D;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormularioLoggin";
            Load += FormularioLoggin_Load;
            MouseDown += FormularioLoggin_MouseDown;
            pnl_izquierda.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)btn_MinimizarLoggin).EndInit();
            ((System.ComponentModel.ISupportInitialize)btn_CerrarLoggin).EndInit();
            ((System.ComponentModel.ISupportInitialize)picture_User).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnl_izquierda;
        private FontAwesome.Sharp.IconSplitButton iconSplitButton1;
        private ContextMenuStrip contextMenuStrip1;
        private Label lbl_LineaPass;
        private Label lbl_IniciarSesion;
        private FontAwesome.Sharp.IconButton btn_Acceder;
        private LinkLabel linkLabel1;
        private PictureBox btn_MinimizarLoggin;
        private PictureBox btn_CerrarLoggin;
        private PictureBox pictureBox1;
        private FontAwesome.Sharp.IconPictureBox picture_User;
        private CheckBox check_visible;
        private Label label1;
        private RJTextBox rjTextBox1_Usuario;
        private RJTextBox rjTextBox1_password;
    }
}