namespace PharmStore
{
    partial class ModalNot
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
            this.mainPal = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // mainPal
            // 
            this.mainPal.AutoScroll = true;
            this.mainPal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPal.Location = new System.Drawing.Point(0, 0);
            this.mainPal.Name = "mainPal";
            this.mainPal.Size = new System.Drawing.Size(384, 108);
            this.mainPal.TabIndex = 0;
            // 
            // ModalNot
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 108);
            this.Controls.Add(this.mainPal);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ModalNot";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Notificações";
            this.Load += new System.EventHandler(this.ModalNot_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel mainPal;
    }
}