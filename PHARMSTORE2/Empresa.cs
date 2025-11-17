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

namespace PHARMSTORE2
{
    public partial class Empresa : Form
    {
        Connect cn = new Connect();
        public Empresa()
        {
            InitializeComponent();
        }

        private void Empresa_Load(object sender, EventArgs e)
        {
            this.cbIdioma.SelectedIndex = 0;

            cn.connect().Open();
            SqlCommand cmm = new SqlCommand("SELECT * FROM EMPRESA", cn.connect());
            SqlDataReader dr = cmm.ExecuteReader();
            if (dr.Read())
            {
                this.txtConcelho.Text   = dr["Concelho"].ToString();
                this.txtCodPost.Text    = dr["Codigo_Postal"].ToString();
                this.txtBairro.Text     = dr["Bairro"].ToString();
                this.txtOutAct.Text     = dr["Outras_Actividades"].ToString();
                this.txtEmail.Text      = dr["Email"].ToString();
                this.txtNome.Text       = dr["Nome"].ToString();
                this.txtActP.Text       = dr["Actividade_Principal"].ToString();
                this.txtNatJ.Text       = dr["Natureza_Juridica"].ToString();
                for (int i = 0; i < txtProv.Items.Count; i++)
                {
                    txtProv.SelectedIndex = i;
                    if (txtProv.SelectedItem.ToString() == dr["Provincia"].ToString())
                        i = txtProv.Items.Count;
                }
                //this.txtProv.Text       = dr["Provincia"].ToString();
                this.txtMuni.Text       = dr["Municipio"].ToString();
                this.txtReg1.Text       = dr["Cod_Regiao2"].ToString();
                this.txtTel1.Text       = dr["Tel1"].ToString();
                this.txtNif.Text        = dr["NIF"].ToString();
                this.txtAno.Text        = dr["Ano_Abertura"].ToString();
                this.txtRua.Text        = dr["Rua"].ToString();
                this.txtReg.Text        = dr["Cod_Regiao"].ToString();
                this.txtFax.Text        = dr["Fax"].ToString();
                this.txtWEB.Text        = dr["ENDERECO_WEB"].ToString();

                if (int.Parse(dr["Registo_Comercial"].ToString()) != 0)
                    this.txtRegisto.Text = dr["Registo_Comercial"].ToString();

                if (int.Parse(dr["Matricula"].ToString()) != 0)
                    this.txtMat.Text = dr["Matricula"].ToString();

                if (int.Parse(dr["Casa"].ToString()) != 0)
                    this.txtCasa.Text = dr["Casa"].ToString();

                if (int.Parse(dr["Tel2"].ToString()) != 0)
                    this.txtTel2.Text = dr["Tel2"].ToString();

                for (int i = 0; i < this.cbIdioma.Items.Count; i++)
                {
                    this.cbIdioma.SelectedIndex = 0;
                    if (this.cbIdioma.Text == dr["Idioma_Base"].ToString())
                        i = cbIdioma.Items.Count;
                }
            }
            dr.Close();
            cn.connect().Close();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            int tel2 = 0;

            if (!String.IsNullOrWhiteSpace(this.txtTel2.Text))
                tel2 = int.Parse(txtTel2.Text);

            cn.connect().Open();
            SqlCommand cm = new SqlCommand("UPDATE Empresa SET Nome = '" + this.txtNome.Text +"', Natureza_juridica = '" 
                + this.txtNatJ.Text + "', NIF = '" + this.txtNif.Text + "', Ano_abertura = '" + this.txtAno.Text + "', Idioma_Base = '" 
                + this.cbIdioma.SelectedText + "', Concelho = '" + this.txtConcelho.Text + "', Actividade_Principal = '" + this.txtActP.Text
                + "', Outras_Actividades = '" + this.txtOutAct.Text + "', Registo_Comercial = '" + this.txtRegisto.Text + "', Matricula = '" 
                + this.txtMat.Text + "', Provincia = '" + this.txtProv.Text + "', Municipio = '" + this.txtMuni.Text + "', Bairro = '" 
                + this.txtBairro.Text + "', Rua = '" + this.txtRua.Text + "', Casa = '" + this.txtCasa.Text + "', Tel1 = '" + this.txtTel1.Text 
                + "', Tel2 = '" + tel2 + "', Email = '" + this.txtEmail.Text + "', FAX = '" + this.txtFax.Text + "', Endereco_Web = '" 
                + this.txtWEB.Text + "', CODIGO_POSTAL = '" + this.txtCodPost.Text + "'", cn.connect());
            if (cm.ExecuteNonQuery() > 0)
                MessageBox.Show("Dados Salvo!", "Dados", MessageBoxButtons.OK, MessageBoxIcon.Information);

            cn.connect().Close();

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
