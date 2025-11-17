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
    public partial class LICENSE : Form
    {
        Connect cn = new Connect();
        SqlCommand cmm;

        public LICENSE()
        {
            InitializeComponent();
        }

        private void txtLicense_Enter(object sender, EventArgs e)
        {
            this.txtLicense.BackColor = Color.White;
        }

        private void txtLicense_Leave(object sender, EventArgs e)
        {
            this.txtLicense.BackColor = Color.FromArgb(194, 214, 234);
        }

        private void LICENSE_Load(object sender, EventArgs e)
        {
            if (vrfL() > 30)
            {
                this.closAll();
                this.txtLicense.Text = "Produto Licenciado";
            }
        }

        public int vrfL()
        {
            int n = 0;
            cn.con().Open();
            SqlCommand cm = new SqlCommand("UPDATE SYST SET Update_Date = GETDATE() WHERE Active = 1", cn.con());
            cm.ExecuteNonQuery();
            cm = new SqlCommand("SELECT (DATEDIFF(dd, Update_Date, Data_Remainning)) as dtr FROM SYST WHERE Active = '1'", cn.con());
            //cm = new SqlCommand("SELECT CAST(DATEADD(dd, DATEDIFF(dd, 0, Data_Remainning), 0) - DATEADD(dd, DATEDIFF(dd, 0, Update_Date), 0) AS INT) as dtr FROM SYST WHERE Active = 1", cn.con());
            SqlDataReader dr = cm.ExecuteReader();
            if (dr.Read())
                n = int.Parse(dr["dtr"].ToString());
            dr.Close();
            cn.con().Close();
            return n;
        }

        private void txtLicense_OnValueChanged(object sender, EventArgs e)
        {
            //if (this.txtLicense.Text.Count<char>() == 5)
            //    this.txtLicense.Text += "-";
            //MessageBox.Show(this.txtLicense.Text.Count<char>().ToString());
        }
        Timer tm;
        int pl;
        private void btnValidar_Click(object sender, EventArgs e)
        {
            this.lblExec.Top = 256;
            pl = 2;
            if (!String.IsNullOrWhiteSpace(this.txtLicense.Text))
                try
                {
                    cn.con().Open();
                    SqlParameterCollection sp = new SqlCommand().Parameters;
                    sp.Add(new SqlParameter("@LICENCE", this.txtLicense.Text));
                    cmm = cn.con().CreateCommand();
                    cmm.CommandType = CommandType.StoredProcedure;
                    cmm.CommandText = "SEL";
                    cmm.CommandTimeout = 7200;
                    foreach (SqlParameter sqp in sp)
                        cmm.Parameters.Add(new SqlParameter(sqp.ParameterName, sqp.Value));
                    try
                    {
                        int n = 0;
                        if (int.TryParse(cmm.ExecuteScalar().ToString(), out n))
                        {
                            SqlCommand cm = new SqlCommand("UPDATE SYST SET Active = 0 WHERE Active = 1", cn.con());
                            cm.ExecuteNonQuery();

                            n = int.Parse(cmm.ExecuteScalar().ToString());
                            if (n != 0)
                            {
                                cmm.Parameters.Clear();
                                sp.Clear();
                                sp.Add(new SqlParameter("@DT_RM", DateTime.Now.ToString("yyyy-MM-dd")));
                                sp.Add(new SqlParameter("@DT_UPD", DateTime.Now.ToString("yyyy-MM-dd")));
                                sp.Add(new SqlParameter("@LICENCE", this.txtLicense.Text));
                                sp.Add(new SqlParameter("@STAT", 1));
                                sp.Add(new SqlParameter("@Act", 1));
                                cmm.CommandText = "UPLICENCE";
                                cmm.CommandTimeout = 7200;
                                foreach (SqlParameter sqp in sp)
                                    cmm.Parameters.Add(new SqlParameter(sqp.ParameterName, sqp.Value));
                                cmm.ExecuteScalar();

                                sp.Clear();
                                cmm.Parameters.Clear();
                                sp.Add(new SqlParameter("@LICENCE", this.txtLicense.Text));
                                cmm = cn.con().CreateCommand();
                                cmm.CommandType = CommandType.StoredProcedure;
                                cmm.CommandText = "SELIS";
                                cmm.CommandTimeout = 7200;
                                foreach (SqlParameter sqp in sp)
                                    cmm.Parameters.Add(new SqlParameter(sqp.ParameterName, sqp.Value));

                                if (int.TryParse(cmm.ExecuteScalar().ToString(), out n))
                                {
                                    this.closAll();
                                    MessageBox.Show("Produto licenciado!\nO Software irá reiniciar para implementar as alterações.", "Reiniciar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    Application.Restart();
                                }
                            }
                        }
                    }
                    catch (NullReferenceException)
                    {
                        tm = new Timer();
                        this.lblExec.Visible = true;
                        tm.Tick += new EventHandler(move);
                        tm.Interval = 2;
                        tm.Start();
                    }
                }
                finally
                {
                    cn.con().Close();
                }
        }

        private void closAll()
        {
            this.lblExec.Visible = false;
            this.txtLicense.ForeColor = Color.White;
            this.txtLicense.Enabled = false;
            this.btnValidar.Enabled = false;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void exc_Tick(object sender, EventArgs e)
        {
        } 

        void move (object sd, EventArgs d)
        {
            this.lblExec.Top -= pl;
            if (this.lblExec.Top < 234)
            {
                tm.Stop();
                pl = 2;
            }
        }
    }
}
