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
    public partial class FacturaType : Form
    {
        public FacturaType()
        {
            InitializeComponent();
        }

        private int tp;
        public int getTP()
        {
            return tp;
        }

        public void setTP(int tp)
        {
            this.tp = tp;
        }

        private void btnMnF_Click(object sender, EventArgs e)
        {
            this.setTP(0);
            this.Close();
        }

        private void btnMF_Click(object sender, EventArgs e)
        {
            this.setTP(1);
            this.Close();
        }
    }
}
