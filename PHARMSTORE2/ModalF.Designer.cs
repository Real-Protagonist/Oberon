namespace PHARMSTORE2
{
    partial class ModalF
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
            this.label1 = new System.Windows.Forms.Label();
            this.tm = new System.Windows.Forms.Timer(this.components);
            this.itpbMod = new iTalk.iTalk_ProgressIndicator();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(0, 96);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(130, 38);
            this.label1.TabIndex = 3;
            this.label1.Text = "Buscando Recibo...";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tm
            // 
            this.tm.Tick += new System.EventHandler(this.tm_Tick);
            // 
            // itpbMod
            // 
            this.itpbMod.Location = new System.Drawing.Point(18, 5);
            this.itpbMod.MinimumSize = new System.Drawing.Size(80, 80);
            this.itpbMod.Name = "itpbMod";
            this.itpbMod.P_AnimationColor = System.Drawing.Color.DimGray;
            this.itpbMod.P_AnimationSpeed = 100;
            this.itpbMod.P_BaseColor = System.Drawing.Color.DarkGray;
            this.itpbMod.Size = new System.Drawing.Size(96, 96);
            this.itpbMod.TabIndex = 2;
            this.itpbMod.Text = "iTalk_ProgressIndicator1";
            // 
            // ModalF
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(130, 134);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.itpbMod);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(276, 227);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(130, 134);
            this.Name = "ModalF";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Modal";
            this.Load += new System.EventHandler(this.ModalF_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private iTalk.iTalk_ProgressIndicator itpbMod;
        private System.Windows.Forms.Timer tm;
    }
}