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
using Dapper;
using PharmStore;

namespace PHARMSTORE2
{
    public partial class Vendas : Form
    {
        public Vendas()
        {
            InitializeComponent();
        }

        Connect cn = new Connect();

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            cn.connect().Open();
            int vf = 0;
            string str = "SELECT Produtos.Id as codigo_pro, Codigo_Barra as codigo, IVA as iva, Compras.Desconto as desconto, Nome_Produto as produto, Compras.quantidade as quantidade, Total_Imposto as troco, Valor_Pagar as VP, Produtos.preco_iva as preco, Data_Compra as dt_vencimento, Categoria as tipo, Cliente_Final as cliente, ft.Numero_Factura as nif FROM Compras INNER JOIN Produtos ON Produtos.id = Compras.id_Produto INNER JOIN Pagamentos as pg ON pg.id = Compras.Pagamento_id INNER JOIN Categorias ON Categorias.id_categoria = Produtos.Tipo_Produto INNER JOIN Factura AS ft ON ft.pagamento_id = pg.id WHERE Data_Compra >= '" + this.dtInicio.Value.ToString("yyyy-MM-dd") + "' AND Data_Compra <= '" + this.dtFim.Value.ToString("yyyy-MM-dd") + "'";
            SqlCommand cm = new SqlCommand(str, cn.connect());
            SqlDataReader dr = cm.ExecuteReader();
            if (dr.Read())
                vf = 1;
            dr.Close();

            if (vf != 0)
            {
                this.listaBindingSource.DataSource = cn.connect().Query<Lista>(str, commandType: CommandType.Text);
                this.dgtProdutos.Refresh();
                //for (int i = 0; i < this.dgtProdutos.Rows.Count; i++)
                //{
                //    this.dgtProdutos.Rows[i].Cells[5].Value = (int.Parse(this.dgtProdutos.Rows[i].Cells[3].Value.ToString()) * double.Parse(this.dgtProdutos.Rows[i].Cells[4].Value.ToString()));
                //    this.dgtProdutos.Rows[i].Cells[7].Value = (int.Parse(this.dgtProdutos.Rows[i].Cells[5].Value.ToString()) * double.Parse(this.dgtProdutos.Rows[i].Cells[6].Value.ToString()));
                //    this.dgtProdutos.Rows[i].Cells[9].Value = ((int.Parse(this.dgtProdutos.Rows[i].Cells[5].Value.ToString()) + double.Parse(this.dgtProdutos.Rows[i].Cells[7].Value.ToString())) - int.Parse(this.dgtProdutos.Rows[i].Cells[8].Value.ToString()));
                //    this.dgtProdutos.Rows[i].Cells[11].Value = (int.Parse(this.dgtProdutos.Rows[i].Cells[10].Value.ToString()) - double.Parse(this.dgtProdutos.Rows[i].Cells[9].Value.ToString()));
                //}
                //this.dgtProdutos.Refresh();
            }
            else
            {
                dgtProdutos.Rows.Clear();
                MessageBox.Show("Não foi encontrado nenhum registo!", "Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            cn.connect().Close();
        }

        private void Vendas_Load(object sender, EventArgs e)
        {
            dtInicio.Value  = DateTime.Now;
            dtFim.Value     = DateTime.Now;
        }
    }
}
