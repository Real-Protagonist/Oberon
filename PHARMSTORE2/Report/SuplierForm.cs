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
using Dapper;
using PharmStore;
using PHARMSTORE2;
using IMPAL;

namespace PHARMSTORE2.Report
{
    public partial class SuplierForm : Form
    {
        Connect cn = new Connect();
        public SuplierForm()
        {
            InitializeComponent();
        }

        private void SuplierForm_Load(object sender, EventArgs e)
        {
            cn.connect().Open();
            string str = "SELECT Nome_Fornecedor as nome, nif, Tel_1 as tele1, Tel_2 as tele2, provincia, Tipo_Fornecedor as tipo FROM FORNECEDOR";
            ListaBindingSource.DataSource = cn.connect().Query<Lista>(str, commandType:CommandType.Text);
            suplier.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Usuario", Login1.idf));
            this.suplier.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);

            SqlCommand cmm = new SqlCommand("SELECT * FROM Empresa", cn.connect());
            SqlDataReader sdr = cmm.ExecuteReader();
            if (sdr.Read())
                this.suplier.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("farmacy", sdr["Nome"].ToString()));
            sdr.Close();

            this.suplier.RefreshReport();
            cn.connect().Close();
        }
    }
}
