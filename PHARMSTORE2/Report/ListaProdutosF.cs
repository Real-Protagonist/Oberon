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
using Dapper;

namespace PHARMSTORE2.Report
{
    public partial class ListaProdutosF : Form
    {
        Connect cn = new Connect();

        public ListaProdutosF()
        {
            InitializeComponent();
        }

        private void ListaProdutosF_Load(object sender, EventArgs e)
        {
            this.ListaProdutos.ShowBackButton = false;
            this.ListaProdutos.ShowStopButton = false;
            this.ListaProdutos.ShowZoomControl = false;
            this.ListaProdutos.ShowFindControls = false;
            this.ListaProdutos.ShowRefreshButton = false;
            this.ListaProdutos.ShowDocumentMapButton = false;
            this.ListaProdutos.ShowPageNavigationControls = false;

            cn.connect().Open();
            SqlDataAdapter da = new SqlDataAdapter();
            DataSet dst = new DataSet();

            da.SelectCommand = new SqlCommand("SELECT id_categoria as id, Categoria as ct FROM Categorias ORDER BY Categoria", cn.connect());
            dst.Clear();
            da.Fill(dst);
            this.cbTipo.DataSource = dst.Tables[0];
            this.cbTipo.ValueMember = "id";
            this.cbTipo.DisplayMember = "ct";
            this.cbTipo.Refresh();

            fillList();
            cn.connect().Close();
            this.ListaProdutos.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
        }

        private void fillList()
        {
            if (this.cbTipo.Items.Count > 0)
            {
                string str = "SELECT Id as codigo_pro, Codigo_Barra as codigo, Nome_Produto as produto, CT.Categoria as tipo, formula, Quantidade_Stock as quantidade FROM PRODUTOS INNER JOIN CATEGORIAS AS CT ON CT.id_categoria = PRODUTOS.Tipo_Produto WHERE CT.Categoria LIKE '" + this.cbTipo.Text + "'";
                this.ListaBindingSource.DataSource = cn.connect().Query<Lista>(str, commandType: CommandType.Text);
                this.ListaProdutos.RefreshReport();
            }
            this.ListaProdutos.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("User", IMPAL.Login1.ns));
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            cn.connect().Open();
            fillList();
            cn.connect().Close();
        }
    }
}
