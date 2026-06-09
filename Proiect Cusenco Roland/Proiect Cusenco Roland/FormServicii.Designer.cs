namespace Proiect_Cusenco_Roland
{
    partial class FormServicii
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
            this.dgvServicii = new System.Windows.Forms.DataGridView();
            this.lblNume = new System.Windows.Forms.Label();
            this.lblDescriere = new System.Windows.Forms.Label();
            this.lblPret = new System.Windows.Forms.Label();
            this.lblDurata = new System.Windows.Forms.Label();
            this.lblTip = new System.Windows.Forms.Label();
            this.txtNume = new System.Windows.Forms.TextBox();
            this.txtDescriere = new System.Windows.Forms.TextBox();
            this.txtPret = new System.Windows.Forms.TextBox();
            this.txtDurata = new System.Windows.Forms.TextBox();
            this.cmbTip = new System.Windows.Forms.ComboBox();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServicii)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvServicii
            // 
            this.dgvServicii.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvServicii.Location = new System.Drawing.Point(12, 12);
            this.dgvServicii.Name = "dgvServicii";
            this.dgvServicii.RowHeadersWidth = 51;
            this.dgvServicii.RowTemplate.Height = 24;
            this.dgvServicii.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvServicii.Size = new System.Drawing.Size(776, 161);
            this.dgvServicii.TabIndex = 0;
            this.dgvServicii.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvServicii_CellContentClick);
            // 
            // lblNume
            // 
            this.lblNume.AutoSize = true;
            this.lblNume.Location = new System.Drawing.Point(29, 198);
            this.lblNume.Name = "lblNume";
            this.lblNume.Size = new System.Drawing.Size(43, 16);
            this.lblNume.TabIndex = 1;
            this.lblNume.Text = "Nume";
            // 
            // lblDescriere
            // 
            this.lblDescriere.AutoSize = true;
            this.lblDescriere.Location = new System.Drawing.Point(29, 251);
            this.lblDescriere.Name = "lblDescriere";
            this.lblDescriere.Size = new System.Drawing.Size(66, 16);
            this.lblDescriere.TabIndex = 2;
            this.lblDescriere.Text = "Descriere";
            // 
            // lblPret
            // 
            this.lblPret.AutoSize = true;
            this.lblPret.Location = new System.Drawing.Point(29, 300);
            this.lblPret.Name = "lblPret";
            this.lblPret.Size = new System.Drawing.Size(31, 16);
            this.lblPret.TabIndex = 3;
            this.lblPret.Text = "Pret";
            // 
            // lblDurata
            // 
            this.lblDurata.AutoSize = true;
            this.lblDurata.Location = new System.Drawing.Point(29, 345);
            this.lblDurata.Name = "lblDurata";
            this.lblDurata.Size = new System.Drawing.Size(47, 16);
            this.lblDurata.TabIndex = 4;
            this.lblDurata.Text = "Durata";
            // 
            // lblTip
            // 
            this.lblTip.AutoSize = true;
            this.lblTip.Location = new System.Drawing.Point(29, 395);
            this.lblTip.Name = "lblTip";
            this.lblTip.Size = new System.Drawing.Size(27, 16);
            this.lblTip.TabIndex = 5;
            this.lblTip.Text = "Tip";
            // 
            // txtNume
            // 
            this.txtNume.Location = new System.Drawing.Point(116, 198);
            this.txtNume.Name = "txtNume";
            this.txtNume.Size = new System.Drawing.Size(138, 22);
            this.txtNume.TabIndex = 6;
            this.txtNume.TextChanged += new System.EventHandler(this.txtNume_TextChanged);
            // 
            // txtDescriere
            // 
            this.txtDescriere.Location = new System.Drawing.Point(116, 251);
            this.txtDescriere.Name = "txtDescriere";
            this.txtDescriere.Size = new System.Drawing.Size(138, 22);
            this.txtDescriere.TabIndex = 7;
            this.txtDescriere.TextChanged += new System.EventHandler(this.txtDescriere_TextChanged);
            // 
            // txtPret
            // 
            this.txtPret.Location = new System.Drawing.Point(116, 294);
            this.txtPret.Name = "txtPret";
            this.txtPret.Size = new System.Drawing.Size(138, 22);
            this.txtPret.TabIndex = 8;
            this.txtPret.TextChanged += new System.EventHandler(this.txtPret_TextChanged);
            // 
            // txtDurata
            // 
            this.txtDurata.Location = new System.Drawing.Point(116, 342);
            this.txtDurata.Name = "txtDurata";
            this.txtDurata.Size = new System.Drawing.Size(138, 22);
            this.txtDurata.TabIndex = 9;
            this.txtDurata.TextChanged += new System.EventHandler(this.txtDurata_TextChanged);
            // 
            // cmbTip
            // 
            this.cmbTip.FormattingEnabled = true;
            this.cmbTip.Items.AddRange(new object[] {
            "Abonament",
            "Antrenament",
            "Curs"});
            this.cmbTip.Location = new System.Drawing.Point(116, 392);
            this.cmbTip.Name = "cmbTip";
            this.cmbTip.Size = new System.Drawing.Size(138, 24);
            this.cmbTip.TabIndex = 10;
            this.cmbTip.SelectedIndexChanged += new System.EventHandler(this.cmbTip_SelectedIndexChanged);
            // 
            // btnAdauga
            // 
            this.btnAdauga.Location = new System.Drawing.Point(625, 251);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(112, 23);
            this.btnAdauga.TabIndex = 11;
            this.btnAdauga.Text = "Adauga";
            this.btnAdauga.UseVisualStyleBackColor = true;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);
            // 
            // btnModifica
            // 
            this.btnModifica.Location = new System.Drawing.Point(625, 310);
            this.btnModifica.Name = "btnModifica";
            this.btnModifica.Size = new System.Drawing.Size(112, 23);
            this.btnModifica.TabIndex = 12;
            this.btnModifica.Text = "Modifica";
            this.btnModifica.UseVisualStyleBackColor = true;
            this.btnModifica.Click += new System.EventHandler(this.btnModifica_Click);
            // 
            // btnSterge
            // 
            this.btnSterge.Location = new System.Drawing.Point(625, 370);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(112, 23);
            this.btnSterge.TabIndex = 13;
            this.btnSterge.Text = "Sterge";
            this.btnSterge.UseVisualStyleBackColor = true;
            this.btnSterge.Click += new System.EventHandler(this.btnSterge_Click);
            // 
            // FormServicii
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSterge);
            this.Controls.Add(this.btnModifica);
            this.Controls.Add(this.btnAdauga);
            this.Controls.Add(this.cmbTip);
            this.Controls.Add(this.txtDurata);
            this.Controls.Add(this.txtPret);
            this.Controls.Add(this.txtDescriere);
            this.Controls.Add(this.txtNume);
            this.Controls.Add(this.lblTip);
            this.Controls.Add(this.lblDurata);
            this.Controls.Add(this.lblPret);
            this.Controls.Add(this.lblDescriere);
            this.Controls.Add(this.lblNume);
            this.Controls.Add(this.dgvServicii);
            this.Name = "FormServicii";
            this.Text = "FormServicii";
            ((System.ComponentModel.ISupportInitialize)(this.dgvServicii)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvServicii;
        private System.Windows.Forms.Label lblNume;
        private System.Windows.Forms.Label lblDescriere;
        private System.Windows.Forms.Label lblPret;
        private System.Windows.Forms.Label lblDurata;
        private System.Windows.Forms.Label lblTip;
        private System.Windows.Forms.TextBox txtNume;
        private System.Windows.Forms.TextBox txtDescriere;
        private System.Windows.Forms.TextBox txtPret;
        private System.Windows.Forms.TextBox txtDurata;
        private System.Windows.Forms.ComboBox cmbTip;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Button btnSterge;
    }
}