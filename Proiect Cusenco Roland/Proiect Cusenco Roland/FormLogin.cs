using ProiectCusencoRoland;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proiect_Cusenco_Roland
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string parola = txtParola.Text.Trim();

            if (username == "" || parola == "")
            {
                MessageBox.Show("Introduceti username si parola!");
                return;
            }

            try
            {
                using (var conn = DB.GetConnection())
                using (var cmd = new SqlCommand(
                    "SELECT Id, Nume, Prenume, Rol FROM Utilizatori WHERE Username=@u AND Parola=@p AND Activ=1", conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", parola);

                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            Sesiune.Id = (int)r["Id"];
                            Sesiune.Nume = r["Prenume"] + " " + r["Nume"];
                            Sesiune.Rol = r["Rol"].ToString();

                            this.Hide();

                            Form dashboard;
                            if (Sesiune.Rol == "Administrator")
                                dashboard = new FormDashboardAdmin();
                            else if (Sesiune.Rol == "Angajat")
                                dashboard = new FormDashboardAngajat();
                            else
                                dashboard = new FormDashboardClient();

                            dashboard.FormClosed += (s, ev) => { this.Show(); txtParola.Clear(); };
                            dashboard.Show();
                        }
                        else
                        {
                            MessageBox.Show("Username sau parola incorecte!");
                            txtParola.Clear();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare baza de date: " + ex.Message);
            }
        }


        private void txtParola_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
