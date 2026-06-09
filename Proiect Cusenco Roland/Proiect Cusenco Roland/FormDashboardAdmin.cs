using ProiectCusencoRoland;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proiect_Cusenco_Roland
{
    public partial class FormDashboardAdmin : Form
    {
        public FormDashboardAdmin()
        {
            InitializeComponent();
            lblWelcome.Text = "Bun venit, " + Sesiune.Nume + " (Administrator)";
        }

        private void FormDashbordAdmin_Load(object sender, EventArgs e)
        {

        }

        private void btnUtilizatori_Click(object sender, EventArgs e)
        {
            new FormUtilizatori().ShowDialog();
        }

        private void btnServicii_Click(object sender, EventArgs e)
        {
            new FormServicii().ShowDialog();

        }

        private void btnProgramari_Click(object sender, EventArgs e)
        {
            new FormProgramari().ShowDialog();
        }

        private void btnPlati_Click(object sender, EventArgs e)
        {
            new FormPlati().ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
