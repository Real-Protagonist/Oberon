namespace PHARMSTORE2
{
    partial class FC2Form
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
            this.fc2 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.ListaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.ListaBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // fc2
            // 
            this.fc2.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "Dados";
            reportDataSource1.Value = this.ListaBindingSource;
            this.fc2.LocalReport.DataSources.Add(reportDataSource1);
            this.fc2.LocalReport.ReportEmbeddedResource = "PHARMSTORE2.FC2.rdlc";
            this.fc2.Location = new System.Drawing.Point(0, 0);
            this.fc2.Name = "fc2";
            this.fc2.Size = new System.Drawing.Size(1287, 567);
            this.fc2.TabIndex = 0;
            this.fc2.PrintingBegin += new Microsoft.Reporting.WinForms.ReportPrintEventHandler(this.fc2_PrintingBegin);
            // 
            // ListaBindingSource
            // 
            this.ListaBindingSource.DataSource = typeof(PharmStore.Lista);
            // 
            // FC2Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1287, 567);
            this.Controls.Add(this.fc2);
            this.Name = "FC2Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FC2Form";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FC2Form_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ListaBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer fc2;
        private System.Windows.Forms.BindingSource ListaBindingSource;
    }
}