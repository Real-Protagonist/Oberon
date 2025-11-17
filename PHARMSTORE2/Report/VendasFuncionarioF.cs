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
    public partial class VendasFuncionarioF : Form
    {
        Connect cn = new Connect();

        public VendasFuncionarioF()
        {
            InitializeComponent();
        }

        private void VendasFuncionarioF_Load(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter();
            DataSet dst = new DataSet();

            cn.connect().Open();
            da.SelectCommand = new SqlCommand("SELECT id, Nome_Completo as ct FROM Pessoal", cn.connect());
            dst.Clear();
            da.Fill(dst);
            this.cbFuncionarios.DataSource = dst.Tables[0];
            this.cbFuncionarios.ValueMember = "id";
            this.cbFuncionarios.DisplayMember = "ct";
            this.cbFuncionarios.Refresh();

            if (this.cbFuncionarios.Items.Count > 0)
            {
                this.vendasF.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Funcionario", this.cbFuncionarios.Text));
                string str = "SELECT Produtos.id as codigo, Produtos.codigo_Barra as codigo_pro, Produtos.Nome_Produto as produto, Categorias.Categoria as tipo, formula, quantidade, desconto, ft.Numero_Factura as nif, Data_Pagamento as dt_vencimento FROM Pessoal INNER JOIN Pagamentos as pg ON pg.Funcionario = Pessoal.Id INNER JOIN Compras as cp ON cp.Pagamento_id = pg.id INNER JOIN Produtos ON Produtos.id = cp.Id_Produto INNER JOIN Categorias ON Categorias.id_categoria = Produtos.Tipo_Produto INNER JOIN FACTURA AS ft ON ft.pagamento_id = pg.id WHERE Pessoal.Nome_Completo LIKE '" + this.cbFuncionarios.Text + "'";
                this.ListaBindingSource.DataSource = cn.connect().Query<Lista>(str, commandType: CommandType.Text);

                SqlCommand cm = new SqlCommand("SELECT COUNT(pg.id) as idm, Nome_Completo as ct FROM Pessoal INNER JOIN Pagamentos as pg ON pg.Funcionario = Pessoal.Id WHERE Pessoal.Nome_Completo LIKE '" + this.cbFuncionarios.Text + "' GROUP BY Nome_Completo", cn.connect());
                SqlDataReader dr = cm.ExecuteReader();
                if (dr.Read())
                    this.vendasF.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Total", dr["idm"].ToString()));
                else
                    this.vendasF.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Total", 0.ToString()));
                dr.Close();
            }
            this.vendasF.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("User", IMPAL.Login1.ns));
            this.vendasF.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
            this.vendasF.RefreshReport();
            cn.connect().Close();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            this.VendasFuncionarioF_Load(sender, e);
        }
    }
}
