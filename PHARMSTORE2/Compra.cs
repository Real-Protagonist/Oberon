using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using Dapper;
using GESTFARMA_TEST;
using PHARMSTORE2;
using System.Globalization;
using IMPAL;

namespace PharmStore
{
    public partial class Compra : MaterialSkin.Controls.MaterialForm
    {
        Connect cn = new Connect();
        SqlCommand cmm;
        SqlDataReader dr;
        private double valorP, valor, valorCl = 1, auxV;
        private string str, prod;
        private int qtS, idC, idP, idPG;
        private float prc;
        NumberFormatInfo nbf = new CultureInfo("en-US").NumberFormat;
        CultureInfo cf = new CultureInfo("pt-PT");

        public Compra()
        {
            InitializeComponent();

            MaterialSkin.MaterialSkinManager mst = MaterialSkin.MaterialSkinManager.Instance;
            mst.AddFormToManage(this);
            mst.Theme = MaterialSkin.MaterialSkinManager.Themes.DARK;
            mst.ColorScheme = new MaterialSkin.ColorScheme(MaterialSkin.Primary.Grey700, MaterialSkin.Primary.Grey700, MaterialSkin.Primary.Blue400, MaterialSkin.Accent.Cyan100, MaterialSkin.TextShade.BLACK);
            this.txtCod.Focus();
            this.txtCod.SelectAll();
            this.lblDeconto.Text = "0,00";
            lblTroco.Text = "0,00";

            cf.NumberFormat.NumberDecimalSeparator = ".";
            cf.NumberFormat.NumberGroupSeparator = "";
        }

        #region shadow
        //private const int sd = 0x00020000;

        //protected override CreateParams CreateParams
        //{
        //    get
        //    {
        //        CreateParams cp = base.CreateParams;
        //        cp.ClassStyle = sd;
        //        return cp;
        //    }
        //}
        #endregion

        private void btnCompra_Click(object sender, EventArgs e)
        {
            LICENSE lc = new LICENSE();

            if (lc.vrfL() > 0)
            {
                if (this.dgCompra.Rows.Count == 0)
                    MessageBox.Show("Não existe compra!", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                {
                    int vP = 0, vVl = 0, vCl = 0;
                    float pr = 0, iv = 0;
                    String prodNome = "";
                    qtS = 0;
                    cn.connect().Open();
                    cmm = new SqlCommand("SELECT COUNT(Id) as idCOUNT FROM Produtos WHERE Status = 1", cn.connect());
                    dr = cmm.ExecuteReader();
                    if (dr.Read())
                        idC = int.Parse(dr["idCOUNT"].ToString());
                    dr.Close();

                    if (this.txtValorPago.Enabled != false)
                        if (!String.IsNullOrEmpty(this.txtValorPago.Text))
                        {
                            this.lblErroValor.Text = "";
                            vVl = 1;
                        }
                        else
                            this.lblErroValor.Text = "Preencha o campo.";
                    else
                        vVl = 1;

                    if (!String.IsNullOrEmpty(this.txtCliente.Text))
                    {
                        this.lblErroCliente.Text = "";
                        vCl = 1;
                    }
                    else
                        this.lblErroCliente.Text = "Preencha o campo.";

                    if (cbPagamento.selectedIndex == 0)
                    {
                        MessageBox.Show("Seleccione o meio de pagamento para concluir a venda!", "Meio de Pagamento", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        vCl = 0;
                    }
                    else if (cbMoeda.selectedIndex == 0)
                    {
                        MessageBox.Show("Seleccione a moeda de pagamento para concluir a venda!", "Moeda de Pagamento", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        vCl = 0;
                    }

                    if (vVl != 0 && vCl != 0)
                    {
                        for (int i = 1; i <= idC; i++)
                        {
                            vP = 0;
                            cmm = new SqlCommand("SELECT preco, iva, Quantidade_Stock, Nome_Produto as pd, id as Pid FROM Produtos INNER JOIN Compras ON Compras.Id_Produto = Produtos.Id WHERE Produtos.Id = '" + i + "' AND Compras.Active = 1 AND Produtos.Status = 1", cn.connect());
                            dr = cmm.ExecuteReader();
                            if (dr.Read())
                            {
                                qtS = int.Parse(dr["Quantidade_Stock"].ToString());
                                prod = dr["Pid"].ToString();
                                prodNome = dr["pd"].ToString();
                                vP = 1;
                                pr = float.Parse(dr["preco"].ToString());
                                iv = float.Parse(dr["iva"].ToString());
                            }
                            dr.Close();

                            if (vP != 0)
                                for (int ii = 0; ii < this.dgCompra.Rows.Count; ii++)
                                    if (this.dgCompra.Rows[ii].Cells[1].Value.ToString() == prodNome)
                                    {
                                        prc += ((pr * iv) / 100) * int.Parse(this.dgCompra.Rows[ii].Cells[2].Value.ToString());
                                        qtS -= int.Parse(this.dgCompra.Rows[ii].Cells[2].Value.ToString());

                                        cmm = new SqlCommand("UPDATE Produtos SET Quantidade_Stock = '" + qtS + "' WHERE id = '" + prod + "' AND Status = 1", cn.connect());
                                        cmm.ExecuteNonQuery();
                                    }
                        }

                        for (int i = 0; i < this.dgvDesontos.Rows.Count; i++)
                        {
                            int ff = 0;
                            cmm = new SqlCommand("SELECT Id FROM Produtos WHERE Nome_Produto LIKE '" + this.dgvDesontos.Rows[i].Cells[0].Value + "'", cn.connect());
                            dr = cmm.ExecuteReader();
                            if (dr.Read())
                                if (!String.IsNullOrEmpty(dr["Id"].ToString()))
                                    ff = int.Parse(dr["Id"].ToString());
                            dr.Close();

                            if (ff != 0)
                            {
                                cmm = new SqlCommand("UPDATE Compras SET Desconto = '" + double.Parse(this.dgvDesontos.Rows[i].Cells[1].ToString()).ToString("N2", cf) + "' WHERE Id_Produto = '" + ff + "' AND Active = '" + 1 + "'", cn.connect());
                                cmm.ExecuteNonQuery();
                            }
                        }

                        cmm = new SqlCommand("UPDATE Compras SET Active = 0, Data_Compra = '" + DateTime.Now.ToString("yyyy-MM-dd") + "', Hora_Compra = '" + DateTime.UtcNow.ToString("HH:mm") + "' WHERE Active = '" + 1 + "'", cn.connect());
                        int n = cmm.ExecuteNonQuery();
                        if (n != 0)
                        {
                            cmm = new SqlCommand("UPDATE Pagamentos SET Total_Imposto = '" + this.prc.ToString("N2", cf) + "', Cliente_Final = '" + this.txtCliente.Text + "', Valor_Pagar = '" + double.Parse(this.lblValorPagar.Text).ToString("N2", cf) + "', Forma_Pagamento = '" + this.cbPagamento.selectedValue + "', Valor_Entregue = '" + double.Parse(this.lblValorPago.Text).ToString("N2", cf) + "', Total_Desconto = '" + double.Parse(this.lblDeconto.Text).ToString("N2", cf) + "', Troco = '" + double.Parse(this.lblTroco.Text).ToString("N2", cf) + "', Status_Pagamento = 0, Data_Pagamento = '" + DateTime.Now.ToString("yyyy-MM-dd") + "', Hora_Pagamento = '" + DateTime.Now.ToString("HH:mm:ss") + "' WHERE Status_Pagamento = '" + 1 + "' AND Funcionario = '" + Login1.nd + "'", cn.connect());
                            cmm.ExecuteNonQuery();

                            valor = 0;
                            
                            FacturaType ft = new FacturaType();
                            ft.ShowDialog();

                            if (ft.getTP() != 1)
                            {
                                FC fc = new PHARMSTORE2.FC();
                                fc.ShowDialog();
                            } 
                            else
                            {
                                FC2Form fc = new FC2Form();
                                fc.ShowDialog();
                            }

                            //LocalReport lcr = new LocalReport();
                            //lcr.ReportPath = Application.StartupPath + "FC2.rdlc";
                            //lcr.PrintToPrinter();
                            if (this.dgvProds.Controls.Count > 0)
                                this.dgvDesontos.Controls.RemoveAt(0);

                            this.txtCod.SelectAll();
                            this.ClearAll();
                            this.Compra_Load(sender, e);
                            dgvDesontos.Rows.Clear();
                        }
                    }
                    cn.connect().Close();
                }
            }
            else
                MessageBox.Show("O Software expirou!\nContacte o fornecedor para adquirir uma licença válida.", "Produto Expirado", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        #region delete all contents from the form
        private void ClearAll()
        {
            this.lblValorPagar.Text = 0.ToString();
            this.lblValorPago.Text  = 0.ToString();
            this.lblDeconto.Text    = 0.ToString();
            this.lblTroco.Text      = 0.ToString();
            this.dgCompra.Controls.Clear();
            this.ClearTextbox();
        }
        #endregion

        #region delete all textbox
        private void ClearTextbox()
        {
            this.txtQuantidade.Clear();
            this.txtValorPago.Clear();
            this.txtCliente.Clear();
            this.txtPreco.Clear();
            this.txtNome.Clear();
            this.txtTipo.Clear();
            this.txtCod.Clear();
            txtProduto.Clear();
        }
        #endregion

        private void preencha(String p, int tp, String pr)
        {
            this.txtNome.Text   = p.ToString();
            cmm = new SqlCommand("SELECT * FROM Categorias WHERE Id_categoria = '" + tp + "'", cn.connect());
            dr = cmm.ExecuteReader();
            if (dr.Read())
                this.txtTipo.Text   = dr["Categoria"].ToString();
            dr.Close();
            this.txtPreco.Text  = pr.ToString();
        }

        private void txtCod_TextChanged(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(this.txtCod.Text))
            {
                int qt = 0, vC = 0, pID = 0, n = 0, vfQ = 0;
                qtS = 0;
                float valor = 0;
                cn.connect().Open();
                cmm = new SqlCommand("SELECT Id, Nome_Produto, Tipo_Produto, Fornecedor_Produto, CAST(Preco as DECIMAL(10,2)) as Preco, CAST(Preco_IVA as DECIMAL(10,2)) as PrecoV, Quantidade_Stock FROM Produtos WHERE Codigo_Barra = '" + this.txtCod.Text + "' AND Status = 1", cn.connect());
                dr = cmm.ExecuteReader();
                if (dr.Read())
                {
                    String np = dr["Nome_Produto"].ToString();
                    int tp = int.Parse(dr["Tipo_Produto"].ToString());
                    String pr = dr["PrecoV"].ToString();
                    pID = int.Parse(dr["Id"].ToString());
                    qtS = int.Parse(dr["Quantidade_Stock"].ToString());
                    if (qtS != 0)
                        vfQ = 1;
                    vC = 1;
                    dr.Close();
                    preencha(np, tp, pr);
                }
                dr.Close();
                
                if (vfQ != 0)
                    if (vC != 0)
                        if (this.dgCompra.Rows.Count != 0)
                        {
                            int chk = 0;
                            for (int i = 0; i < this.dgCompra.Rows.Count; i++)
                                if (this.dgCompra.Rows[i].Cells[1].Value.ToString() == this.txtNome.Text.ToString())
                                {
                                    qt = (int.Parse(this.dgCompra.Rows[i].Cells[2].Value.ToString()) + 1);
                                    this.txtPreco.Text = dgCompra.Rows[i].Cells[3].Value.ToString();
                                    //dgCompra.Rows[i].Cells[4].Value = (float.Parse(this.dgCompra.Rows[i].Cells[2].Value.ToString()) * float.Parse(this.txtPreco.Text)).ToString();
                                    if (qtS > qt)
                                    {
                                        int ff = 0;

                                        cmm = new SqlCommand("SELECT Id FROM Produtos WHERE Nome_Produto LIKE '" + this.txtNome.Text.ToString() + "'", cn.connect());
                                        dr = cmm.ExecuteReader();
                                        if (dr.Read())
                                            if (!String.IsNullOrEmpty(dr["Id"].ToString()))
                                                ff = int.Parse(dr["Id"].ToString());
                                        dr.Close();

                                        this.txtQuantidade.Text = qt.ToString();
                                        cmm = new SqlCommand("UPDATE Compras SET Quantidade = '" + qt + "' WHERE Active = 1 AND Id_Produto = '" + ff + "'", cn.connect());
                                        n = cmm.ExecuteNonQuery();
                                    }
                                    else
                                    {
                                        MessageBox.Show("Quantidade em stoque muito baixa!");
                                        i = this.dgCompra.Rows.Count;
                                    }
                                    chk++;
                                }

                            if (chk == 0)
                            {
                                this.txtQuantidade.Text = 1.ToString();
                                MessageBox.Show("Quantidade em estoque muito baixa!");

                                //NÃO ESQUECER ID_FUNCIONARIOS
                                //dgCompra.Rows.Add(this.txtNome.Text, this.txtTipo.Text, (qt + 1).ToString(), this.txtPreco.Text, ((qt + 1) * float.Parse(this.txtPreco.Text)).ToString());
                                if (qt < qtS)
                                {
                                    cmm = new SqlCommand("INSERT INTO Compras(Quantidade, Id_Produto, Pagamento_Id, Active, Data_Compra, Hora_Compra) VALUES('" + int.Parse(this.txtQuantidade.Text.ToString()) + "', '" + pID + "', '" + idPG + "', '" + 1 + "', '" + DateTime.Now.ToString("yyyy-MM-dd") + "', '" + DateTime.Now.ToString("HH:mm:ss") + "')", cn.connect());
                                    n = cmm.ExecuteNonQuery();
                                }
                                else
                                    MessageBox.Show("Quantidade em stoque muito baixa!");
                            }
                        }
                        else
                        {
                           qt += 1;
                            if (qt < qtS)
                            {
                                this.txtQuantidade.Text = qt.ToString();
                                cmm = new SqlCommand("INSERT INTO Pagamentos(Data_Pagamento, Funcionario) VALUES('" + DateTime.Now.ToString("yyy-MM-dd") + "', '" + Login1.nd + "')", cn.connect());
                                cmm.ExecuteNonQuery();
                                cmm = new SqlCommand("SELECT Id FROM Pagamentos WHERE Status_Pagamento = 1", cn.connect());
                                dr = cmm.ExecuteReader();
                                if (dr.Read())
                                    idPG = int.Parse(dr["Id"].ToString());
                                dr.Close();
                                    
                                cmm = new SqlCommand("INSERT INTO Compras(Quantidade, Id_Produto, Pagamento_Id, Active, Data_Compra, Hora_Compra) VALUES('" + int.Parse(this.txtQuantidade.Text.ToString()) + "', '" + pID + "', '" + idPG + "', '" + 1 + "', '" + DateTime.Now.ToString("yyy-MM-dd") + "', '" + DateTime.Now.ToString("HH:mm:ss") + "')", cn.connect());
                                n = cmm.ExecuteNonQuery();
                            }
                            else
                                MessageBox.Show("Quantidade em estoque muito baixa!");
                        }

                this.Compra_Load(sender, e);

                for (int i = 0; i < dgCompra.Rows.Count; i++)
                    valor += float.Parse(this.dgCompra.Rows[i].Cells[4].Value.ToString());

                this.lblValorPagar.Text = (valor * valorCl).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
                this.auxV = valor;
                valorP = valor;
                this.cbPagamento_onItemSelected(sender, e);

                if (n != 0)
                {
                    this.txtCod.Clear();
                    this.txtCod.SelectAll();
                }
                cn.connect().Close();
            }
                        
        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtValorPago_TextChanged(object sender, EventArgs e)
        {
            if (this.txtValorPago.Enabled != false)
                if (!String.IsNullOrEmpty(this.txtValorPago.Text))
                    if (!int.TryParse(this.txtValorPago.Text, out idC))
                        MessageBox.Show("Valor inválido!", "Valor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    else
                    {
                        this.lblValorPago.Text  = double.Parse(this.txtValorPago.Text).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
                        this.lblTroco.Text      = (Convert.ToDouble(this.txtValorPago.Text.ToString()) - (Convert.ToDouble(this.lblValorPagar.Text))).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
                    }
        }

        private void btnConsulta_Click(object sender, EventArgs e)
        {
            Consulta cs = new Consulta();
            cs.ShowDialog();
            cs.ShowInTaskbar = false;
        }

        private void btnEliminarP_Click(object sender, EventArgs e)
        {
            cn.connect().Open();
            if (this.dgCompra.Rows.Count == 0)
                MessageBox.Show("Não existe compra!", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else if (MessageBox.Show("Eliminar o produto \''" + this.dgCompra.CurrentRow.Cells[1].Value.ToString() + "'\' do carrinho de compras.\nProssegui com a acção?", "Eliminar Produto", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                cmm = new SqlCommand("DELETE FROM Compras WHERE Id_Produto = '" + this.dgCompra.CurrentRow.Cells[0].Value.ToString() + "' AND Active = 1", cn.connect());
                int nn = cmm.ExecuteNonQuery();
                if (nn != 0)
                {
                    MessageBox.Show("Produto retirado!", "Produto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    valorP -= float.Parse(this.dgCompra.CurrentRow.Cells[3].Value.ToString());
                    this.lblValorPagar.Text = valorP.ToString();
                    this.Compra_Load(sender, e);
                    this.ClearTextbox();
                }
            }

            if (this.dgCompra.Rows.Count == 0)
            {
                cmm = new SqlCommand("DELETE FROM Pagamentos WHERE Status_Pagamento = 1 AND Funcionario = '" + Login1.nd + "'", cn.connect());
                cmm.ExecuteNonQuery();
            }
            cn.connect().Close();
        }

        private void txtNome_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (e.Handled = (e.KeyChar) == (char)Keys.Enter)
            //    MessageBox.Show("SSD");
        }

        private void Compra_Load(object sender, EventArgs e)
        {
            this.cbPagamento_onItemSelected(sender, e);
            this.rbNomeP_CheckedChanged(sender, e);
            rbCExt_CheckedChanged(sender, e);

            this.cbMoeda.selectedIndex = 1;
            this.cbPagamento.selectedIndex = 1;

            str = "SELECT Codigo_Barra as codigo, Nome_Produto as produto, Quantidade as quantidade, Produtos.Preco_iva as preco FROM Compras INNER JOIN Produtos ON Produtos.Id = Compras.Id_Produto WHERE Active = 1 AND Produtos.Status = 1";
            this.dgCompra.DataSource = cn.connect().Query<Lista>(str, commandType: CommandType.Text);
            this.dgCompra.Refresh();

            float vlp = 0;
            if (this.dgCompra.Rows.Count > 0)
                for (int i = 0; i < this.dgCompra.Rows.Count; i++)
                {
                    if (i < 10)
                        this.dgCompra.Rows[i].Cells[0].Value = "0" + (i + 1);
                    else
                        this.dgCompra.Rows[i].Cells[0].Value = (i + 1);

                    vlp += float.Parse(this.dgCompra.Rows[i].Cells[4].Value.ToString());
                }
            this.lblValorPagar.Text = vlp.ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
            this.valorP = vlp;
        }

        private void txtQuantidade_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.Handled = (e.KeyChar) == (char)Keys.Enter)
                this.btnAdd_Click(sender, e);
        }

        private void Compra_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form1 fm = new Form1();
            fm.setCVLP(0);
            fm.LblProdutos_MouseLeave(sender, e);
        }

        private void cbPagamento_onItemSelected(object sender, EventArgs e)
        {
            if (this.cbPagamento.selectedIndex == 1)
            {
                this.txtValorPago.Enabled   = true;
                this.lblValorPago.Text      = this.lblValorPagar.Text;
                this.lblValorPago.Text      = "0,00";
            }
            else if (this.cbPagamento.selectedIndex == 0)
            {
                this.txtValorPago.Enabled   = false;
                this.txtValorPago.Text      = "0,00";
                this.lblTroco.Text          = 0.ToString();
            }
            else
            {
                this.txtValorPago.Enabled = false;
                this.txtValorPago.Text = lblValorPagar.Text;
                this.lblTroco.Text = 0.ToString();
                this.lblValorPago.Text = lblValorPagar.Text;
            }
        }

        private void rbPercentagem_CheckedChanged(object sender)
        {
            if (this.rbPercentagem.Checked != false)
            {
                this.lblTipoDesc.Text   = "%";
                this.lblTroco.Text      = "0,00";
            }
            else
                this.lblTipoDesc.Text = "Kz";
        }

        private void dgCompra_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            this.txtProduto.Text =  this.dgCompra.CurrentRow.Cells[1].Value.ToString();
            this.valor = double.Parse(this.dgCompra.CurrentRow.Cells[3].Value.ToString());
            idP = int.Parse(this.dgCompra.CurrentRow.Cells[0].Value.ToString());
        }

        private void txtProd_TextChanged(object sender, EventArgs e)
        {
            if (!String.IsNullOrWhiteSpace(this.txtProd.Text))
            {
                str = "SELECT formula, Categoria as tipo, Produtor as produtor, Nome_Produto as produto FROM Produtos INNER JOIN categorias ON Produtos.Tipo_Produto = categorias.id_categoria WHERE Nome_Produto LIKE '" + this.txtProd.Text + "%' AND Produtos.Status = 1";
                this.dgvProds.DataSource = cn.connect().Query<Lista>(str, commandType: CommandType.Text);
                this.dgvProds.Refresh();
            }
            else
                if (this.dgvProds.Controls.Count > 0)
                    this.dgvProds.Controls.RemoveAt(0);
        }

        private void rbNomeP_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rbNomeP.Checked)
            {
                this.txtCod.Enabled     = false;
                this.txtProd.Enabled    = true;
                this.btnAdd.Enabled     = true;
            }
            else
            {
                this.txtProd.Enabled    = false;
                this.txtCod.Enabled     = true;
                this.btnAdd.Enabled     = false;
            }
        }

        private void dgvProds_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private int getStock(int qts, int qtm)
        {
            if (qts >= qtm)
                return 1;
            else
                return 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int qt = 0, vC = 0, pID = 0, n = 0, vfQ = 0, qtM = 0;
            qtS = 0;
            float valor = 0;

            try
            {

                if (this.btnAdd.Enabled)
                    if (!String.IsNullOrWhiteSpace(this.txtQuantidade.Text))
                    {
                        if (cn.connect().State == ConnectionState.Closed)
                            cn.connect().Open();
                        cmm = new SqlCommand("SELECT Id, Quantidade_Minima, Nome_Produto, Tipo_Produto, Fornecedor_Produto, CAST(Preco as DECIMAL(10,2)) as Preco, Quantidade_Stock FROM Produtos WHERE Nome_Produto LIKE '" + this.dgvProds.CurrentRow.Cells[0].Value.ToString() + "' AND formula LIKE '" + this.dgvProds.CurrentRow.Cells[1].Value.ToString() + "' AND Produtor LIKE '" + this.dgvProds.CurrentRow.Cells[3].Value.ToString() + "' AND Status = 1", cn.connect());
                        dr = cmm.ExecuteReader();
                        if (dr.Read())
                        {
                            //this.preencha(dr["Nome_Produto"].ToString(), dr["Tipo_Produto"].ToString(), dr["Preco"].ToString());
                            pID = int.Parse(dr["Id"].ToString());
                            qtS = int.Parse(dr["Quantidade_Stock"].ToString());
                            qtM = int.Parse(dr["Quantidade_Minima"].ToString());

                            if (qtS != 0)
                                vfQ = 1;
                            vC = 1;
                        }
                        dr.Close();

                        if (vfQ != 0)
                            if (vC != 0)
                                if (this.dgCompra.Rows.Count != 0)
                                {
                                    int chk = 0;
                                    for (int i = 0; i < this.dgCompra.Rows.Count; i++)
                                        if (this.dgCompra.Rows[i].Cells[1].Value.ToString() == this.txtNome.Text.ToString())
                                        {
                                            qt = int.Parse(this.txtQuantidade.Text) + int.Parse(this.dgCompra.Rows[i].Cells[2].Value.ToString());
                                            //this.txtPreco.Text = dgCompra.Rows[i].Cells[3].Value.ToString();
                                            //dgCompra.Rows[i].Cells[4].Value = (float.Parse(this.dgCompra.Rows[i].Cells[2].Value.ToString()) * float.Parse(this.txtPreco.Text)).ToString();
                                            qtS -= qt;
                                            if (this.getStock(qtS, qtM) == 1)
                                            {
                                                int ff = 0;

                                                cmm = new SqlCommand("SELECT Id FROM Produtos WHERE Nome_Produto LIKE '" + this.txtNome.Text + "' AND formula LIKE '" + this.dgvProds.CurrentRow.Cells[1].Value.ToString() + "' AND Produtor LIKE '" + this.dgvProds.CurrentRow.Cells[3].Value.ToString() + "' AND Status = 1", cn.connect());
                                                dr = cmm.ExecuteReader();
                                                if (dr.Read())
                                                    if (!String.IsNullOrEmpty(dr["Id"].ToString()))
                                                        ff = int.Parse(dr["Id"].ToString());
                                                dr.Close();

                                                //this.txtQuantidade.Text = qt.ToString();
                                                cmm = new SqlCommand("UPDATE Compras SET Quantidade = '" + qt + "' WHERE Active = 1 AND Id_Produto = '" + ff + "'", cn.connect());
                                                n = cmm.ExecuteNonQuery();
                                            }
                                            else
                                            {
                                                MessageBox.Show("Quantidade em stoque muito baixa!");
                                                i = this.dgCompra.Rows.Count;
                                            }
                                            chk++;
                                        }

                                    if (chk == 0)
                                    {
                                        qt = int.Parse(this.txtQuantidade.Text);
                                        qtS -= qt;
                                        //NÃO ESQUECER ID_FUNCIONARIOS
                                        //dgCompra.Rows.Add(this.txtNome.Text, this.txtTipo.Text, (qt + 1).ToString(), this.txtPreco.Text, ((qt + 1) * float.Parse(this.txtPreco.Text)).ToString());
                                        if (this.getStock(qtS, qtM) == 1)
                                        {
                                            cmm = new SqlCommand("INSERT INTO Compras(Quantidade, Id_Produto, Pagamento_Id, Active, Data_Compra, Hora_Compra) VALUES('" + int.Parse(this.txtQuantidade.Text.ToString()) + "', '" + pID + "', '" + idPG + "', '" + 1 + "', '" + DateTime.Now.ToString("yyyy-MM-dd") + "', '" + DateTime.Now.ToString("HH:mm:ss") + "')", cn.connect());
                                            n = cmm.ExecuteNonQuery();
                                        }
                                        else
                                            MessageBox.Show("Quantidade em stoque muito baixa!");
                                    }
                                }
                                else
                                {
                                    qt = int.Parse(this.txtQuantidade.Text);
                                    qtS -= qt;
                                    //qt += 1;
                                    if (this.getStock(qtS, qtM) == 1)
                                    {
                                        qt = int.Parse(this.txtQuantidade.Text);

                                        //this.txtQuantidade.Text = qt.ToString();
                                        cmm = new SqlCommand("INSERT INTO Pagamentos(Data_Pagamento, Funcionario) VALUES('" + DateTime.Now.ToString("yyy-MM-dd") + "', '" + Login1.nd + "')", cn.connect());
                                        cmm.ExecuteNonQuery();
                                        cmm = new SqlCommand("SELECT Id FROM Pagamentos WHERE Status_Pagamento = 1 AND Funcionario = '" + Login1.nd + "'", cn.connect());
                                        dr = cmm.ExecuteReader();

                                        if (dr.Read())
                                            idPG = int.Parse(dr["Id"].ToString());
                                        dr.Close();

                                        cmm = new SqlCommand("INSERT INTO Compras(Quantidade, Id_Produto, Pagamento_Id, Active, Data_Compra, Hora_Compra) VALUES('" + int.Parse(this.txtQuantidade.Text.ToString()) + "', '" + pID + "', '" + idPG + "', '" + 1 + "', '" + DateTime.Now.ToString("yyy-MM-dd") + "', '" + DateTime.Now.ToString("HH:mm:ss") + "')", cn.connect());
                                        n = cmm.ExecuteNonQuery();
                                    }
                                    else
                                        MessageBox.Show("Quantidade em estoque muito baixa!");
                                }

                        this.Compra_Load(sender, e);

                        for (int i = 0; i < dgCompra.Rows.Count; i++)
                            valor += float.Parse(this.dgCompra.Rows[i].Cells[4].Value.ToString());

                        this.lblValorPagar.Text = (valor * valorCl).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
                        this.auxV = valor;
                        valorP = valor;
                        this.cbPagamento_onItemSelected(sender, e);

                        if (n != 0)
                        {
                            this.txtCod.Clear();
                            this.txtCod.SelectAll();
                        }
                    }
                    else
                        MessageBox.Show("Insira a quantidade da compra!");
            } catch (SqlException ex)
            {
                MessageBox.Show("Possível erro com a conexão.");
            } finally
            {
                cn.connect().Close();
            }
        }

        private void rbCExt_CheckedChanged(object sender, EventArgs e)
        {
            this.txtCliente.Text = "Consumidor Final";
        }

        private void dgvProds_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvProds_DoubleClick(object sender, EventArgs e)
        {
            cn.connect().Open();
            cmm = new SqlCommand("SELECT Preco_IVA as pr FROM Produtos WHERE Nome_Produto LIKE '" + this.dgvProds.CurrentRow.Cells[0].Value.ToString() + "' AND formula LIKE '" + this.dgvProds.CurrentRow.Cells[1].Value.ToString() + "' AND Produtor LIKE '" + this.dgvProds.CurrentRow.Cells[3].Value.ToString() + "' AND Status = 1", cn.connect());
            dr = cmm.ExecuteReader();
            if (dr.Read())
                if (!String.IsNullOrEmpty(dr["pr"].ToString()))
                {
                    this.txtNome.Text = this.dgvProds.CurrentRow.Cells[0].Value.ToString();
                    this.txtTipo.Text = this.dgvProds.CurrentRow.Cells[2].Value.ToString();
                    this.txtPreco.Text = dr["pr"].ToString();
                    txtQuantidade.Clear();
                }
            dr.Close();
            cn.connect().Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtProduto_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cbMoeda_onItemSelected(object sender, EventArgs e)
        {

        }

        private void dgvProds_CellToolTipTextChanged(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnEraseD_Click(object sender, EventArgs e)
        {
            if (this.dgvDesontos.Rows.Count == 0)
                MessageBox.Show("Não há registo de descontos feito!", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else if (MessageBox.Show("Eliminar Desconto?", "Eliminando Desconto", MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dgvDesontos.Rows.RemoveAt(dgvDesontos.CurrentRow.Index);
                double vlds = 0;

                for (int i = 0; i < dgvDesontos.Rows.Count; i++)
                    vlds += double.Parse(dgvDesontos.Rows[i].Cells[1].Value.ToString());

                Compra_Load(sender, e);
                lblDeconto.Text = (vlds).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
                cbPagamento_onItemSelected(sender, e);
            }
        }

        private void lblDeconto_TabIndexChanged(object sender, EventArgs e)
        {
        }
        

        private void lblDeconto_TextChanged(object sender, EventArgs e)
        {
            if (double.Parse(this.lblDeconto.Text) != 0)
                this.lblValorPagar.Text = (double.Parse(this.lblValorPagar.Text) - double.Parse(this.lblDeconto.Text)).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
        }

        private void lblValorPagar_TextChanged(object sender, EventArgs e)
        {
            if (this.cbPagamento.selectedValue != "Dinheiro" && cbPagamento.selectedIndex != 0)
                this.lblValorPago.Text = this.lblValorPagar.Text;
        }

        private void btnDesconto_Click(object sender, EventArgs e)
        {
            if (txtProduto.Text == "")
                MessageBox.Show("Nenhum produto foi seleccionado para desconto!", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
            {
                int desc = 0;
                if (this.lblTipoDesc.Text == "%")
                {
                    valor = double.Parse(this.txtDesconto.Text) * valor;
                    this.lblDeconto.Text = (double.Parse(this.lblDeconto.Text) + valor).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
                    this.dgvDesontos.Rows.Add(idP, this.valor);
                }
                else if (int.TryParse(this.txtDesconto.Text, out desc))
                {
                    this.lblDeconto.Text = (double.Parse(this.lblDeconto.Text) + (double.Parse(this.txtDesconto.Text))).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
                    double vll = 0;
                    int vfn = 0;
                    String id = "";

                    if (idP < 10)
                        id = "0" + idP;
                    else
                        id = idP.ToString();

                    for (int i = 0; i < dgCompra.Rows.Count; i++)
                        if (txtProduto.Text == dgCompra.Rows[i].Cells[1].Value.ToString())
                            if (dgvDesontos.Controls.Count > 0)
                            {
                                for (int ii = 0; ii < dgvDesontos.Rows.Count; ii++)
                                    if (dgvDesontos.Rows[ii].Cells[0].Value.ToString() == dgCompra.Rows[i].Cells[0].Value.ToString())
                                    {
                                        dgvDesontos.Rows[ii].Cells[1].Value = double.Parse((double.Parse(dgvDesontos.Rows[ii].Cells[1].Value.ToString()) + double.Parse(this.txtDesconto.Text)).ToString());
                                        vfn = 1;
                                    }
                                if (vfn == 0)
                                    this.dgvDesontos.Rows.Add(id, double.Parse(this.txtDesconto.Text));
                            }
                            else
                                this.dgvDesontos.Rows.Add(id, double.Parse(this.txtDesconto.Text));

                    cn.connect().Open();

                    for (int i = 0; i < dgvDesontos.Rows.Count; i++)
                    {
                        cmm = new SqlCommand("UPDATE Compras SET Desconto = '" + double.Parse(dgvDesontos.Rows[i].Cells[1].Value.ToString()).ToString("N2", cf)
                            + "' WHERE Id_Produto = '" + dgvDesontos.Rows[i].Cells[0].Value.ToString() + "' AND Active = 1", cn.connect());
                        cmm.ExecuteNonQuery();
                        cmm = new SqlCommand("SELECT * FROM PRODUTOS WHERE Id = '" + dgvDesontos.Rows[i].Cells[0].Value.ToString() + "'", cn.connect());
                        dr = cmm.ExecuteReader();

                        if (dr.Read())
                        {
                            double vlp = double.Parse(dr["Preco"].ToString());
                            double txiva = double.Parse(dr["IVA"].ToString());
                            for (int ii = 0; ii < dgCompra.Rows.Count; ii++)
                                if (dgCompra.Rows[ii].Cells[0].Value == dgvDesontos.Rows[i].Cells[0].Value)
                                {
                                    vlp *= int.Parse(dgCompra.Rows[ii].Cells[2].Value.ToString());
                                    vlp -= double.Parse(dgvDesontos.Rows[i].Cells[1].Value.ToString());
                                    vlp *= txiva;
                                }
                        }
                        dr.Close();
                    }
                    cn.connect().Close();
                }
                else
                    MessageBox.Show("Valor inválido. Active o modo percentágem para este tipo de valor");

                this.txtPreco.Clear();
                this.txtDesconto.Clear();
                cbPagamento_onItemSelected(sender, e);
            }
        }

        private void pcBC_Click(object sender, EventArgs e)
        {
            this.txtCod.SelectAll();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            int nn = 0;
            cn.connect().Open();

            if (this.dgCompra.Rows.Count == 0)
                MessageBox.Show("Não existe compra!", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else if (MessageBox.Show("Cancelar a compra.\nProsseguir com a acção?", "Cancelar Carrinho", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                for (int i = 0; i < dgCompra.Rows.Count; i++)
                {
                    cmm = new SqlCommand("DELETE FROM Compras WHERE Active = 1", cn.connect());
                    nn = cmm.ExecuteNonQuery();
                    cmm = new SqlCommand("DELETE FROM Pagamentos WHERE Status_Pagamento = 1", cn.connect());
                    nn = cmm.ExecuteNonQuery();
                }
            
            if (nn > 0)
            {
                this.ClearAll();
                this.Compra_Load(sender, e);
                MessageBox.Show("Carrinho Cancelado!");
                cbPagamento.selectedIndex = 0;
            }
            cn.connect().Close();
        }
    }
}