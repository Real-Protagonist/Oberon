using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using PharmStore;
using System.Security.Cryptography;
using System.Threading;
using PHARMSTORE2;

namespace IMPAL
{
    public partial class Login1 : Form
    {
        Connect cn = new Connect();
        SqlCommand cmm;
        SqlDataReader dr;
        
        private String nome_user = "Nome de usuário";
        private String senha_user = "Senha de usuário", pswd;
        private bool isc;
        private int pb;
        public static String idf, ns;
        public static int nv, nd;
        private int t;
        public Login1(int tp)
        {
            t = tp;
            Thread th = new Thread(iniciarSplash);
            if (tp != 1)
            {
                th.Start();
                Thread.Sleep(20000);
            }
            InitializeComponent();
            if (tp != 1)
                th.Abort();
            this.txtUsuario.Text = nome_user;
            this.txtSenha.Text = senha_user;
        }

        private void iniciarSplash()
        {
            if (t != 1)
                Application.Run(new SplashScreen());
        }

        private string getSHA(string text)
        {
            SHA1CryptoServiceProvider sha = new SHA1CryptoServiceProvider();
            sha.ComputeHash(ASCIIEncoding.ASCII.GetBytes(text));
            byte[] bt = sha.Hash;
            StringBuilder strb = new StringBuilder();
            foreach (byte btb in bt)
                strb.Append(btb.ToString("X2"));
            return strb.ToString();
        }

        private void pbClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void closeAll()
        {
            this.txtSenha.Enabled = false;
            this.txtUsuario.Enabled = false;
            this.btnEntrar.Enabled = false;
        }

        private void openAll()
        {
            this.txtSenha.Enabled = true;
            this.txtUsuario.Enabled = true;
            this.btnEntrar.Enabled = true;
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            if (this.txtUsuario.Text == nome_user || this.txtSenha.Text == senha_user || String.IsNullOrEmpty(this.txtSenha.Text))
            {
                pnErro.Visible = true;
                this.lblErro.Text = "Digite um nome de usuário e senha.";
            }
            else
            {
                this.pswd = this.getSHA(this.txtSenha.Text);
                this.progress.Visible = true;
                this.closeAll();
                pnErro.Visible = false;
                isc = true;
                pb = 0;
                this.prb.Start();
            }
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtUsuario_Enter(object sender, EventArgs e)
        {
            if (this.txtUsuario.Text == this.nome_user)
                this.txtUsuario.Text = "";
        }

        private void txtSenha_Enter(object sender, EventArgs e)
        {
            if (this.txtSenha.Text == this.senha_user)
                this.txtSenha.Text = "";
        }

        private void txtSenha_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.Handled = (e.KeyChar == (char)Keys.Enter))
                this.btnEntrar_Click(sender, e);
        }

        private void txtUsuario_Leave(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(this.txtUsuario.Text))
                this.txtUsuario.Text = "Nome de usuário";
        }

        private void txtSenha_Leave(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(this.txtSenha.Text))
            {
                this.txtSenha.Text = "Senha de usuário";
                this.txtSenha.isPassword = false;
                this.pbFoto.Visible = false;
            }
        }

        private void Login1_Load(object sender, EventArgs e)
        {
            this.txtSenha.isPassword = false;
            this.pbFoto.Visible = false;
        }

        private void txtSenha_OnValueChanged(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(this.txtSenha.Text))
            {
                this.pbFoto.Visible = false;
                this.txtSenha.isPassword = false;
            }
            else
            {
                this.pbFoto.Visible = true;
                this.txtSenha.isPassword = true;
            }
        }

        private void lblSenha_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            PSW_ASSIST ps = new PSW_ASSIST();
            ps.ShowDialog();
        }

        private void lb_Click(object sender, EventArgs e)
        {
        }

        private void pbFoto_MouseDown(object sender, MouseEventArgs e)
        {
            this.pbFoto.Image = PHARMSTORE2.Properties.Resources.Show;
            this.txtSenha.isPassword = false;
        }

        private void pbFoto_MouseUp(object sender, MouseEventArgs e)
        {
            this.pbFoto.Image = PHARMSTORE2.Properties.Resources.Hide;
            this.txtSenha.isPassword = true;
        }

        private void prb_Tick(object sender, EventArgs e)
        {
            int id = 0;
            if (isc)
            {
                pb += 5;
                if (pb == 100)
                {
                    cn.connect().Open();
                    cmm = new SqlCommand("SELECT nome_usuario, id_funcionario as idf, nivel_accesso as nv FROM usuarios WHERE nome_usuario LIKE '" + this.txtUsuario.Text + "' AND senha_usuario LIKE '" + this.pswd + "'", cn.connect());
                    dr = cmm.ExecuteReader();
                    if (dr.Read())
                        if (!String.IsNullOrEmpty(dr["idf"].ToString()))
                        {
                            id = int.Parse(dr["idf"].ToString());
                            ns = dr["nome_usuario"].ToString();
                            nv = int.Parse(dr["nv"].ToString());
                            nd = id;
                        }
                    dr.Close();

                    if (id != 0)
                    {
                        isc = false;
                        prb.Stop();
                        pnErro.Visible = true;
                        this.Hide();
                        this.progress.Visible = false;
                        GESTFARMA_TEST.Form1 bs = new GESTFARMA_TEST.Form1();
                        cmm = new SqlCommand("SELECT nome_completo as nc FROM pessoal WHERE id = '" + id + "'", cn.connect());
                        dr = cmm.ExecuteReader();
                        if (dr.Read())
                            if (!String.IsNullOrEmpty(dr["nc"].ToString()))
                                idf = dr["nc"].ToString();
                        dr.Close();
                        if (cn.connect().State == ConnectionState.Open)
                            cn.connect().Close();
                        bs.Show();
                    }
                    else
                    {
                        this.openAll();
                        this.progress.Visible = false;
                        this.lblErro.Text = "Nome de usuário ou senha inválido.";
                        this.txtSenha.Text = "";
                        pnErro.Visible = true;
                    }
                    cn.connect().Close();
                }
            }
        }
    }
}
