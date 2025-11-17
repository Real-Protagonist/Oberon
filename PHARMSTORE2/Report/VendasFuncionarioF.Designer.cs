namespace PHARMSTORE2.Report
{
    partial class VendasFuncionarioF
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VendasFuncionarioF));
            this.ListaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.vendasF = new Microsoft.Reporting.WinForms.ReportViewer();
            this.btnFilter = new Bunifu.Framework.UI.BunifuFlatButton();
            this.bunifuCustomLabel6 = new Bunifu.Framework.UI.BunifuCustomLabel();
            this.cbFuncionarios = new iTalk.iTalk_ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.ListaBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // ListaBindingSource
            // 
            this.ListaBindingSource.DataSource = typeof(PharmStore.Lista);
            // 
            // vendasF
            // 
            this.vendasF.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.ListaBindingSource;
            this.vendasF.LocalReport.DataSources.Add(reportDataSource1);
            this.vendasF.LocalReport.ReportEmbeddedResource = "PHARMSTORE2.Report.VendasFuncionarios.rdlc";
            this.vendasF.Location = new System.Drawing.Point(3, 74);
            this.vendasF.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.vendasF.Name = "vendasF";
            this.vendasF.Size = new System.Drawing.Size(1662, 662);
            this.vendasF.TabIndex = 0;
            this.vendasF.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.PageWidth;
            this.vendasF.ZoomPercent = 90;
            // 
            // btnFilter
            // 
            this.btnFilter.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(182)))), ((int)(((byte)(204)))));
            this.btnFilter.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnFilter.BorderRadius = 3;
            this.btnFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.btnFilter.ButtonText = "";
            this.btnFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFilter.DisabledColor = System.Drawing.Color.Gray;
            this.btnFilter.Iconcolor = System.Drawing.Color.Transparent;
            this.btnFilter.Iconimage = ((System.Drawing.Image)(resources.GetObject("btnFilter.Iconimage")));
            this.btnFilter.Iconimage_right = null;
            this.btnFilter.Iconimage_right_Selected = null;
            this.btnFilter.Iconimage_Selected = null;
            this.btnFilter.IconMarginLeft = -2;
            this.btnFilter.IconMarginRight = 0;
            this.btnFilter.IconRightVisible = true;
            this.btnFilter.IconRightZoom = 0D;
            this.btnFilter.IconVisible = true;
            this.btnFilter.IconZoom = 155D;
            this.btnFilter.IsTab = false;
            this.btnFilter.Location = new System.Drawing.Point(419, 28);
            this.btnFilter.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(182)))), ((int)(((byte)(204)))));
            this.btnFilter.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(129)))), ((int)(((byte)(77)))));
            this.btnFilter.OnHoverTextColor = System.Drawing.Color.White;
            this.btnFilter.selected = false;
            this.btnFilter.Size = new System.Drawing.Size(39, 32);
            this.btnFilter.TabIndex = 77;
            this.btnFilter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFilter.Textcolor = System.Drawing.Color.White;
            this.btnFilter.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // bunifuCustomLabel6
            // 
            this.bunifuCustomLabel6.AutoSize = true;
            this.bunifuCustomLabel6.BackColor = System.Drawing.Color.Transparent;
            this.bunifuCustomLabel6.Location = new System.Drawing.Point(25, 34);
            this.bunifuCustomLabel6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.bunifuCustomLabel6.Name = "bunifuCustomLabel6";
            this.bunifuCustomLabel6.Size = new System.Drawing.Size(84, 16);
            this.bunifuCustomLabel6.TabIndex = 75;
            this.bunifuCustomLabel6.Text = "Funcionários";
            // 
            // cbFuncionarios
            // 
            this.cbFuncionarios.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.cbFuncionarios.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbFuncionarios.DropDownHeight = 100;
            this.cbFuncionarios.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFuncionarios.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbFuncionarios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(142)))), ((int)(((byte)(142)))));
            this.cbFuncionarios.FormattingEnabled = true;
            this.cbFuncionarios.HoverSelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(241)))), ((int)(((byte)(241)))));
            this.cbFuncionarios.IntegralHeight = false;
            this.cbFuncionarios.ItemHeight = 20;
            this.cbFuncionarios.Location = new System.Drawing.Point(116, 27);
            this.cbFuncionarios.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbFuncionarios.Name = "cbFuncionarios";
            this.cbFuncionarios.Size = new System.Drawing.Size(293, 26);
            this.cbFuncionarios.StartIndex = 0;
            this.cbFuncionarios.TabIndex = 76;
            // 
            // VendasFuncionarioF
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1669, 741);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.cbFuncionarios);
            this.Controls.Add(this.bunifuCustomLabel6);
            this.Controls.Add(this.vendasF);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "VendasFuncionarioF";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "VendasFuncionarioF";
            this.Load += new System.EventHandler(this.VendasFuncionarioF_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ListaBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer vendasF;
        private System.Windows.Forms.BindingSource ListaBindingSource;
        private Bunifu.Framework.UI.BunifuFlatButton btnFilter;
        private iTalk.iTalk_ComboBox cbFuncionarios;
        private Bunifu.Framework.UI.BunifuCustomLabel bunifuCustomLabel6;
    }
}