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
    public partial class FormProgramari : Form
    {
        public FormProgramari()
        {
            InitializeComponent();
            IncarcaClienti();
            IncarcaServicii();
            IncarcaDate();
        }

        public class ComboItem
        {
            public string Text { get; }
            public int Id { get; }
            public ComboItem(string text, int id) { Text = text; Id = id; }
            public override string ToString() => Text;
        }

        private void IncarcaClienti()
        {
            try
            {
                using (var conn = DB.GetConnection())
                using (var cmd = new SqlCommand("SELECT Id, Prenume + ' ' + Nume AS Nume FROM Utilizatori WHERE Rol='Client' AND Activ=1 ORDER BY Nume", conn))
                using (var r = cmd.ExecuteReader())
                {
                    cmbClient.Items.Clear();
                    while (r.Read())
                        cmbClient.Items.Add(new ComboItem(r["Nume"].ToString(), (int)r["Id"]));
                }
            }
            catch (Exception ex) { MessageBox.Show("Eroare: " + ex.Message); }
        }

        private void IncarcaServicii()
        {
            try
            {
                using (var conn = DB.GetConnection())
                using (var cmd = new SqlCommand("SELECT Id, Nume FROM Servicii WHERE Activ=1 ORDER BY Nume", conn))
                using (var r = cmd.ExecuteReader())
                {
                    cmbServiciu.Items.Clear();
                    while (r.Read())
                        cmbServiciu.Items.Add(new ComboItem(r["Nume"].ToString(), (int)r["Id"]));
                }
            }
            catch (Exception ex) { MessageBox.Show("Eroare: " + ex.Message); }
        }

        private void IncarcaDate()
        {
            try
            {
                using (var conn = DB.GetConnection())
                using (var da = new SqlDataAdapter(
                    @"SELECT p.Id,
                             uc.Prenume + ' ' + uc.Nume AS Client,
                             s.Nume AS Serviciu,
                             CONVERT(NVARCHAR, p.DataProgramare, 103) + ' ' + CONVERT(NVARCHAR, p.DataProgramare, 108) AS Data,
                             p.Status, p.Observatii
                      FROM Programari p
                      JOIN Utilizatori uc ON uc.Id = p.ClientId
                      JOIN Servicii s ON s.Id = p.ServiciuId
                      ORDER BY p.DataProgramare DESC", conn))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvProgramari.DataSource = dt;
                    dgvProgramari.Columns["Id"].Visible = false;
                }
            }
            catch (Exception ex) { MessageBox.Show("Eroare: " + ex.Message); }
        }

        private void GolesteFormular()
        {
            cmbClient.SelectedIndex = -1;
            cmbServiciu.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;
            txtObservatii.Clear();
            dtpData.Value = System.DateTime.Now;
        }


        private void dgvProgramari_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvProgramari.SelectedRows.Count == 0) return;
            var row = dgvProgramari.SelectedRows[0];
            cmbStatus.Text = row.Cells["Status"].Value?.ToString();
            txtObservatii.Text = row.Cells["Observatii"].Value?.ToString();
        }

        private void cmbClient_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbServiciu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dtpData_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtObservatii_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            if (cmbClient.SelectedItem == null || cmbServiciu.SelectedItem == null)
            {
                MessageBox.Show("Selectati clientul si serviciul!"); return;
            }
            int clientId = ((ComboItem)cmbClient.SelectedItem).Id;
            int serviciuId = ((ComboItem)cmbServiciu.SelectedItem).Id;
            try
            {
                using (var conn = DB.GetConnection())
                using (var cmd = new SqlCommand(
                    "INSERT INTO Programari (ClientId, ServiciuId, DataProgramare, Status, Observatii) VALUES (@c,@s,@d,@st,@obs)", conn))
                {
                    cmd.Parameters.AddWithValue("@c", clientId);
                    cmd.Parameters.AddWithValue("@s", serviciuId);
                    cmd.Parameters.AddWithValue("@d", dtpData.Value);
                    cmd.Parameters.AddWithValue("@st", cmbStatus.Text == "" ? "In asteptare" : cmbStatus.Text);
                    cmd.Parameters.AddWithValue("@obs", txtObservatii.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Programare adaugata!"); GolesteFormular(); IncarcaDate();
            }
            catch (Exception ex) { MessageBox.Show("Eroare: " + ex.Message); }
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (dgvProgramari.SelectedRows.Count == 0) { MessageBox.Show("Selectati o programare!"); return; }
            int id = (int)dgvProgramari.SelectedRows[0].Cells["Id"].Value;
            try
            {
                using (var conn = DB.GetConnection())
                using (var cmd = new SqlCommand(
                    "UPDATE Programari SET DataProgramare=@d, Status=@st, Observatii=@obs WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@d", dtpData.Value);
                    cmd.Parameters.AddWithValue("@st", cmbStatus.Text);
                    cmd.Parameters.AddWithValue("@obs", txtObservatii.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Programare modificata!"); GolesteFormular(); IncarcaDate();
            }
            catch (Exception ex) { MessageBox.Show("Eroare: " + ex.Message); }
        }

        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (dgvProgramari.SelectedRows.Count == 0) { MessageBox.Show("Selectati o programare!"); return; }
            int id = (int)dgvProgramari.SelectedRows[0].Cells["Id"].Value;
            if (MessageBox.Show("Stergeti programarea?", "Confirmare", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (var conn = DB.GetConnection())
                    using (var cmd = new SqlCommand("DELETE FROM Programari WHERE Id=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Programare stearsa!"); GolesteFormular(); IncarcaDate();
                }
                catch (Exception ex) { MessageBox.Show("Eroare: " + ex.Message); }
            }
        }

        private void FormProgramari_Load(object sender, EventArgs e)
        {

        }
    }
}
