using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Dapper;
using IMPAL;
using PharmStore;
using System.Data.SqlClient;

namespace PHARMSTORE2
{
    public partial class Gastos : Form
    {
        Connect cn = new Connect();

        public Gastos()
        {
            InitializeComponent();
            this.dtGast.Value = DateTime.Now;
            this.dtGstFin.Value = DateTime.Now;
        }

        private void Gastos_Load(object sender, EventArgs e)
        {
            this.cbPeriodo_SelectedIndexChanged(sender, e);
            cn.connect().Open();
            string str = "";
                if (this.cbPeriodo.SelectedIndex == 0)
                    str = "SELECT Gastos.id as codigo, Razao as produto, Obs as fornecedor, Montante as VP, Data as dt_Vencimento FROM GASTOS INNER JOIN Usuarios ON Usuarios.id_funcionario = GASTOS.Funcionario WHERE Data LIKE '" + DateTime.Now.ToString("yyyy-MM-dd") + "'";
                else if (this.cbPeriodo.SelectedIndex == 1)
                    str = "SELECT Gastos.id as codigo, Razao as produto, Obs as fornecedor, Montante as VP, Data as dt_Vencimento FROM GASTOS INNER JOIN Usuarios ON Usuarios.id_funcionario = GASTOS.Funcionario WHERE Data LIKE '" + this.dtGast.Value.ToString("yyyy-MM-dd") + "'";
                else if (this.cbPeriodo.SelectedIndex == 2)
                    str = "SELECT Gastos.id as codigo, Razao as produto, Obs as fornecedor, Montante as VP, Data as dt_Vencimento FROM GASTOS INNER JOIN Usuarios ON Usuarios.id_funcionario = GASTOS.Funcionario WHERE Data >= '" + this.dtGast.Value.ToString("yyyy-MM-dd") + "' AND Data <= '" + this.dtGstFin.Value.ToString("yyyy-MM-dd") + "'";

            this.listaBindingSource.DataSource = cn.connect().Query<Lista>(str, commandType: CommandType.Text);
            this.dgGastos.Refresh();
            cn.connect().Close();

            double vl = 0;
            if (this.dgGastos.Rows.Count > 0)
                for (int i = 0; i < dgGastos.Rows.Count; i++)
                    vl += double.Parse(this.dgGastos.Rows[i].Cells[3].Value.ToString());
            this.lblTot.Text = vl.ToString("N2");

            this.dgGastos.MouseClick += new MouseEventHandler(this.right_click);
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (!String.IsNullOrWhiteSpace(this.txtMount.Text))
                try
                {
                    cn.connect().Open();
                    //for (int i = 0; i <= 500; i++)
                    //{
                        String vl = double.Parse(this.txtMount.Text.ToString()).ToString("N2");
                        SqlCommand cm = new SqlCommand("INSERT INTO Gastos VALUES ('" + this.cbTipo.Text + "', '" + this.txtObs.Text + "', '" + this.txtMount.Text.ToString() + "', '" + DateTime.Now.ToString("yyyy-MM-dd") + "', '" + Login1.nd + "')", cn.connect());
                    //    cm.ExecuteNonQuery();
                    //}
                    if (cm.ExecuteNonQuery() > 0)
                        MessageBox.Show("Saída Confirmada!");
                }
                catch (SqlException)
                {
                    MessageBox.Show("Possível erro na conexão com o Banco de Dados.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    cn.connect().Close();
                    this.Gastos_Load(sender, e);
                }
            else
                MessageBox.Show("Nenhum informação introduzido.", "Campos Vazios", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private void btnSerc_Click(object sender, EventArgs e)
        {
            this.Gastos_Load(sender, e);
        }

        private void cbPeriodo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.cbPeriodo.SelectedIndex == 0)
            {
                this.dtGast.Enabled = false;
                this.dtGstFin.Enabled = false;
            }
            else if (this.cbPeriodo.SelectedIndex == 1)
            {
                this.dtGast.Enabled = true;
                this.dtGstFin.Enabled = false;
            }
            else if (this.cbPeriodo.SelectedIndex == 2)
            {
                this.dtGstFin.Enabled = true;
                this.dtGast.Enabled = true;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Cancelar a saída?", "Cancelar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.txtMount.Text = "0,00";
                this.txtObs.Clear();
            }
        }

        private void right_click(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                ContextMenuStrip ctm = new ContextMenuStrip();
                int pos_xy = this.dgGastos.HitTest(e.X, e.Y).RowIndex;
                ctm.BackColor = Color.FromArgb((02), (222), (112), (22));
                if (pos_xy >= 0)
                {
                    ctm.Items.Add("Editar", Properties.Resources.edit_property_2);
                    ctm.Items.Add("Eliminar", Properties.Resources.icodelete);
                    ctm.Show(this.dgGastos, new Point(e.X, e.Y));
                }
                ctm.ItemClicked += new ToolStripItemClickedEventHandler(this.ctm_item_sel);
            }
        }

        private void ctm_item_sel(object sender, ToolStripItemClickedEventArgs e)
        {
            if (e.ClickedItem.Text.ToString() == "Eliminar")
                this.dgGastos.CurrentRow.Visible = false;
            if (e.ClickedItem.Text.ToString() == "Editar")
                this.dgGastos.Enabled = true;
        }
    }
}
