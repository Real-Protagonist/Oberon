using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PHARMSTORE2;
using GESTFARMA_TEST;

namespace PHARMSTORE2
{
    public partial class FREmited : Form
    {
        public FREmited()
        {
            InitializeComponent();
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(this.txtNR.Text))
            {
                MessageBox.Show("Informe o número do Recíbo.", "Campo Vazio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Form1.nm = 0;
            }
            else
            {
                ModalF.setTxt(this.txtNR.Text);
                this.Hide();
                Form1.nm = 1;
            }
        }

        private void FREmited_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form1.nm = 0;
        }

        private void txtNR_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.Handled = (e.KeyChar == (char)Keys.Enter))
                this.btnConfirmar_Click(sender, e);
        }
    }
}
