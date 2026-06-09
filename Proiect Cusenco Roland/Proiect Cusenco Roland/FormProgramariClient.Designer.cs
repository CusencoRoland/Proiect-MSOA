namespace Proiect_Cusenco_Roland
{
    partial class FormProgramariClient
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
            this.lblServiciu = new System.Windows.Forms.Label();
            this.lblData = new System.Windows.Forms.Label();
            this.lblObservatii = new System.Windows.Forms.Label();
            this.cmbServiciu = new System.Windows.Forms.ComboBox();
            this.dtpData = new System.Windows.Forms.DateTimePicker();
            this.txtObservatii = new System.Windows.Forms.TextBox();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.btnAnuleaza = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProgramari)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvProgramari
            // 
            this.dgvProgramari.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProgramari.Location = new System.Drawing.Point(3, 3);
            this.dgvProgramari.Name = "dgvProgramari";
            this.dgvProgramari.RowHeadersWidth = 51;
            this.dgvProgramari.RowTemplate.Height = 24;
            this.dgvProgramari.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProgramari.Size = new System.Drawing.Size(794, 157);
            this.dgvProgramari.TabIndex = 0;
            this.dgvProgramari.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProgramari_CellContentClick);
            // 
            // lblServiciu
            // 
            this.lblServiciu.AutoSize = true;
            this.lblServiciu.Location = new System.Drawing.Point(50, 206);
            this.lblServiciu.Name = "lblServiciu";
            this.lblServiciu.Size = new System.Drawing.Size(55, 16);
            this.lblServiciu.TabIndex = 1;
            this.lblServiciu.Text = "Serviciu";
            // 
            // lblData
            // 
            this.lblData.AutoSize = true;
            this.lblData.Location = new System.Drawing.Point(50, 277);
            this.lblData.Name = "lblData";
            this.lblData.Size = new System.Drawing.Size(34, 16);
            this.lblData.TabIndex = 2;
            this.lblData.Text = "data";
            // 
            // lblObservatii
            // 
            this.lblObservatii.AutoSize = true;
            this.lblObservatii.Location = new System.Drawing.Point(50, 350);
            this.lblObservatii.Name = "lblObservatii";
            this.lblObservatii.Size = new System.Drawing.Size(66, 16);
            this.lblObservatii.TabIndex = 3;
            this.lblObservatii.Text = "observatii";
            // 
            // cmbServiciu
            // 
            this.cmbServiciu.FormattingEnabled = true;
            this.cmbServiciu.Location = new System.Drawing.Point(122, 203);
            this.cmbServiciu.Name = "cmbServiciu";
            this.cmbServiciu.Size = new System.Drawing.Size(141, 24);
            this.cmbServiciu.TabIndex = 4;
            this.cmbServiciu.SelectedIndexChanged += new System.EventHandler(this.cmbServiciu_SelectedIndexChanged);
            // 
            // dtpData
            // 
            this.dtpData.Location = new System.Drawing.Point(122, 271);
            this.dtpData.Name = "dtpData";
            this.dtpData.Size = new System.Drawing.Size(200, 22);
            this.dtpData.TabIndex = 5;
            this.dtpData.ValueChanged += new System.EventHandler(this.dtpData_ValueChanged);
            // 
            // txtObservatii
            // 
            this.txtObservatii.Location = new System.Drawing.Point(122, 316);
            this.txtObservatii.Multiline = true;
            this.txtObservatii.Name = "txtObservatii";
            this.txtObservatii.Size = new System.Drawing.Size(200, 122);
            this.txtObservatii.TabIndex = 6;
            this.txtObservatii.TextChanged += new System.EventHandler(this.txtObservatii_TextChanged);
            // 
            // btnAdauga
            // 
            this.btnAdauga.Location = new System.Drawing.Point(607, 270);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(139, 45);
            this.btnAdauga.TabIndex = 7;
            this.btnAdauga.Text = "Adauga";
            this.btnAdauga.UseVisualStyleBackColor = true;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);
            // 
            // btnAnuleaza
            // 
            this.btnAnuleaza.Location = new System.Drawing.Point(607, 350);
            this.btnAnuleaza.Name = "btnAnuleaza";
            this.btnAnuleaza.Size = new System.Drawing.Size(139, 48);
            this.btnAnuleaza.TabIndex = 8;
            this.btnAnuleaza.Text = "Anuleaza";
            this.btnAnuleaza.UseVisualStyleBackColor = true;
            this.btnAnuleaza.Click += new System.EventHandler(this.btnAnuleaza_Click);
            // 
            // FormProgramariClient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnAnuleaza);
            this.Controls.Add(this.btnAdauga);
            this.Controls.Add(this.txtObservatii);
            this.Controls.Add(this.dtpData);
            this.Controls.Add(this.cmbServiciu);
            this.Controls.Add(this.lblObservatii);
            this.Controls.Add(this.lblData);
            this.Controls.Add(this.lblServiciu);
            this.Controls.Add(this.dgvProgramari);
            this.Name = "FormProgramariClient";
            this.Text = "FormProgramariClient";
            this.Load += new System.EventHandler(this.FormProgramariClient_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProgramari)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvProgramari;
        private System.Windows.Forms.Label lblServiciu;
        private System.Windows.Forms.Label lblData;
        private System.Windows.Forms.Label lblObservatii;
        private System.Windows.Forms.ComboBox cmbServiciu;
        private System.Windows.Forms.DateTimePicker dtpData;
        private System.Windows.Forms.TextBox txtObservatii;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnAnuleaza;
    }
}