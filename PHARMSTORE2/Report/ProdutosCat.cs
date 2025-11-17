using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PHARMSTORE2.Report
{
    public partial class ProdutosCat : Form
    {
        public ProdutosCat()
        {
            InitializeComponent();
        }

        private void ProdutosCat_Load(object sender, EventArgs e)
        {
            this.Produtos.ShowBackButton = false;
            this.Produtos.ShowStopButton = false;
            this.Produtos.ShowZoomControl = false;
            this.Produtos.ShowFindControls = false;
            this.Produtos.ShowRefreshButton = false;
            this.Produtos.ShowDocumentMapButton = false;
            this.Produtos.ShowPageNavigationControls = false;

            this.Produtos.RefreshReport();
        }
    }
}
