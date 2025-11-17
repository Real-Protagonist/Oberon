namespace PHARMSTORE2.Report
{
    partial class ProdutosCat
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.ListaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.Produtos = new Microsoft.Reporting.WinForms.ReportViewer();
            this.bunifuCustomLabel6 = new Bunifu.Framework.UI.BunifuCustomLabel();
            this.cbCat = new Bunifu.Framework.UI.BunifuDropdown();
            ((System.ComponentModel.ISupportInitialize)(this.ListaBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // ListaBindingSource
            // 
            this.ListaBindingSource.DataSource = typeof(PharmStore.Lista);
            // 
            // Produtos
            // 
            this.Produtos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.ListaBindingSource;
            this.Produtos.LocalReport.DataSources.Add(reportDataSource1);
            this.Produtos.LocalReport.ReportEmbeddedResource = "PHARMSTORE2.Report.ProdutoCategoria.rdlc";
            this.Produtos.Location = new System.Drawing.Point(3, 81);
            this.Produtos.Name = "Produtos";
            this.Produtos.Size = new System.Drawing.Size(1379, 455);
            this.Produtos.TabIndex = 0;
            this.Produtos.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.FullPage;
            this.Produtos.ZoomPercent = 90;
            // 
            // bunifuCustomLabel6
            // 
            this.bunifuCustomLabel6.AutoSize = true;
            this.bunifuCustomLabel6.BackColor = System.Drawing.Color.Transparent;
            this.bunifuCustomLabel6.Location = new System.Drawing.Point(49, 43);
            this.bunifuCustomLabel6.Name = "bunifuCustomLabel6";
            this.bunifuCustomLabel6.Size = new System.Drawing.Size(52, 13);
            this.bunifuCustomLabel6.TabIndex = 14;
            this.bunifuCustomLabel6.Text = "Categoria";
            // 
            // cbCat
            // 
            this.cbCat.BackColor = System.Drawing.Color.Transparent;
            this.cbCat.BorderRadius = 3;
            this.cbCat.ForeColor = System.Drawing.Color.White;
            this.cbCat.Items = new string[] {
        "Ampolas",
        "Antibióticos",
        "Ceringas",
        "Preservativos",
        "Perfumes",
        "Gotas",
        "Inalador",
        "Cremes",
        "Sondas",
        "Sobões",
        "Shampoo",
        "Charope",
        "Injecção",
        "Capsulas",
        "Tester",
        "Outros"};
            this.cbCat.Location = new System.Drawing.Point(107, 38);
            this.cbCat.Name = "cbCat";
            this.cbCat.NomalColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(46)))), ((int)(((byte)(59)))));
            this.cbCat.onHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(36)))), ((int)(((byte)(49)))));
            this.cbCat.selectedIndex = 0;
            this.cbCat.Size = new System.Drawing.Size(222, 23);
            this.cbCat.TabIndex = 13;
            // 
            // ProdutosCat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1386, 537);
            this.Controls.Add(this.bunifuCustomLabel6);
            this.Controls.Add(this.cbCat);
            this.Controls.Add(this.Produtos);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ProdutosCat";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ProdutosCat";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.ProdutosCat_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ListaBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer Produtos;
        private Bunifu.Framework.UI.BunifuCustomLabel bunifuCustomLabel6;
        private Bunifu.Framework.UI.BunifuDropdown cbCat;
        private System.Windows.Forms.BindingSource ListaBindingSource;
    }
}