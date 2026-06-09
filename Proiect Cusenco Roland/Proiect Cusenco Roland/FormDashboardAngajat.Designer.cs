namespace Proiect_Cusenco_Roland
{
    partial class FormDashboardAngajat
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
            this.btnProgramari = new System.Windows.Forms.Button();
            this.btnPlati = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnProgramari
            // 
            this.btnProgramari.Location = new System.Drawing.Point(85, 110);
            this.btnProgramari.Name = "btnProgramari";
            this.btnProgramari.Size = new System.Drawing.Size(118, 42);
            this.btnProgramari.TabIndex = 0;
            this.btnProgramari.Text = "Programari";
            this.btnProgramari.UseVisualStyleBackColor = true;
            this.btnProgramari.Click += new System.EventHandler(this.btnProgramari_Click);
            // 
            // btnPlati
            // 
            this.btnPlati.Location = new System.Drawing.Point(85, 212);
            this.btnPlati.Name = "btnPlati";
            this.btnPlati.Size = new System.Drawing.Size(118, 42);
            this.btnPlati.TabIndex = 1;
            this.btnPlati.Text = "Plati";
            this.btnPlati.UseVisualStyleBackColor = true;
            this.btnPlati.Click += new System.EventHandler(this.btnPlati_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(85, 316);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(118, 47);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Location = new System.Drawing.Point(358, 36);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(61, 16);
            this.lblWelcome.TabIndex = 3;
            this.lblWelcome.Text = "Bun venit";
            // 
            // FormDashbordAngajat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnPlati);
            this.Controls.Add(this.btnProgramari);
            this.Name = "FormDashbordAngajat";
            this.Text = "FormDashbordAngajat";
            this.Load += new System.EventHandler(this.FormDashbordAngajat_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnProgramari;
        private System.Windows.Forms.Button btnPlati;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblWelcome;
    }
}