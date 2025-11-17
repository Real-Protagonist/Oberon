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
using System.Globalization;
using PHARMSTORE2;

namespace PharmStore
{
    public partial class Cadastrar_Produts : Form
    {
        Connect cn = new Connect();
        SqlCommand cmm;
        SqlDataReader dr;
        SqlDataAdapter da = new SqlDataAdapter();
        DataSet dst = new DataSet();
        AutoCompleteStringCollection dd = new AutoCompleteStringCollection();

        public Cadastrar_Produts()
        {
            InitializeComponent();
            MaterialSkin.MaterialSkinManager mst = MaterialSkin.MaterialSkinManager.Instance;
            mst.AddFormToManage(new Compra());
            mst.Theme = MaterialSkin.MaterialSkinManager.Themes.LIGHT;
            mst.ColorScheme = new MaterialSkin.ColorScheme(MaterialSkin.Primary.Grey700, MaterialSkin.Primary.Grey700, MaterialSkin.Primary.Blue400, MaterialSkin.Accent.Cyan100, MaterialSkin.TextShade.WHITE);

            this.txtCod.SelectAll();
        }

        private double f;
        private int inv, ivv;

        NumberFormatInfo m = new CultureInfo("en-US").NumberFormat;
        CultureInfo df = new CultureInfo("pt-PT");

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (this.btnCadastrar.Enabled != false)
            {
                int vN = 0, vP = 0;
                df.NumberFormat.NumberDecimalSeparator = ".";
                df.NumberFormat.NumberGroupSeparator = "";

                if (!String.IsNullOrEmpty(this.txtNome.Text))
                {
                    this.lblNomeProduto.Text = "";
                    vN = 1;
                }
                else
                    this.lblNomeProduto.Text = "Preencha o campo!";

                if (!String.IsNullOrEmpty(this.txtPreco.Text))
                {
                    this.lblPrecoProduto.Text = "";
                    vP = 1;
                }
                else
                    this.lblPrecoProduto.Text = "Preencha o campo!";

                double iva = 0;

                if (this.cbTipo.Text == "")
                {
                    MessageBox.Show("Não existe categorias cadastradas");
                    vP = 0;
                }

                if (this.cbImposto.selectedIndex == 0)
                {
                    MessageBox.Show("Seleccione o tipo de imposto para o produto.");
                    vP = 0;
                }
                else if (cbTaxa.selectedValue == "" || this.cbTaxa.selectedValue == "Taxa")
                {
                    MessageBox.Show("Seleccione a taxa de imposto a cobrar.");
                    vP = 0;
                }

                if (String.IsNullOrWhiteSpace(this.txtMargemL.Text))
                {
                    vN = 0;
                    MessageBox.Show("Introduza a porcentagem de Lucro.", "Empty", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                if (txtProdutor.selectedIndex == 0)
                {
                    MessageBox.Show("Informe o fabricante do produto", "Campo Vazio", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    vN = 0;
                }

                if (vN != 0 && vP != 0)
                {
                    LICENSE lc = new LICENSE();
                    if (lc.vrfL() > 0)
                    {
                        //try
                        //{
                        String pr = float.Parse(txtPreco.Text.ToString()).ToString("N2", CultureInfo.CreateSpecificCulture("en-EN"));
                        String prc = float.Parse(txtPrecoCompra.Text.ToString()).ToString("N2", CultureInfo.CreateSpecificCulture("en-EN"));

                        if (!String.IsNullOrEmpty(this.txtIVA.Text))
                            iva = double.Parse(this.txtIVA.Text);

                        double paym = (iva / 100) * float.Parse(txtPreco.Text.ToString()) + float.Parse(txtPreco.Text.ToString());

                        cn.connect().Open();
                        if (!String.IsNullOrEmpty(this.txtCod.Text))
                            cmm = new SqlCommand("INSERT INTO Produtos(Codigo_Barra, Nome_Produto, Tipo_Produto, Fornecedor_Produto, Quantidade_Stock, Quantidade_Minima, Preco, Preco_IVA, Preco_Compra, Produtor, Margem_Lucro, Lucro, IVA, Formula, Tipo_Imposto, Codigo_Taxa, Data_Cadastro, Data_Vencimento) VALUES ('" + this.txtCod.Text + "', '" + this.txtNome.Text + "', '" + this.cbTipo.SelectedValue + "', '" + this.txtFornecedor.Text + "', '" + int.Parse(this.nbQuantidadeS.Value.ToString()) + "', '" + int.Parse(nbQuantidadeM.Value.ToString()) + "', '" + float.Parse(txtPreco.Text.ToString()).ToString("N2", df) + "', '" + double.Parse(paym.ToString()).ToString("N2", df) + "', '" + double.Parse(txtPrecoCompra.Text.ToString()).ToString("N2", df) + "', '" + this.txtProdutor.selectedValue + "', '" + double.Parse(this.txtMargemL.Text.ToString()).ToString("N2", df) + "', '" + double.Parse(this.txtLucro.Text.ToString()).ToString("N2", df) + "', '" + iva + "', '" + this.txtFormula.Text + "', '" + this.cbImposto.selectedValue.ToString() + "', '" + this.cbTaxa.selectedValue.ToString() + "', '" + DateTime.Now.ToString("yyyy-MM-dd") + "', '" + dtVencimento.Value.ToString("yyyy-MM-dd") + "')", cn.connect());
                        else
                            cmm = new SqlCommand("INSERT INTO Produtos(Nome_Produto, Tipo_Produto, Fornecedor_Produto, Quantidade_Stock, Quantidade_Minima, Preco, Preco_IVA, Preco_Compra, Produtor, Margem_Lucro, Lucro, IVA, Formula, Tipo_Imposto, Codigo_Taxa, Data_Cadastro, Data_Vencimento) VALUES('" + this.txtNome.Text + "', '" + this.cbTipo.SelectedValue + "', '" + this.txtFornecedor.Text + "', '" + int.Parse(nbQuantidadeS.Value.ToString()) + "', '" + int.Parse(nbQuantidadeM.Value.ToString()) + "', '" + double.Parse(txtPreco.Text.ToString()).ToString("N2", df) + "', '" + double.Parse(paym.ToString()).ToString("N2", df) + "', '" + double.Parse(txtPrecoCompra.Text.ToString()).ToString("N2", df) + "', '" + this.txtProdutor.selectedValue + "', '" + double.Parse(this.txtMargemL.Text.ToString()).ToString("N2", df) + "', '" + double.Parse(this.txtLucro.Text.ToString()).ToString("N2", df) + "', '" + iva + "', '" + this.txtFormula.Text + "', '" + this.cbImposto.selectedValue.ToString() + "', '" + this.cbTaxa.selectedValue.ToString() + "', '" + DateTime.Now.ToString("yyyy-MM-dd") + "', '" + dtVencimento.Value.ToString("yyyy-MM-dd") + "')", cn.connect());
                        int n = cmm.ExecuteNonQuery();
                        //}
                        //catch
                        //{
                        //    MessageBox.Show("Erro na conexão com o Banco de Dados!\nContacte o técnico!");
                        //}
                        //finally
                        //{
                        cn.connect().Close();
                        this.Cadastrar_Produts_Load(sender, e);
                        this.clearAll();
                        //}
                    }
                    else
                        MessageBox.Show("O Software expirou!\nContacte o fornecedor para adquirir uma licença válida.", "Produto Expirado", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void clearAll()
        {
            this.txtCod.Clear();
            this.txtNome.Clear();
            this.txtPreco.Clear();
            this.txtProdutor.selectedIndex = 0;
            this.txtFornecedor.Clear();
            this.txtPrecoCompra.Clear();
            this.txtCod.SelectAll();
            this.txtFormula.Clear();
            //txtMargemL.Text = "0,00";
            //txtLucro.Text = "";
            txtIVA.Clear();
            txtTotIva.Clear();
            nbQuantidadeM.Value = 1;
            nbQuantidadeS.Value = 1;
        }

        private String ntx;
        private void Cadastrar_Produts_Load(object sender, EventArgs e)
        {
            ntx = "";
            this.cbTaxa.Clear();
            this.cbImposto_onItemSelected(sender, e);
            this.dtVencimento.Value = DateTime.Now;
            this.cbImposto_onItemSelected(sender, e);
            cn.connect().Open();
            cmm = new SqlCommand("SELECT Nome_Fornecedor FROM Fornecedor", cn.connect());
            dr = cmm.ExecuteReader();
            if (dr.Read())
                dd.Add(dr["Nome_Fornecedor"].ToString());
            dr.Close();

            this.txtFornecedor.AutoCompleteCustomSource = dd;

            da.SelectCommand = new SqlCommand("SELECT id_categoria as id, Categoria as ct FROM Categorias ORDER BY Categoria", cn.connect());
            dst.Clear();
            da.Fill(dst);
            this.cbTipo.DataSource = dst.Tables[0];
            this.cbTipo.ValueMember = "id";
            this.cbTipo.DisplayMember = "ct";
            this.cbTipo.Refresh();

            codShow();

            loadList();
            cn.connect().Close();

            if (this.dgtProdutos.Rows.Count > 0)
                this.totCads.Text = this.dgtProdutos.Rows.Count.ToString();

            this.txtPreco_TextChanged(sender, e);
        }

        private void codShow()
        {
            if (cn.connect().State == ConnectionState.Closed)
                cn.connect().Open();
            cmm = new SqlCommand("SELECT MAX(Id) as id FROM Produtos WHERE Status != 0", cn.connect());
            dr = cmm.ExecuteReader();
            if (dr.Read())
                if (!String.IsNullOrEmpty(dr["id"].ToString()))
                    this.txtCodProd.Text = (int.Parse(dr["id"].ToString()) + 1).ToString();
                else
                    this.txtCodProd.Text = (0 + 1).ToString();
            dr.Close();
        }

        private void loadList()
        {
            string str = "SELECT Codigo_Barra as codigo, Produtos.Id as codigo_pro, Nome_Produto as produto, ct.Categoria as tipo, Fornecedor_Produto as fornecedor, formula, Produtor as produtor, Data_Vencimento as dt_vencimento, Preco_Compra as preco_compra, CAST(Preco_IVA as DECIMAL(10,2)) as preco, Quantidade_Stock as quantidade FROM Produtos INNER JOIN categorias as ct ON ct.id_categoria = Produtos.Tipo_Produto WHERE Status = 1 ORDER BY Nome_Produto";
            this.dgtProdutos.DataSource = cn.connect().Query<Lista>(str, commandType: CommandType.Text);
            this.dgtProdutos.Refresh();
        }

        private void txtCod_TextChanged(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(this.txtCod.Text) || ivv == 1)
            {
                if (cn.connect().State == ConnectionState.Closed)
                    cn.connect().Open();
                if (ivv != 1)
                    if (inv != 0)
                        cmm = new SqlCommand("SELECT * FROM Produtos INNER JOIN Categorias AS ct ON ct.id_categoria = Produtos.Tipo_Produto WHERE Codigo_Barra LIKE '" + this.txtCod.Text + "' AND Formula = '"  + this.dgtProdutos.CurrentRow.Cells[3].Value.ToString() + "' AND Status != 0", cn.connect());
                    else
                        cmm = new SqlCommand("SELECT * FROM Produtos INNER JOIN Categorias AS ct ON ct.id_categoria = Produtos.Tipo_Produto WHERE Codigo_Barra LIKE '" + this.txtCod.Text + "' AND Status != 0", cn.connect());
                else
                    cmm = new SqlCommand("SELECT * FROM Produtos INNER JOIN Categorias AS ct ON ct.id_categoria = Produtos.Tipo_Produto WHERE Id = '" + this.txtCodProd.Text + "' AND Status != 0", cn.connect());

                dr = cmm.ExecuteReader();
                if (dr.Read())
                {
                    this.btnCadastrar.Enabled   = false;
                    this.txtNome.Text           = dr["Nome_Produto"].ToString();
                    this.dtVencimento.Value     = DateTime.Parse(dr["Data_Vencimento"].ToString());
                    this.txtFormula.Text        = dr["Formula"].ToString();
                    this.txtFornecedor.Text     = dr["Fornecedor_Produto"].ToString();
                    for (int i = 0; i < txtProdutor.Items.Length; i++)
                    {
                        txtProdutor.selectedIndex = i;
                        if (txtProdutor.Items.GetValue(i).ToString() == dr["Produtor"].ToString())
                            i = txtProdutor.Items.Length;
                    }

                    //this.txtProdutor.Text       = dr["Produtor"].ToString();
                    this.nbQuantidadeS.Value    = Convert.ToDecimal(dr["Quantidade_Stock"]);
                    this.nbQuantidadeM.Value    = Convert.ToDecimal(dr["Quantidade_Minima"]);
                    this.txtPrecoCompra.Text    = double.Parse(dr["Preco_Compra"].ToString()).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
                    this.txtPreco.Text          = double.Parse(dr["preco"].ToString()).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
                    this.txtMargemL.Text        = double.Parse(dr["Margem_Lucro"].ToString()).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT")); ;

                    for (int i = 0; i < cbTipo.Items.Count; i++)
                    {
                        this.cbTipo.SelectedIndex = i;
                        if (this.cbTipo.Text == dr["Categoria"].ToString())
                            i = cbTipo.Items.Count;
                    }

                    for (int i = 0; i < cbImposto.Items.Length; i++)
                    {
                        this.cbImposto.selectedIndex = i;
                        if (this.cbImposto.Items.GetValue(i).ToString() == dr["Tipo_Imposto"].ToString())
                            i = cbImposto.Items.Length;
                    }
                    this.cbImposto_onItemSelected(sender, e);

                    //ntx = dr["Codigo_Taxa"].ToString();
                }
                dr.Close();
                cn.connect().Close();
            }
        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {
            //if (String.IsNullOrEmpty(this.txtCod.Text))
            //{
            //    cn.connect().Open();
            //    cmm = new SqlCommand("SELECT Codigo_Barra, Tipo_Produto, Fornecedor_Produto, Preco, Quantidade_Stock as quantidade, Quantidade_Minima FROM Produtos WHERE Nome_Produto LIKE '" + this.txtNome.Text + "' AND Status = 1", cn.connect());
            //    dr = cmm.ExecuteReader();
            //    if (dr.Read())
            //    {
            //        this.txtCod.Text = dr["Codigo_Barra"].ToString();
            //        this.txtFornecedor.Text = dr["Fornecedor_Produto"].ToString();
            //        this.txtPreco.Text = double.Parse(dr["Preco"].ToString()).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
            //        for (int i = 0; i < txtTipo.Items.Length; i++)
            //        {
            //            this.txtTipo.selectedIndex = i;
            //            if (this.txtTipo.selectedValue.ToString() == dr["Tipo_Produto"].ToString())
            //                i = txtTipo.Items.Length;
            //        }
            //        this.nbQuantidadeS.Value = Convert.ToDecimal(dr["quantidade"]);
            //        this.nbQuantidadeM.Value = Convert.ToDecimal(dr["Quantidade_Minima"]);
            //    }
            //    dr.Close();
            //    cn.connect().Close();
            //}
        }

        private void pcBC_Click(object sender, EventArgs e)
        {
            this.txtCod.SelectAll();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            var msg = "";
            cn.connect().Open();
            if (this.dgtProdutos.CurrentRow.Cells[1].Value.ToString() != null)
                msg = "código de barra: " + dgtProdutos.CurrentRow.Cells[1].Value.ToString();
            if (MessageBox.Show("Desactivar o produto " + dgtProdutos.CurrentRow.Cells[2].Value.ToString() + msg + " do sistema.\nProsseguir?", "Desactivar de Produto", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                cmm = new SqlCommand("UPDATE Produtos SET Status = 0 WHERE Id = '" + this.dgtProdutos.CurrentRow.Cells[0].Value.ToString() + "' AND Nome_Produto LIKE '" + this.dgtProdutos.CurrentRow.Cells[2].Value.ToString() + "'", cn.connect());
                int nn = cmm.ExecuteNonQuery();
                if (nn != 0)
                {
                    MessageBox.Show("Produto Desactivado");
                    loadList();
                }
            }
            cn.connect().Close();
        }

        private void dgtProdutos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            df.NumberFormat.NumberDecimalSeparator = ".";
            df.NumberFormat.NumberGroupSeparator = "";

            if (this.btnCadastrar.Enabled != true)
            {
                try
                {
                    if (cn.connect().State == ConnectionState.Closed)
                        cn.connect().Open();

                    cmm = new SqlCommand("UPDATE Produtos SET Nome_Produto = '" + this.txtNome.Text + "', IVA = '" + double.Parse(this.txtIVA.Text).ToString("N2", df) + "', Formula = '" + this.txtFormula.Text + "', Tipo_Imposto = '"
                        + this.cbImposto.selectedValue + "', Codigo_Taxa = '" + this.cbTaxa.selectedValue + "', Data_Atualizacao = '" + DateTime.Now.ToString("yyyy-MM-dd") + "', Tipo_Produto = '" + this.cbTipo.SelectedValue
                        + "', Fornecedor_Produto = '" + this.txtFornecedor.Text + "', Preco = '" + double.Parse(txtPreco.Text.ToString()).ToString("N2", df) + "', Preco_IVA = '" + double.Parse(this.txtTotIva.Text.ToString()).ToString("N2", df)
                        + "', Preco_Compra = '" + double.Parse(txtPrecoCompra.Text.ToString()).ToString("N2", df) + "', Data_Vencimento = '" + this.dtVencimento.Value.ToString("yyyy-MM-dd") + "', Produtor = '" + this.txtProdutor.selectedValue
                        + "', Quantidade_Stock = '" + this.nbQuantidadeS.Value + "', Quantidade_Minima = '" + this.nbQuantidadeM.Value + "' WHERE Nome_Produto LIKE '" + this.txtNome.Text + "' OR Codigo_Barra = '" + this.txtCod.Text + "' AND Id = '" + this.txtCodProd.Text + "'", cn.connect());

                    int nn = cmm.ExecuteNonQuery();

                    if (nn != 0)
                    {
                        MessageBox.Show("Produto Actualizado!");
                        loadList();
                        this.clearAll();
                        this.btnCadastrar.Enabled = true;
                        codShow();
                    }
                }
                catch (NoNullAllowedException)
                {
                    MessageBox.Show("Um ou mais campos devem ser preencidos", "Campos Vazios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (FormatException)
                {
                    MessageBox.Show("Possível erro na conversão de um ou mais valores.\nVerifique os dados introduzidos e preencha os campos vazios.", "Valor Inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (SqlException)
                {
                    MessageBox.Show("Erro na conexão com o banco de dado, tente novamente.", "Data Conection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    cn.connect().Close();
                }
            }
        }
        private int vfcll;
        private void dgtProdutos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            vfcll = 1;
            if (this.dgtProdutos.CurrentRow.Cells[1].Value != null)
            {
                ivv = 1;
                this.txtCod.Text = this.dgtProdutos.CurrentRow.Cells[1].Value.ToString();
                this.txtCodProd.Text = this.dgtProdutos.CurrentRow.Cells[0].Value.ToString();
                this.txtCod_TextChanged(sender, e);
            }
            else
            {
                ivv = 1;
                txtCod.Clear();
                this.txtCodProd.Text = this.dgtProdutos.CurrentRow.Cells[0].Value.ToString();
                this.txtCod_TextChanged(sender, e);
            }
        }

        private void txtNome_Click(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.clearAll();
            this.btnCadastrar.Enabled = true;
        }

        private void txtPreco_TextChanged(object sender, EventArgs e)
        {
            if (vfcll == 0)
                if (!String.IsNullOrWhiteSpace(this.txtPreco.Text))
                {
                    this.cbImposto.Enabled = true;
                    if (double.TryParse(this.txtPreco.Text, out f))
                    {
                        float ml = float.Parse((float.Parse(this.txtPreco.Text) - float.Parse(this.txtPrecoCompra.Text)).ToString());
                        //this.txtMargemL.Text = ml.ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
                        //ml = float.Parse(((float.Parse(this.txtPreco.Text) * float.Parse(nbQuantidadeS.Value.ToString())) - (float.Parse(this.txtPrecoCompra.Text) * float.Parse(nbQuantidadeS.Value.ToString()))).ToString());
                        //this.txtLucro.Text = ml.ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
                    }
                    else
                    {
                        this.txtPreco.Clear();
                        MessageBox.Show("Formato de valor invalido para moeda!");
                    }
                }
                else
                    this.cbImposto.Enabled = false;
        }

        private void Cadastrar_Produts_Enter(object sender, EventArgs e)
        {
            
        }

        private void Cadastrar_Produts_MouseEnter(object sender, EventArgs e)
        {
            
        }

        private void Cadastrar_Produts_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }

        private void Cadastrar_Produts_Leave(object sender, EventArgs e)
        {
            GESTFARMA_TEST.Form1 fm = new GESTFARMA_TEST.Form1();
            fm.setCVLP(0);
            fm.LblProdutos_MouseLeave(sender, e);
        }

        private void cbImposto_onItemSelected(object sender, EventArgs e)
        {
            this.cbTaxa.Clear();
            if (this.cbImposto.selectedValue.ToString() == "IVA")
            {
                this.cbTaxa.AddItem("Taxa");
                this.cbTaxa.AddItem("NOR");
                this.cbTaxa.AddItem("ISE");
                this.cbTaxa.AddItem("OUT");
                this.lblIVA.Text = "IVA";
                this.cbTaxa.selectedIndex = 0;
            }
            if (this.cbImposto.selectedValue.ToString() == "IS")
            {
                this.cbTaxa.AddItem("ISE");
                this.cbTaxa.AddItem("NA");
                this.lblIVA.Text = "IS";
                this.cbTaxa.selectedIndex = 0;
            }

            if (this.cbImposto.selectedValue.ToString() == "NS")
            {
                this.cbTaxa.Enabled = false;
                this.cbTaxa.AddItem("NS");
                this.cbTaxa.selectedIndex = 0;
                this.txtIVA.Enabled = false;
                this.txtIVA.Text = 0.ToString();
            }
            if (this.cbImposto.selectedIndex != 0)
                this.cbTaxa.Enabled = true;
            else
                this.cbTaxa.Enabled = false;

            if (ntx != "")
                for (int i = 0; i < cbTaxa.Items.Length; i++)
                {
                    this.cbTaxa.selectedIndex = i;
                    if (this.cbTaxa.selectedValue.ToString() == ntx)
                        i = cbTaxa.Items.Length;
                }
        }

        private void ivaAtive_Click(object sender, EventArgs e)
        {
            if (this.ivaAtive.Value != false)
            {
                this.cbImposto.Enabled  = true;
                this.cbTaxa.Enabled     = true;
                this.txtIVA.Enabled     = true;
            }
            else
            {
                this.cbImposto.Enabled = false;
                this.cbTaxa.Enabled = false;
                this.txtIVA.Enabled = false;
            }
        }

        private void cbTaxa_onItemSelected(object sender, EventArgs e)
        {
            if (cbTaxa.selectedValue == "NOR")
            {
                this.txtIVA.Text = 14.ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
                this.txtTotIva.Text = (0.14 * float.Parse(txtPreco.Text.ToString()) + float.Parse(txtPreco.Text.ToString())).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
            }
            if (cbTaxa.selectedValue == "ISE")
            {
                this.txtIVA.Text = 0.ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
                this.txtTotIva.Text = (0 * float.Parse(txtPreco.Text.ToString()) + float.Parse(txtPreco.Text.ToString())).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
            }
            if (cbTaxa.selectedValue == "OUT")
            {
                this.txtIVA.Enabled = true;
                this.txtIVA.Clear();
                //this.txtTotIva.Text = ((float.Parse(this.txtIVA.Text) / 100) * float.Parse(txtPreco.Text.ToString()) + float.Parse(txtPreco.Text.ToString())).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
            }
            else
                this.txtIVA.Enabled = false;
        }

        private void dgtProdutos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblCdCat_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Categoria ct = new Categoria();
            ct.ShowDialog();
            this.Cadastrar_Produts_Load(sender, e);
        }

        private void nbQuantidadeS_Validated(object sender, EventArgs e)
        {
            if (!String.IsNullOrWhiteSpace(this.txtPreco.Text))
                this.txtPreco_TextChanged(sender, e);
        }

        private void txtIVA_TextChanged(object sender, EventArgs e)
        {
            if (this.cbTaxa.selectedValue == "OUT")
                if (!String.IsNullOrWhiteSpace(this.txtIVA.Text))
                    this.txtTotIva.Text = ((float.Parse(this.txtIVA.Text) / 100) * float.Parse(txtPreco.Text.ToString()) + float.Parse(txtPreco.Text.ToString())).ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
                else
                    this.txtTotIva.Clear();
        }

        int vle, vlm;
        private void txtMargemL_Enter(object sender, EventArgs e)
        {
            vle = 1;
        }

        private void txtLucro_Leave(object sender, EventArgs e)
        {
            vlm = 0;
        }

        private void txtMargemL_Leave(object sender, EventArgs e)
        {
            vle = 0;
        }

        private void txtLucro_TextChanged(object sender, EventArgs e)
        {
            if (vfcll == 0)
            if (vle != 1)
                if (!String.IsNullOrWhiteSpace(this.txtLucro.Text))
                {
                    if (double.TryParse(this.txtLucro.Text, out f))
                    {
                        float ml = float.Parse((float.Parse(this.txtLucro.Text)).ToString());
                        ml = float.Parse((((float.Parse(this.txtLucro.Text) * 100) / double.Parse(this.txtPreco.Text))).ToString());
                        this.txtMargemL.Text = ml.ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
                    }
                    else
                    {
                        this.txtLucro.Clear();
                        MessageBox.Show("Formato de valor invalido para porcentagem!");
                    }
                }
                else
                    this.txtMargemL.Text = "0,00";
        }

        private void txtLucro_Enter(object sender, EventArgs e)
        {
            vlm = 1;
        }

        private void txtMargemL_TextChanged(object sender, EventArgs e)
        {
            if (vfcll == 0)
                if (vlm != 1)
                if (!String.IsNullOrWhiteSpace(this.txtMargemL.Text))
                {
                    if (double.TryParse(this.txtMargemL.Text, out f))
                    {
                        float ml = float.Parse((float.Parse(this.txtMargemL.Text)).ToString());
                        ml = float.Parse((((float.Parse(this.txtMargemL.Text) / 100) * float.Parse(this.txtPreco.Text))).ToString());
                        this.txtLucro.Text = ml.ToString("N2", CultureInfo.CreateSpecificCulture("pt-PT"));
                    }
                    else
                    {
                        this.txtMargemL.Clear();
                        MessageBox.Show("Formato de valor invalido para porcentagem!");
                    }
                }
                else
                    this.txtLucro.Text = "0,00";
        }
    }
}
