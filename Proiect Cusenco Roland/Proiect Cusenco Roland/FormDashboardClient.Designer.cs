namespace Proiect_Cusenco_Roland
{
    partial class FormDashboardClient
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
            this.btnProgramarile = new System.Windows.Forms.Button();
            this.btnServicii = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Location = new System.Drawing.Point(395, 45);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(61, 16);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Bun venit";
            // 
            // btnProgramarile
            // 
            this.btnProgramarile.Location = new System.Drawing.Point(86, 82);
            this.btnProgramarile.Name = "btnProgramarile";
            this.btnProgramarile.Size = new System.Drawing.Size(147, 48);
            this.btnProgramarile.TabIndex = 1;
            this.btnProgramarile.Text = "Programari";
            this.btnProgramarile.UseVisualStyleBackColor = true;
            this.btnProgramarile.Click += new System.EventHandler(this.btnProgramarile_Click);
            // 
            // btnServicii
            // 
            this.btnServicii.Location = new System.Drawing.Point(86, 202);
            this.btnServicii.Name = "btnServicii";
            this.btnServicii.Size = new System.Drawing.Size(147, 51);
            this.btnServicii.TabIndex = 2;
            this.btnServicii.Text = "Servicii";
            this.btnServicii.UseVisualStyleBackColor = true;
            this.btnServicii.Click += new System.EventHandler(this.btnServicii_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(86, 316);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(147, 49);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // FormDashboardClient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnServicii);
            this.Controls.Add(this.btnProgramarile);
            this.Controls.Add(this.lblWelcome);
            this.Name = "FormDashboardClient";
            this.Text = "FormDashboardClient";
            this.Load += new System.EventHandler(this.FormDashboardClient_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnProgramarile;
        private System.Windows.Forms.Button btnServicii;
        private System.Windows.Forms.Button btnLogout;
    }
}