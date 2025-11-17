namespace PHARMSTORE2
{
    partial class Back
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
            this.backTime = new System.Windows.Forms.Timer(this.components);
            this.lblText = new System.Windows.Forms.Label();
            this.progress = new iTalk.iTalk_ProgressIndicator();
            this.bdBack = new Bunifu.Framework.UI.BunifuFlatButton();
            this.txtBD = new Bunifu.Framework.UI.BunifuMaterialTextbox();
            this.pbBar = new System.Windows.Forms.ProgressBar();
            this.lblPercent = new Bunifu.Framework.UI.BunifuCustomLabel();
            this.lblStatus = new Bunifu.Framework.UI.BunifuCustomLabel();
            this.btnRestore = new Bunifu.Framework.UI.BunifuFlatButton();
            this.txtImportBD = new Bunifu.Framework.UI.BunifuMaterialTextbox();
            this.btnImport = new Bunifu.Framework.UI.BunifuFlatButton();
            this.txtDBName = new Bunifu.Framework.UI.BunifuMaterialTextbox();
            this.SuspendLayout();
            // 
            // backTime
            // 
            this.backTime.Tick += new System.EventHandler(this.backTime_Tick);
            // 
            // lblText
            // 
            this.lblText.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblText.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblText.Location = new System.Drawing.Point(240, 257);
            this.lblText.Name = "lblText";
            this.lblText.Size = new System.Drawing.Size(899, 44);
            this.lblText.TabIndex = 60;
            this.lblText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblText.Visible = false;
            // 
            // progress
            // 
            this.progress.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.progress.Location = new System.Drawing.Point(690, 165);
            this.progress.MinimumSize = new System.Drawing.Size(60, 60);
            this.progress.Name = "progress";
            this.progress.P_AnimationColor = System.Drawing.Color.DarkGray;
            this.progress.P_AnimationSpeed = 140;
            this.progress.P_BaseColor = System.Drawing.Color.WhiteSmoke;
            this.progress.Size = new System.Drawing.Size(80, 80);
            this.progress.TabIndex = 59;
            this.progress.UseWaitCursor = true;
            this.progress.Visible = false;
            // 
            // bdBack
            // 
            this.bdBack.Activecolor = System.Drawing.Color.LightSeaGreen;
            this.bdBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bdBack.BackColor = System.Drawing.Color.DarkCyan;
            this.bdBack.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bdBack.BorderRadius = 0;
            this.bdBack.ButtonText = "Efectuar Backup do Banco de Dados";
            this.bdBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bdBack.DisabledColor = System.Drawing.Color.Gray;
            this.bdBack.Iconcolor = System.Drawing.Color.Transparent;
            this.bdBack.Iconimage = null;
            this.bdBack.Iconimage_right = null;
            this.bdBack.Iconimage_right_Selected = null;
            this.bdBack.Iconimage_Selected = null;
            this.bdBack.IconMarginLeft = 0;
            this.bdBack.IconMarginRight = 0;
            this.bdBack.IconRightVisible = false;
            this.bdBack.IconRightZoom = 0D;
            this.bdBack.IconVisible = false;
            this.bdBack.IconZoom = 90D;
            this.bdBack.IsTab = false;
            this.bdBack.Location = new System.Drawing.Point(390, 487);
            this.bdBack.Name = "bdBack";
            this.bdBack.Normalcolor = System.Drawing.Color.DarkCyan;
            this.bdBack.OnHovercolor = System.Drawing.Color.Teal;
            this.bdBack.OnHoverTextColor = System.Drawing.Color.White;
            this.bdBack.selected = false;
            this.bdBack.Size = new System.Drawing.Size(311, 48);
            this.bdBack.TabIndex = 61;
            this.bdBack.Text = "Efectuar Backup do Banco de Dados";
            this.bdBack.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.bdBack.Textcolor = System.Drawing.Color.White;
            this.bdBack.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bdBack.Click += new System.EventHandler(this.bdBack_Click);
            // 
            // txtBD
            // 
            this.txtBD.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBD.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtBD.Enabled = false;
            this.txtBD.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtBD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtBD.HintForeColor = System.Drawing.Color.Empty;
            this.txtBD.HintText = "Banco de Dados";
            this.txtBD.isPassword = false;
            this.txtBD.LineFocusedColor = System.Drawing.Color.Teal;
            this.txtBD.LineIdleColor = System.Drawing.Color.Gray;
            this.txtBD.LineMouseHoverColor = System.Drawing.Color.Teal;
            this.txtBD.LineThickness = 3;
            this.txtBD.Location = new System.Drawing.Point(390, 332);
            this.txtBD.Margin = new System.Windows.Forms.Padding(4);
            this.txtBD.Name = "txtBD";
            this.txtBD.Size = new System.Drawing.Size(311, 33);
            this.txtBD.TabIndex = 62;
            this.txtBD.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // pbBar
            // 
            this.pbBar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pbBar.ForeColor = System.Drawing.Color.Teal;
            this.pbBar.Location = new System.Drawing.Point(390, 395);
            this.pbBar.Name = "pbBar";
            this.pbBar.Size = new System.Drawing.Size(311, 23);
            this.pbBar.TabIndex = 63;
            this.pbBar.Visible = false;
            // 
            // lblPercent
            // 
            this.lblPercent.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPercent.AutoSize = true;
            this.lblPercent.Location = new System.Drawing.Point(531, 419);
            this.lblPercent.Name = "lblPercent";
            this.lblPercent.Size = new System.Drawing.Size(24, 13);
            this.lblPercent.TabIndex = 64;
            this.lblPercent.Text = "0 %";
            this.lblPercent.Visible = false;
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(387, 459);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(40, 13);
            this.lblStatus.TabIndex = 65;
            this.lblStatus.Text = "Status:";
            this.lblStatus.Visible = false;
            // 
            // btnRestore
            // 
            this.btnRestore.Activecolor = System.Drawing.Color.LightSeaGreen;
            this.btnRestore.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRestore.BackColor = System.Drawing.Color.DarkCyan;
            this.btnRestore.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRestore.BorderRadius = 0;
            this.btnRestore.ButtonText = "Restaurar Banco de Dados";
            this.btnRestore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestore.DisabledColor = System.Drawing.Color.Gray;
            this.btnRestore.Iconcolor = System.Drawing.Color.Transparent;
            this.btnRestore.Iconimage = null;
            this.btnRestore.Iconimage_right = null;
            this.btnRestore.Iconimage_right_Selected = null;
            this.btnRestore.Iconimage_Selected = null;
            this.btnRestore.IconMarginLeft = 0;
            this.btnRestore.IconMarginRight = 0;
            this.btnRestore.IconRightVisible = false;
            this.btnRestore.IconRightZoom = 0D;
            this.btnRestore.IconVisible = false;
            this.btnRestore.IconZoom = 90D;
            this.btnRestore.IsTab = false;
            this.btnRestore.Location = new System.Drawing.Point(730, 487);
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.Normalcolor = System.Drawing.Color.DarkCyan;
            this.btnRestore.OnHovercolor = System.Drawing.Color.Teal;
            this.btnRestore.OnHoverTextColor = System.Drawing.Color.White;
            this.btnRestore.selected = false;
            this.btnRestore.Size = new System.Drawing.Size(259, 48);
            this.btnRestore.TabIndex = 66;
            this.btnRestore.Text = "Restaurar Banco de Dados";
            this.btnRestore.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnRestore.Textcolor = System.Drawing.Color.White;
            this.btnRestore.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);
            // 
            // txtImportBD
            // 
            this.txtImportBD.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtImportBD.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtImportBD.Enabled = false;
            this.txtImportBD.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtImportBD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtImportBD.HintForeColor = System.Drawing.Color.Empty;
            this.txtImportBD.HintText = "Caminho do Banco de Dados";
            this.txtImportBD.isPassword = false;
            this.txtImportBD.LineFocusedColor = System.Drawing.Color.Teal;
            this.txtImportBD.LineIdleColor = System.Drawing.Color.Gray;
            this.txtImportBD.LineMouseHoverColor = System.Drawing.Color.Teal;
            this.txtImportBD.LineThickness = 3;
            this.txtImportBD.Location = new System.Drawing.Point(730, 332);
            this.txtImportBD.Margin = new System.Windows.Forms.Padding(4);
            this.txtImportBD.Name = "txtImportBD";
            this.txtImportBD.Size = new System.Drawing.Size(259, 33);
            this.txtImportBD.TabIndex = 67;
            this.txtImportBD.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btnImport
            // 
            this.btnImport.Activecolor = System.Drawing.Color.LightBlue;
            this.btnImport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnImport.BackColor = System.Drawing.Color.SkyBlue;
            this.btnImport.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnImport.BorderRadius = 0;
            this.btnImport.ButtonText = "Carregar...";
            this.btnImport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImport.DisabledColor = System.Drawing.Color.Gray;
            this.btnImport.Iconcolor = System.Drawing.Color.Transparent;
            this.btnImport.Iconimage = null;
            this.btnImport.Iconimage_right = null;
            this.btnImport.Iconimage_right_Selected = null;
            this.btnImport.Iconimage_Selected = null;
            this.btnImport.IconMarginLeft = 0;
            this.btnImport.IconMarginRight = 0;
            this.btnImport.IconRightVisible = false;
            this.btnImport.IconRightZoom = 0D;
            this.btnImport.IconVisible = false;
            this.btnImport.IconZoom = 90D;
            this.btnImport.IsTab = false;
            this.btnImport.Location = new System.Drawing.Point(996, 332);
            this.btnImport.Name = "btnImport";
            this.btnImport.Normalcolor = System.Drawing.Color.SkyBlue;
            this.btnImport.OnHovercolor = System.Drawing.Color.LightSkyBlue;
            this.btnImport.OnHoverTextColor = System.Drawing.Color.White;
            this.btnImport.selected = false;
            this.btnImport.Size = new System.Drawing.Size(119, 33);
            this.btnImport.TabIndex = 68;
            this.btnImport.Text = "Carregar...";
            this.btnImport.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnImport.Textcolor = System.Drawing.Color.White;
            this.btnImport.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // txtDBName
            // 
            this.txtDBName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDBName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDBName.Enabled = false;
            this.txtDBName.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtDBName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtDBName.HintForeColor = System.Drawing.Color.Empty;
            this.txtDBName.HintText = "Banco de Dados";
            this.txtDBName.isPassword = false;
            this.txtDBName.LineFocusedColor = System.Drawing.Color.Teal;
            this.txtDBName.LineIdleColor = System.Drawing.Color.Gray;
            this.txtDBName.LineMouseHoverColor = System.Drawing.Color.Teal;
            this.txtDBName.LineThickness = 3;
            this.txtDBName.Location = new System.Drawing.Point(730, 395);
            this.txtDBName.Margin = new System.Windows.Forms.Padding(4);
            this.txtDBName.Name = "txtDBName";
            this.txtDBName.Size = new System.Drawing.Size(259, 33);
            this.txtDBName.TabIndex = 69;
            this.txtDBName.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // Back
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1386, 714);
            this.Controls.Add(this.lblText);
            this.Controls.Add(this.txtDBName);
            this.Controls.Add(this.btnImport);
            this.Controls.Add(this.txtImportBD);
            this.Controls.Add(this.btnRestore);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblPercent);
            this.Controls.Add(this.pbBar);
            this.Controls.Add(this.txtBD);
            this.Controls.Add(this.bdBack);
            this.Controls.Add(this.progress);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Back";
            this.Text = "Back";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer backTime;
        private System.Windows.Forms.Label lblText;
        private iTalk.iTalk_ProgressIndicator progress;
        private Bunifu.Framework.UI.BunifuFlatButton bdBack;
        private Bunifu.Framework.UI.BunifuMaterialTextbox txtBD;
        private System.Windows.Forms.ProgressBar pbBar;
        private Bunifu.Framework.UI.BunifuCustomLabel lblPercent;
        private Bunifu.Framework.UI.BunifuCustomLabel lblStatus;
        private Bunifu.Framework.UI.BunifuFlatButton btnRestore;
        private Bunifu.Framework.UI.BunifuMaterialTextbox txtImportBD;
        private Bunifu.Framework.UI.BunifuFlatButton btnImport;
        private Bunifu.Framework.UI.BunifuMaterialTextbox txtDBName;
    }
}