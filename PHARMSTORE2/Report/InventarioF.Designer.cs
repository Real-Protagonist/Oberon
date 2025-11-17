namespace PHARMSTORE2.Report
{
    partial class InventarioF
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
            this.Inventario = new Microsoft.Reporting.WinForms.ReportViewer();
            ((System.ComponentModel.ISupportInitialize)(this.ListaBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // ListaBindingSource
            // 
            this.ListaBindingSource.DataSource = typeof(PharmStore.Lista);
            // 
            // Inventario
            // 
            this.Inventario.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.Inventario.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.ListaBindingSource;
            this.Inventario.LocalReport.DataSources.Add(reportDataSource1);
            this.Inventario.LocalReport.ReportEmbeddedResource = "PHARMSTORE2.Report.Inventario.rdlc";
            this.Inventario.Location = new System.Drawing.Point(0, 0);
            this.Inventario.Name = "Inventario";
            this.Inventario.Size = new System.Drawing.Size(1354, 551);
            this.Inventario.TabIndex = 0;
            this.Inventario.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.FullPage;
            this.Inventario.ZoomPercent = 90;
            // 
            // InventarioF
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1354, 551);
            this.Controls.Add(this.Inventario);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "InventarioF";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "InventarioF";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.InventarioF_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ListaBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer Inventario;
        private System.Windows.Forms.BindingSource ListaBindingSource;
    }
}