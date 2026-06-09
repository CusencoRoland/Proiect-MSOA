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
using static Proiect_Cusenco_Roland.FormProgramari;

namespace Proiect_Cusenco_Roland
{
    public partial class FormProgramariClient : Form
    {
        public FormProgramariClient()
        {
            InitializeComponent();
            IncarcaServicii();
            IncarcaDate();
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
                    @"SELECT p.Id, s.Nume AS Serviciu,
                             CONVERT(NVARCHAR, p.DataProgramare, 103) + ' ' + CONVERT(NVARCHAR, p.DataProgramare, 108) AS Data,
                             p.Status, p.Observatii
                      FROM Programari p
                      JOIN Servicii s ON s.Id = p.ServiciuId
                      WHERE p.ClientId = @cid
                      ORDER BY p.DataProgramare DESC", conn))
                {
                    da.SelectCommand.Parameters.AddWithValue("@cid", Sesiune.Id);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvProgramari.DataSource = dt;
                    dgvProgramari.Columns["Id"].Visible = false;
                }
            }
            catch (Exception ex) { MessageBox.Show("Eroare: " + ex.Message); }
        }

        private void dgvProgramari_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvProgramari.SelectedRows.Count == 0) return;
            var row = dgvProgramari.SelectedRows[0];
            txtObservatii.Text = row.Cells["Observatii"].Value?.ToString();
        }

        private void cmbServiciu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dtpData_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtObservatii_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            if (cmbServiciu.SelectedItem == null)
            {
                MessageBox.Show("Selectati un serviciu!"); return;
            }
            int serviciuId = ((ComboItem)cmbServiciu.SelectedItem).Id;
            try
            {
                using (var conn = DB.GetConnection())
                using (var cmd = new SqlCommand(
                    "INSERT INTO Programari (ClientId, ServiciuId, DataProgramare, Status, Observatii) VALUES (@c,@s,@d,'In asteptare',@obs)", conn))
                {
                    cmd.Parameters.AddWithValue("@c", Sesiune.Id);
                    cmd.Parameters.AddWithValue("@s", serviciuId);
                    cmd.Parameters.AddWithValue("@d", dtpData.Value);
                    cmd.Parameters.AddWithValue("@obs", txtObservatii.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Programare adaugata!");
                cmbServiciu.SelectedIndex = -1;
                txtObservatii.Clear();
                IncarcaDate();
            }
            catch (Exception ex) { MessageBox.Show("Eroare: " + ex.Message); }
        }

        private void btnAnuleaza_Click(object sender, EventArgs e)
        {
            if (dgvProgramari.SelectedRows.Count == 0) { MessageBox.Show("Selectati o programare!"); return; }
            int id = (int)dgvProgramari.SelectedRows[0].Cells["Id"].Value;
            if (MessageBox.Show("Anulati programarea?", "Confirmare", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (var conn = DB.GetConnection())
                    using (var cmd = new SqlCommand("UPDATE Programari SET Status='Anulata' WHERE Id=@id AND ClientId=@cid", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@cid", Sesiune.Id);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Programare anulata!"); IncarcaDate();
                }
                catch (Exception ex) { MessageBox.Show("Eroare: " + ex.Message); }
            }
        }

        private void FormProgramariClient_Load(object sender, EventArgs e)
        {

        }
    }
}
