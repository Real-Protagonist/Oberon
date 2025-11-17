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
using System.IO;

namespace PHARMSTORE2
{
    public partial class Back : Form
    {
        private int pt;
        SqlCommand cmm;
        //SqlDataReader dr;

        public Back()
        {
            InitializeComponent();
            this.txtBD.Text = "C:\\DataBackup\\Oberon\\Store" + "_" + DateTime.Now.ToString("yyyyMMdd") + ".Bak";
        }
        private int cont;
        Connect dta = new Connect();

        private void btnBackup_Click(object sender, EventArgs e)
        {
            this.cont = 0;
            this.progress.Visible = true;
            this.lblText.Visible = true;
            this.backTime.Start();
        }

        public void backTime_Tick(object sender, EventArgs e)
        {
            this.cont += 2;

            if (this.cont == 100)
            {
                int n = 0;

                //try
                //{
                    dta.connect().Open();
                    if (pt != 0)
                    {
                    FileInfo fl = new FileInfo(Path.Combine(Application.StartupPath, @"Store.mdf"));
                        DateTime dt = DateTime.Now;
                        this.pbBar.Value = 0;
                        string dd = dt.Year + "" + dt.Day + "" + dt.Month;
                        if (!Directory.Exists(@"C:\DataBackup\Oberon"))
                            Directory.CreateDirectory(@"C:\DataBackup\Oberon");

                        string localConn = string.Format(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Store.mdf;Integrated Security=True;Pooling=false;");
                        SqlConnection commn = new SqlConnection();
                        commn.ConnectionString = localConn;
                        commn.Open();
                        SqlCommand lpd = commn.CreateCommand();
                        string pku = @"BACKUP DATABASE ""{0}"" TO DISK '{1}'";
                        pku = string.Format(@"BACKUP DATABASE [" + fl.FullName +@"] TO DISK='C:\DataBackup\Oberon\Store" + "_" + dd + ".Bak' WITH FORMAT, MEDIANAME = 'Z_SQLServerBackups', NAME='FULL BACKUP OF Store';");
                        SqlCommand bccomm = new SqlCommand(pku, commn);
                        bccomm.ExecuteNonQuery();
                        n = bccomm.ExecuteNonQuery();
                        if (n < 0)
                            this.lblText.Text = "Backup efectuado com successo!";
                    }
                    else
                    {
                        cmm = new SqlCommand("USE master;", dta.connect());
                        cmm.ExecuteNonQuery();
                        string str = @"ALTER DATABASE " + this.txtDBName.Text + " SET MULTI_USER WITH ROLLBACK IMMEDIATE";
                        cmm = new SqlCommand(str, dta.connect());
                        cmm.ExecuteNonQuery();
                        cmm = new SqlCommand(@"RESTORE DATABASE " + this.txtDBName.Text + " FROM DISK = '" + this.txtImportBD.Text + "' WITH REPLACE", dta.connect());
                        n = cmm.ExecuteNonQuery();
                    }

                    if (n < 0)
                    {
                        if (pt != 0)
                            this.lblText.Text = "Backup efectuado com sucesso!";
                        else
                            this.lblText.Text = "Restauro efectuado com sucesso!";
                    }
                //}
                //catch (SqlException)
                //{
                //    MessageBox.Show("Não foi possível realizar o processo.\nOcorreu um erro na conexão com Banco de Dados.\n\nTente novamente caso o problema permaneça solicite apoio técnico.", "Erro Backup/Restauro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //}
                //finally
                //{
                    dta.connect().Close();
                    this.backTime.Stop();
                    this.progress.Visible = false;
                //}
            }
            //this.cont += 2;

            //if (this.cont == 100)
            //{
            //    string local = @"C:\Backups";
            //    if (!Directory.Exists(local))
            //        Directory.CreateDirectory(local);

            //    local = "C:\\Backups\\Backup'" + DateTime.Now.ToString("yyyy-MM-dd") + ".sql'";
            //    using (MySqlConnection cn = new MySqlConnection(cnn.getstr()))
            //    {
            //        cn.Close();
            //        using (MySqlCommand cmd = new MySqlCommand())
            //        {
            //            using (MySqlBackup mbc = new MySqlBackup(cmd))
            //            {
            //                cmd.Connection = cn;
            //                cn.Open();
            //                if (pt != 0)
            //                    mbc.ExportToFile(local);
            //                else
            //                    mbc.ImportFromFile(local);

            //                cn.Close();
            //                this.backTime.Stop();
            //                this.progress.Visible = false;

            //                if (pt != 0)
            //                    this.lblText.Text = "Backup efectuado com sucesso!";
            //                else
            //                    this.lblText.Text = "Restauro efectuado com sucesso!";
            //            }
            //        }
            //    }
            //}
        }

        private void bdBack_Click(object sender, EventArgs e)
        {
            pt                      = 1;
            this.cont               = 0;
            this.progress.Visible   = true;
            this.lblText.Text       = "Aguarde enquanto o backup do banco de dados está em andamento.";
            this.lblText.Visible    = true;
            this.backTime.Start();
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(this.txtDBName.Text))
                MessageBox.Show("Seleccione um Backup para o restauro.", "Restauro BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
            {
                pt                      = 0;
                this.cont               = 0;
                this.progress.Visible   = true;
                this.lblText.Text       = "Aguarde enquanto o restauro do banco de dados está em andamento.";
                this.lblText.Visible    = true;
                this.backTime.Start();
            }
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            OpenFileDialog opf = new OpenFileDialog();
            if (Directory.Exists(@"C:\DataBackup\Oberon"))
                opf.InitialDirectory = @"C:\DataBackup\Oberon\";
            else
                opf.InitialDirectory = @"C:\";

            opf.Title               = "Browse Text File";
            opf.CheckFileExists     = true;
            opf.CheckPathExists     = true;
            opf.DefaultExt          = "BAK";
            opf.Filter              = "Text files (*.bak)|*.bak| All Files (*.*)|*.*";
            opf.FilterIndex         = 2;
            opf.RestoreDirectory    = true;
            opf.ReadOnlyChecked     = true;
            opf.ShowReadOnly        = true;

            if (opf.ShowDialog() == DialogResult.OK)
            {
                this.txtImportBD.Text   = opf.FileName;
                this.txtDBName.Text     = "Store";
            }
        }
    }
}
