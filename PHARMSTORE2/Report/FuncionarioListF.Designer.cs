namespace PHARMSTORE2.Report
{
    partial class FuncionarioListF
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
            this.FuncionariosList = new Microsoft.Reporting.WinForms.ReportViewer();
            ((System.ComponentModel.ISupportInitialize)(this.ListaBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // ListaBindingSource
            // 
            this.ListaBindingSource.DataSource = typeof(PharmStore.Lista);
            // 
            // FuncionariosList
            // 
            this.FuncionariosList.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.ListaBindingSource;
            this.FuncionariosList.LocalReport.DataSources.Add(reportDataSource1);
            this.FuncionariosList.LocalReport.ReportEmbeddedResource = "PHARMSTORE2.Report.FuncionariosList.rdlc";
            this.FuncionariosList.Location = new System.Drawing.Point(0, 0);
            this.FuncionariosList.Name = "FuncionariosList";
            this.FuncionariosList.Size = new System.Drawing.Size(1240, 538);
            this.FuncionariosList.TabIndex = 0;
            this.FuncionariosList.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.FullPage;
            this.FuncionariosList.ZoomPercent = 90;
            // 
            // FuncionarioListF
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1240, 538);
            this.Controls.Add(this.FuncionariosList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FuncionarioListF";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FuncionarioListF";
            this.Load += new System.EventHandler(this.FuncionarioListF_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ListaBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer FuncionariosList;
        private System.Windows.Forms.BindingSource ListaBindingSource;
    }
}