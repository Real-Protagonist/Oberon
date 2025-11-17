using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PharmStore;
using System.Data.SqlClient;
using Dapper;
using IMPAL;

namespace PHARMSTORE2.Report
{
    public partial class PPVencerForm : Form
    {
        Connect cn = new Connect();
        public PPVencerForm()
        {
            InitializeComponent();
        }

        private void PPVencerForm_Load(object sender, EventArgs e)
        {
            int n = 0;
            cn.connect().Open();
            SqlCommand cm = new SqlCommand("SELECT COUNT(ID) AS IDP FROM PRODUTOS", cn.connect());
            SqlDataReader dr = cm.ExecuteReader();
            if (dr.Read())
                if (int.Parse(dr["IDP"].ToString()) != 0)
                    n = 1;
            dr.Close();

            if (n != 0)
            {
                string str = "SELECT ID AS codigo_pro, CODIGO_BARRA AS codigo, NOME_PRODUTO AS produto, formula, FORNECEDOR_PRODUTO AS fornecedor, produtor, QUANTIDADE_STOCK AS quantidade, DATA_VENCIMENTO AS dt_vencimento FROM PRODUTOS WHERE CAST((DATEADD(dd, DATEDIFF(dd, 0, DATA_VENCIMENTO), 0) - DATEADD(dd, DATEDIFF(dd, 0, '" + DateTime.Now.ToString("yyyy-MM-dd") + "'), 0)) AS INT) <= 90";
                this.ListaBindingSource.DataSource = cn.connect().Query<Lista>(str, commandType: CommandType.Text);

                cm = new SqlCommand("SELECT COUNT(ID) AS IDP FROM PRODUTOS WHERE CAST((DATEADD(dd, DATEDIFF(dd, 0, DATA_VENCIMENTO), 0) - DATEADD(dd, DATEDIFF(dd, 0, '" + DateTime.Now.ToString("yyyy-MM-dd") + "'), 0)) AS INT) <= 90", cn.connect());
                dr = cm.ExecuteReader();
                if (dr.Read())
                    this.VencerP.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("TotalP", dr["IDP"].ToString()));
                dr.Close();
            }
            if (DateTime.Now.Year != 2021)
                this.VencerP.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("To", "- " + DateTime.Now.Year.ToString()));
            this.VencerP.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Usuario", Login1.ns));
            this.VencerP.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
            this.VencerP.RefreshReport();
            cn.connect().Close();
        }
    }
}
