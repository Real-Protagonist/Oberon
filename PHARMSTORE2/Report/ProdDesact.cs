using Dapper;
using PharmStore;
using System;
using System.Data;
using System.Windows.Forms;

namespace PHARMSTORE2.Report
{
    public partial class ProdDesact : Form
    {
        Connect cn = new Connect();

        public ProdDesact()
        {
            InitializeComponent();
        }

        private void ProdDesact_Load(object sender, EventArgs e)
        {
            cn.connect().Open();
            string str = "SELECT Id as codigo_pro, Codigo_Barra as codigo, Nome_Produto as produto, CT.Categoria as tipo, formula, Quantidade_Stock as quantidade FROM PRODUTOS INNER JOIN CATEGORIAS AS CT ON CT.id_categoria = PRODUTOS.Tipo_Produto WHERE Status = 0";
            this.ListaBindingSource.DataSource = cn.connect().Query<Lista>(str, commandType: CommandType.Text);
            this.reportViewer1.RefreshReport();
            this.reportViewer1.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("User", IMPAL.Login1.ns));
            cn.connect().Close();
            this.reportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
        }
    }
}
