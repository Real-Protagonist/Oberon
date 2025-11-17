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
using Microsoft.Reporting.WinForms;
using System.IO;

namespace PHARMSTORE2
{
    public partial class FC : Form
    {
        public FC()
        {
            InitializeComponent();
        }

        Connect cn = new Connect();
        SqlCommand cmm;
        SqlDataReader sdr;
        private int idr;
        public static int tp;

        private void FC_Load(object sender, EventArgs e)
        {
            /*PRINTING WITHOUT SHOW*/
            //LocalReport lv = new LocalReport();
            //string path = Path.GetDirectoryName(Application.ExecutablePath);
            //string fpath = Path.GetDirectoryName(Application.ExecutablePath).Remove(path.Length - 10) + @"\Factura.rdlc";
            //lv.ReportPath = fpath;
            //lv.DataSources.Add(new ReportDataSource("Lista", slet));

            this.factura.ShowBackButton = false;
            this.factura.ShowStopButton = false;
            this.factura.ShowFindControls = false;
            this.factura.ShowRefreshButton = false;
            this.factura.ShowDocumentMapButton = false;
            this.factura.ShowPageNavigationControls = false;
            if (tp != 0)
                this.FormBorderStyle = FormBorderStyle.None;
            cn.connect().Open();

            cmm = new SqlCommand("SELECT * FROM Empresa", cn.connect());
            sdr = cmm.ExecuteReader();
            if (sdr.Read())
            {
                this.factura.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Empresa", sdr["Nome"].ToString()));
                this.factura.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("NIF", sdr["NIF"].ToString()));
                this.factura.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Contactos", sdr["Cod_Regiao"].ToString() + ""+sdr["Tel1"].ToString() + "\n           " + sdr["Cod_Regiao"].ToString() + "" + sdr["Tel2"].ToString()));
                this.factura.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Endereco", sdr["Municipio"].ToString() + ";" + sdr["Bairro"].ToString() + ";" + sdr["Rua"].ToString() + ";" + sdr["Casa"].ToString()));
            }
            sdr.Close();

            string str;
            if (tp != 1)
                str = "SELECT Nome_Produto as produto, Quantidade as quantidade, Produtos.Preco_IVA as preco, IVA as iva FROM Compras as cp INNER JOIN Produtos ON cp.Id_Produto = Produtos.id WHERE cp.Status = 1";
            else
                str = "SELECT Nome_Produto as produto, Quantidade as quantidade, Produtos.Preco_IVA as preco, IVA as iva FROM Compras as cp INNER JOIN Produtos ON cp.Id_Produto = Produtos.id INNER JOIN Pagamentos ON Pagamentos.id = cp.pagamento_id INNER JOIN Factura ON Factura.Pagamento_id = Pagamentos.id WHERE Factura.Numero_Factura = '" + ModalF.getTxt() + "'";

            this.ListaBindingSource.DataSource = cn.connect().Query<Lista>(str, commandType: CommandType.Text);

            if (tp != 1)
                cmm = new SqlCommand("SELECT Troco, valor_Entregue as vp, forma_pagamento as fp, Total_Imposto as timp, Total_Desconto as td, Cliente_Final as clf FROM Pagamentos WHERE status_checkin = 1", cn.connect());
            else
                cmm = new SqlCommand("SELECT Troco, valor_Entregue as vp, forma_pagamento as fp, Total_Imposto as timp, Total_Desconto as td, Cliente_Final as clf, Factura.Data_Emissao as dte, Factura.Hora_Emissao as hem FROM Pagamentos INNER JOIN Factura ON Factura.Pagamento_id = Pagamentos.id WHERE Factura.Numero_Factura = '" + ModalF.getTxt() + "'", cn.connect());
            sdr = cmm.ExecuteReader();
            if (sdr.Read())
            {
                this.factura.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("ValorEntregue", sdr["vp"].ToString()));
                this.factura.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Troco", sdr["Troco"].ToString()));
                this.factura.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Pagamento", sdr["fp"].ToString()));
                this.factura.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Desconto", sdr["td"].ToString()));
                this.factura.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Cliente", sdr["clf"].ToString()));
                this.factura.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Imposto", sdr["timp"].ToString()));
                if (tp != 0)
                    this.factura.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("dtEmited", Convert.ToDateTime(sdr["dte"].ToString()).ToString("yyyy-MM-dd") + " " + sdr["hem"].ToString()));
                else
                    this.factura.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("dtEmited", DateTime.Now.ToString("yyyy-MM-dd") + " " + DateTime.Now.ToString("HH:mm:ss")));
            }
            sdr.Close();

            this.factura.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("atualYear", DateTime.Now.ToString("yyyy")));

            if (tp != 0)
                this.factura.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Factura", ModalF.getTxt()));
            else
            {
                cmm = new SqlCommand("SELECT MAX(id_factura) as ft, MAX(MONTH(Data_Emissao)) as dte, MAX(YEAR(Data_Emissao)) as me FROM Factura WHERE Data_Emissao LIKE '%" + DateTime.Now.Year + "%'", cn.connect());
                sdr = cmm.ExecuteReader();
                if (sdr.Read())
                {
                    if (String.IsNullOrEmpty(sdr["ft"].ToString()))
                        idr += 1;
                    else
                        idr = (int.Parse(sdr["ft"].ToString()) + 1);

                    if (idr < 10)
                        if (idr == 1)
                            this.factura.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Factura", DateTime.Now.Year.ToString() + "" + DateTime.Now.Month.ToString() + "/" + idr.ToString()));
                        else
                            this.factura.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Factura", sdr["me"].ToString() + sdr["dte"].ToString() + "/" + idr.ToString()));
                    else
                        this.factura.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Factura", sdr["me"].ToString() + sdr["dte"].ToString() + "/" + idr.ToString()));
                }
                sdr.Close();
            }
            string sd = System.Windows.Forms.SystemInformation.ComputerName;
            this.factura.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Computador", sd.ToString()));

            if (tp != 1)
                cmm = new SqlCommand("SELECT valor_pagar as vp FROM Pagamentos WHERE status_checkin = 1", cn.connect());
            else
                cmm = new SqlCommand("SELECT valor_pagar as vp FROM Pagamentos INNER JOIN Factura ON Factura.Pagamento_id = Pagamentos.id WHERE Factura.Numero_Factura = '" + ModalF.getTxt() + "'", cn.connect());
            sdr = cmm.ExecuteReader();
            if (sdr.Read())
                this.factura.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("Total", sdr["vp"].ToString()));
            sdr.Close();

            this.factura.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("NomeUser", IMPAL.Login1.ns));

            this.factura.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
            this.factura.RefreshReport();
            cn.connect().Close();

            if (tp != 1)
            {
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

        }

        private void factura_PrintingBegin(object sender, Microsoft.Reporting.WinForms.ReportPrintEventArgs e)
        {
            
        }
    }
}
