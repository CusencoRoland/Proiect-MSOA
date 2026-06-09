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
    public partial class FormDashboardClient : Form
    {
        public FormDashboardClient()
        {
            InitializeComponent();
            lblWelcome.Text = "Bun venit, " + Sesiune.Nume + " (Client)";
        }

        private void FormDashboardClient_Load(object sender, EventArgs e)
        {

        }

        private void btnProgramarile_Click(object sender, EventArgs e)
        {
            new FormProgramariClient().ShowDialog();
        }

        private void btnServicii_Click(object sender, EventArgs e)
        {
            new FormServicii().ShowDialog();

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
