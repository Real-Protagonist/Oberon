namespace PHARMSTORE2
{
    partial class iventarioNS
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
            this.iventario = new Microsoft.Reporting.WinForms.ReportViewer();
            this.ListaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.ListaBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // iventario
            // 
            this.iventario.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.ListaBindingSource;
            this.iventario.LocalReport.DataSources.Add(reportDataSource1);
            this.iventario.LocalReport.ReportEmbeddedResource = "PHARMSTORE2.Report.IventarioNSP.rdlc";
            this.iventario.Location = new System.Drawing.Point(0, 0);
            this.iventario.Name = "iventario";
            this.iventario.Size = new System.Drawing.Size(1477, 658);
            this.iventario.TabIndex = 0;
            // 
            // ListaBindingSource
            // 
            this.ListaBindingSource.DataSource = typeof(PharmStore.Lista);
            // 
            // iventarioNS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1477, 658);
            this.Controls.Add(this.iventario);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "iventarioNS";
            this.Text = "iventarioNS";
            this.Load += new System.EventHandler(this.iventarioNS_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ListaBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer iventario;
        private System.Windows.Forms.BindingSource ListaBindingSource;
    }
}