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
using GESTFARMA_TEST;

namespace PHARMSTORE2
{
    public partial class ModalF : Form
    {
        Connect cn = new Connect();

        public ModalF()
        {
            InitializeComponent();
        }

        private static String txto;
        private int pn;

        public static String getTxt()
        {
            return txto;
        }
        
        public static void setTxt(String txt)
        {
            txto = txt;
        }

        private void tm_Tick(object sender, EventArgs e)
        {
            this.pn += 5;
            if (this.pn == 100)
            {
                cn.connect().Open();
                SqlCommand cm = new SqlCommand("SELECT * FROM Factura WHERE Numero_Factura LIKE '" + getTxt() + "'", cn.connect());
                SqlDataReader dr = cm.ExecuteReader();
                if (dr.Read())
                {
                    dr.Close();
                    tm.Stop();
                    FREmited fr = new FREmited();
                    fr.Close();
                    Form1.nm1 = 1;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Recíbo não encontrado.", "Resultado de Pesquisa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Form1.nm1 = 0;
                    tm.Stop();
                    this.Close();
                }
                cn.connect().Close();
            }
        }

        private void ModalF_Load(object sender, EventArgs e)
        {
            this.tm.Start();
        }
    }
}
