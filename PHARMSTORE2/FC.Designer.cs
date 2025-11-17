namespace PHARMSTORE2
{
    partial class FC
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
            this.factura = new Microsoft.Reporting.WinForms.ReportViewer();
            ((System.ComponentModel.ISupportInitialize)(this.ListaBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // ListaBindingSource
            // 
            this.ListaBindingSource.DataSource = typeof(PharmStore.Lista);
            // 
            // factura
            // 
            this.factura.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.ListaBindingSource;
            this.factura.LocalReport.DataSources.Add(reportDataSource1);
            this.factura.LocalReport.ReportEmbeddedResource = "PHARMSTORE2.Factura.rdlc";
            this.factura.Location = new System.Drawing.Point(0, 0);
            this.factura.Name = "factura";
            this.factura.Size = new System.Drawing.Size(1256, 619);
            this.factura.TabIndex = 0;
            this.factura.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.FullPage;
            this.factura.ZoomPercent = 90;
            this.factura.PrintingBegin += new Microsoft.Reporting.WinForms.ReportPrintEventHandler(this.factura_PrintingBegin);
            // 
            // FC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1256, 619);
            this.Controls.Add(this.factura);
            this.Name = "FC";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FC";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FC_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ListaBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer factura;
        private System.Windows.Forms.BindingSource ListaBindingSource;
    }
}