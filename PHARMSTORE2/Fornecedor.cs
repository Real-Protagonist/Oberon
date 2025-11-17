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
using Dapper;
using PHARMSTORE2;

namespace PharmStore
{
    public partial class Fornecedor : Form
    {
        Connect cn = new Connect();
        SqlCommand cmm;
        SqlDataReader dr;

        public Fornecedor()
        {
            InitializeComponent();
        }

        private void limpa()
        {
            this.txtNome.Clear();
            this.txtNIF.Clear();
            this.txtTelefone.Clear();
            this.txtTelefone2.Clear();
            this.txtEmail.Clear();
            this.txtEmailAlt.Clear();
            this.txtFax.Clear();
            this.txtProvincia.Clear();
            this.txtMunicipio.Clear();
            this.txtBairro.Clear();
            this.txtRua.Clear();
            this.txtOBS.Text = "";
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            int vf = 0, tel1 = 0, tel2 = 0, vff = 0;

            if (!String.IsNullOrWhiteSpace(this.txtNome.Text))
                this.lblNome.Visible = false;
            else
            {
                this.lblNome.Visible = true;
                vf = 1;
            }

            if (!String.IsNullOrWhiteSpace(this.txtNIF.Text))
            {
                if (int.TryParse(this.txtNIF.Text, out vff))
                    this.lblNIF.Visible = false;
                else
                {
                    this.lblNIF.Text = "Valor inválido.";
                    this.lblNIF.Visible = true;
                    vf = 1;
                }
            }
            else
            {
                this.lblNIF.Visible = true;
                vf = 1;
            }

            if (!String.IsNullOrWhiteSpace(this.txtTelefone.Text))
            {
                if (int.TryParse(this.txtTelefone.Text, out tel1))
                {
                    tel1 = int.Parse(this.txtTelefone.Text);
                    this.lblTel.Visible = false;
                }
                else
                {
                    this.lblTel.Text = "Valor inválido.";
                    this.lblTel.Visible = true;
                    vf = 1;
                }
            }
            else
            {
                this.lblTel.Visible = true;
                vf = 1;
            }

            if (!String.IsNullOrWhiteSpace(this.txtTelefone2.Text))
            {
                if (int.TryParse(this.txtTelefone2.Text, out tel2))
                {
                    tel2 = int.Parse(this.txtTelefone2.Text);
                    this.lblTel2.Visible = false;
                }
                else
                {
                    this.lblTel2.Visible = true;
                    vf = 1;
                    tel2 = 0;
                }
            }
            else
            {
                tel2 = 0;
                this.lblTel2.Visible = false;
            }

            if (!String.IsNullOrWhiteSpace(this.txtProvincia.Text))
                this.lblProvincia.Visible = false;
            else
            {
                this.lblProvincia.Visible = true;
                vf = 1;
            }

            if (vf != 1)
            {
                LICENSE lc = new LICENSE();

                if (lc.vrfL() > 0)
                {
                    try
                    {
                        cn.connect().Open();
                        cmm = new SqlCommand("SELECT Id_Fornecedor as id FROM Fornecedor WHERE Nome_Fornecedor LIKE '" + this.txtNome.Text + "' AND NIF = '" + this.txtNIF.Text + "'", cn.connect());
                        dr = cmm.ExecuteReader();
                        if (dr.Read())
                            if (!String.IsNullOrEmpty(dr["id"].ToString()))
                                vf++;
                        dr.Close();

                        if (vf == 0)
                        {
                            cmm = new SqlCommand("INSERT INTO Fornecedor VALUES('" + this.txtNome.Text + "', '" + this.txtNIF.Text + "', '"
                                    + tel1 + "', '" + tel2 + "', '" + this.txtEmail.Text + "', '"
                                    + this.txtEmailAlt.Text + "', '" + this.txtFax.Text + "', '"
                                    + this.dtDataCadastro.Value.ToString("yyyy-MM-dd") + "', '" + this.cbTipoFornecedor.Text + "', '" + this.txtProvincia.Text + "', '"
                                    + this.txtMunicipio.Text + "', '" + this.txtBairro.Text + "', '" + this.txtRua.Text + "', '" + this.txtOBS.Text + "')", cn.connect());
                            int n = cmm.ExecuteNonQuery();
                            if (n > 0)
                            {
                                MessageBox.Show("Cadastrado com sucesso!");
                                this.limpa();
                            }
                        }
                        else
                            MessageBox.Show("Fornecedor já encontra-se cadastrado!");
                    }
                    finally
                    {
                        cn.connect().Close();
                        this.Fornecedor_Load(sender, e);
                    }
                }
                else
                    MessageBox.Show("O Software expirou!\nContacte o fornecedor para adquirir uma licença válida.", "Produto Expirado", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void Fornecedor_Load(object sender, EventArgs e)
        {
            this.dtDataCadastro.Value = DateTime.Now.Date;
            try
            {
                cn.connect().Open();
                string str = "SELECT Nome_Fornecedor as fornecedor, Tipo_Fornecedor as tipo, nif, Tel_1 as tele1, Tel_2 as tele2, email, Email_Alternativo as emailAlt, fax, provincia, municipio, bairro, rua, Data_Contrato as dt_vencimento FROM Fornecedor";
                this.listaBindingSource.DataSource = cn.connect().Query<Lista>(str, commandType: CommandType.Text);
                this.dgFornecedor.Refresh();
                this.dgEnd.Refresh();

                //str = "SELECT Nome_Fornecedor as fornecedor, provincia, mucipio, bairro, rua, FROM Fornecedor";
                //this.listaBindingSource.DataSource = cn.connect().Query<Lista>(str, commandType: CommandType.Text);
                //this.dgEnd.Refresh();
            }
            catch (SqlException er)
            {
                MessageBox.Show("Erro na conexão com o banco de Dados.\nErro: "+ er);
            }
            catch (Exception dd)
            {
                MessageBox.Show("Possível erro no sistema.\nErro: " + dd + "\nReinicie o programa, caso o erro persistir, contacte o fornecedor.", "Erro", MessageBoxButtons.OK);
            }
            finally
            {
                cn.connect().Close();
            }
        }

        private void dgFornecedor_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            this.txtNome.Text = this.dgFornecedor.CurrentRow.Cells[0].Value.ToString();
            this.txtNIF.Text = this.dgFornecedor.CurrentRow.Cells[2].Value.ToString();
            this.txtTelefone.Text = this.dgFornecedor.CurrentRow.Cells[3].Value.ToString();
            this.txtTelefone2.Text = this.dgFornecedor.CurrentRow.Cells[4].Value.ToString();
            this.txtEmail.Text = this.dgFornecedor.CurrentRow.Cells[5].Value.ToString();
            this.txtEmailAlt.Text = this.dgFornecedor.CurrentRow.Cells[6].Value.ToString();
            this.txtFax.Text = this.dgFornecedor.CurrentRow.Cells[7].Value.ToString();
            this.dtDataCadastro.Value = Convert.ToDateTime(this.dgFornecedor.CurrentRow.Cells[8].Value.ToString());
            for (int i = 0; i < this.cbTipoFornecedor.Items.Count; i++)
            {
                this.cbTipoFornecedor.SelectedIndex = i;
                if (this.cbTipoFornecedor.Text == this.dgFornecedor.CurrentRow.Cells[1].Value.ToString())
                {
                    this.cbTipoFornecedor.SelectedIndex = i;
                    break;
                }
            }
            try
            {
                cn.connect().Open();
                cmm = new SqlCommand("SELECT provincia, municipio, bairro, OBS, rua FROM Fornecedor WHERE Nome_Fornecedor LIKE '" + this.txtNome.Text + "' AND NIF = '" + this.txtNIF.Text + "'", cn.connect());
                dr = cmm.ExecuteReader();
                if (dr.Read())
                {
                    this.txtProvincia.Text = dr["provincia"].ToString();
                    this.txtMunicipio.Text = dr["municipio"].ToString();
                    this.txtBairro.Text = dr["bairro"].ToString();
                    this.txtRua.Text = dr["rua"].ToString();
                    this.txtOBS.Text = dr["OBS"].ToString();
                }
                dr.Close();
            }
            finally
            {
                cn.connect().Close();
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            int vf = 0, tel1 = 0, tel2 = 0;

            if (!String.IsNullOrWhiteSpace(this.txtNIF.Text))
            {
                if (int.TryParse(this.txtNIF.Text, out tel2))
                    this.lblNIF.Visible = false;
                else
                {
                    this.lblNIF.Text = "Valor inválido.";
                    this.lblNIF.Visible = true;
                    vf = 1;
                }
            }
            else
            {
                this.lblNIF.Visible = true;
                vf = 1;
            }

            if (!String.IsNullOrWhiteSpace(this.txtTelefone.Text))
            {
                if (int.TryParse(this.txtTelefone.Text, out tel1))
                {
                    tel1 = int.Parse(this.txtTelefone.Text);
                    this.lblTel.Visible = false;
                }
                else
                {
                    this.lblTel.Text = "Valor inválido.";
                    this.lblTel.Visible = true;
                    vf = 1;
                }
            }
            else
            {
                this.lblTel.Visible = true;
                vf = 1;
            }

            if (!String.IsNullOrWhiteSpace(this.txtTelefone2.Text))
            {
                if (int.TryParse(this.txtTelefone2.Text, out tel2))
                {
                    tel2 = int.Parse(this.txtTelefone2.Text);
                    this.lblTel2.Visible = false;
                }
                else
                {
                    this.lblTel2.Visible = true;
                    tel2 = 0;
                    vf = 1;
                }
            }
            else
                this.lblTel2.Visible = false;

            if (vf == 0)
            {
                try
                {
                    cn.connect().Open();
                    cmm = new SqlCommand("UPDATE Fornecedor SET Nome_Fornecedor = '" + this.txtNome.Text + "', NIF = '" + this.txtNIF.Text + "', Fax = '" + this.txtFax.Text + "', Email = '"
                        + this.txtEmail.Text + "', Email_Alternativo = '" + this.txtEmailAlt.Text + "', Data_Contrato = '" + this.dtDataCadastro.Value.ToString("yyyy-MM-dd") + "', Provincia = '" + this.txtProvincia.Text + "', Municipio = '"
                        + this.txtMunicipio.Text + "', Tel_1 = '" + tel1 + "', Tel_2 = '" + tel2 + "', OBS = '" + this.txtOBS.Text + "', Bairro = '" + this.txtBairro.Text + "', Rua = '" 
                        + this.txtRua.Text + "' WHERE NIF = '" + this.txtNIF.Text + "'", cn.connect());
                    int n = cmm.ExecuteNonQuery();
                    if (n > 0)
                    {
                        MessageBox.Show("Atualido com succeso!");
                        this.limpa();
                    }
                }
                finally
                {
                    cn.connect().Close();
                    this.Fornecedor_Load(sender, e);
                }
            }
        }
    }
}
