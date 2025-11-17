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
using IMPAL;

namespace PHARMSTORE2.Report
{
    public partial class InventarioF : Form
    {
        public InventarioF()
        {
            InitializeComponent();
        }

        Connect cn = new Connect();

        private void InventarioF_Load(object sender, EventArgs e)
        {
            this.Inventario.ShowBackButton              = false;
            this.Inventario.ShowStopButton              = false;
            this.Inventario.ShowZoomControl             = false;
            this.Inventario.ShowFindControls            = false;
            this.Inventario.ShowRefreshButton           = false;
            this.Inventario.ShowDocumentMapButton       = false;
            this.Inventario.ShowPageNavigationControls  = false;

            cn.connect().Open();

            SqlCommand cmm = new SqlCommand("SELECT * FROM Empresa", cn.connect());
            SqlDataReader sdr = cmm.ExecuteReader();
            if (sdr.Read())
                this.Inventario.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Empresa", sdr["Nome"].ToString()));
            sdr.Close();

            string str = "SELECT Codigo_Barra as codigo, Id as codigo_pro, iva, Nome_Produto as produto, Quantidade_Stock as quantidade, preco_compra, produtor, Fornecedor_Produto as fornecedor, Data_Vencimento as dt_vencimento, Preco as preco, Margem_Lucro as VP, lucro FROM Produtos WHERE Status = 1";
            this.ListaBindingSource.DataSource = cn.connect().Query<Lista>(str, commandType: CommandType.Text);
            this.Inventario.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("computer", System.Windows.Forms.SystemInformation.ComputerName));
            this.Inventario.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("UserName", Login1.ns));
            this.Inventario.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
            cn.connect().Close();
            if (DateTime.Now.Year > 2021)
                this.Inventario.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("To", "- " + DateTime.Now.Year.ToString()));
            this.Inventario.RefreshReport();
        }
    }
}
