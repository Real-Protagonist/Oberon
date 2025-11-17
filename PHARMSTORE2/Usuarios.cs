using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using PharmStore;
using System.Security.Cryptography;
using PHARMSTORE2.Properties;

namespace PHARMSTORE2
{
    public partial class Usuarios : MaterialSkin.Controls.MaterialForm
    {
        Connect cn = new Connect();
        SqlCommand cmm;
        SqlDataReader dr;
        SqlDataAdapter da = new SqlDataAdapter();
        DataSet dst = new DataSet();
        private String nomeS = "Nome de Usuário";
        private String senhaS = "Senha de usuário";
        private String confS = "Confirmar senha";

        public Usuarios()
        {
            InitializeComponent();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {
            
        }

        private void txtSenhaUsuarios_Enter(object sender, EventArgs e)
        {
            this.txtSenhaUsuarios.Text = "";
            this.txtSenhaUsuarios.isPassword = true;
        }

        private void txtConfirm_Enter(object sender, EventArgs e)
        {
            this.txtConfirm.Text = "";
            this.txtConfirm.isPassword = true;
        }

        private void txtSenhaUsuarios_OnValueChanged(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(this.txtSenhaUsuarios.Text))
                this.pbFoto.Visible = true;
            else
                this.pbFoto.Visible = false;
        }

        private void txtConfirm_OnValueChanged(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(this.txtConfirm.Text))
            {
                this.pbFotoConf.Visible = true;
                if (this.txtConfirm.Text != this.txtSenhaUsuarios.Text)
                {
                    this.lblSenha.Text = "A senha não combina.";
                    this.lblSenha.ForeColor = Color.Turquoise;
                    this.pnUser.Visible = false;
                }
                else
                {
                    this.lblSenha.ForeColor = Color.Maroon;
                    this.lblSenha.Text = "Senha confirmada.";
                    this.pnUser.Visible = true;
                }
            }
            else
            {
                this.pbFotoConf.Visible = false;
                this.lblSenha.ForeColor = Color.Maroon;
                this.lblSenha.Text = "";
                this.pnUser.Visible = false;
            }
        }

        private void Usuarios_Load(object sender, EventArgs e)
        {
            cn.connect().Open();
            da.SelectCommand = new SqlCommand("SELECT id, nome_completo FROM Pessoal", cn.connect());
            dst.Clear();
            da.Fill(dst);
            this.cbFuncionarios.DataSource = dst.Tables[0];
            this.cbFuncionarios.ValueMember = "id";
            this.cbFuncionarios.DisplayMember = "nome_completo";
            this.cbFuncionarios.Refresh();

            da.SelectCommand = new SqlCommand("SELECT id, nome_completo FROM Pessoal", cn.connect());
            dst.Clear();
            da.Fill(dst);
            this.cbFuncionariosB.DataSource = dst.Tables[0];
            this.cbFuncionariosB.ValueMember = "id";
            this.cbFuncionariosB.DisplayMember = "nome_completo";
            this.cbFuncionariosB.Refresh();
            
            cmm = new SqlCommand("SELECT id, nome_usuario, nivel_accesso FROM Usuarios WHERE id_funcionario = '" + this.cbFuncionariosB.SelectedValue + "'", cn.connect());
            SqlDataReader ddr = cmm.ExecuteReader();
            if (ddr.Read())
            {
                this.txtNomB.Text = ddr["nome_usuario"].ToString();
                this.cbTypeUserB.StartIndex = int.Parse(ddr["nivel_accesso"].ToString());
            }
            ddr.Close();
            cn.connect().Close();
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

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            int vf = 0, idf = 0;
            cn.connect().Open();
            cmm = new SqlCommand("SELECT id FROM Usuarios WHERE id_funcionario = '" + this.cbFuncionarios.SelectedValue + "'", cn.connect());
            dr = cmm.ExecuteReader();
            if (dr.Read())
                if (!String.IsNullOrEmpty(dr["id"].ToString()))
                    vf = 1;
            dr.Close();

            if (vf != 1)
            {
                cmm = new SqlCommand("INSERT INTO Usuarios values('" + txtNomeUsuario.Text + "', '" + this.getSHA(this.txtSenhaUsuarios.Text) + "', '" + this.cbFuncionarios.SelectedValue + "', '" + this.cbUserType.SelectedIndex + "', '" + idf +"',1)", cn.connect());
                int n = cmm.ExecuteNonQuery();

                if (n != 0)
                {
                    MessageBox.Show("Cadastrado com sucesso!");
                    this.txtNomeUsuario.Text = nomeS;
                    this.txtSenhaUsuarios.Text = senhaS;
                    this.txtConfirm.Text = confS;
                }
            }
            else
                MessageBox.Show("O funcionário seleccionado já encontra-se cadastrado como usuário.");
            cn.connect().Close();
        }

        private void txtNomeUsuario_Leave(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(this.txtNomeUsuario.Text))
                this.txtNomeUsuario.Text = nomeS;
        }

        private void txtSenhaUsuarios_Leave(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(this.txtSenhaUsuarios.Text))
                this.txtSenhaUsuarios.Text = senhaS;
        }

        private void txtConfirm_Leave(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(this.txtConfirm.Text))
                this.txtConfirm.Text = confS;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.txtNomeUsuario_Leave(sender, e);
            this.txtSenhaUsuarios_Leave(sender, e);
            this.pnUser.Visible = false;
            this.lblSenha.Visible = false;
        }

        private void cbFuncionarioB_SelectionChangeCommitted(object sender, EventArgs e)
        {
            cn.connect().Open();
            cmm = new SqlCommand("SELECT id, nome_usuario, nivel_accesso FROM Usuarios WHERE id_funcionario = '" + this.cbFuncionariosB.SelectedValue + "'", cn.connect());
            dr = cmm.ExecuteReader();
            if (dr.Read())
            {
                this.txtNomB.Text = dr["nome_usuario"].ToString();
                this.cbTypeUserB.StartIndex = int.Parse(dr["nivel_accesso"].ToString());
                this.txtSenhaB.isPassword = true;
                this.txtconfSB.isPassword = true;
            }
            dr.Close();
            cn.connect().Close();
        }

        private void btnSalvarB_Click(object sender, EventArgs e)
        {
            if (this.txtconfSB.Text == this.txtSenhaB.Text)
            {
                if (cn.connect().State == ConnectionState.Closed)
                    cn.connect().Open();
                cmm = new SqlCommand("UPDATE Usuarios SET nome_usuario = '" + this.txtNomB.Text + "', senha_usuario = '" + this.getSHA(this.txtSenhaB.Text) + "', nivel_accesso = '" + this.cbTypeUserB.SelectedValue + "' WHERE id_funcionario = '" + this.cbFuncionariosB.SelectedValue + "'", cn.connect());
                int n = cmm.ExecuteNonQuery();
                if (n != 0)
                    MessageBox.Show("Dados alterados com successo!");
                if (cn.connect().State == ConnectionState.Open)
                    cn.connect().Close();
            }
            else
                MessageBox.Show("A senha não combina.", "Senha Inválida", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private void btCancelarB_Click(object sender, EventArgs e)
        {
            this.cbFuncionarioB_SelectionChangeCommitted(sender, e);
        }

        private void txtNomeUsuario_Enter(object sender, EventArgs e)
        {
            this.txtNomeUsuario.Text = "";
        }

        private void txtSenhaB_Enter(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(this.txtSenhaB.Text) || this.txtSenhaB.Text == senhaS)
            {
                this.txtSenhaB.Text = "";
                this.txtSenhaB.isPassword = true;
            }
        }

        private void txtSenhaB_Leave(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(this.txtSenhaB.Text))
            {
                this.txtSenhaB.Text = senhaS;
                this.txtSenhaB.isPassword = false;
                this.pbFotoB.Visible = false;
            }
        }

        private void txtSenhaB_OnValueChanged(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(this.txtSenhaB.Text))
                this.pbFotoB.Visible = true;
            else
                this.pbFotoB.Visible = false;
        }

        private void txtconfSB_Enter(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(this.txtconfSB.Text) || this.txtconfSB.Text == confS)
            {
                this.txtconfSB.Text = "";
                this.txtconfSB.isPassword = true;
            }
        }

        private void txtconfSB_Leave(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(this.txtconfSB.Text))
            {
                this.txtconfSB.Text = confS;
                this.txtconfSB.isPassword = false;
                this.pbFoto2B.Visible = false;
            }
        }

        private void txtconfSB_OnValueChanged(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(this.txtconfSB.Text))
                this.pbFoto2B.Visible = true;
            else
                this.pbFoto2B.Visible = false;
        }

        private void pbFotoB_Click(object sender, EventArgs e)
        {
        }

        private void pbFotoB_MouseDown(object sender, MouseEventArgs e)
        {
            this.pbFotoB.Image = Resources.Show;
            this.txtSenhaB.isPassword = false;
        }

        private void pbFotoB_MouseUp(object sender, MouseEventArgs e)
        {
            this.pbFotoB.Image = Resources.Hide;
            this.txtSenhaB.isPassword = true;
        }

        private void pbFoto2B_MouseDown(object sender, MouseEventArgs e)
        {
            this.pbFoto2B.Image = Resources.Show;
            this.txtconfSB.isPassword = false;
        }

        private void pbFoto2B_MouseUp(object sender, MouseEventArgs e)
        {
            this.pbFoto2B.Image = Resources.Hide;
            this.txtconfSB.isPassword = true;
        }

        private void cbFuncionariosB_TextChanged(object sender, EventArgs e)
        {
            //if (cn.connect().State == ConnectionState.Closed)
            //    cn.connect().Open();
            //SqlCommand cms = new SqlCommand("SELECT id, nome_usuario, nivel_accesso FROM Usuarios WHERE id_funcionario = '" + this.cbFuncionariosB.SelectedValue + "'", cn.connect());
            //SqlDataReader ddr = cms.ExecuteReader();
            //if (ddr.Read())
            //{
            //    this.txtNomB.Text = ddr["nome_usuario"].ToString();
            //    this.cbTypeUserB.StartIndex = int.Parse(ddr["nivel_accesso"].ToString());
            //    this.txtSenhaB.isPassword = true;
            //    this.txtconfSB.isPassword = true;
            //}
            //ddr.Close();
            //cn.connect().Close();
        }
    }
}
