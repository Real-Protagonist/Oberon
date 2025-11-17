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


namespace PHARMSTORE2
{
    public partial class FC2Form : Form
    {
        public FC2Form()
        {
            InitializeComponent();
        }

        Connect cn = new Connect();
        SqlCommand cmm;
        SqlDataReader sdr;
        private int idr;

        private void FC2Form_Load(object sender, EventArgs e)
        {
            this.fc2.ShowBackButton = false;
            this.fc2.ShowStopButton = false;
            this.fc2.ShowZoomControl = false;
            this.fc2.ShowFindControls = false;
            this.fc2.ShowRefreshButton = false;
            this.fc2.ShowDocumentMapButton = false;
            this.fc2.ShowPageNavigationControls = false;

            cn.connect().Open();

            cmm = new SqlCommand("SELECT * FROM Empresa", cn.connect());
            sdr = cmm.ExecuteReader();
            if (sdr.Read())
            {
                this.fc2.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Empresa", sdr["Nome"].ToString()));
                this.fc2.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("NIF", sdr["NIF"].ToString()));
                this.fc2.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Contactos", sdr["Cod_Regiao"].ToString() + "" + sdr["Tel1"].ToString() + "\n           " + sdr["Cod_Regiao"].ToString() + "" + sdr["Tel2"].ToString()));
                this.fc2.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Endereco", sdr["Municipio"].ToString() + "; " + sdr["Bairro"].ToString() + "; " + sdr["Rua"].ToString() + "; Casa Nº: " + sdr["Casa"].ToString()));
            }
            sdr.Close();
            string str = "SELECT Nome_Produto as produto, Quantidade as quantidade, Produtos.Preco as preco, IVA as iva FROM Compras as cp INNER JOIN Produtos ON cp.Id_Produto = Produtos.id WHERE cp.Status = 1";
            this.ListaBindingSource.DataSource = cn.connect().Query<Lista>(str, commandType: CommandType.Text);

            cmm = new SqlCommand("SELECT Troco, valor_Entregue as vp, forma_pagamento as fp, Total_Desconto as td, Total_Imposto as timp, Cliente_Final as clf FROM Pagamentos WHERE status_checkin = 1", cn.connect());
            sdr = cmm.ExecuteReader();
            if (sdr.Read())
            {
                this.fc2.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("ValorEntregue", sdr["vp"].ToString()));
                this.fc2.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Troco", sdr["Troco"].ToString()));
                this.fc2.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Pagamento", sdr["fp"].ToString()));
                this.fc2.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Desconto", sdr["td"].ToString()));
                this.fc2.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Cliente", sdr["clf"].ToString()));
                this.fc2.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Imposto", sdr["timp"].ToString()));
            }
            sdr.Close();

            cmm = new SqlCommand("SELECT MAX(id_factura) as ft, MAX(MONTH(Data_Emissao)) as dte, MAX(YEAR(Data_Emissao)) as me FROM factura WHERE Data_Emissao LIKE '%" + DateTime.Now.Year + "%'", cn.connect());
            sdr = cmm.ExecuteReader();
            if (sdr.Read())
            {
                if (String.IsNullOrEmpty(sdr["ft"].ToString()))
                    idr += 1;
                else
                    idr = (int.Parse(sdr["ft"].ToString()) + 1);

                if (idr < 10)
                    if (idr == 1)
                        this.fc2.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Factura", DateTime.Now.Year.ToString() + "" + DateTime.Now.Month.ToString() + "/" + idr.ToString()));
                    else
                        this.fc2.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Factura", sdr["me"].ToString() + sdr["dte"].ToString() + "/" + idr.ToString()));
                else
                    this.fc2.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Factura", sdr["me"].ToString() + sdr["dte"].ToString() + "/" + idr.ToString()));
            }
            sdr.Close();

            string sd = System.Windows.Forms.SystemInformation.ComputerName;
            this.fc2.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Computador", sd.ToString()));

            cmm = new SqlCommand("SELECT valor_pagar as vp FROM Pagamentos WHERE status_checkin = 1", cn.connect());
            sdr = cmm.ExecuteReader();
            if (sdr.Read())
                this.fc2.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Total", sdr["vp"].ToString()));
            sdr.Close();

            this.fc2.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("NomeUser", IMPAL.Login1.ns));

            this.fc2.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
            this.fc2.RefreshReport();
            cn.connect().Close();

            this.fc2.RefreshReport();

            cn.connect().Open();
            cmm = new SqlCommand("UPDATE Compras SET Status = 0 WHERE Status = 1 AND Data_Compra LIKE '" + DateTime.Now.ToString("yyyy-MM-dd") + "'", cn.connect());
            cmm.ExecuteNonQuery();

            int rc = 0;
            cmm = new SqlCommand("SELECT id FROM Pagamentos WHERE status_checkin = 1", cn.connect());
            sdr = cmm.ExecuteReader();
            if (sdr.Read())
                rc = int.Parse(sdr["id"].ToString());
            sdr.Close();
            String frc = DateTime.Now.ToString("yyyy") + "" + DateTime.Now.Month + "/" + idr;
            cmm = new SqlCommand("INSERT INTO factura VALUES('" + rc + "', '" + DateTime.Now.ToString("yyyy-MM-dd") + "', '" + DateTime.Now.ToString("HH:mm:ss") + "', '" + frc + "')", cn.connect());
            cmm.ExecuteNonQuery();

            cmm = new SqlCommand("UPDATE Pagamentos SET Status_checkin = 0 WHERE Status_checkin = 1", cn.connect());
            cmm.ExecuteNonQuery();
            cn.connect().Close();
        }

        private void fc2_PrintingBegin(object sender, Microsoft.Reporting.WinForms.ReportPrintEventArgs e)
        {
            
        }
    }
}
