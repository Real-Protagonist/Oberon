using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using Dapper;
using PharmStore;
using IMPAL;

namespace PHARMSTORE2
{
    public partial class VendasDia : Form
    {
        public VendasDia()
        {
            InitializeComponent();
        }

        Connect cn = new Connect();

        private void VendasDia_Load(object sender, EventArgs e)
        {
            this.produtos.ShowBackButton = false;
            this.produtos.ShowStopButton = false;
            this.produtos.ShowZoomControl = false;
            this.produtos.ShowFindControls = false;
            this.produtos.ShowRefreshButton = false;
            this.produtos.ShowDocumentMapButton = false;
            this.produtos.ShowPageNavigationControls = false;

            if (cn.connect().State == ConnectionState.Closed)
                cn.connect().Open();
            SqlCommand cm = new SqlCommand("SELECT * FROM EMPRESA", cn.connect());
            SqlDataReader dr = cm.ExecuteReader();
            if (dr.Read())
                this.produtos.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Empresa", dr["Nome"].ToString()));
            dr.Close();

            string str = "SELECT Codigo_Barra as codigo, Id as codigo_pro, Nome_produto as produto, quantidade_stock as quantidade, fornecedor_produto as fornecedor, CT.Categoria as tipo, produtor, preco_compra, Data_Vencimento as dt_Vencimento FROM Produtos INNER JOIN Categorias as CT ON CT.Id_categoria = Produtos.Tipo_produto WHERE Data_Vencimento <= '" + DateTime.Now.ToString("yyyy-MM-dd") + "'";
            this.ListaBindingSource.DataSource = cn.connect().Query<Lista>(str, commandType: CommandType.Text);

            this.produtos.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Usuario", Login1.ns));
            cm = new SqlCommand("SELECT COUNT(Id) as idc FROM Produtos INNER JOIN Categorias as CT ON CT.Id_categoria = Produtos.Tipo_produto WHERE Data_Vencimento <= '" + DateTime.Now.ToString("yyyy-MM-dd") + "'", cn.connect());
            dr = cm.ExecuteReader();
            if (dr.Read())
                this.produtos.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("TotalP", dr["idc"].ToString()));
            dr.Close();
            this.produtos.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
            this.produtos.RefreshReport();
            cn.connect().Close();
        }
    }
}
