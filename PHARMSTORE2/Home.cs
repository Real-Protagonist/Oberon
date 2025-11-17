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
using System.Windows.Forms.DataVisualization.Charting;
using Microsoft.Reporting.WinForms;

namespace PHARMSTORE2
{
    public partial class Home : Form
    {
        SqlCommand cmm;
        SqlDataReader drr;
        public Home()
        {
            InitializeComponent();
        }

        PharmStore.Connect cn = new PharmStore.Connect();

        private void Home_Load(object sender, EventArgs e)
        {
            int vf = 0;
            cn.connect().Open();

            cmm = new SqlCommand("SELECT COUNT(Id) as np FROM Produtos", cn.connect());
            drr = cmm.ExecuteReader();
            if (drr.Read())
                if (!String.IsNullOrEmpty(drr["np"].ToString()))
                    if (int.Parse(drr["np"].ToString()) != 0)
                        vf = 1;
            drr.Close();

            //COUNT PARA PRODUTOS VENDIDDO AO DIA
            cmm = new SqlCommand("SELECT COUNT(Id) as idP FROM Pagamentos WHERE Data_Pagamento LIKE '" + DateTime.Now.ToString("yyyy-MM-dd") + "'", cn.connect());
            drr = cmm.ExecuteReader();
            if (drr.Read())
                this.lblProdVD.Text = drr["idP"].ToString();
            drr.Close();

            //COUNT VENDIDOS PELA SEMANA
            cmm = new SqlCommand("SELECT COUNT(Id) as idP FROM Pagamentos WHERE DATEADD(wk, DATEDIFF(wk, 0, GETDATE()),0) = DATEADD(wk, DATEDIFF(wk, 0, Data_Pagamento),0) AND DATEADD(wk, DATEDIFF(wk, 0, Data_Pagamento),0) < GETDATE()", cn.connect());
            drr = cmm.ExecuteReader();
            if (drr.Read())
                this.lblProduVS.Text = drr["idP"].ToString();
            drr.Close();

            //PRODUTOS VENDIDOS DURANTE O MÊS
            cmm = new SqlCommand("SELECT COUNT(Pagamentos.id) as idP FROM Pagamentos WHERE DATEADD(mm, DATEDIFF(mm, 0, GETDATE()),0) = DATEADD(mm, DATEDIFF(mm, 0, Data_Pagamento), 0)", cn.connect());
            drr = cmm.ExecuteReader();
            if (drr.Read())
                this.lblProdVM.Text = drr["idP"].ToString();
            drr.Close();

            if (vf != 0)
            {
                SqlDataAdapter dr = new SqlDataAdapter("SELECT Quantidade_Stock, Nome_Produto as Produto FROM Produtos WHERE Status != 0", cn.connect());
                DataSet dst = new DataSet();

                dr.Fill(dst, "Quantidade_Stock");
                grafic.DataSource = dst.Tables["Quantidade_Stock"];
                Series series = grafic.Series["Series1"];

                series.ChartType = SeriesChartType.Doughnut;
                series.Name = "Produtos";

                var ch = grafic;
                ch.Series[series.Name].XValueMember = "Produto";
                ch.Series[series.Name].YValueMembers = "Quantidade_Stock";

                ch.Series[0].IsValueShownAsLabel = true;
                //ch.Series[0].LegendText = "#VALX (#PERCENT)";
                ch.Series[0].LegendText = "#VALX";

            }
            else
            {
                this.lblArtigos.Visible = true;
                this.lblArtigos.AutoSize = false;
                this.lblArtigos.Dock = DockStyle.Fill;
                this.lblArtigos.ForeColor = Color.DimGray;
                this.lblArtigos.TextAlign = ContentAlignment.MiddleCenter;
                this.lblArtigos.Text = "Não existe produtos cadastrados.";
            }
            cn.connect().Close();
        }

        private void data_Tick(object sender, EventArgs e)
        {

        }

        private void lblArtigos_Click(object sender, EventArgs e)
        {

        }
    }
}
