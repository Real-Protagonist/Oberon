using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmStore
{
    public partial class ModalNot : Form
    {
        public ModalNot()
        {
            InitializeComponent();
        }
        public static int pnt, tp;

        private void ModalNot_Load(object sender, EventArgs e)
        {
            preencha();
        }

        private void preencha()
        {
            UserControl1[] usc = new UserControl1[3];
            StockEmp[] stp = new StockEmp[1];

            //for (int i = 0; i < 3; i++)
            if (pnt != 0)
            {
                usc[0] = new UserControl1();
                this.mainPal.Controls.Add(usc[0]);
                this.Height += 54;

            }
            if (tp == 2)
            { 
                stp[0] = new StockEmp();
                this.mainPal.Controls.Add(stp[0]);
            }
        }
    }
}
