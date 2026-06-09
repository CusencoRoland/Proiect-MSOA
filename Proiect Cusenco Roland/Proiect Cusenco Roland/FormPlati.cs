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
    public partial class FormPlati : Form
    {
        public FormPlati()
        {
            InitializeComponent();
            IncarcaDate();
        }


        private void IncarcaDate()
        {
            try
            {
                string where = Sesiune.Rol == "Client" ? $"WHERE pl.ClientId = {Sesiune.Id}" : "";
                using (var conn = DB.GetConnection())
                using (var da = new SqlDataAdapter(
                    $@"SELECT pl.Id,
                              uc.Prenume + ' ' + uc.Nume AS Client,
                              s.Nume AS Serviciu,
                              pl.Suma,
                              pl.MetodaPlata,
                              pl.Status,
                              ISNULL(CONVERT(NVARCHAR, pl.DataPlata, 103), '-') AS DataPlata
                       FROM Plati pl
                       JOIN Utilizatori uc ON uc.Id = pl.ClientId
                       JOIN Programari pr  ON pr.Id = pl.ProgramareId
                       JOIN Servicii s     ON s.Id  = pr.ServiciuId
                       {where}
                       ORDER BY pl.Id DESC", conn))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvPlati.DataSource = dt;
                    dgvPlati.Columns["Id"].Visible = false;
                }
            }
            catch (Exception ex) { MessageBox.Show("Eroare: " + ex.Message); }
        }

        private void dgvPlati_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvPlati.SelectedRows.Count == 0) return;
            var row = dgvPlati.SelectedRows[0];
            cmbMetoda.Text = row.Cells["MetodaPlata"].Value?.ToString();
            cmbStatus.Text = row.Cells["Status"].Value?.ToString();

        }

        private void cmbMetoda_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnInregistreaza_Click(object sender, EventArgs e)
        {
            if (dgvPlati.SelectedRows.Count == 0) { MessageBox.Show("Selectati o plata!"); return; }
            int id = (int)dgvPlati.SelectedRows[0].Cells["Id"].Value;
            try
            {
                using (var conn = DB.GetConnection())
                using (var cmd = new SqlCommand(
                    "UPDATE Plati SET MetodaPlata=@m, Status=@st, DataPlata=GETDATE() WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@m", cmbMetoda.Text);
                    cmd.Parameters.AddWithValue("@st", cmbStatus.Text);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Plata inregistrata!"); IncarcaDate();
            }
            catch (Exception ex) { MessageBox.Show("Eroare: " + ex.Message); }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            IncarcaDate();

        }
    }
}
