namespace PHARMSTORE2
{
    partial class Usuarios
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Usuarios));
            this.iTalk_TabControl1 = new iTalk.iTalk_TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.pnUser = new System.Windows.Forms.Panel();
            this.cbUserType = new iTalk.iTalk_ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pbFotoConf = new System.Windows.Forms.PictureBox();
            this.pbFoto = new System.Windows.Forms.PictureBox();
            this.lblSenha = new System.Windows.Forms.Label();
            this.btnCancelar = new Bunifu.Framework.UI.BunifuFlatButton();
            this.btnSalvar = new Bunifu.Framework.UI.BunifuFlatButton();
            this.txtConfirm = new Bunifu.Framework.UI.BunifuMetroTextbox();
            this.txtSenhaUsuarios = new Bunifu.Framework.UI.BunifuMetroTextbox();
            this.txtNomeUsuario = new Bunifu.Framework.UI.BunifuMetroTextbox();
            this.cbFuncionarios = new iTalk.iTalk_ComboBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbTypeUserB = new iTalk.iTalk_ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.pbFoto2B = new System.Windows.Forms.PictureBox();
            this.pbFotoB = new System.Windows.Forms.PictureBox();
            this.lblSenhaB = new System.Windows.Forms.Label();
            this.btCancelarB = new Bunifu.Framework.UI.BunifuFlatButton();
            this.btnSalvarB = new Bunifu.Framework.UI.BunifuFlatButton();
            this.txtconfSB = new Bunifu.Framework.UI.BunifuMetroTextbox();
            this.txtSenhaB = new Bunifu.Framework.UI.BunifuMetroTextbox();
            this.txtNomB = new Bunifu.Framework.UI.BunifuMetroTextbox();
            this.cbFuncionariosB = new iTalk.iTalk_ComboBox();
            this.iTalk_TabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.pnUser.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbFotoConf)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbFoto)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbFoto2B)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbFotoB)).BeginInit();
            this.SuspendLayout();
            // 
            // iTalk_TabControl1
            // 
            this.iTalk_TabControl1.Alignment = System.Windows.Forms.TabAlignment.Left;
            this.iTalk_TabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.iTalk_TabControl1.Controls.Add(this.tabPage1);
            this.iTalk_TabControl1.Controls.Add(this.tabPage2);
            this.iTalk_TabControl1.ItemSize = new System.Drawing.Size(64, 135);
            this.iTalk_TabControl1.Location = new System.Drawing.Point(1, 66);
            this.iTalk_TabControl1.Multiline = true;
            this.iTalk_TabControl1.Name = "iTalk_TabControl1";
            this.iTalk_TabControl1.SelectedIndex = 0;
            this.iTalk_TabControl1.Size = new System.Drawing.Size(686, 326);
            this.iTalk_TabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.iTalk_TabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.tabPage1.Controls.Add(this.pnUser);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.pbFotoConf);
            this.tabPage1.Controls.Add(this.pbFoto);
            this.tabPage1.Controls.Add(this.lblSenha);
            this.tabPage1.Controls.Add(this.btnCancelar);
            this.tabPage1.Controls.Add(this.btnSalvar);
            this.tabPage1.Controls.Add(this.txtConfirm);
            this.tabPage1.Controls.Add(this.txtSenhaUsuarios);
            this.tabPage1.Controls.Add(this.txtNomeUsuario);
            this.tabPage1.Controls.Add(this.cbFuncionarios);
            this.tabPage1.Location = new System.Drawing.Point(139, 4);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(543, 318);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Cadastrar Usuário";
            this.tabPage1.Click += new System.EventHandler(this.tabPage1_Click);
            // 
            // pnUser
            // 
            this.pnUser.Controls.Add(this.cbUserType);
            this.pnUser.Controls.Add(this.label2);
            this.pnUser.Location = new System.Drawing.Point(23, 218);
            this.pnUser.Name = "pnUser";
            this.pnUser.Size = new System.Drawing.Size(192, 58);
            this.pnUser.TabIndex = 30;
            // 
            // cbUserType
            // 
            this.cbUserType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.cbUserType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbUserType.DropDownHeight = 100;
            this.cbUserType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbUserType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbUserType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(142)))), ((int)(((byte)(142)))));
            this.cbUserType.FormattingEnabled = true;
            this.cbUserType.HoverSelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(241)))), ((int)(((byte)(241)))));
            this.cbUserType.IntegralHeight = false;
            this.cbUserType.ItemHeight = 20;
            this.cbUserType.Items.AddRange(new object[] {
            "Administrador",
            "Supervisor",
            "Balconista"});
            this.cbUserType.Location = new System.Drawing.Point(7, 22);
            this.cbUserType.Name = "cbUserType";
            this.cbUserType.Size = new System.Drawing.Size(169, 26);
            this.cbUserType.StartIndex = 0;
            this.cbUserType.TabIndex = 28;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 6);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 13);
            this.label2.TabIndex = 29;
            this.label2.Text = "Tipo de usuário";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(26, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 13);
            this.label1.TabIndex = 27;
            this.label1.Text = "Funcionário";
            // 
            // pbFotoConf
            // 
            this.pbFotoConf.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pbFotoConf.Image = global::PHARMSTORE2.Properties.Resources.Hide;
            this.pbFotoConf.Location = new System.Drawing.Point(273, 168);
            this.pbFotoConf.Name = "pbFotoConf";
            this.pbFotoConf.Size = new System.Drawing.Size(27, 25);
            this.pbFotoConf.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbFotoConf.TabIndex = 26;
            this.pbFotoConf.TabStop = false;
            this.pbFotoConf.Visible = false;
            // 
            // pbFoto
            // 
            this.pbFoto.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pbFoto.Image = global::PHARMSTORE2.Properties.Resources.Hide;
            this.pbFoto.Location = new System.Drawing.Point(273, 126);
            this.pbFoto.Name = "pbFoto";
            this.pbFoto.Size = new System.Drawing.Size(27, 25);
            this.pbFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbFoto.TabIndex = 25;
            this.pbFoto.TabStop = false;
            this.pbFoto.Visible = false;
            // 
            // lblSenha
            // 
            this.lblSenha.AutoSize = true;
            this.lblSenha.ForeColor = System.Drawing.Color.DarkRed;
            this.lblSenha.Location = new System.Drawing.Point(26, 199);
            this.lblSenha.Name = "lblSenha";
            this.lblSenha.Size = new System.Drawing.Size(113, 13);
            this.lblSenha.TabIndex = 7;
            this.lblSenha.Text = "A senha não combina.";
            this.lblSenha.Visible = false;
            // 
            // btnCancelar
            // 
            this.btnCancelar.Activecolor = System.Drawing.Color.Maroon;
            this.btnCancelar.BackColor = System.Drawing.Color.Firebrick;
            this.btnCancelar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCancelar.BorderRadius = 0;
            this.btnCancelar.ButtonText = "Cancelar";
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.DisabledColor = System.Drawing.Color.Gray;
            this.btnCancelar.Iconcolor = System.Drawing.Color.Transparent;
            this.btnCancelar.Iconimage = global::PHARMSTORE2.Properties.Resources.icons8_cancel_64px;
            this.btnCancelar.Iconimage_right = null;
            this.btnCancelar.Iconimage_right_Selected = null;
            this.btnCancelar.Iconimage_Selected = null;
            this.btnCancelar.IconMarginLeft = 0;
            this.btnCancelar.IconMarginRight = 0;
            this.btnCancelar.IconRightVisible = false;
            this.btnCancelar.IconRightZoom = 0D;
            this.btnCancelar.IconVisible = false;
            this.btnCancelar.IconZoom = 55D;
            this.btnCancelar.IsTab = false;
            this.btnCancelar.Location = new System.Drawing.Point(419, 275);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Normalcolor = System.Drawing.Color.Firebrick;
            this.btnCancelar.OnHovercolor = System.Drawing.Color.Brown;
            this.btnCancelar.OnHoverTextColor = System.Drawing.Color.White;
            this.btnCancelar.selected = false;
            this.btnCancelar.Size = new System.Drawing.Size(107, 35);
            this.btnCancelar.TabIndex = 6;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancelar.Textcolor = System.Drawing.Color.White;
            this.btnCancelar.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnSalvar
            // 
            this.btnSalvar.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(149)))), ((int)(((byte)(97)))));
            this.btnSalvar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnSalvar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSalvar.BorderRadius = 0;
            this.btnSalvar.ButtonText = "Salvar";
            this.btnSalvar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSalvar.DisabledColor = System.Drawing.Color.Gray;
            this.btnSalvar.Iconcolor = System.Drawing.Color.Transparent;
            this.btnSalvar.Iconimage = ((System.Drawing.Image)(resources.GetObject("btnSalvar.Iconimage")));
            this.btnSalvar.Iconimage_right = null;
            this.btnSalvar.Iconimage_right_Selected = null;
            this.btnSalvar.Iconimage_Selected = null;
            this.btnSalvar.IconMarginLeft = 0;
            this.btnSalvar.IconMarginRight = 0;
            this.btnSalvar.IconRightVisible = false;
            this.btnSalvar.IconRightZoom = 0D;
            this.btnSalvar.IconVisible = false;
            this.btnSalvar.IconZoom = 90D;
            this.btnSalvar.IsTab = false;
            this.btnSalvar.Location = new System.Drawing.Point(320, 275);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnSalvar.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(129)))), ((int)(((byte)(77)))));
            this.btnSalvar.OnHoverTextColor = System.Drawing.Color.White;
            this.btnSalvar.selected = false;
            this.btnSalvar.Size = new System.Drawing.Size(93, 35);
            this.btnSalvar.TabIndex = 5;
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSalvar.Textcolor = System.Drawing.Color.White;
            this.btnSalvar.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            // 
            // txtConfirm
            // 
            this.txtConfirm.BorderColorFocused = System.Drawing.Color.LightSkyBlue;
            this.txtConfirm.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtConfirm.BorderColorMouseHover = System.Drawing.Color.DeepSkyBlue;
            this.txtConfirm.BorderThickness = 1;
            this.txtConfirm.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtConfirm.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtConfirm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtConfirm.isPassword = false;
            this.txtConfirm.Location = new System.Drawing.Point(23, 163);
            this.txtConfirm.Margin = new System.Windows.Forms.Padding(4);
            this.txtConfirm.Name = "txtConfirm";
            this.txtConfirm.Padding = new System.Windows.Forms.Padding(0, 0, 37, 0);
            this.txtConfirm.Size = new System.Drawing.Size(281, 34);
            this.txtConfirm.TabIndex = 4;
            this.txtConfirm.Text = "Confirmar senha";
            this.txtConfirm.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtConfirm.OnValueChanged += new System.EventHandler(this.txtConfirm_OnValueChanged);
            this.txtConfirm.Enter += new System.EventHandler(this.txtConfirm_Enter);
            this.txtConfirm.Leave += new System.EventHandler(this.txtConfirm_Leave);
            // 
            // txtSenhaUsuarios
            // 
            this.txtSenhaUsuarios.BorderColorFocused = System.Drawing.Color.LightSkyBlue;
            this.txtSenhaUsuarios.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtSenhaUsuarios.BorderColorMouseHover = System.Drawing.Color.DeepSkyBlue;
            this.txtSenhaUsuarios.BorderThickness = 1;
            this.txtSenhaUsuarios.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSenhaUsuarios.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtSenhaUsuarios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtSenhaUsuarios.isPassword = false;
            this.txtSenhaUsuarios.Location = new System.Drawing.Point(23, 121);
            this.txtSenhaUsuarios.Margin = new System.Windows.Forms.Padding(4);
            this.txtSenhaUsuarios.Name = "txtSenhaUsuarios";
            this.txtSenhaUsuarios.Padding = new System.Windows.Forms.Padding(0, 0, 37, 0);
            this.txtSenhaUsuarios.Size = new System.Drawing.Size(281, 34);
            this.txtSenhaUsuarios.TabIndex = 3;
            this.txtSenhaUsuarios.Text = "Senha de usuário";
            this.txtSenhaUsuarios.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtSenhaUsuarios.OnValueChanged += new System.EventHandler(this.txtSenhaUsuarios_OnValueChanged);
            this.txtSenhaUsuarios.Enter += new System.EventHandler(this.txtSenhaUsuarios_Enter);
            this.txtSenhaUsuarios.Leave += new System.EventHandler(this.txtSenhaUsuarios_Leave);
            // 
            // txtNomeUsuario
            // 
            this.txtNomeUsuario.BorderColorFocused = System.Drawing.Color.LightSkyBlue;
            this.txtNomeUsuario.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtNomeUsuario.BorderColorMouseHover = System.Drawing.Color.DeepSkyBlue;
            this.txtNomeUsuario.BorderThickness = 1;
            this.txtNomeUsuario.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNomeUsuario.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtNomeUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtNomeUsuario.isPassword = false;
            this.txtNomeUsuario.Location = new System.Drawing.Point(23, 79);
            this.txtNomeUsuario.Margin = new System.Windows.Forms.Padding(4);
            this.txtNomeUsuario.Name = "txtNomeUsuario";
            this.txtNomeUsuario.Size = new System.Drawing.Size(281, 34);
            this.txtNomeUsuario.TabIndex = 2;
            this.txtNomeUsuario.Text = "Nome de usuário";
            this.txtNomeUsuario.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtNomeUsuario.Enter += new System.EventHandler(this.txtNomeUsuario_Enter);
            this.txtNomeUsuario.Leave += new System.EventHandler(this.txtNomeUsuario_Leave);
            // 
            // cbFuncionarios
            // 
            this.cbFuncionarios.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.cbFuncionarios.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbFuncionarios.DropDownHeight = 100;
            this.cbFuncionarios.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFuncionarios.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbFuncionarios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(142)))), ((int)(((byte)(142)))));
            this.cbFuncionarios.FormattingEnabled = true;
            this.cbFuncionarios.HoverSelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(241)))), ((int)(((byte)(241)))));
            this.cbFuncionarios.IntegralHeight = false;
            this.cbFuncionarios.ItemHeight = 20;
            this.cbFuncionarios.Location = new System.Drawing.Point(23, 35);
            this.cbFuncionarios.Name = "cbFuncionarios";
            this.cbFuncionarios.Size = new System.Drawing.Size(281, 26);
            this.cbFuncionarios.StartIndex = 0;
            this.cbFuncionarios.TabIndex = 1;
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.tabPage2.Controls.Add(this.panel1);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.pbFoto2B);
            this.tabPage2.Controls.Add(this.pbFotoB);
            this.tabPage2.Controls.Add(this.lblSenhaB);
            this.tabPage2.Controls.Add(this.btCancelarB);
            this.tabPage2.Controls.Add(this.btnSalvarB);
            this.tabPage2.Controls.Add(this.txtconfSB);
            this.tabPage2.Controls.Add(this.txtSenhaB);
            this.tabPage2.Controls.Add(this.txtNomB);
            this.tabPage2.Controls.Add(this.cbFuncionariosB);
            this.tabPage2.Location = new System.Drawing.Point(139, 4);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(543, 318);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Dados da Conta";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cbTypeUserB);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(20, 213);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(192, 58);
            this.panel1.TabIndex = 41;
            // 
            // cbTypeUserB
            // 
            this.cbTypeUserB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.cbTypeUserB.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbTypeUserB.DropDownHeight = 100;
            this.cbTypeUserB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTypeUserB.Enabled = false;
            this.cbTypeUserB.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbTypeUserB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(142)))), ((int)(((byte)(142)))));
            this.cbTypeUserB.FormattingEnabled = true;
            this.cbTypeUserB.HoverSelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(241)))), ((int)(((byte)(241)))));
            this.cbTypeUserB.IntegralHeight = false;
            this.cbTypeUserB.ItemHeight = 20;
            this.cbTypeUserB.Items.AddRange(new object[] {
            "Administrador",
            "Supervisor",
            "Balconista"});
            this.cbTypeUserB.Location = new System.Drawing.Point(7, 22);
            this.cbTypeUserB.Name = "cbTypeUserB";
            this.cbTypeUserB.Size = new System.Drawing.Size(169, 26);
            this.cbTypeUserB.StartIndex = 0;
            this.cbTypeUserB.TabIndex = 28;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 6);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 13);
            this.label3.TabIndex = 29;
            this.label3.Text = "Tipo de usuário";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(23, 14);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 13);
            this.label4.TabIndex = 40;
            this.label4.Text = "Funcionário";
            // 
            // pbFoto2B
            // 
            this.pbFoto2B.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pbFoto2B.Image = global::PHARMSTORE2.Properties.Resources.Hide;
            this.pbFoto2B.Location = new System.Drawing.Point(270, 161);
            this.pbFoto2B.Name = "pbFoto2B";
            this.pbFoto2B.Size = new System.Drawing.Size(27, 25);
            this.pbFoto2B.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbFoto2B.TabIndex = 39;
            this.pbFoto2B.TabStop = false;
            this.pbFoto2B.Visible = false;
            this.pbFoto2B.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pbFoto2B_MouseDown);
            this.pbFoto2B.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pbFoto2B_MouseUp);
            // 
            // pbFotoB
            // 
            this.pbFotoB.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pbFotoB.Image = global::PHARMSTORE2.Properties.Resources.Hide;
            this.pbFotoB.Location = new System.Drawing.Point(270, 119);
            this.pbFotoB.Name = "pbFotoB";
            this.pbFotoB.Size = new System.Drawing.Size(27, 25);
            this.pbFotoB.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbFotoB.TabIndex = 38;
            this.pbFotoB.TabStop = false;
            this.pbFotoB.Visible = false;
            this.pbFotoB.Click += new System.EventHandler(this.pbFotoB_Click);
            this.pbFotoB.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pbFotoB_MouseDown);
            this.pbFotoB.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pbFotoB_MouseUp);
            // 
            // lblSenhaB
            // 
            this.lblSenhaB.AutoSize = true;
            this.lblSenhaB.ForeColor = System.Drawing.Color.DarkRed;
            this.lblSenhaB.Location = new System.Drawing.Point(23, 194);
            this.lblSenhaB.Name = "lblSenhaB";
            this.lblSenhaB.Size = new System.Drawing.Size(113, 13);
            this.lblSenhaB.TabIndex = 37;
            this.lblSenhaB.Text = "A senha não combina.";
            this.lblSenhaB.Visible = false;
            // 
            // btCancelarB
            // 
            this.btCancelarB.Activecolor = System.Drawing.Color.Maroon;
            this.btCancelarB.BackColor = System.Drawing.Color.Firebrick;
            this.btCancelarB.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btCancelarB.BorderRadius = 0;
            this.btCancelarB.ButtonText = "Cancelar";
            this.btCancelarB.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btCancelarB.DisabledColor = System.Drawing.Color.Gray;
            this.btCancelarB.Iconcolor = System.Drawing.Color.Transparent;
            this.btCancelarB.Iconimage = global::PHARMSTORE2.Properties.Resources.icons8_cancel_64px;
            this.btCancelarB.Iconimage_right = null;
            this.btCancelarB.Iconimage_right_Selected = null;
            this.btCancelarB.Iconimage_Selected = null;
            this.btCancelarB.IconMarginLeft = 0;
            this.btCancelarB.IconMarginRight = 0;
            this.btCancelarB.IconRightVisible = false;
            this.btCancelarB.IconRightZoom = 0D;
            this.btCancelarB.IconVisible = false;
            this.btCancelarB.IconZoom = 55D;
            this.btCancelarB.IsTab = false;
            this.btCancelarB.Location = new System.Drawing.Point(416, 270);
            this.btCancelarB.Name = "btCancelarB";
            this.btCancelarB.Normalcolor = System.Drawing.Color.Firebrick;
            this.btCancelarB.OnHovercolor = System.Drawing.Color.Brown;
            this.btCancelarB.OnHoverTextColor = System.Drawing.Color.White;
            this.btCancelarB.selected = false;
            this.btCancelarB.Size = new System.Drawing.Size(107, 35);
            this.btCancelarB.TabIndex = 36;
            this.btCancelarB.Text = "Cancelar";
            this.btCancelarB.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btCancelarB.Textcolor = System.Drawing.Color.White;
            this.btCancelarB.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btCancelarB.Click += new System.EventHandler(this.btCancelarB_Click);
            // 
            // btnSalvarB
            // 
            this.btnSalvarB.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(149)))), ((int)(((byte)(97)))));
            this.btnSalvarB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnSalvarB.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSalvarB.BorderRadius = 0;
            this.btnSalvarB.ButtonText = "Salvar";
            this.btnSalvarB.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSalvarB.DisabledColor = System.Drawing.Color.Gray;
            this.btnSalvarB.Iconcolor = System.Drawing.Color.Transparent;
            this.btnSalvarB.Iconimage = ((System.Drawing.Image)(resources.GetObject("btnSalvarB.Iconimage")));
            this.btnSalvarB.Iconimage_right = null;
            this.btnSalvarB.Iconimage_right_Selected = null;
            this.btnSalvarB.Iconimage_Selected = null;
            this.btnSalvarB.IconMarginLeft = 0;
            this.btnSalvarB.IconMarginRight = 0;
            this.btnSalvarB.IconRightVisible = false;
            this.btnSalvarB.IconRightZoom = 0D;
            this.btnSalvarB.IconVisible = false;
            this.btnSalvarB.IconZoom = 90D;
            this.btnSalvarB.IsTab = false;
            this.btnSalvarB.Location = new System.Drawing.Point(317, 270);
            this.btnSalvarB.Name = "btnSalvarB";
            this.btnSalvarB.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnSalvarB.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(129)))), ((int)(((byte)(77)))));
            this.btnSalvarB.OnHoverTextColor = System.Drawing.Color.White;
            this.btnSalvarB.selected = false;
            this.btnSalvarB.Size = new System.Drawing.Size(93, 35);
            this.btnSalvarB.TabIndex = 35;
            this.btnSalvarB.Text = "Salvar";
            this.btnSalvarB.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSalvarB.Textcolor = System.Drawing.Color.White;
            this.btnSalvarB.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalvarB.Click += new System.EventHandler(this.btnSalvarB_Click);
            // 
            // txtconfSB
            // 
            this.txtconfSB.BorderColorFocused = System.Drawing.Color.LightSkyBlue;
            this.txtconfSB.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtconfSB.BorderColorMouseHover = System.Drawing.Color.DeepSkyBlue;
            this.txtconfSB.BorderThickness = 1;
            this.txtconfSB.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtconfSB.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtconfSB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtconfSB.isPassword = false;
            this.txtconfSB.Location = new System.Drawing.Point(20, 158);
            this.txtconfSB.Margin = new System.Windows.Forms.Padding(4);
            this.txtconfSB.Name = "txtconfSB";
            this.txtconfSB.Padding = new System.Windows.Forms.Padding(0, 0, 37, 0);
            this.txtconfSB.Size = new System.Drawing.Size(281, 30);
            this.txtconfSB.TabIndex = 34;
            this.txtconfSB.Text = "Confirmar senha";
            this.txtconfSB.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtconfSB.OnValueChanged += new System.EventHandler(this.txtconfSB_OnValueChanged);
            this.txtconfSB.Enter += new System.EventHandler(this.txtconfSB_Enter);
            this.txtconfSB.Leave += new System.EventHandler(this.txtconfSB_Leave);
            // 
            // txtSenhaB
            // 
            this.txtSenhaB.BorderColorFocused = System.Drawing.Color.LightSkyBlue;
            this.txtSenhaB.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtSenhaB.BorderColorMouseHover = System.Drawing.Color.DeepSkyBlue;
            this.txtSenhaB.BorderThickness = 1;
            this.txtSenhaB.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSenhaB.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtSenhaB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtSenhaB.isPassword = false;
            this.txtSenhaB.Location = new System.Drawing.Point(20, 116);
            this.txtSenhaB.Margin = new System.Windows.Forms.Padding(4);
            this.txtSenhaB.Name = "txtSenhaB";
            this.txtSenhaB.Padding = new System.Windows.Forms.Padding(0, 0, 37, 0);
            this.txtSenhaB.Size = new System.Drawing.Size(281, 30);
            this.txtSenhaB.TabIndex = 33;
            this.txtSenhaB.Text = "Senha de usuário";
            this.txtSenhaB.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtSenhaB.OnValueChanged += new System.EventHandler(this.txtSenhaB_OnValueChanged);
            this.txtSenhaB.Enter += new System.EventHandler(this.txtSenhaB_Enter);
            this.txtSenhaB.Leave += new System.EventHandler(this.txtSenhaB_Leave);
            // 
            // txtNomB
            // 
            this.txtNomB.BorderColorFocused = System.Drawing.Color.LightSkyBlue;
            this.txtNomB.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtNomB.BorderColorMouseHover = System.Drawing.Color.DeepSkyBlue;
            this.txtNomB.BorderThickness = 1;
            this.txtNomB.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNomB.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtNomB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtNomB.isPassword = false;
            this.txtNomB.Location = new System.Drawing.Point(20, 74);
            this.txtNomB.Margin = new System.Windows.Forms.Padding(4);
            this.txtNomB.Name = "txtNomB";
            this.txtNomB.Size = new System.Drawing.Size(281, 30);
            this.txtNomB.TabIndex = 32;
            this.txtNomB.Text = "Nome de usuário";
            this.txtNomB.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // cbFuncionariosB
            // 
            this.cbFuncionariosB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.cbFuncionariosB.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbFuncionariosB.DropDownHeight = 100;
            this.cbFuncionariosB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFuncionariosB.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbFuncionariosB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(142)))), ((int)(((byte)(142)))));
            this.cbFuncionariosB.FormattingEnabled = true;
            this.cbFuncionariosB.HoverSelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(241)))), ((int)(((byte)(241)))));
            this.cbFuncionariosB.IntegralHeight = false;
            this.cbFuncionariosB.ItemHeight = 20;
            this.cbFuncionariosB.Location = new System.Drawing.Point(20, 30);
            this.cbFuncionariosB.Name = "cbFuncionariosB";
            this.cbFuncionariosB.Size = new System.Drawing.Size(281, 26);
            this.cbFuncionariosB.StartIndex = 0;
            this.cbFuncionariosB.TabIndex = 31;
            this.cbFuncionariosB.SelectionChangeCommitted += new System.EventHandler(this.cbFuncionarioB_SelectionChangeCommitted);
            this.cbFuncionariosB.TextChanged += new System.EventHandler(this.cbFuncionariosB_TextChanged);
            // 
            // Usuarios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(690, 396);
            this.Controls.Add(this.iTalk_TabControl1);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(690, 396);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(690, 396);
            this.Name = "Usuarios";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Usuarios";
            this.Load += new System.EventHandler(this.Usuarios_Load);
            this.iTalk_TabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.pnUser.ResumeLayout(false);
            this.pnUser.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbFotoConf)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbFoto)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbFoto2B)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbFotoB)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private iTalk.iTalk_TabControl iTalk_TabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private Bunifu.Framework.UI.BunifuFlatButton btnCancelar;
        private Bunifu.Framework.UI.BunifuFlatButton btnSalvar;
        private Bunifu.Framework.UI.BunifuMetroTextbox txtConfirm;
        private Bunifu.Framework.UI.BunifuMetroTextbox txtSenhaUsuarios;
        private Bunifu.Framework.UI.BunifuMetroTextbox txtNomeUsuario;
        private iTalk.iTalk_ComboBox cbFuncionarios;
        private System.Windows.Forms.Label lblSenha;
        private System.Windows.Forms.PictureBox pbFoto;
        private System.Windows.Forms.PictureBox pbFotoConf;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private iTalk.iTalk_ComboBox cbUserType;
        private System.Windows.Forms.Panel pnUser;
        private System.Windows.Forms.Panel panel1;
        private iTalk.iTalk_ComboBox cbTypeUserB;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.PictureBox pbFoto2B;
        private System.Windows.Forms.PictureBox pbFotoB;
        private System.Windows.Forms.Label lblSenhaB;
        private Bunifu.Framework.UI.BunifuFlatButton btCancelarB;
        private Bunifu.Framework.UI.BunifuFlatButton btnSalvarB;
        private Bunifu.Framework.UI.BunifuMetroTextbox txtconfSB;
        private Bunifu.Framework.UI.BunifuMetroTextbox txtSenhaB;
        private Bunifu.Framework.UI.BunifuMetroTextbox txtNomB;
        private iTalk.iTalk_ComboBox cbFuncionariosB;
    }
}