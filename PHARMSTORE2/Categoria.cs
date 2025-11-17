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
using PharmStore;
using Dapper;

namespace PHARMSTORE2
{
    public partial class Categoria : MaterialSkin.Controls.MaterialForm
    {
        Connect cn = new Connect();
        SqlCommand cmm;
        SqlDataReader dr;

        public Categoria()
        {
            InitializeComponent();

            MaterialSkin.MaterialSkinManager mst = MaterialSkin.MaterialSkinManager.Instance;
            mst.AddFormToManage(this);
            mst.ColorScheme = new MaterialSkin.ColorScheme(MaterialSkin.Primary.LightBlue800, MaterialSkin.Primary.LightBlue900, MaterialSkin.Primary.Blue400, MaterialSkin.Accent.Cyan100, MaterialSkin.TextShade.WHITE);
        }

        private void Categoria_Load(object sender, EventArgs e)
        {
            txtCategoria.SelectAll();
            cn.connect().Open();
            string str = "SELECT Categoria as tipo FROM Categorias ORDER BY Categoria";
            this.listaBindingSource.DataSource = cn.connect().Query<Lista>(str, commandType: CommandType.Text);
            this.dgCategorias.Refresh();

            if (this.dgCategorias.Rows.Count > 0)
                for (int i = 0; i < this.dgCategorias.Rows.Count; i++)
                    if (i < 10)
                        this.dgCategorias.Rows[i].Cells[0].Value = "0"+ "" + (i + 1);
                    else
                        this.dgCategorias.Rows[i].Cells[0].Value = i + 1;

            this.dgCategorias.Refresh();
            cn.connect().Close();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            LICENSE lc = new LICENSE();

            if (lc.vrfL() > 0)
            {
                int idd = 0;
                if (!String.IsNullOrWhiteSpace(this.txtCategoria.Text))
                {
                    cn.connect().Open();
                    cmm = new SqlCommand("SELECT id_categoria as id FROM Categorias WHERE Categoria LIKE '" + this.txtCategoria.Text + "'", cn.connect());
                    dr = cmm.ExecuteReader();
                    if (dr.Read())
                        if (!String.IsNullOrEmpty(dr["id"].ToString()))
                            idd = int.Parse(dr["id"].ToString());
                    dr.Close();

                    if (idd == 0)
                    {
                        cmm = new SqlCommand("INSERT INTO Categorias (Categoria) VALUES ('" + this.txtCategoria.Text + "')", cn.connect());
                        cmm.ExecuteNonQuery();
                        cn.connect().Close();
                        this.Categoria_Load(sender, e);
                        this.txtCategoria.Clear();
                    }
                    else
                        MessageBox.Show("A categoria já existe!");
                }
                else
                    MessageBox.Show("Preencha o campo.");
            }
            else
                MessageBox.Show("O Software expirou!\nContacte o fornecedor para adquirir uma licença válida.", "Produto Expirado", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private void txtCategoria_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.Handled = (e.KeyChar) == (char)Keys.Enter)
                this.btnCadastrar_Click(sender, e);
        }
    }
}
