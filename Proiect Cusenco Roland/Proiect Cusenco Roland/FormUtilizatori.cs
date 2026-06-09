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
    public partial class FormUtilizatori : Form
    {
        public FormUtilizatori()
        {
            InitializeComponent();
            IncarcaDate();
        }

        private void IncarcaDate()
        {
            try
            {
                using (var conn = DB.GetConnection())
                using (var da = new SqlDataAdapter("SELECT Id, Nume, Prenume, Username, Parola, Rol, Telefon, CASE Activ WHEN 1 THEN 'Activ' ELSE 'Inactiv' END AS Status FROM Utilizatori ORDER BY Id", conn))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvUtilizatori.DataSource = dt;
                    dgvUtilizatori.Columns["Id"].Visible = false;
                }
            }
            catch (Exception ex) { MessageBox.Show("Eroare: " + ex.Message); }
        }

        private void GolesteFormular()
        {
            txtNume.Clear(); txtPrenume.Clear(); txtUsername.Clear();
            txtParola.Clear(); txtTelefon.Clear(); cmbRol.SelectedIndex = -1;
        }


        private void FormUtilizatori_Load(object sender, EventArgs e)
        {

        }

        private void txtCautare_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvUtilizatori_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvUtilizatori.SelectedRows.Count == 0) return;
            var row = dgvUtilizatori.SelectedRows[0];
            txtNume.Text = row.Cells["Nume"].Value?.ToString();
            txtPrenume.Text = row.Cells["Prenume"].Value?.ToString();
            txtUsername.Text = row.Cells["Username"].Value?.ToString();
            txtParola.Text = row.Cells["Parola"].Value?.ToString();
            txtTelefon.Text = row.Cells["Telefon"].Value?.ToString();
            cmbRol.Text = row.Cells["Rol"].Value?.ToString();

        }

        private void btnCautare_Click(object sender, EventArgs e)
        {
            string cauta = txtCautare.Text.Trim();
            try
            {
                using (var conn = DB.GetConnection())
                using (var da = new SqlDataAdapter(
                    "SELECT Id, Nume, Prenume, Username, Parola, Rol, Telefon, CASE Activ WHEN 1 THEN 'Activ' ELSE 'Inactiv' END AS Status FROM Utilizatori WHERE Nume LIKE @c OR Prenume LIKE @c OR Username LIKE @c ORDER BY Id", conn))
                {
                    da.SelectCommand.Parameters.AddWithValue("@c", "%" + cauta + "%");
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvUtilizatori.DataSource = dt;
                    dgvUtilizatori.Columns["Id"].Visible = false;
                }
            }
            catch (Exception ex) { MessageBox.Show("Eroare: " + ex.Message); }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtCautare.Clear();
            GolesteFormular();
            IncarcaDate();

        }

        private void txtNume_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPrenume_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtParola_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbRol_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtTelefon_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            if (txtNume.Text == "" || txtUsername.Text == "" || txtParola.Text == "")
            {
                MessageBox.Show("Completati Nume, Username si Parola!");
                return;
            }
            try
            {
                using (var conn = DB.GetConnection())
                using (var cmd = new SqlCommand(
                    "INSERT INTO Utilizatori (Nume, Prenume, Username, Parola, Rol, Telefon) VALUES (@n,@p,@u,@pw,@r,@t)", conn))
                {
                    cmd.Parameters.AddWithValue("@n", txtNume.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", txtPrenume.Text.Trim());
                    cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@pw", txtParola.Text.Trim());
                    cmd.Parameters.AddWithValue("@r", cmbRol.Text);
                    cmd.Parameters.AddWithValue("@t", txtTelefon.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Utilizator adaugat!");
                GolesteFormular();
                IncarcaDate();
            }
            catch (Exception ex) { MessageBox.Show("Eroare: " + ex.Message); }
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (dgvUtilizatori.SelectedRows.Count == 0) { MessageBox.Show("Selectati un utilizator!"); return; }
            int id = (int)dgvUtilizatori.SelectedRows[0].Cells["Id"].Value;
            try
            {
                using (var conn = DB.GetConnection())
                using (var cmd = new SqlCommand(
                    "UPDATE Utilizatori SET Nume=@n, Prenume=@p, Username=@u, Parola=@pw, Rol=@r, Telefon=@t WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@n", txtNume.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", txtPrenume.Text.Trim());
                    cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@pw", txtParola.Text.Trim());
                    cmd.Parameters.AddWithValue("@r", cmbRol.Text);
                    cmd.Parameters.AddWithValue("@t", txtTelefon.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Utilizator modificat!");
                GolesteFormular();
                IncarcaDate();
            }
            catch (Exception ex) { MessageBox.Show("Eroare: " + ex.Message); }
        }

        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (dgvUtilizatori.SelectedRows.Count == 0) { MessageBox.Show("Selectati un utilizator!"); return; }
            int id = (int)dgvUtilizatori.SelectedRows[0].Cells["Id"].Value;
            if (MessageBox.Show("Stergeti utilizatorul?", "Confirmare", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (var conn = DB.GetConnection())
                    using (var cmd = new SqlCommand("UPDATE Utilizatori SET Activ=0 WHERE Id=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Utilizator dezactivat!");
                    GolesteFormular();
                    IncarcaDate();
                }
                catch (Exception ex) { MessageBox.Show("Eroare: " + ex.Message); }
            }
        }
    }
}
