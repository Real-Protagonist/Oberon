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
using System.Globalization;

namespace PHARMSTORE2
{
    public partial class Lucros : Form
    {
        Connect cn = new Connect();

        public Lucros()
        {
            InitializeComponent();

            this.cbMes.SelectedIndex = DateTime.Now.Month - 1;
            this.dtInicio.Value = DateTime.Now;
            this.dtFim.Value = DateTime.Now;

            for (int i = DateTime.Now.Year; i > 2020; i--)
                this.cbAno.Items.Add(i.ToString());
            this.cbAno.SelectedIndex = 0;
        }

        private void Lucros_Load(object sender, EventArgs e)
        {
            this.cbPeriodo_SelectedIndexChanged(sender, e);
            cn.connect().Open();
            SqlCommand cm = new SqlCommand();
            SqlCommand cc = new SqlCommand();
            SqlCommand cc1 = new SqlCommand();
            SqlCommand cc2 = new SqlCommand();
            SqlCommand cc3 = new SqlCommand();
            SqlCommand cc4 = new SqlCommand();
            SqlCommand cc5 = new SqlCommand();

            if (this.cbPeriodo.SelectedIndex == 0)
            {
                int ms = this.cbMes.SelectedIndex + 1;
                String msn = "";
                if (ms < 10)
                    msn = ("0" + ms);
                else
                    msn = ms.ToString();

                cm = new SqlCommand("SELECT SUM(Montante) as vla FROM GASTOS WHERE Razao LIKE 'Alimentação' AND Data LIKE '" + (this.cbAno.Text + "-" + msn) + "%'", cn.connect());
                cc = new SqlCommand("SELECT SUM(Montante) as vla FROM GASTOS WHERE Razao LIKE 'Transporte' AND Data LIKE '" + (this.cbAno.Text + "-" + msn) + "%'", cn.connect());
                cc1 = new SqlCommand("SELECT SUM(Montante) as vla FROM GASTOS WHERE Razao LIKE 'Energia' AND Data LIKE '" + (this.cbAno.Text + "-" + msn) + "%'", cn.connect());
                cc2 = new SqlCommand("SELECT SUM(Montante) as vla FROM GASTOS WHERE Razao LIKE 'Outro' AND Data LIKE '" + (this.cbAno.Text + "-" + msn) + "%'", cn.connect());
                cc3 = new SqlCommand("SELECT SUM(Montante) as vla FROM GASTOS WHERE Razao LIKE 'Renda' AND Data LIKE '" + (this.cbAno.Text + "-" + msn) + "%'", cn.connect());
                cc4 = new SqlCommand("SELECT SUM(Montante) as vla FROM GASTOS WHERE Data LIKE '" + (this.cbAno.Text + "-" + msn) + "%'", cn.connect());
                cc5 = new SqlCommand("SELECT SUM(Valor_Pagar) as vla, SUM(Total_Desconto) as vls, SUM(Total_Imposto) as vli, SUM(id_compra) as vlc FROM Pagamentos, Compras WHERE Data_Compra LIKE '" + (this.cbAno.Text + "-" + msn) + "%' AND Data_Pagamento LIKE '" + (this.cbAno.Text + "-" + msn) + "%'", cn.connect());
            }
            if (this.cbPeriodo.SelectedIndex == 1)
            {
                cm = new SqlCommand("SELECT SUM(Montante) as vla FROM GASTOS WHERE Razao LIKE 'Alimentação' AND Data >= '" + this.dtInicio.Value.ToString("yyyy-MM-dd") + "' AND Data <= '" + this.dtFim.Value.ToString("yyyy-MM-dd") + "'", cn.connect());
                cc = new SqlCommand("SELECT SUM(Montante) as vla FROM GASTOS WHERE Razao LIKE 'Transporte' AND Data >= '" + this.dtInicio.Value.ToString("yyyy-MM-dd") + "' AND Data <= '" + this.dtFim.Value.ToString("yyyy-MM-dd") + "'", cn.connect());
                cc1 = new SqlCommand("SELECT SUM(Montante) as vla FROM GASTOS WHERE Razao LIKE 'Energia' AND Data >= '" + this.dtInicio.Value.ToString("yyyy-MM-dd") + "' AND Data <= '" + this.dtFim.Value.ToString("yyyy-MM-dd") + "'", cn.connect());
                cc2 = new SqlCommand("SELECT SUM(Montante) as vla FROM GASTOS WHERE Razao LIKE 'Outro' AND Data >= '" + this.dtInicio.Value.ToString("yyyy-MM-dd") + "' AND Data <= '" + this.dtFim.Value.ToString("yyyy-MM-dd") + "'", cn.connect());
                cc3 = new SqlCommand("SELECT SUM(Montante) as vla FROM GASTOS WHERE Razao LIKE 'Renda' AND Data >= '" + this.dtInicio.Value.ToString("yyyy-MM-dd") + "' AND Data <= '" + this.dtFim.Value.ToString("yyyy-MM-dd") + "'", cn.connect());
                cc4 = new SqlCommand("SELECT SUM(Montante) as vla FROM GASTOS WHERE Data >= '" + this.dtInicio.Value.ToString("yyyy-MM-dd") + "' AND Data <= '" + this.dtFim.Value.ToString("yyyy-MM-dd") + "'", cn.connect());
                cc5 = new SqlCommand("SELECT SUM(Valor_Pagar) as vla, SUM(Total_Desconto) as vls, SUM(Total_Imposto) as vli, SUM(id_compra) as vlc FROM Pagamentos, Compras WHERE Data_Compra >= '" + this.dtInicio.Value.ToString("yyyy-MM-dd") + "' AND Data_Pagamento <= '" + this.dtFim.Value.ToString("yyyy-MM-dd") + "'", cn.connect());
            }
            if (this.cbPeriodo.SelectedIndex == 2)
            {
                cm = new SqlCommand("SELECT SUM(Montante) as vla FROM GASTOS WHERE Razao LIKE 'Alimentação' AND Data LIKE '" + (this.cbAno.Text) + "%'", cn.connect());
                cc = new SqlCommand("SELECT SUM(Montante) as vla FROM GASTOS WHERE Razao LIKE 'Transporte' AND Data LIKE '" + (this.cbAno.Text) + "%'", cn.connect());
                cc1 = new SqlCommand("SELECT SUM(Montante) as vla FROM GASTOS WHERE Razao LIKE 'Energia' AND Data LIKE '" + (this.cbAno.Text) + "%'", cn.connect());
                cc2 = new SqlCommand("SELECT SUM(Montante) as vla FROM GASTOS WHERE Razao LIKE 'Outro' AND Data LIKE '" + (this.cbAno.Text) + "%'", cn.connect());
                cc3 = new SqlCommand("SELECT SUM(Montante) as vla FROM GASTOS WHERE Razao LIKE 'Renda' AND Data LIKE '" + (this.cbAno.Text) + "%'", cn.connect());
                cc4 = new SqlCommand("SELECT SUM(Montante) as vla FROM GASTOS WHERE Data LIKE '" + (this.cbAno.Text) + "%'", cn.connect());
                cc5 = new SqlCommand("SELECT SUM(Valor_Pagar) as vla, SUM(Total_Desconto) as vls, SUM(Total_Imposto) as vli, SUM(id_compra) as vlc FROM Pagamentos, Compras WHERE Data_Compra LIKE '" + (this.cbAno.Text) + "%' AND Data_Pagamento LIKE '" + (this.cbAno.Text) + "%'", cn.connect());
            }
            SqlDataReader dr = cm.ExecuteReader();
            if (dr.Read())
                if (!String.IsNullOrEmpty(dr["vla"].ToString()))
                    this.txtAliment.Text = double.Parse(dr["vla"].ToString()).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
            dr.Close();

            dr = cc.ExecuteReader();
            if (dr.Read())
                if (!String.IsNullOrEmpty(dr["vla"].ToString()))
                    this.txtTrans.Text = double.Parse(dr["vla"].ToString()).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
            dr.Close();

            dr = cc1.ExecuteReader();
            if (dr.Read())
                if (!String.IsNullOrEmpty(dr["vla"].ToString()))
                    this.txtEnerg.Text = double.Parse(dr["vla"].ToString()).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
            dr.Close();

            dr = cc2.ExecuteReader();
            if (dr.Read())
                if (!String.IsNullOrEmpty(dr["vla"].ToString()))
                    this.txtOutG.Text = double.Parse(dr["vla"].ToString()).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
            dr.Close();

            dr = cc3.ExecuteReader();
            if (dr.Read())
                if (!String.IsNullOrEmpty(dr["vla"].ToString()))
                    this.txtRenda.Text = double.Parse(dr["vla"].ToString()).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
            dr.Close();

            dr = cc4.ExecuteReader();
            if (dr.Read())
                if (!String.IsNullOrEmpty(dr["vla"].ToString()))
                    this.txtTotG.Text = double.Parse(dr["vla"].ToString()).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
            dr.Close();

            //VENDAS

            dr = cc5.ExecuteReader();
            if (dr.Read())
            {
                if (!String.IsNullOrEmpty(dr["vla"].ToString()))
                    this.txtVenda.Text = double.Parse(dr["vla"].ToString()).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
                if (!String.IsNullOrEmpty(dr["vls"].ToString()))
                    this.txtDesc.Text = double.Parse(dr["vls"].ToString()).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
                if (!String.IsNullOrEmpty(dr["vli"].ToString()))
                    this.txtImpost.Text = double.Parse(dr["vli"].ToString()).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
                if (!String.IsNullOrEmpty(dr["vlc"].ToString()))
                    this.txtTotPVend.Text = double.Parse(dr["vlc"].ToString()).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
            }
            dr.Close();

                this.txtToVP.Text = double.Parse(this.txtVenda.Text.ToString()).ToString("N2");
                if ((double.Parse(this.txtToVP.Text) > double.Parse(this.txtTotG.Text)))
                    this.txtLiq.Text = double.Parse((double.Parse(this.txtToVP.Text) - double.Parse(this.txtTotG.Text)).ToString()).ToString("N2");
                else
                    this.txtLiq.Text = 0.ToString("N2");
            cn.connect().Close();
        }

        private void cbPeriodo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.cbPeriodo.SelectedIndex != 0)
                this.cbMes.Enabled = false;
            else
                this.cbMes.Enabled = true;

            if (this.cbPeriodo.SelectedIndex != 1)
            {
                this.dtFim.Enabled = false;
                this.dtInicio.Enabled = false;
            }
            else
            {
                this.dtFim.Enabled = true;
                this.dtInicio.Enabled = true;
            }

            if (this.cbPeriodo.SelectedIndex != 2)
                this.cbAno.Enabled = false;
            else
                this.cbAno.Enabled = true;
        }

        private void btnSerc_Click(object sender, EventArgs e)
        {
            this.Lucros_Load(sender, e);
        }

        private void cbPeriodo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            this.Lucros_Load(sender, e);
        }
    }
}
