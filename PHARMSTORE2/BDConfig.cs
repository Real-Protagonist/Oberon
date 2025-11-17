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

namespace PHARMSTORE2
{
    public partial class BDConfig : Form
    {
        Connect cn = new Connect();
        public BDConfig()
        {
            InitializeComponent();
        }

        private void cbTipoBD_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.cbTipoBD.SelectedIndex == 0)
            {
                this.txtBdServer.Enabled = false;
                this.txtBdServer.Text = "Banco de Dados Local";
            }
            else
            {
                this.txtBdServer.Enabled = true;
                this.txtBdServer.Clear();
            }
        }

        private void BDConfig_Load(object sender, EventArgs e)
        {
            this.cbTipoBD.SelectedIndex = 0;
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            cn.con().Open();
            SqlCommand cm = new SqlCommand("UPDATE DBCONF SET db_server = '" + cbTipoBD.SelectedText + "', server_site = '" + txtBdServer.Text + "'", cn.con());
            cm.ExecuteNonQuery();
            cn.con().Close();
        }
    }
}
