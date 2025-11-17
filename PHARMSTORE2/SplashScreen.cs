using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PHARMSTORE2
{
    public partial class SplashScreen : Form
    {
        public SplashScreen()
        {
            InitializeComponent();
            //this.panel1.BackColor = Color.FromArgb(10, 20, 0, 0);
        }

        private void pictureBox18_Click(object sender, EventArgs e)
        {

        }

        int n, nv;
        String l = "", ll = "Carregando.";

        private void timerSp_Tick(object sender, EventArgs e)
        {
            if (panelPro.Width < panelPro.MaximumSize.Width)
            {
                nv += 2;
                if (nv < 50)
                    panelPro.Width += 4;
                if (nv >= 100 && nv < 210)
                {
                    ll = "Estabelecendo conexões";
                    panelPro.Width += 8;
                }
                else
                    ll = "Carregando.";
                if (nv > 260)
                    panelPro.Width += 4;
            }
            else
            {
                timerSp.Stop();
                timerload.Stop();
            }
        }

        private void timerload_Tick(object sender, EventArgs e)
        {
            if (n < 3)
            {
                l += ".";
                n++;
            }
            else
            {
                l = "";
                n = 0;
            }
            lblLoad.Text = ll + l;
        }

        private void SplashScreen_Load(object sender, EventArgs e)
        {
            timerSp.Start();
            timerload.Start();
        }
    }
}
