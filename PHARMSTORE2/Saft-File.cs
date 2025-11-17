using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace PHARMSTORE2
{
    public partial class Saft_File : Form
    {
        public Saft_File()
        {
            InitializeComponent();
        }

        private void btnGerar_Click(object sender, EventArgs e)
        {
            List<Vendas_Saft> vsf = new List<Vendas_Saft>();
            XmlSerializer ser = new XmlSerializer(typeof(List<Vendas_Saft>));
            vsf.Add(new Vendas_Saft { id = 1, produto = "Casa"});
            vsf.Add(new Vendas_Saft { id = 2, produto = "Livro" });
            Directory.SetCurrentDirectory("C:\\DC");
            using (FileStream fs = new FileStream(@"C:\DC\Saft-Vendas" + DateTime.Now.ToString("yyyy") + ".xml", FileMode.Create, FileAccess.Write))
            {
                ser.Serialize(fs, vsf);
                MessageBox.Show("Created");
            }
        }
    }
}
