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

namespace PHARMSTORE2
{
    public partial class iventarioNS : Form
    {
        public iventarioNS()
        {
            InitializeComponent();
        }
        Connect cn = new Connect();

        private void iventarioNS_Load(object sender, EventArgs e)
        {
            this.iventario.ShowBackButton = false;
            this.iventario.ShowStopButton = false;
            this.iventario.ShowZoomControl = false;
            this.iventario.ShowFindControls = false;
            this.iventario.ShowRefreshButton = false;
            this.iventario.ShowDocumentMapButton = false;
            this.iventario.ShowPageNavigationControls = false;

            cn.connect().Open();
            string str = "SELECT Codigo_Barra as codigo, Nome_Produto as produto, Quantidade_Stock as quantidade, produtor, Fornecedor_Produto as fornecedor, Data_Vencimento as dt_vencimento, Data_Cadastro as hora_compra, Preco as preco FROM Produtos WHERE Status = 1";
            this.ListaBindingSource.DataSource = cn.connect().Query<Lista>(str, commandType: CommandType.Text);

            this.iventario.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("UserName", Login1.ns));
            this.iventario.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("computer", System.Windows.Forms.SystemInformation.ComputerName));

            this.iventario.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
            cn.connect().Close();
            this.iventario.RefreshReport();
        }
    }
}
