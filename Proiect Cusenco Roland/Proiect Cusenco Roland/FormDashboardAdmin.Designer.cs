namespace Proiect_Cusenco_Roland
{
    partial class FormDashboardAdmin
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
            this.lblWelcome = new System.Windows.Forms.Label();
            this.btnUtilizatori = new System.Windows.Forms.Button();
            this.btnServicii = new System.Windows.Forms.Button();
            this.btnProgramari = new System.Windows.Forms.Button();
            this.btnPlati = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Location = new System.Drawing.Point(392, 40);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(61, 16);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Bun venit";
            // 
            // btnUtilizatori
            // 
            this.btnUtilizatori.Location = new System.Drawing.Point(82, 33);
            this.btnUtilizatori.Name = "btnUtilizatori";
            this.btnUtilizatori.Size = new System.Drawing.Size(124, 49);
            this.btnUtilizatori.TabIndex = 1;
            this.btnUtilizatori.Text = "Utilizatori";
            this.btnUtilizatori.UseVisualStyleBackColor = true;
            this.btnUtilizatori.Click += new System.EventHandler(this.btnUtilizatori_Click);
            // 
            // btnServicii
            // 
            this.btnServicii.Location = new System.Drawing.Point(82, 111);
            this.btnServicii.Name = "btnServicii";
            this.btnServicii.Size = new System.Drawing.Size(124, 50);
            this.btnServicii.TabIndex = 2;
            this.btnServicii.Text = "Servicii";
            this.btnServicii.UseVisualStyleBackColor = true;
            this.btnServicii.Click += new System.EventHandler(this.btnServicii_Click);
            // 
            // btnProgramari
            // 
            this.btnProgramari.Location = new System.Drawing.Point(82, 196);
            this.btnProgramari.Name = "btnProgramari";
            this.btnProgramari.Size = new System.Drawing.Size(124, 49);
            this.btnProgramari.TabIndex = 3;
            this.btnProgramari.Text = "Programari";
            this.btnProgramari.UseVisualStyleBackColor = true;
            this.btnProgramari.Click += new System.EventHandler(this.btnProgramari_Click);
            // 
            // btnPlati
            // 
            this.btnPlati.Location = new System.Drawing.Point(82, 276);
            this.btnPlati.Name = "btnPlati";
            this.btnPlati.Size = new System.Drawing.Size(124, 48);
            this.btnPlati.TabIndex = 4;
            this.btnPlati.Text = "Plati";
            this.btnPlati.UseVisualStyleBackColor = true;
            this.btnPlati.Click += new System.EventHandler(this.btnPlati_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(82, 359);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(124, 44);
            this.btnLogout.TabIndex = 5;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // FormDashbordAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnPlati);
            this.Controls.Add(this.btnProgramari);
            this.Controls.Add(this.btnServicii);
            this.Controls.Add(this.btnUtilizatori);
            this.Controls.Add(this.lblWelcome);
            this.Name = "FormDashbordAdmin";
            this.Text = "FormDashbordAdmin";
            this.Load += new System.EventHandler(this.FormDashbordAdmin_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnUtilizatori;
        private System.Windows.Forms.Button btnServicii;
        private System.Windows.Forms.Button btnProgramari;
        private System.Windows.Forms.Button btnPlati;
        private System.Windows.Forms.Button btnLogout;
    }
}