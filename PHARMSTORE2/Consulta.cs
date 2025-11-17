using System;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Globalization;

namespace PharmStore
{
    public partial class Consulta : MaterialSkin.Controls.MaterialForm
    {
        Connect cn = new Connect();
        SqlCommand cmm;
        SqlDataReader dr;

        public Consulta()
        {
            InitializeComponent();
            MaterialSkin.MaterialSkinManager mst = MaterialSkin.MaterialSkinManager.Instance;
            mst.AddFormToManage(this);
            mst.Theme = MaterialSkin.MaterialSkinManager.Themes.DARK;
            mst.ColorScheme = new MaterialSkin.ColorScheme(MaterialSkin.Primary.Grey700, MaterialSkin.Primary.Grey700, MaterialSkin.Primary.Blue400, MaterialSkin.Accent.Cyan100, MaterialSkin.TextShade.BLACK);
            this.txtCodigo.SelectAll();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            int vf = 0;
            cn.connect().Open();
            if (!String.IsNullOrEmpty(this.txtCodigo.Text))
                cmm = new SqlCommand("SELECT Nome_Produto, Tipo_Produto, Fornecedor_Produto, CAST(Preco as DECIMAL(10,2)) as Preco, Quantidade_Stock, Produtor, CONVERT(nvarchar(30), GETDATE(), 103) as dt FROM Produtos WHERE Codigo_Barra = '" + this.txtCodigo.Text + "'", cn.connect());
            else if (!String.IsNullOrEmpty(this.txtNome.Text))
                cmm = new SqlCommand("SELECT Nome_Produto, Tipo_Produto, Fornecedor_Produto, CAST(Preco as DECIMAL(10,2)) as Preco, Quantidade_Stock, Produtor, CONVERT(nvarchar(30), GETDATE(), 103) as dt FROM Produtos WHERE Nome_Produto = '" + this.txtNome.Text + "'", cn.connect());
            else
            {
                MessageBox.Show("Preencha um dos campos para efectuar a busca!", "Busca Vazia", MessageBoxButtons.OK, MessageBoxIcon.Information);
                vf = 1;
            }
            if (vf == 0)
            {
                dr = cmm.ExecuteReader();
                if (dr.Read())
                {
                    this.txtProdutor.Text = dr["Produtor"].ToString();
                    this.txtNomePesquisa.Text = dr["Nome_Produto"].ToString();
                    this.txtQuantidade.Text = dr["Quantidade_Stock"].ToString();
                    this.txtFornecedor.Text = dr["Fornecedor_Produto"].ToString();
                    this.dtVencimento.Text = DateTime.Parse(dr["dt"].ToString()).ToLongDateString();
                    this.txtPreco.Text = dr["Preco"].ToString().ToString(CultureInfo.CreateSpecificCulture("pt-PT"));
                }
                dr.Close();
                this.txtCodigo.Clear();
                this.txtCodigo.SelectAll();
            }
            cn.connect().Close();
        }

        private void pcBC_Click(object sender, EventArgs e)
        {
            this.txtCodigo.SelectAll();
        }

        private void Consulta_Load(object sender, EventArgs e)
        {
            this.txtCodigo.SelectAll();
        }
    }
}
