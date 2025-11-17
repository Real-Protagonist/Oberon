namespace PHARMSTORE2.SAF_T
{
    partial class SAFT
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
            this.btnSaft = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtEnd = new System.Windows.Forms.DateTimePicker();
            this.dtInit = new System.Windows.Forms.DateTimePicker();
            this.lblSMS = new System.Windows.Forms.Label();
            this.barP = new System.Windows.Forms.ProgressBar();
            this.timerBar = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // btnSaft
            // 
            this.btnSaft.Location = new System.Drawing.Point(282, 39);
            this.btnSaft.Name = "btnSaft";
            this.btnSaft.Size = new System.Drawing.Size(106, 26);
            this.btnSaft.TabIndex = 9;
            this.btnSaft.Text = "Gerar Ficheiro";
            this.btnSaft.UseVisualStyleBackColor = true;
            this.btnSaft.Click += new System.EventHandler(this.btnSaft_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(155, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "Data de Fim";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "Data de Início";
            // 
            // dtEnd
            // 
            this.dtEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtEnd.Location = new System.Drawing.Point(158, 41);
            this.dtEnd.Name = "dtEnd";
            this.dtEnd.Size = new System.Drawing.Size(103, 20);
            this.dtEnd.TabIndex = 6;
            this.dtEnd.Value = new System.DateTime(2021, 4, 18, 0, 0, 0, 0);
            // 
            // dtInit
            // 
            this.dtInit.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtInit.Location = new System.Drawing.Point(18, 41);
            this.dtInit.Name = "dtInit";
            this.dtInit.Size = new System.Drawing.Size(103, 20);
            this.dtInit.TabIndex = 5;
            this.dtInit.Value = new System.DateTime(2021, 4, 18, 0, 0, 0, 0);
            // 
            // lblSMS
            // 
            this.lblSMS.AutoSize = true;
            this.lblSMS.Location = new System.Drawing.Point(18, 74);
            this.lblSMS.Name = "lblSMS";
            this.lblSMS.Size = new System.Drawing.Size(122, 13);
            this.lblSMS.TabIndex = 10;
            this.lblSMS.Text = "Gerando Ficheiro XML...";
            this.lblSMS.Visible = false;
            // 
            // barP
            // 
            this.barP.Location = new System.Drawing.Point(3, 90);
            this.barP.Name = "barP";
            this.barP.Size = new System.Drawing.Size(395, 10);
            this.barP.TabIndex = 11;
            // 
            // timerBar
            // 
            this.timerBar.Interval = 50;
            this.timerBar.Tick += new System.EventHandler(this.timerBar_Tick);
            // 
            // SAFT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(401, 104);
            this.Controls.Add(this.barP);
            this.Controls.Add(this.lblSMS);
            this.Controls.Add(this.btnSaft);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtEnd);
            this.Controls.Add(this.dtInit);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(417, 143);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(417, 143);
            this.Name = "SAFT";
            this.ShowIcon = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gerar Ficheiro SAF-T";
            this.Load += new System.EventHandler(this.SAFT_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSaft;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtEnd;
        private System.Windows.Forms.DateTimePicker dtInit;
        private System.Windows.Forms.Label lblSMS;
        private System.Windows.Forms.ProgressBar barP;
        private System.Windows.Forms.Timer timerBar;
    }
}