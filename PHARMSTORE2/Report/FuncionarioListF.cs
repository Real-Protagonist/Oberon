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
    public partial class FuncionarioListF : Form
    {
        Connect cn = new Connect();

        public FuncionarioListF()
        {
            InitializeComponent();
        }

        private void FuncionarioListF_Load(object sender, EventArgs e)
        {
            this.FuncionariosList.ShowBackButton = false;
            this.FuncionariosList.ShowStopButton = false;
            this.FuncionariosList.ShowZoomControl = false;
            this.FuncionariosList.ShowFindControls = false;
            this.FuncionariosList.ShowRefreshButton = false;
            this.FuncionariosList.ShowDocumentMapButton = false;
            this.FuncionariosList.ShowPageNavigationControls = false;

            cn.connect().Open();
            string str = "SELECT ID as codigo, NOME_COMPLETO AS nome, Tel1 as tel22, DATA_ENTRADA AS dt_vencimento FROM PESSOAL";
            this.ListaBindingSource.DataSource = cn.connect().Query<Lista>(str, commandType: CommandType.Text);
            this.FuncionariosList.RefreshReport();
            FuncionariosList.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);

            this.FuncionariosList.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("User", IMPAL.Login1.ns));
            cn.connect().Close();
        }
    }
}
