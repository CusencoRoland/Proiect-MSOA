namespace Proiect_Cusenco_Roland
{
    partial class FormProgramari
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
            this.dgvProgramari = new System.Windows.Forms.DataGridView();
            this.lblClient = new System.Windows.Forms.Label();
            this.lblServiciu = new System.Windows.Forms.Label();
            this.lblData = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbClient = new System.Windows.Forms.ComboBox();
            this.cmbServiciu = new System.Windows.Forms.ComboBox();
            this.dtpData = new System.Windows.Forms.DateTimePicker();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.txtObservatii = new System.Windows.Forms.TextBox();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProgramari)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvProgramari
            // 
            this.dgvProgramari.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProgramari.Location = new System.Drawing.Point(1, 2);
            this.dgvProgramari.Name = "dgvProgramari";
            this.dgvProgramari.RowHeadersWidth = 51;
            this.dgvProgramari.RowTemplate.Height = 24;
            this.dgvProgramari.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProgramari.Size = new System.Drawing.Size(787, 158);
            this.dgvProgramari.TabIndex = 0;
            this.dgvProgramari.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProgramari_CellContentClick);
            // 
            // lblClient
            // 
            this.lblClient.AutoSize = true;
            this.lblClient.Location = new System.Drawing.Point(41, 197);
            this.lblClient.Name = "lblClient";
            this.lblClient.Size = new System.Drawing.Size(38, 16);
            this.lblClient.TabIndex = 1;
            this.lblClient.Text = "client";
            // 
            // lblServiciu
            // 
            this.lblServiciu.AutoSize = true;
            this.lblServiciu.Location = new System.Drawing.Point(41, 246);
            this.lblServiciu.Name = "lblServiciu";
            this.lblServiciu.Size = new System.Drawing.Size(53, 16);
            this.lblServiciu.TabIndex = 2;
            this.lblServiciu.Text = "serviciu";
            // 
            // lblData
            // 
            this.lblData.AutoSize = true;
            this.lblData.Location = new System.Drawing.Point(41, 301);
            this.lblData.Name = "lblData";
            this.lblData.Size = new System.Drawing.Size(34, 16);
            this.lblData.TabIndex = 3;
            this.lblData.Text = "data";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(41, 347);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(42, 16);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "status";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(304, 355);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(66, 16);
            this.label5.TabIndex = 5;
            this.label5.Text = "observatii";
            // 
            // cmbClient
            // 
            this.cmbClient.FormattingEnabled = true;
            this.cmbClient.Location = new System.Drawing.Point(117, 197);
            this.cmbClient.Name = "cmbClient";
            this.cmbClient.Size = new System.Drawing.Size(134, 24);
            this.cmbClient.TabIndex = 6;
            this.cmbClient.SelectedIndexChanged += new System.EventHandler(this.cmbClient_SelectedIndexChanged);
            // 
            // cmbServiciu
            // 
            this.cmbServiciu.FormattingEnabled = true;
            this.cmbServiciu.Location = new System.Drawing.Point(117, 243);
            this.cmbServiciu.Name = "cmbServiciu";
            this.cmbServiciu.Size = new System.Drawing.Size(134, 24);
            this.cmbServiciu.TabIndex = 7;
            this.cmbServiciu.SelectedIndexChanged += new System.EventHandler(this.cmbServiciu_SelectedIndexChanged);
            // 
            // dtpData
            // 
            this.dtpData.Location = new System.Drawing.Point(117, 295);
            this.dtpData.Name = "dtpData";
            this.dtpData.Size = new System.Drawing.Size(200, 22);
            this.dtpData.TabIndex = 8;
            this.dtpData.ValueChanged += new System.EventHandler(this.dtpData_ValueChanged);
            // 
            // cmbStatus
            // 
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "In asteptate",
            "Confirmata",
            "Anulata",
            "Finalizata"});
            this.cmbStatus.Location = new System.Drawing.Point(117, 347);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(121, 24);
            this.cmbStatus.TabIndex = 9;
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
            // 
            // txtObservatii
            // 
            this.txtObservatii.Location = new System.Drawing.Point(385, 295);
            this.txtObservatii.Multiline = true;
            this.txtObservatii.Name = "txtObservatii";
            this.txtObservatii.Size = new System.Drawing.Size(216, 118);
            this.txtObservatii.TabIndex = 10;
            this.txtObservatii.TextChanged += new System.EventHandler(this.txtObservatii_TextChanged);
            // 
            // btnAdauga
            // 
            this.btnAdauga.Location = new System.Drawing.Point(626, 243);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(108, 48);
            this.btnAdauga.TabIndex = 11;
            this.btnAdauga.Text = "adauga";
            this.btnAdauga.UseVisualStyleBackColor = true;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);
            // 
            // btnModifica
            // 
            this.btnModifica.Location = new System.Drawing.Point(626, 301);
            this.btnModifica.Name = "btnModifica";
            this.btnModifica.Size = new System.Drawing.Size(108, 44);
            this.btnModifica.TabIndex = 12;
            this.btnModifica.Text = "modifica";
            this.btnModifica.UseVisualStyleBackColor = true;
            this.btnModifica.Click += new System.EventHandler(this.btnModifica_Click);
            // 
            // btnSterge
            // 
            this.btnSterge.Location = new System.Drawing.Point(626, 351);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(108, 43);
            this.btnSterge.TabIndex = 13;
            this.btnSterge.Text = "sterge";
            this.btnSterge.UseVisualStyleBackColor = true;
            this.btnSterge.Click += new System.EventHandler(this.btnSterge_Click);
            // 
            // FormProgramari
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSterge);
            this.Controls.Add(this.btnModifica);
            this.Controls.Add(this.btnAdauga);
            this.Controls.Add(this.txtObservatii);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.dtpData);
            this.Controls.Add(this.cmbServiciu);
            this.Controls.Add(this.cmbClient);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblData);
            this.Controls.Add(this.lblServiciu);
            this.Controls.Add(this.lblClient);
            this.Controls.Add(this.dgvProgramari);
            this.Name = "FormProgramari";
            this.Text = "FormProgramari";
            this.Load += new System.EventHandler(this.FormProgramari_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProgramari)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvProgramari;
        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.Label lblServiciu;
        private System.Windows.Forms.Label lblData;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbClient;
        private System.Windows.Forms.ComboBox cmbServiciu;
        private System.Windows.Forms.DateTimePicker dtpData;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.TextBox txtObservatii;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Button btnSterge;
    }
}