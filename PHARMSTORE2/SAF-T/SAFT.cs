using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PHARMSTORE2.SAF_T
{
    public partial class SAFT : Form
    {
        public SAFT()
        {
            InitializeComponent();
        }

        private void btnSaft_Click(object sender, EventArgs e)
        {
            lblSMS.Visible = true;
            SAF_T.xmlFile fl = new xmlFile();

            if (!Directory.Exists("C:\\saft_file"))
                Directory.CreateDirectory("C:\\saft_file");

            fl.saveXML(dtInit.Value.ToString("yyyy-MM-dd"), dtEnd.Value.ToString("yyyy-MM-dd"));
            timerBar.Start();
        }

        private void SAFT_Load(object sender, EventArgs e)
        {
            this.dtEnd.Value = DateTime.Now;
            this.dtInit.Value = DateTime.Now;
        }

        private void timerBar_Tick(object sender, EventArgs e)
        {
            if (this.barP.Value < 100)
                this.barP.Value += 4;
            else
            {
                this.timerBar.Stop();
                MessageBox.Show("Ficheiro \'SAFT-(AO)\' exportado com sucesso!", "SAFT Salvo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.lblSMS.Text = "Ficheiro gerado e salvo em: C:\\saft_file";
            }
        }
    }
}
