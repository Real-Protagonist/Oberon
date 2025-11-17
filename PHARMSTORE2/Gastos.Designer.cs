namespace PHARMSTORE2
{
    partial class Gastos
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Gastos));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.bunifuCustomLabel25 = new Bunifu.Framework.UI.BunifuCustomLabel();
            this.bunifuCustomLabel6 = new Bunifu.Framework.UI.BunifuCustomLabel();
            this.txtObs = new System.Windows.Forms.RichTextBox();
            this.txtMount = new MaterialSkin.Controls.MaterialSingleLineTextField();
            this.bunifuCustomLabel9 = new Bunifu.Framework.UI.BunifuCustomLabel();
            this.dgGastos = new Bunifu.Framework.UI.BunifuCustomDataGrid();
            this.bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
            this.dtGast = new Bunifu.Framework.UI.BunifuDatepicker();
            this.bunifuCustomLabel2 = new Bunifu.Framework.UI.BunifuCustomLabel();
            this.btnSerc = new System.Windows.Forms.Button();
            this.btnCancelar = new Bunifu.Framework.UI.BunifuFlatButton();
            this.btnConfirmar = new Bunifu.Framework.UI.BunifuFlatButton();
            this.bunifuCustomLabel3 = new Bunifu.Framework.UI.BunifuCustomLabel();
            this.lblTot = new Bunifu.Framework.UI.BunifuCustomLabel();
            this.bunifuCustomLabel4 = new Bunifu.Framework.UI.BunifuCustomLabel();
            this.dtGstFin = new Bunifu.Framework.UI.BunifuDatepicker();
            this.cbPeriodo = new iTalk.iTalk_ComboBox();
            this.codigoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.produtoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fornecedorDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.vPDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dtvencimentoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.listaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.cbTipo = new iTalk.iTalk_ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgGastos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.listaBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // bunifuCustomLabel25
            // 
            this.bunifuCustomLabel25.AutoSize = true;
            this.bunifuCustomLabel25.BackColor = System.Drawing.Color.Transparent;
            this.bunifuCustomLabel25.ForeColor = System.Drawing.Color.Black;
            this.bunifuCustomLabel25.Location = new System.Drawing.Point(51, 145);
            this.bunifuCustomLabel25.Name = "bunifuCustomLabel25";
            this.bunifuCustomLabel25.Size = new System.Drawing.Size(68, 13);
            this.bunifuCustomLabel25.TabIndex = 76;
            this.bunifuCustomLabel25.Text = "Observação:";
            // 
            // bunifuCustomLabel6
            // 
            this.bunifuCustomLabel6.AutoSize = true;
            this.bunifuCustomLabel6.BackColor = System.Drawing.Color.Transparent;
            this.bunifuCustomLabel6.ForeColor = System.Drawing.Color.Black;
            this.bunifuCustomLabel6.Location = new System.Drawing.Point(51, 69);
            this.bunifuCustomLabel6.Name = "bunifuCustomLabel6";
            this.bunifuCustomLabel6.Size = new System.Drawing.Size(41, 13);
            this.bunifuCustomLabel6.TabIndex = 77;
            this.bunifuCustomLabel6.Text = "Razão:";
            // 
            // txtObs
            // 
            this.txtObs.Location = new System.Drawing.Point(144, 145);
            this.txtObs.Name = "txtObs";
            this.txtObs.Size = new System.Drawing.Size(245, 100);
            this.txtObs.TabIndex = 79;
            this.txtObs.Text = "";
            // 
            // txtMount
            // 
            this.txtMount.BackColor = System.Drawing.Color.White;
            this.txtMount.Depth = 0;
            this.txtMount.Hint = "0,00";
            this.txtMount.Location = new System.Drawing.Point(144, 103);
            this.txtMount.MouseState = MaterialSkin.MouseState.HOVER;
            this.txtMount.Name = "txtMount";
            this.txtMount.PasswordChar = '\0';
            this.txtMount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtMount.SelectedText = "";
            this.txtMount.SelectionLength = 0;
            this.txtMount.SelectionStart = 0;
            this.txtMount.Size = new System.Drawing.Size(140, 23);
            this.txtMount.TabIndex = 83;
            this.txtMount.UseSystemPasswordChar = false;
            // 
            // bunifuCustomLabel9
            // 
            this.bunifuCustomLabel9.AutoSize = true;
            this.bunifuCustomLabel9.BackColor = System.Drawing.Color.Transparent;
            this.bunifuCustomLabel9.ForeColor = System.Drawing.Color.Black;
            this.bunifuCustomLabel9.Location = new System.Drawing.Point(51, 107);
            this.bunifuCustomLabel9.Name = "bunifuCustomLabel9";
            this.bunifuCustomLabel9.Size = new System.Drawing.Size(55, 13);
            this.bunifuCustomLabel9.TabIndex = 84;
            this.bunifuCustomLabel9.Text = "Montante:";
            // 
            // dgGastos
            // 
            this.dgGastos.AllowUserToAddRows = false;
            this.dgGastos.AllowUserToDeleteRows = false;
            this.dgGastos.AllowUserToResizeColumns = false;
            this.dgGastos.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            this.dgGastos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgGastos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgGastos.AutoGenerateColumns = false;
            this.dgGastos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgGastos.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.dgGastos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgGastos.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(46)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Snow;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgGastos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgGastos.ColumnHeadersHeight = 35;
            this.dgGastos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgGastos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.codigoDataGridViewTextBoxColumn,
            this.produtoDataGridViewTextBoxColumn,
            this.fornecedorDataGridViewTextBoxColumn,
            this.vPDataGridViewTextBoxColumn,
            this.dtvencimentoDataGridViewTextBoxColumn});
            this.dgGastos.DataSource = this.listaBindingSource;
            this.dgGastos.DoubleBuffered = true;
            this.dgGastos.EnableHeadersVisualStyles = false;
            this.dgGastos.HeaderBgColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(46)))), ((int)(((byte)(59)))));
            this.dgGastos.HeaderForeColor = System.Drawing.Color.Snow;
            this.dgGastos.Location = new System.Drawing.Point(425, 107);
            this.dgGastos.Name = "dgGastos";
            this.dgGastos.ReadOnly = true;
            this.dgGastos.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgGastos.RowHeadersVisible = false;
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            this.dgGastos.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgGastos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgGastos.Size = new System.Drawing.Size(667, 376);
            this.dgGastos.TabIndex = 85;
            // 
            // bunifuCustomLabel1
            // 
            this.bunifuCustomLabel1.AutoSize = true;
            this.bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
            this.bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
            this.bunifuCustomLabel1.Location = new System.Drawing.Point(422, 77);
            this.bunifuCustomLabel1.Name = "bunifuCustomLabel1";
            this.bunifuCustomLabel1.Size = new System.Drawing.Size(48, 13);
            this.bunifuCustomLabel1.TabIndex = 89;
            this.bunifuCustomLabel1.Text = "Período:";
            // 
            // dtGast
            // 
            this.dtGast.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(46)))), ((int)(((byte)(59)))));
            this.dtGast.BorderRadius = 0;
            this.dtGast.ForeColor = System.Drawing.Color.White;
            this.dtGast.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtGast.FormatCustom = null;
            this.dtGast.Location = new System.Drawing.Point(658, 72);
            this.dtGast.Name = "dtGast";
            this.dtGast.Size = new System.Drawing.Size(162, 26);
            this.dtGast.TabIndex = 90;
            this.dtGast.Value = new System.DateTime(2021, 1, 3, 0, 0, 0, 0);
            // 
            // bunifuCustomLabel2
            // 
            this.bunifuCustomLabel2.AutoSize = true;
            this.bunifuCustomLabel2.BackColor = System.Drawing.Color.Transparent;
            this.bunifuCustomLabel2.ForeColor = System.Drawing.Color.Black;
            this.bunifuCustomLabel2.Location = new System.Drawing.Point(655, 56);
            this.bunifuCustomLabel2.Name = "bunifuCustomLabel2";
            this.bunifuCustomLabel2.Size = new System.Drawing.Size(33, 13);
            this.bunifuCustomLabel2.TabIndex = 91;
            this.bunifuCustomLabel2.Text = "Data:";
            // 
            // btnSerc
            // 
            this.btnSerc.BackgroundImage = global::PHARMSTORE2.Properties.Resources.search;
            this.btnSerc.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSerc.Location = new System.Drawing.Point(1046, 69);
            this.btnSerc.Name = "btnSerc";
            this.btnSerc.Size = new System.Drawing.Size(29, 28);
            this.btnSerc.TabIndex = 92;
            this.btnSerc.UseVisualStyleBackColor = true;
            this.btnSerc.Click += new System.EventHandler(this.btnSerc_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Activecolor = System.Drawing.Color.DarkRed;
            this.btnCancelar.BackColor = System.Drawing.Color.Maroon;
            this.btnCancelar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCancelar.BorderRadius = 3;
            this.btnCancelar.ButtonText = "Cancelar ";
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.DisabledColor = System.Drawing.Color.Gray;
            this.btnCancelar.Iconcolor = System.Drawing.Color.Transparent;
            this.btnCancelar.Iconimage = ((System.Drawing.Image)(resources.GetObject("btnCancelar.Iconimage")));
            this.btnCancelar.Iconimage_right = null;
            this.btnCancelar.Iconimage_right_Selected = null;
            this.btnCancelar.Iconimage_Selected = null;
            this.btnCancelar.IconMarginLeft = 0;
            this.btnCancelar.IconMarginRight = 0;
            this.btnCancelar.IconRightVisible = true;
            this.btnCancelar.IconRightZoom = 0D;
            this.btnCancelar.IconVisible = true;
            this.btnCancelar.IconZoom = 90D;
            this.btnCancelar.IsTab = false;
            this.btnCancelar.Location = new System.Drawing.Point(272, 260);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Normalcolor = System.Drawing.Color.Maroon;
            this.btnCancelar.OnHovercolor = System.Drawing.Color.DarkRed;
            this.btnCancelar.OnHoverTextColor = System.Drawing.Color.White;
            this.btnCancelar.selected = false;
            this.btnCancelar.Size = new System.Drawing.Size(117, 36);
            this.btnCancelar.TabIndex = 87;
            this.btnCancelar.Text = "Cancelar ";
            this.btnCancelar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancelar.Textcolor = System.Drawing.Color.White;
            this.btnCancelar.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnConfirmar
            // 
            this.btnConfirmar.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnConfirmar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(182)))), ((int)(((byte)(204)))));
            this.btnConfirmar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnConfirmar.BorderRadius = 3;
            this.btnConfirmar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.btnConfirmar.ButtonText = "Confirmar";
            this.btnConfirmar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfirmar.DisabledColor = System.Drawing.Color.Gray;
            this.btnConfirmar.Iconcolor = System.Drawing.Color.Transparent;
            this.btnConfirmar.Iconimage = ((System.Drawing.Image)(resources.GetObject("btnConfirmar.Iconimage")));
            this.btnConfirmar.Iconimage_right = null;
            this.btnConfirmar.Iconimage_right_Selected = null;
            this.btnConfirmar.Iconimage_Selected = null;
            this.btnConfirmar.IconMarginLeft = 0;
            this.btnConfirmar.IconMarginRight = 0;
            this.btnConfirmar.IconRightVisible = true;
            this.btnConfirmar.IconRightZoom = 0D;
            this.btnConfirmar.IconVisible = true;
            this.btnConfirmar.IconZoom = 120D;
            this.btnConfirmar.IsTab = false;
            this.btnConfirmar.Location = new System.Drawing.Point(144, 260);
            this.btnConfirmar.Name = "btnConfirmar";
            this.btnConfirmar.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(182)))), ((int)(((byte)(204)))));
            this.btnConfirmar.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(129)))), ((int)(((byte)(77)))));
            this.btnConfirmar.OnHoverTextColor = System.Drawing.Color.White;
            this.btnConfirmar.selected = false;
            this.btnConfirmar.Size = new System.Drawing.Size(122, 36);
            this.btnConfirmar.TabIndex = 86;
            this.btnConfirmar.Text = "Confirmar";
            this.btnConfirmar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnConfirmar.Textcolor = System.Drawing.Color.White;
            this.btnConfirmar.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfirmar.Click += new System.EventHandler(this.btnConfirmar_Click);
            // 
            // bunifuCustomLabel3
            // 
            this.bunifuCustomLabel3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.bunifuCustomLabel3.AutoSize = true;
            this.bunifuCustomLabel3.BackColor = System.Drawing.Color.Transparent;
            this.bunifuCustomLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel3.ForeColor = System.Drawing.Color.Black;
            this.bunifuCustomLabel3.Location = new System.Drawing.Point(912, 495);
            this.bunifuCustomLabel3.Name = "bunifuCustomLabel3";
            this.bunifuCustomLabel3.Size = new System.Drawing.Size(77, 13);
            this.bunifuCustomLabel3.TabIndex = 93;
            this.bunifuCustomLabel3.Text = "Total Gasto:";
            // 
            // lblTot
            // 
            this.lblTot.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTot.BackColor = System.Drawing.Color.Transparent;
            this.lblTot.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTot.ForeColor = System.Drawing.Color.Black;
            this.lblTot.Location = new System.Drawing.Point(983, 495);
            this.lblTot.Name = "lblTot";
            this.lblTot.Size = new System.Drawing.Size(109, 13);
            this.lblTot.TabIndex = 94;
            this.lblTot.Text = "0,00";
            this.lblTot.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // bunifuCustomLabel4
            // 
            this.bunifuCustomLabel4.AutoSize = true;
            this.bunifuCustomLabel4.BackColor = System.Drawing.Color.Transparent;
            this.bunifuCustomLabel4.ForeColor = System.Drawing.Color.Black;
            this.bunifuCustomLabel4.Location = new System.Drawing.Point(833, 56);
            this.bunifuCustomLabel4.Name = "bunifuCustomLabel4";
            this.bunifuCustomLabel4.Size = new System.Drawing.Size(33, 13);
            this.bunifuCustomLabel4.TabIndex = 96;
            this.bunifuCustomLabel4.Text = "Data:";
            // 
            // dtGstFin
            // 
            this.dtGstFin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(46)))), ((int)(((byte)(59)))));
            this.dtGstFin.BorderRadius = 0;
            this.dtGstFin.ForeColor = System.Drawing.Color.White;
            this.dtGstFin.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtGstFin.FormatCustom = null;
            this.dtGstFin.Location = new System.Drawing.Point(836, 72);
            this.dtGstFin.Name = "dtGstFin";
            this.dtGstFin.Size = new System.Drawing.Size(162, 26);
            this.dtGstFin.TabIndex = 95;
            this.dtGstFin.Value = new System.DateTime(2021, 1, 3, 0, 0, 0, 0);
            // 
            // cbPeriodo
            // 
            this.cbPeriodo.BackColor = System.Drawing.Color.White;
            this.cbPeriodo.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbPeriodo.DropDownHeight = 100;
            this.cbPeriodo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPeriodo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbPeriodo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(142)))), ((int)(((byte)(142)))));
            this.cbPeriodo.FormattingEnabled = true;
            this.cbPeriodo.HoverSelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(241)))), ((int)(((byte)(241)))));
            this.cbPeriodo.IntegralHeight = false;
            this.cbPeriodo.ItemHeight = 20;
            this.cbPeriodo.Items.AddRange(new object[] {
            "Data Atual",
            "Data",
            "Intervalo de Datas"});
            this.cbPeriodo.Location = new System.Drawing.Point(476, 71);
            this.cbPeriodo.Name = "cbPeriodo";
            this.cbPeriodo.Size = new System.Drawing.Size(162, 26);
            this.cbPeriodo.StartIndex = 0;
            this.cbPeriodo.TabIndex = 88;
            this.cbPeriodo.SelectedIndexChanged += new System.EventHandler(this.cbPeriodo_SelectedIndexChanged);
            // 
            // codigoDataGridViewTextBoxColumn
            // 
            this.codigoDataGridViewTextBoxColumn.DataPropertyName = "codigo";
            this.codigoDataGridViewTextBoxColumn.FillWeight = 60F;
            this.codigoDataGridViewTextBoxColumn.HeaderText = "Nº";
            this.codigoDataGridViewTextBoxColumn.Name = "codigoDataGridViewTextBoxColumn";
            this.codigoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // produtoDataGridViewTextBoxColumn
            // 
            this.produtoDataGridViewTextBoxColumn.DataPropertyName = "produto";
            this.produtoDataGridViewTextBoxColumn.HeaderText = "Razão";
            this.produtoDataGridViewTextBoxColumn.Name = "produtoDataGridViewTextBoxColumn";
            this.produtoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // fornecedorDataGridViewTextBoxColumn
            // 
            this.fornecedorDataGridViewTextBoxColumn.DataPropertyName = "fornecedor";
            this.fornecedorDataGridViewTextBoxColumn.FillWeight = 120F;
            this.fornecedorDataGridViewTextBoxColumn.HeaderText = "Observação";
            this.fornecedorDataGridViewTextBoxColumn.Name = "fornecedorDataGridViewTextBoxColumn";
            this.fornecedorDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // vPDataGridViewTextBoxColumn
            // 
            this.vPDataGridViewTextBoxColumn.DataPropertyName = "VP";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N2";
            dataGridViewCellStyle3.NullValue = null;
            this.vPDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle3;
            this.vPDataGridViewTextBoxColumn.HeaderText = "Montante";
            this.vPDataGridViewTextBoxColumn.Name = "vPDataGridViewTextBoxColumn";
            this.vPDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // dtvencimentoDataGridViewTextBoxColumn
            // 
            this.dtvencimentoDataGridViewTextBoxColumn.DataPropertyName = "dt_vencimento";
            this.dtvencimentoDataGridViewTextBoxColumn.FillWeight = 80F;
            this.dtvencimentoDataGridViewTextBoxColumn.HeaderText = "Data Saída";
            this.dtvencimentoDataGridViewTextBoxColumn.Name = "dtvencimentoDataGridViewTextBoxColumn";
            this.dtvencimentoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // listaBindingSource
            // 
            this.listaBindingSource.DataSource = typeof(PharmStore.Lista);
            // 
            // cbTipo
            // 
            this.cbTipo.BackColor = System.Drawing.Color.White;
            this.cbTipo.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbTipo.DropDownHeight = 100;
            this.cbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTipo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbTipo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(142)))), ((int)(((byte)(142)))));
            this.cbTipo.FormattingEnabled = true;
            this.cbTipo.HoverSelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(241)))), ((int)(((byte)(241)))));
            this.cbTipo.IntegralHeight = false;
            this.cbTipo.ItemHeight = 20;
            this.cbTipo.Items.AddRange(new object[] {
            "Alimentação",
            "Transporte",
            "Energia",
            "Renda",
            "Outro"});
            this.cbTipo.Location = new System.Drawing.Point(144, 71);
            this.cbTipo.Name = "cbTipo";
            this.cbTipo.Size = new System.Drawing.Size(162, 26);
            this.cbTipo.StartIndex = 0;
            this.cbTipo.TabIndex = 78;
            // 
            // Gastos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1104, 537);
            this.Controls.Add(this.bunifuCustomLabel4);
            this.Controls.Add(this.dtGstFin);
            this.Controls.Add(this.lblTot);
            this.Controls.Add(this.bunifuCustomLabel3);
            this.Controls.Add(this.btnSerc);
            this.Controls.Add(this.bunifuCustomLabel2);
            this.Controls.Add(this.dtGast);
            this.Controls.Add(this.bunifuCustomLabel1);
            this.Controls.Add(this.cbPeriodo);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnConfirmar);
            this.Controls.Add(this.dgGastos);
            this.Controls.Add(this.txtMount);
            this.Controls.Add(this.bunifuCustomLabel9);
            this.Controls.Add(this.txtObs);
            this.Controls.Add(this.cbTipo);
            this.Controls.Add(this.bunifuCustomLabel6);
            this.Controls.Add(this.bunifuCustomLabel25);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Gastos";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Gastos";
            this.Load += new System.EventHandler(this.Gastos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgGastos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.listaBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Bunifu.Framework.UI.BunifuCustomLabel bunifuCustomLabel25;
        private iTalk.iTalk_ComboBox cbTipo;
        private Bunifu.Framework.UI.BunifuCustomLabel bunifuCustomLabel6;
        private System.Windows.Forms.RichTextBox txtObs;
        private MaterialSkin.Controls.MaterialSingleLineTextField txtMount;
        private Bunifu.Framework.UI.BunifuCustomLabel bunifuCustomLabel9;
        private Bunifu.Framework.UI.BunifuCustomDataGrid dgGastos;
        private Bunifu.Framework.UI.BunifuFlatButton btnConfirmar;
        private Bunifu.Framework.UI.BunifuFlatButton btnCancelar;
        private System.Windows.Forms.BindingSource listaBindingSource;
        private iTalk.iTalk_ComboBox cbPeriodo;
        private Bunifu.Framework.UI.BunifuCustomLabel bunifuCustomLabel1;
        private Bunifu.Framework.UI.BunifuDatepicker dtGast;
        private Bunifu.Framework.UI.BunifuCustomLabel bunifuCustomLabel2;
        private System.Windows.Forms.Button btnSerc;
        private System.Windows.Forms.DataGridViewTextBoxColumn codigoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn produtoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn fornecedorDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn vPDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dtvencimentoDataGridViewTextBoxColumn;
        private Bunifu.Framework.UI.BunifuCustomLabel bunifuCustomLabel3;
        private Bunifu.Framework.UI.BunifuCustomLabel lblTot;
        private Bunifu.Framework.UI.BunifuCustomLabel bunifuCustomLabel4;
        private Bunifu.Framework.UI.BunifuDatepicker dtGstFin;
    }
}