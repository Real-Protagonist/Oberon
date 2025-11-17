namespace PHARMSTORE2
{
    partial class FREmited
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btnConfirmar = new System.Windows.Forms.Button();
            this.label30 = new System.Windows.Forms.Label();
            this.txtNR = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Enabled = false;
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(16, 38);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(30, 26);
            this.textBox1.TabIndex = 83;
            this.textBox1.Text = "FR";
            // 
            // btnConfirmar
            // 
            this.btnConfirmar.Location = new System.Drawing.Point(187, 70);
            this.btnConfirmar.Name = "btnConfirmar";
            this.btnConfirmar.Size = new System.Drawing.Size(96, 31);
            this.btnConfirmar.TabIndex = 82;
            this.btnConfirmar.Text = "Confirmar";
            this.btnConfirmar.UseVisualStyleBackColor = true;
            this.btnConfirmar.Click += new System.EventHandler(this.btnConfirmar_Click);
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Location = new System.Drawing.Point(13, 22);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(157, 13);
            this.label30.TabIndex = 80;
            this.label30.Text = "Introduza o Número do Recíbo:";
            // 
            // txtNR
            // 
            this.txtNR.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNR.Location = new System.Drawing.Point(45, 38);
            this.txtNR.Name = "txtNR";
            this.txtNR.Size = new System.Drawing.Size(238, 26);
            this.txtNR.TabIndex = 81;
            this.txtNR.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNR_KeyPress);
            // 
            // FREmited
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(304, 117);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.btnConfirmar);
            this.Controls.Add(this.label30);
            this.Controls.Add(this.txtNR);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(320, 156);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(320, 156);
            this.Name = "FREmited";
            this.ShowIcon = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Factura/Recibo Emitida";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FREmited_FormClosed);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnConfirmar;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.TextBox txtNR;
    }
}