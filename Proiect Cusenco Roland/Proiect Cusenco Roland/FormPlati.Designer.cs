namespace Proiect_Cusenco_Roland
{
    partial class FormPlati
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
            this.dgvPlati = new System.Windows.Forms.DataGridView();
            this.lblMetoda = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnInregistreaza = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.cmbMetoda = new System.Windows.Forms.ComboBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlati)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvPlati
            // 
            this.dgvPlati.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPlati.Location = new System.Drawing.Point(12, 12);
            this.dgvPlati.Name = "dgvPlati";
            this.dgvPlati.RowHeadersWidth = 51;
            this.dgvPlati.RowTemplate.Height = 24;
            this.dgvPlati.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPlati.Size = new System.Drawing.Size(776, 150);
            this.dgvPlati.TabIndex = 0;
            this.dgvPlati.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPlati_CellContentClick);
            // 
            // lblMetoda
            // 
            this.lblMetoda.AutoSize = true;
            this.lblMetoda.Location = new System.Drawing.Point(41, 222);
            this.lblMetoda.Name = "lblMetoda";
            this.lblMetoda.Size = new System.Drawing.Size(53, 16);
            this.lblMetoda.TabIndex = 1;
            this.lblMetoda.Text = "Metoda";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(41, 298);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(44, 16);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "Status";
            // 
            // btnInregistreaza
            // 
            this.btnInregistreaza.Location = new System.Drawing.Point(609, 291);
            this.btnInregistreaza.Name = "btnInregistreaza";
            this.btnInregistreaza.Size = new System.Drawing.Size(143, 49);
            this.btnInregistreaza.TabIndex = 3;
            this.btnInregistreaza.Text = "Inregistreaza";
            this.btnInregistreaza.UseVisualStyleBackColor = true;
            this.btnInregistreaza.Click += new System.EventHandler(this.btnInregistreaza_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(609, 366);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(143, 47);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // cmbMetoda
            // 
            this.cmbMetoda.FormattingEnabled = true;
            this.cmbMetoda.Items.AddRange(new object[] {
            "Cash",
            "Card",
            "Transfer"});
            this.cmbMetoda.Location = new System.Drawing.Point(146, 214);
            this.cmbMetoda.Name = "cmbMetoda";
            this.cmbMetoda.Size = new System.Drawing.Size(141, 24);
            this.cmbMetoda.TabIndex = 5;
            this.cmbMetoda.SelectedIndexChanged += new System.EventHandler(this.cmbMetoda_SelectedIndexChanged);
            // 
            // cmbStatus
            // 
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "Neplata",
            "Platita",
            "Rambursata"});
            this.cmbStatus.Location = new System.Drawing.Point(146, 298);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(141, 24);
            this.cmbStatus.TabIndex = 6;
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
            // 
            // FormPlati
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.cmbMetoda);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnInregistreaza);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblMetoda);
            this.Controls.Add(this.dgvPlati);
            this.Name = "FormPlati";
            this.Text = "FormPlati";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlati)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPlati;
        private System.Windows.Forms.Label lblMetoda;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnInregistreaza;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.ComboBox cmbMetoda;
        private System.Windows.Forms.ComboBox cmbStatus;
    }
}