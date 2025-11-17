namespace PHARMSTORE2
{
    partial class FacturaType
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
            this.btnMF = new System.Windows.Forms.Button();
            this.btnMnF = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnMF
            // 
            this.btnMF.BackgroundImage = global::PHARMSTORE2.Properties.Resources.printer_90px;
            this.btnMF.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnMF.Location = new System.Drawing.Point(199, 21);
            this.btnMF.Name = "btnMF";
            this.btnMF.Size = new System.Drawing.Size(117, 107);
            this.btnMF.TabIndex = 1;
            this.btnMF.Text = "Max-Factura";
            this.btnMF.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnMF.UseVisualStyleBackColor = true;
            this.btnMF.Click += new System.EventHandler(this.btnMF_Click);
            // 
            // btnMnF
            // 
            this.btnMnF.BackgroundImage = global::PHARMSTORE2.Properties.Resources.receipt_90px;
            this.btnMnF.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnMnF.Location = new System.Drawing.Point(61, 21);
            this.btnMnF.Name = "btnMnF";
            this.btnMnF.Size = new System.Drawing.Size(117, 107);
            this.btnMnF.TabIndex = 0;
            this.btnMnF.Text = "Mini-Factura";
            this.btnMnF.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnMnF.UseVisualStyleBackColor = true;
            this.btnMnF.Click += new System.EventHandler(this.btnMnF_Click);
            // 
            // FacturaType
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(379, 152);
            this.Controls.Add(this.btnMF);
            this.Controls.Add(this.btnMnF);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FacturaType";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FacturaType";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnMnF;
        private System.Windows.Forms.Button btnMF;
    }
}