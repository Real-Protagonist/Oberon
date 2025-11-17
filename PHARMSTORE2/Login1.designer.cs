namespace IMPAL
{
    partial class Login1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login1));
            this.footer = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.btnFechar = new Bunifu.Framework.UI.BunifuFlatButton();
            this.txtSenha = new Bunifu.Framework.UI.BunifuMetroTextbox();
            this.txtUsuario = new Bunifu.Framework.UI.BunifuMetroTextbox();
            this.btnEntrar = new Bunifu.Framework.UI.BunifuFlatButton();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.pbClose = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pbFoto = new System.Windows.Forms.PictureBox();
            this.prb = new System.Windows.Forms.Timer(this.components);
            this.pnErro = new iTalk.iTalk_Panel();
            this.lblErro = new System.Windows.Forms.Label();
            this.progress = new iTalk.iTalk_ProgressIndicator();
            this.lblSenha = new iTalk.iTalk_LinkLabel();
            this.lb = new System.Windows.Forms.Label();
            this.footer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbFoto)).BeginInit();
            this.pnErro.SuspendLayout();
            this.SuspendLayout();
            // 
            // footer
            // 
            this.footer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.footer.Controls.Add(this.label5);
            this.footer.Controls.Add(this.lb);
            this.footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footer.Location = new System.Drawing.Point(0, 361);
            this.footer.Name = "footer";
            this.footer.Size = new System.Drawing.Size(315, 36);
            this.footer.TabIndex = 0;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Gray;
            this.label5.Location = new System.Drawing.Point(11, 11);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(114, 15);
            this.label5.TabIndex = 0;
            this.label5.Text = "© 2021 by StarTech";
            // 
            // btnFechar
            // 
            this.btnFechar.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(76)))), ((int)(((byte)(63)))));
            this.btnFechar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(76)))), ((int)(((byte)(63)))));
            this.btnFechar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnFechar.BorderRadius = 0;
            this.btnFechar.ButtonText = "FECHAR";
            this.btnFechar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFechar.DisabledColor = System.Drawing.Color.Gray;
            this.btnFechar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFechar.ForeColor = System.Drawing.Color.White;
            this.btnFechar.Iconcolor = System.Drawing.Color.Transparent;
            this.btnFechar.Iconimage = null;
            this.btnFechar.Iconimage_right = null;
            this.btnFechar.Iconimage_right_Selected = null;
            this.btnFechar.Iconimage_Selected = null;
            this.btnFechar.IconMarginLeft = 0;
            this.btnFechar.IconMarginRight = 0;
            this.btnFechar.IconRightVisible = true;
            this.btnFechar.IconRightZoom = 0D;
            this.btnFechar.IconVisible = true;
            this.btnFechar.IconZoom = 90D;
            this.btnFechar.IsTab = false;
            this.btnFechar.Location = new System.Drawing.Point(165, 275);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(76)))), ((int)(((byte)(63)))));
            this.btnFechar.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(76)))), ((int)(((byte)(63)))));
            this.btnFechar.OnHoverTextColor = System.Drawing.Color.White;
            this.btnFechar.selected = false;
            this.btnFechar.Size = new System.Drawing.Size(123, 32);
            this.btnFechar.TabIndex = 27;
            this.btnFechar.Text = "FECHAR";
            this.btnFechar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnFechar.Textcolor = System.Drawing.Color.White;
            this.btnFechar.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);
            // 
            // txtSenha
            // 
            this.txtSenha.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtSenha.BorderColorFocused = System.Drawing.Color.DodgerBlue;
            this.txtSenha.BorderColorIdle = System.Drawing.Color.White;
            this.txtSenha.BorderColorMouseHover = System.Drawing.Color.DeepSkyBlue;
            this.txtSenha.BorderThickness = 2;
            this.txtSenha.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSenha.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSenha.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(34)))), ((int)(((byte)(34)))));
            this.txtSenha.isPassword = true;
            this.txtSenha.Location = new System.Drawing.Point(27, 230);
            this.txtSenha.Margin = new System.Windows.Forms.Padding(4);
            this.txtSenha.Name = "txtSenha";
            this.txtSenha.Padding = new System.Windows.Forms.Padding(25, 0, 30, 0);
            this.txtSenha.Size = new System.Drawing.Size(261, 26);
            this.txtSenha.TabIndex = 23;
            this.txtSenha.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtSenha.OnValueChanged += new System.EventHandler(this.txtSenha_OnValueChanged);
            this.txtSenha.Enter += new System.EventHandler(this.txtSenha_Enter);
            this.txtSenha.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSenha_KeyPress);
            this.txtSenha.Leave += new System.EventHandler(this.txtSenha_Leave);
            // 
            // txtUsuario
            // 
            this.txtUsuario.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtUsuario.BorderColorFocused = System.Drawing.Color.DodgerBlue;
            this.txtUsuario.BorderColorIdle = System.Drawing.Color.White;
            this.txtUsuario.BorderColorMouseHover = System.Drawing.Color.DeepSkyBlue;
            this.txtUsuario.BorderThickness = 2;
            this.txtUsuario.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUsuario.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(34)))), ((int)(((byte)(34)))));
            this.txtUsuario.isPassword = false;
            this.txtUsuario.Location = new System.Drawing.Point(27, 193);
            this.txtUsuario.Margin = new System.Windows.Forms.Padding(4);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            this.txtUsuario.Size = new System.Drawing.Size(261, 26);
            this.txtUsuario.TabIndex = 22;
            this.txtUsuario.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtUsuario.Enter += new System.EventHandler(this.txtUsuario_Enter);
            this.txtUsuario.Leave += new System.EventHandler(this.txtUsuario_Leave);
            // 
            // btnEntrar
            // 
            this.btnEntrar.Activecolor = System.Drawing.Color.DeepSkyBlue;
            this.btnEntrar.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btnEntrar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnEntrar.BorderRadius = 0;
            this.btnEntrar.ButtonText = "LOGIN";
            this.btnEntrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEntrar.DisabledColor = System.Drawing.Color.Gray;
            this.btnEntrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEntrar.ForeColor = System.Drawing.Color.White;
            this.btnEntrar.Iconcolor = System.Drawing.Color.Transparent;
            this.btnEntrar.Iconimage = null;
            this.btnEntrar.Iconimage_right = null;
            this.btnEntrar.Iconimage_right_Selected = null;
            this.btnEntrar.Iconimage_Selected = null;
            this.btnEntrar.IconMarginLeft = 0;
            this.btnEntrar.IconMarginRight = 0;
            this.btnEntrar.IconRightVisible = true;
            this.btnEntrar.IconRightZoom = 0D;
            this.btnEntrar.IconVisible = true;
            this.btnEntrar.IconZoom = 90D;
            this.btnEntrar.IsTab = false;
            this.btnEntrar.Location = new System.Drawing.Point(27, 275);
            this.btnEntrar.Name = "btnEntrar";
            this.btnEntrar.Normalcolor = System.Drawing.Color.DeepSkyBlue;
            this.btnEntrar.OnHovercolor = System.Drawing.Color.DodgerBlue;
            this.btnEntrar.OnHoverTextColor = System.Drawing.Color.White;
            this.btnEntrar.selected = false;
            this.btnEntrar.Size = new System.Drawing.Size(123, 32);
            this.btnEntrar.TabIndex = 21;
            this.btnEntrar.Text = "LOGIN";
            this.btnEntrar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnEntrar.Textcolor = System.Drawing.Color.White;
            this.btnEntrar.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEntrar.Click += new System.EventHandler(this.btnEntrar_Click);
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.label4.Location = new System.Drawing.Point(117, 125);
            this.label4.Margin = new System.Windows.Forms.Padding(0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(19, 21);
            this.label4.TabIndex = 38;
            this.label4.Text = "O";
            this.label4.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(165)))), ((int)(((byte)(187)))));
            this.label6.Location = new System.Drawing.Point(125, 125);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(96, 22);
            this.label6.TabIndex = 41;
            this.label6.Text = "BERON";
            this.label6.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // pbClose
            // 
            this.pbClose.Image = global::PHARMSTORE2.Properties.Resources.icons8_delete_50px_1;
            this.pbClose.Location = new System.Drawing.Point(270, 14);
            this.pbClose.Name = "pbClose";
            this.pbClose.Size = new System.Drawing.Size(24, 22);
            this.pbClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbClose.TabIndex = 43;
            this.pbClose.TabStop = false;
            this.pbClose.Visible = false;
            this.pbClose.Click += new System.EventHandler(this.pbClose_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pictureBox2.Image = global::PHARMSTORE2.Properties.Resources.password;
            this.pictureBox2.Location = new System.Drawing.Point(33, 234);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(19, 18);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 26;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pictureBox1.Image = global::PHARMSTORE2.Properties.Resources.icons8_User_50px;
            this.pictureBox1.Location = new System.Drawing.Point(33, 197);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(19, 18);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 25;
            this.pictureBox1.TabStop = false;
            // 
            // pbFoto
            // 
            this.pbFoto.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pbFoto.Image = global::PHARMSTORE2.Properties.Resources.Hide;
            this.pbFoto.Location = new System.Drawing.Point(263, 235);
            this.pbFoto.Name = "pbFoto";
            this.pbFoto.Size = new System.Drawing.Size(19, 18);
            this.pbFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbFoto.TabIndex = 24;
            this.pbFoto.TabStop = false;
            this.pbFoto.Visible = false;
            this.pbFoto.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pbFoto_MouseDown);
            this.pbFoto.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pbFoto_MouseUp);
            // 
            // prb
            // 
            this.prb.Tick += new System.EventHandler(this.prb_Tick);
            // 
            // pnErro
            // 
            this.pnErro.BackColor = System.Drawing.Color.Transparent;
            this.pnErro.Controls.Add(this.lblErro);
            this.pnErro.Location = new System.Drawing.Point(27, 157);
            this.pnErro.Name = "pnErro";
            this.pnErro.Padding = new System.Windows.Forms.Padding(5);
            this.pnErro.Size = new System.Drawing.Size(261, 31);
            this.pnErro.TabIndex = 47;
            this.pnErro.Text = "iTalk_Panel1";
            this.pnErro.Visible = false;
            // 
            // lblErro
            // 
            this.lblErro.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblErro.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblErro.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblErro.Location = new System.Drawing.Point(5, 5);
            this.lblErro.Name = "lblErro";
            this.lblErro.Size = new System.Drawing.Size(251, 21);
            this.lblErro.TabIndex = 0;
            this.lblErro.Text = "Nome de usuário ou senha inválido.";
            this.lblErro.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // progress
            // 
            this.progress.Location = new System.Drawing.Point(127, 42);
            this.progress.MinimumSize = new System.Drawing.Size(60, 60);
            this.progress.Name = "progress";
            this.progress.P_AnimationColor = System.Drawing.Color.DimGray;
            this.progress.P_AnimationSpeed = 110;
            this.progress.P_BaseColor = System.Drawing.Color.DarkGray;
            this.progress.Size = new System.Drawing.Size(80, 80);
            this.progress.TabIndex = 46;
            this.progress.Text = "iTalk_ProgressIndicator1";
            this.progress.UseWaitCursor = true;
            this.progress.Visible = false;
            // 
            // lblSenha
            // 
            this.lblSenha.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(101)))), ((int)(((byte)(202)))));
            this.lblSenha.AutoSize = true;
            this.lblSenha.BackColor = System.Drawing.Color.Transparent;
            this.lblSenha.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSenha.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
            this.lblSenha.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(153)))), ((int)(((byte)(225)))));
            this.lblSenha.Location = new System.Drawing.Point(23, 334);
            this.lblSenha.Name = "lblSenha";
            this.lblSenha.Size = new System.Drawing.Size(147, 19);
            this.lblSenha.TabIndex = 42;
            this.lblSenha.TabStop = true;
            this.lblSenha.Text = "Esqueci a minha senha";
            this.lblSenha.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(101)))), ((int)(((byte)(202)))));
            this.lblSenha.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblSenha_LinkClicked);
            // 
            // lb
            // 
            this.lb.AutoSize = true;
            this.lb.Font = new System.Drawing.Font("Microsoft Sans Serif", 5.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb.Location = new System.Drawing.Point(15, 26);
            this.lb.Name = "lb";
            this.lb.Size = new System.Drawing.Size(6, 7);
            this.lb.TabIndex = 48;
            this.lb.Text = ".";
            this.lb.Click += new System.EventHandler(this.lb_Click);
            // 
            // Login1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(95)))));
            this.ClientSize = new System.Drawing.Size(315, 397);
            this.Controls.Add(this.pnErro);
            this.Controls.Add(this.progress);
            this.Controls.Add(this.pbClose);
            this.Controls.Add(this.lblSenha);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnFechar);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.pbFoto);
            this.Controls.Add(this.txtSenha);
            this.Controls.Add(this.txtUsuario);
            this.Controls.Add(this.btnEntrar);
            this.Controls.Add(this.footer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Login1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login1";
            this.Load += new System.EventHandler(this.Login1_Load);
            this.footer.ResumeLayout(false);
            this.footer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbFoto)).EndInit();
            this.pnErro.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel footer;
        private Bunifu.Framework.UI.BunifuFlatButton btnFechar;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pbFoto;
        private Bunifu.Framework.UI.BunifuMetroTextbox txtSenha;
        private Bunifu.Framework.UI.BunifuMetroTextbox txtUsuario;
        private Bunifu.Framework.UI.BunifuFlatButton btnEntrar;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private iTalk.iTalk_LinkLabel lblSenha;
        private System.Windows.Forms.PictureBox pbClose;
        private iTalk.iTalk_Panel pnErro;
        private System.Windows.Forms.Label lblErro;
        private iTalk.iTalk_ProgressIndicator progress;
        private System.Windows.Forms.Timer prb;
        private System.Windows.Forms.Label lb;
    }
}