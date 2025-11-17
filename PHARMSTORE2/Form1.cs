using IMPAL;
using PharmStore;
using PHARMSTORE2;
using PHARMSTORE2.About;
using PHARMSTORE2.Report;
using School2;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GESTFARMA_TEST
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();

            Left = Top = 0;
            this.Height = Screen.PrimaryScreen.WorkingArea.Height;
            this.Location = Screen.PrimaryScreen.WorkingArea.Location;
            this.Size = new Size(Screen.PrimaryScreen.Bounds.Width, Screen.PrimaryScreen.WorkingArea.Size.Height - 10);

            if (Login1.nv == 2)
            {
                this.itemBackupBD.Visible = false;
                this.itemCadastro.Visible = false;
                this.itemCadCateg.Visible = false;
                this.itemCadClientes.Visible = false;
                this.itemConfig.Visible = false;
                this.itemFornecedor.Visible = false;
                //this.itemCompras.Visible = false;
                this.PNFornecedores.Visible = false;
                this.PNCompras.Visible = false;
                this.PNLucros.Visible = false;
                this.PNProdutos.Visible = false;
                this.PNClientes.Visible = false;
                this.itemFuncionarios.Visible = false;
                this.vendaPorFuncionáriosToolStripMenuItem.Visible = false;
                this.ficheiroSAFTXMLTool.Visible = false;
                this.itemRegist.Visible = false;
            }

            if (Login1.nv == 1)
            {
                this.itemBackupBD.Visible = false;
                this.itemCadastro.Visible = false;
                this.itemConfig.Visible = false;
                this.PNCompras.Visible = false;
                this.PNLucros.Visible = false;
            }
        }

        private void novoForm(object form)
        {
            Form nf = form as Form;

            if (this.mainControl.Controls.Count > 0)
                this.mainControl.Controls.RemoveAt(0);

            nf.TopLevel = false;
            nf.Dock = DockStyle.Fill;
            this.mainControl.Controls.Add(nf);
            this.mainControl.Tag = nf;
            nf.Show();
        }

        private bool clp = false;
        public static int d;
        private int clV;

        //NumberFormatInfo m = new CultureInfo("en-US").NumberFormat;
        //CultureInfo df = new CultureInfo("pt-PT");

        Funcoes fc = new Funcoes();
        public void Form1_Load(object sender, EventArgs e)
        {
            this.lblUser.Text = IMPAL.Login1.idf;
            this.data.Start();

            if (fc.exp() > 0)
            {
                this.lblNot.Text = fc.exp().ToString();
                this.pnlNot.Visible = true;
            }
            else
            {
                this.lblNot.Text = "0";
                this.pnlNot.Visible = false;
            }
            //df.NumberFormat.NumberDecimalSeparator = ".";
            //df.NumberFormat.NumberGroupSeparator = "";
            //double d = double.Parse("2323,34");
            //MessageBox.Show(d.ToString("N2", df));

            this.novoForm(new PHARMSTORE2.Home());
            LICENSE lc = new LICENSE();
            if (lc.vrfL() > 0 && lc.vrfL() <= 30)
            {
                this.lblExpi.Visible = true;
                this.lblExpi.Text = ("Expira dentro de " + lc.vrfL().ToString() + " dias");
            }
            if (lc.vrfL() <= 0)
            {
                this.lblExpi.Visible = true;
                this.lblExpi.Text = ("O Produto Expirou!");
            }
        }

        private void panelcabecario_Paint(object sender, PaintEventArgs e)
        {

        }

        private void PBSair_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Tem certeza que pretendes sair?", "Sair", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                IMPAL.Login1 lg = new IMPAL.Login1(1);
                this.Hide();
                lg.Show();
            }
        }

        private void LBPrincipal_MouseLeave(object sender, EventArgs e)
        {
            this.PNPrincipal.BackColor = Color.Transparent;
            this.SPPrincipal.LineColor = Color.FromArgb(37, 46, 59);
        }

        private void LBPrincipal_MouseMove(object sender, MouseEventArgs e)
        {
            this.PNPrincipal.BackColor = Color.FromArgb(57, 56, 69);
            this.SPPrincipal.LineColor = Color.DodgerBlue;
        }

        private void PBMenu_Click(object sender, EventArgs e)
        {
            //this.novoForm(new PHARMSTORE2.Home());
            this.Form1_Load(sender, e);
        }

        private void PBMenu_MouseMove(object sender, MouseEventArgs e)
        {
            this.LBPrincipal_MouseMove(sender, e);
        }

        private void PBMenu_MouseLeave(object sender, EventArgs e)
        {
            this.LBPrincipal_MouseLeave(sender, e);
        }

        public int getCVLV()
        {
            return this.clV;
        }

        public void setCVLV(int cVL)
        {
            this.clV = cVL;
        }
        private void LblVendas_Click(object sender, EventArgs e)
        {
            this.setCVLV(1);
            Compra cp = new Compra();
            cp.ShowDialog();
            this.setCVLV(0);
            this.Form1_Load(sender, e);
            this.LblCompras_MouseLeave(sender, e);
        }

        private void LblVendas_MouseLeave(object sender, EventArgs e)
        {
            if (getCVLV() != 1)
            {
                this.PNVendas.BackColor = Color.Transparent;
                this.SPVendas.LineColor = Color.FromArgb(37, 46, 59);
            }
        }

        private void LblVendas_MouseMove(object sender, MouseEventArgs e)
        {
            this.PNVendas.BackColor = Color.FromArgb(57, 56, 69);
            this.SPVendas.LineColor = Color.DodgerBlue;
        }

        private void PBVendas_MouseMove(object sender, MouseEventArgs e)
        {
            this.LblVendas_MouseMove(sender, e);
        }

        private void PBVendas_MouseLeave(object sender, EventArgs e)
        {
            this.LblVendas_MouseLeave(sender, e);
        }

        private void LblCompras_Click(object sender, EventArgs e)
        {
            this.novoForm(new Gastos());
        }

        private void LblCompras_MouseMove(object sender, MouseEventArgs e)
        {
            this.PNCompras.BackColor = Color.FromArgb(57, 56, 69);
            this.SPCompras.LineColor = Color.DodgerBlue;
        }

        private void LblCompras_MouseLeave(object sender, EventArgs e)
        {
            this.PNCompras.BackColor = Color.Transparent;
            this.SPCompras.LineColor = Color.FromArgb(37, 46, 59);
        }

        private void PBCompras_MouseMove(object sender, MouseEventArgs e)
        {
            this.LblCompras_MouseMove(sender, e);
        }

        private void PBCompras_MouseLeave(object sender, EventArgs e)
        {
            this.LblCompras_MouseLeave(sender, e);
        }

        private void LblProdutos_MouseMove(object sender, MouseEventArgs e)
        {
            this.PNProdutos.BackColor = Color.FromArgb(57, 56, 69);
            this.SPProdutos.LineColor = Color.DodgerBlue;
        }

        public int getCVLP()
        {
            return this.cvlP;
        }

        public void setCVLP(int cVlp)
        {
            this.cvlP = cVlp;
        }
        public void LblProdutos_MouseLeave(object sender, EventArgs e)
        {
            if (getCVLP() != 1)
            {
                this.PNProdutos.BackColor = Color.Transparent;
                this.SPProdutos.LineColor = Color.FromArgb(37, 46, 59);
            }
        }

        private void PBProdutos_MouseMove(object sender, MouseEventArgs e)
        {
            this.LblProdutos_MouseMove(sender, e);
        }

        private void PBProdutos_MouseLeave(object sender, EventArgs e)
        {
            this.LblProdutos_MouseLeave(sender, e);
        }

        private void LblLucros_MouseMove(object sender, MouseEventArgs e)
        {
            this.PNLucros.BackColor = Color.FromArgb(57, 56, 69);
            this.SPLucros.LineColor = Color.DodgerBlue;
        }

        private void LblLucros_MouseLeave(object sender, EventArgs e)
        {
            this.PNLucros.BackColor = Color.Transparent;
            this.SPLucros.LineColor = Color.FromArgb(37, 46, 59);
        }

        private void PBLucros_MouseMove(object sender, MouseEventArgs e)
        {
            this.LblLucros_MouseMove(sender, e);
        }

        private void PBLucros_MouseLeave(object sender, EventArgs e)
        {
            this.LblLucros_MouseLeave(sender, e);
        }

        private void LblClientes_MouseMove(object sender, MouseEventArgs e)
        {
            this.PNClientes.BackColor = Color.FromArgb(57, 56, 69);
            this.SPClientes.LineColor = Color.DodgerBlue;
        }

        private void LblClientes_MouseLeave(object sender, EventArgs e)
        {
            this.PNClientes.BackColor = Color.Transparent;
            this.SPClientes.LineColor = Color.FromArgb(37, 46, 59);
        }

        private void PBClientes_MouseMove(object sender, MouseEventArgs e)
        {
            this.LblClientes_MouseMove(sender, e);
        }

        private void PBClientes_MouseLeave(object sender, EventArgs e)
        {
            this.LblClientes_MouseLeave(sender, e);
        }

        private void PBFornecedores_MouseMove(object sender, MouseEventArgs e)
        {
            this.lblFornece_MouseMove(sender, e);
        }

        private void PBFornecedores_MouseLeave(object sender, EventArgs e)
        {
            this.lblFornece_MouseLeave(sender, e);
        }

        private void LblSair_MouseMove(object sender, MouseEventArgs e)
        {
            this.PNSair.BackColor = Color.FromArgb(57, 56, 69);
            this.SPSair.LineColor = Color.DodgerBlue;
        }

        private void LblSair_MouseLeave(object sender, EventArgs e)
        {
            this.PNSair.BackColor = Color.Transparent;
            this.SPSair.LineColor = Color.FromArgb(37, 46, 59);
        }

        private void PBSair_MouseMove(object sender, MouseEventArgs e)
        {
            this.LblSair_MouseMove(sender, e);
        }

        private void PBSair_MouseLeave(object sender, EventArgs e)
        {
            this.LblSair_MouseLeave(sender, e);
        }

        private void LblSair_Click(object sender, EventArgs e)
        {
            this.PBSair_Click(sender, e);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (clp)
            {
                this.panelMenu.Width += 18;//8
                if (panelMenu.Width == panelMenu.MaximumSize.Width)
                {
                    clp = false;
                    timer1.Stop();
                }
            }
            else
            {
                this.panelMenu.Width -= 18;//8
                if (panelMenu.Width == panelMenu.MinimumSize.Width)
                {
                    clp = true;
                    timer1.Stop();
                }
            }
        }

        private void PBMenu_Click_1(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private int cvlP = 0;

        public int getCVL()
        {
            return cvlP;
        }
        public void setCVL(int cvlpp)
        {
            this.cvlP = cvlpp;
        }

        private void LblProdutos_Click(object sender, EventArgs e)
        {
            setCVL(1);
            this.novoForm(new Cadastrar_Produts());
        }

        private void LblClientes_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Funcionalidade em Desenvolvimento!");
        }

        private void lblFornece_Click(object sender, EventArgs e)
        {
            this.novoForm(new Fornecedor());
        }

        private void lblFornece_MouseMove(object sender, MouseEventArgs e)
        {
            this.PNFornecedores.BackColor = Color.FromArgb(57, 56, 69);
            this.SPFornecedores.LineColor = Color.DodgerBlue;
        }

        private void lblFornece_MouseLeave(object sender, EventArgs e)
        {
            this.PNFornecedores.BackColor = Color.Transparent;
            this.SPFornecedores.LineColor = Color.FromArgb(37, 46, 59);
        }

        private void data_Tick(object sender, EventArgs e)
        {
            this.lblHora.Text = (DateTime.Now.DayOfWeek.ToString() + ", " + DateTime.Now.ToLongDateString() + " " + DateTime.Now.ToString("HH:mm:ss")).ToString();
        }

        private void LblPrincipal_Click(object sender, EventArgs e)
        {
            this.PBMenu_Click(sender, e);
        }

        private void itemIVTProdutos_Click(object sender, EventArgs e)
        {
            if (Login1.nv == 0 || Login1.nv == 1)
                this.novoForm(new PHARMSTORE2.Report.InventarioF());
            else
                this.novoForm(new iventarioNS());
        }

        private void utilitáriosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.utilitáriosToolStripMenuItem.ForeColor = Color.Black;
        }

        private void utilitáriosToolStripMenuItem_DropDownClosed(object sender, EventArgs e)
        {
            this.utilitáriosToolStripMenuItem.ForeColor = Color.White;
        }

        private void utilitáriosToolStripMenuItem_DropDownOpened(object sender, EventArgs e)
        {
            this.utilitáriosToolStripMenuItem.ForeColor = Color.Black;
        }

        private void itemFornecedor_Click(object sender, EventArgs e)
        {
            this.novoForm(new Cadastrar_Funcionarios());
        }

        private void itemProdutos_Click(object sender, EventArgs e)
        {
            this.novoForm(new PharmStore.Cadastrar_Produts());
        }

        private void itemVendas_Click(object sender, EventArgs e)
        {
            Compra cp = new Compra();
            cp.ShowDialog();
        }

        private void itemProcess_Click(object sender, EventArgs e)
        {
            this.itemProcess.ForeColor = Color.Black;
        }

        private void itemProcess_DropDownOpened(object sender, EventArgs e)
        {
            this.itemProcess_Click(sender, e);
        }

        private void itemProcess_DropDownClosed(object sender, EventArgs e)
        {
            this.itemProcess.ForeColor = Color.White;
        }

        private void itemCadastro_Click(object sender, EventArgs e)
        {
            this.itemCadastro.ForeColor = Color.Black;
        }

        private void itemCadastro_DropDownClosed(object sender, EventArgs e)
        {
            this.itemCadastro.ForeColor = Color.White;
        }

        private void itemCadastro_DropDownOpened(object sender, EventArgs e)
        {
            this.itemCadastro_Click(sender, e);
        }

        private void itemConsultas_Click(object sender, EventArgs e)
        {
            this.itemConsultas.ForeColor = Color.Black;
        }

        private void itemConsultas_DropDownClosed(object sender, EventArgs e)
        {
            this.itemConsultas.ForeColor = Color.White;
        }

        private void itemConsultas_DropDownOpened(object sender, EventArgs e)
        {
            this.itemConsultas_Click(sender, e);
        }

        private void itemListas_Click(object sender, EventArgs e)
        {
            this.itemListas.ForeColor = Color.Black;
        }

        private void itemListas_DropDownClosed(object sender, EventArgs e)
        {
            this.itemListas.ForeColor = Color.White;
        }

        private void itemListas_DropDownOpened(object sender, EventArgs e)
        {
            this.itemListas_Click(sender, e);
        }

        private void itemConfig_Click(object sender, EventArgs e)
        {
            this.itemConfig.ForeColor = Color.Black;
        }

        private void itemConfig_DropDownClosed(object sender, EventArgs e)
        {
            this.itemConfig.ForeColor = Color.White;
        }

        private void itemConfig_DropDownOpened(object sender, EventArgs e)
        {
            this.itemConfig_Click(sender, e);
        }

        private void itemSobreM_Click(object sender, EventArgs e)
        {
            this.itemSobreM.ForeColor = Color.Black;
        }

        private void itemSobreM_DropDownClosed(object sender, EventArgs e)
        {
            this.itemSobreM.ForeColor = Color.White;
        }

        private void itemSobreM_DropDownOpened(object sender, EventArgs e)
        {
            this.itemSobreM_Click(sender, e);
        }

        private void itemCadCateg_Click_1(object sender, EventArgs e)
        {
            Categoria ctg = new Categoria();
            ctg.ShowDialog();
        }

        private void itemCadClientes_Click(object sender, EventArgs e)
        {
            this.novoForm(new Fornecedor());
        }

        private void vendasDiáriasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.novoForm(new Vendas());
        }

        private void itemBackupBD_Click(object sender, EventArgs e)
        {
            this.novoForm(new Back());
        }

        private void itemCalculadora_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("calc.exe");
            }
            catch (Exception)
            {

                MessageBox.Show("O sistema não conseguiu localizar o ficheiro especificado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void blocoDeNotasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("Notepad.exe");
            }
            catch (Exception)
            {

                MessageBox.Show("O sistema não conseguiu localizar o ficheiro especificado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void itemWord_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(@"Winword.exe");
            }
            catch (Exception)
            {

                MessageBox.Show("O sistema não conseguiu localizar o ficheiro especificado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void itemExcel_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(@"Winexcel.exe");
            }
            catch (Exception)
            {

                MessageBox.Show("O sistema não conseguiu localizar o ficheiro especificado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ItemProdutosList_Click(object sender, EventArgs e)
        {
            this.novoForm(new PHARMSTORE2.Report.ListaProdutosF());
        }

        private void listaDeProdutosPorCategoriaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.novoForm(new PHARMSTORE2.Report.FuncionarioListF());
        }

        private void vendaPorFuncionáriosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.novoForm(new PHARMSTORE2.Report.VendasFuncionarioF());
        }

        private void itemPExpires_Click(object sender, EventArgs e)
        {
            this.novoForm(new VendasDia());
        }

        private void itemPExp_Click(object sender, EventArgs e)
        {
            this.novoForm(new PHARMSTORE2.Report.PPVencerForm());
        }

        private void LblLucros_Click(object sender, EventArgs e)
        {
            this.novoForm(new Lucros());
        }

        private void itemConfBD_Click(object sender, EventArgs e)
        {
            BDConfig bd = new BDConfig();
            bd.ShowDialog();
        }

        private void lblExpi_Click(object sender, EventArgs e)
        {
            LICENSE lc = new LICENSE();
            if (lc.vrfL() <= 0)
                MessageBox.Show("O Produto expirou!.\nAdquira uma Licença válida para continuar a usar o produto.", "Licença", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Restam " + lc.vrfL() + " dias para o Software expirar.\nAdquira uma Licença válida para continuar a usar\no produto.", "Licença", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void itemRegist_Click(object sender, EventArgs e)
        {
            LICENSE lc = new LICENSE();
            lc.ShowDialog();
        }

        public static int nm, nm1;

        private void itemEmpresa_Click(object sender, EventArgs e)
        {
            Empresa ep = new Empresa();
            ep.ShowDialog();
        }

        private void panelMenu_Paint(object sender, PaintEventArgs e)
        {

        }

        private void itemSobre_Click(object sender, EventArgs e)
        {
            Abouts ab = new Abouts();
            ab.ShowDialog();
        }

        private void lblNot_Click(object sender, EventArgs e)
        {
            if (lblNot.Text != "0")
                MessageBox.Show("Alguns medicamentos encontram-se fora do prazo.");
            else
                MessageBox.Show("Não há nenhuma notificação");
        }

        private void ItemFact_Click(object sender, EventArgs e)
        {
            int i = 0;
            do
            {
                FREmited fr = new FREmited();
                fr.ShowDialog();
                if (nm != 0)
                {
                    fr.Close();
                    ModalF mdf = new ModalF();
                    mdf.ShowDialog();
                    if (nm1 != 0)
                    {
                        i = 1;
                        FC.tp = 1;
                        this.novoForm(new FC());
                    }
                    else
                        fr.Close();
                }
                else
                {
                    fr.Close();
                    i = 1;
                }
            } while (i != 1);
        }

        private void pbClose_MouseMove(object sender, MouseEventArgs e)
        {
            this.pbClose.BackColor = Color.Firebrick;
        }

        private void pbClose_MouseLeave(object sender, EventArgs e)
        {
            this.pbClose.BackColor = Color.Transparent;
        }

        private void pbClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void listaDeFornecedores_Click(object sender, EventArgs e)
        {
            novoForm(new SuplierForm());
        }

        private void listaDeProdDes_Click(object sender, EventArgs e)
        {
            novoForm(new ProdDesact());
        }

        private void ficheiroSAFTXMLTool_Click(object sender, EventArgs e)
        {
            PHARMSTORE2.SAF_T.SAFT ft = new PHARMSTORE2.SAF_T.SAFT();
            ft.ShowDialog();
        }

        private void centralDeSuporteTool_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://localhost/mistyc/index.php");
        }

        private void itemCompras_Click(object sender, EventArgs e)
        {
            this.novoForm(new Gastos());
        }

        private void itemUsuarios_Click(object sender, EventArgs e)
        {
            Usuarios us = new Usuarios();
            us.ShowDialog();
        }
    }
}
