namespace PHARMSTORE2
{
    partial class Saft_File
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
            this.btnGerar = new iTalk.iTalk_Button_2();
            this.SuspendLayout();
            // 
            // btnGerar
            // 
            this.btnGerar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGerar.BackColor = System.Drawing.Color.Transparent;
            this.btnGerar.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.btnGerar.ForeColor = System.Drawing.Color.White;
            this.btnGerar.Image = null;
            this.btnGerar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGerar.Location = new System.Drawing.Point(80, 293);
            this.btnGerar.Name = "btnGerar";
            this.btnGerar.Size = new System.Drawing.Size(143, 37);
            this.btnGerar.TabIndex = 128;
            this.btnGerar.Text = "Gerar Ficheiro";
            this.btnGerar.TextAlignment = System.Drawing.StringAlignment.Center;
            this.btnGerar.Click += new System.EventHandler(this.btnGerar_Click);
            // 
            // Saft_File
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(773, 342);
            this.Controls.Add(this.btnGerar);
            this.Name = "Saft_File";
            this.Text = "Saft_File";
            this.ResumeLayout(false);

        }

        #endregion

        private iTalk.iTalk_Button_2 btnGerar;
    }
}