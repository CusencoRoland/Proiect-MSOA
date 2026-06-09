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
    public partial class FormServicii : Form
    {
        public FormServicii()
        {
            InitializeComponent();
            IncarcaDate();
        }

        private void IncarcaDate()
        {
            try
            {
                using (var conn = DB.GetConnection())
                using (var da = new SqlDataAdapter("SELECT Id, Nume, Descriere, Pret, Durata, Tip, CASE Activ WHEN 1 THEN 'Activ' ELSE 'Inactiv' END AS Status FROM Servicii ORDER BY Tip, Nume", conn))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvServicii.DataSource = dt;
                    dgvServicii.Columns["Id"].Visible = false;
                }
            }
            catch (Exception ex) { MessageBox.Show("Eroare: " + ex.Message); }
        }


        private void GolesteFormular()
        {
            txtNume.Clear(); txtDescriere.Clear(); txtPret.Clear();
            txtDurata.Clear(); cmbTip.SelectedIndex = -1;
        }

        private void dgvServicii_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvServicii.SelectedRows.Count == 0) return;
            var row = dgvServicii.SelectedRows[0];
            txtNume.Text = row.Cells["Nume"].Value?.ToString();
            txtDescriere.Text = row.Cells["Descriere"].Value?.ToString();
            txtPret.Text = row.Cells["Pret"].Value?.ToString();
            txtDurata.Text = row.Cells["Durata"].Value?.ToString();
            cmbTip.Text = row.Cells["Tip"].Value?.ToString();

        }

        private void txtNume_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDescriere_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPret_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDurata_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbTip_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            if (txtNume.Text == "" || txtPret.Text == "" || txtDurata.Text == "")
            {
                MessageBox.Show("Completati Nume, Pret si Durata!"); return;
            }
            try
            {
                using (var conn = DB.GetConnection())
                using (var cmd = new SqlCommand("INSERT INTO Servicii (Nume, Descriere, Pret, Durata, Tip) VALUES (@n,@d,@p,@dur,@t)", conn))
                {
                    cmd.Parameters.AddWithValue("@n", txtNume.Text.Trim());
                    cmd.Parameters.AddWithValue("@d", txtDescriere.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", decimal.Parse(txtPret.Text));
                    cmd.Parameters.AddWithValue("@dur", int.Parse(txtDurata.Text));
                    cmd.Parameters.AddWithValue("@t", cmbTip.Text);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Serviciu adaugat!"); GolesteFormular(); IncarcaDate();
            }
            catch (Exception ex) { MessageBox.Show("Eroare: " + ex.Message); }
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (dgvServicii.SelectedRows.Count == 0) { MessageBox.Show("Selectati un serviciu!"); return; }
            int id = (int)dgvServicii.SelectedRows[0].Cells["Id"].Value;
            try
            {
                using (var conn = DB.GetConnection())
                using (var cmd = new SqlCommand("UPDATE Servicii SET Nume=@n, Descriere=@d, Pret=@p, Durata=@dur, Tip=@t WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@n", txtNume.Text.Trim());
                    cmd.Parameters.AddWithValue("@d", txtDescriere.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", decimal.Parse(txtPret.Text));
                    cmd.Parameters.AddWithValue("@dur", int.Parse(txtDurata.Text));
                    cmd.Parameters.AddWithValue("@t", cmbTip.Text);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Serviciu modificat!"); GolesteFormular(); IncarcaDate();
            }
            catch (Exception ex) { MessageBox.Show("Eroare: " + ex.Message); }
        }

        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (dgvServicii.SelectedRows.Count == 0) { MessageBox.Show("Selectati un serviciu!"); return; }
            int id = (int)dgvServicii.SelectedRows[0].Cells["Id"].Value;
            if (MessageBox.Show("Dezactivati serviciul?", "Confirmare", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (var conn = DB.GetConnection())
                    using (var cmd = new SqlCommand("UPDATE Servicii SET Activ=0 WHERE Id=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Serviciu dezactivat!"); GolesteFormular(); IncarcaDate();
                }
                catch (Exception ex) { MessageBox.Show("Eroare: " + ex.Message); }
            }
        }
    }
}
