using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DatabaseRelated.Connection;
using MySql.Data.MySqlClient;
using UserInterfaceLayer.StaffApplication.AdminForms;
using UserInterfaceLayer.StaffApplication.Helpers;

namespace UserInterfaceLayer.StaffApplication.Forms
{
    public partial class TripsForm : Form
    {

        public TripsForm()
        {
            InitializeComponent();
            LoadTrips();
        }

        private void TripsForm_Load(object sender, EventArgs e)
        {
        }

        private void LoadTrips()
        {
            DataGridHelper.ApplyDefaultStyle(dgvTrips);
            DataGridHelper.SetReadOnlyExceptButtons(dgvTrips);
            dgvTrips.CellContentClick += DataGridHelper.HandleCellClick;

            LoadDataGrid();
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var addTripForm = new AddTrip())
            {
                addTripForm.StartPosition = FormStartPosition.CenterParent;

                var result = addTripForm.ShowDialog(this);

                if (result == DialogResult.OK)
                {
                    dgvTrips.Rows.Clear();
                    LoadTrips();
                }
            }
        }

        private void LoadDataGrid()
        {
            var db = DatabaseConnection.Instance;
            try
            {
                var conn = db.GetConnection();
                conn.Open();

                string query = @"SELECT t.trip_id, r.origin, r.destination, bt.name, t.trip_date, t.departure_time, t.arrival_time, 
	                                       t.trip_status, t.fare, b.plate_no
                                    FROM trips t 
                                    INNER JOIN routes r ON t.route_id = r.route_id
                                    INNER JOIN buses b ON t.bus_id = b.bus_id
                                    INNER JOIN bus_types bt ON b.bus_type_id = bt.bus_type_id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    dgvTrips.Rows.Add(
                        reader["trip_id"].ToString(),
                        reader["origin"].ToString(),
                        reader["destination"].ToString(),
                        reader["name"].ToString(),
                        reader["trip_date"].ToString(),
                        reader["departure_time"].ToString(),
                        reader["arrival_time"].ToString(),
                        reader["trip_status"].ToString(),
                        reader["fare"].ToString(),
                        reader["plate_no"].ToString()
                    );
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading trips: " + ex.Message);
            }
        }



        private void tbSearch_TextChanged_1(object sender, EventArgs e)
        {
            string searchValue = tbSearch.Text.ToLower();

            foreach (DataGridViewRow row in dgvTrips.Rows)
            {
                if (row.IsNewRow) continue;

                bool visible = row.Cells.Cast<DataGridViewCell>()
                    .Any(cell => cell.Value != null &&
                                 cell.Value.ToString().ToLower().Contains(searchValue));

                row.Visible = visible;
            }
        }

        private void AddBus_Click(object sender, EventArgs e)
        {
            using (var addbus = new AddBus())
            {
                addbus.StartPosition = FormStartPosition.CenterParent;

                var result = addbus.ShowDialog(this);
            }
        }

        private void addcompany_Click(object sender, EventArgs e)
        {
            using (var add = new AddCompany())
            {
                add.StartPosition = FormStartPosition.CenterParent;

                var result = add.ShowDialog(this);

            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            using (var add = new EditCompany())
            {
                add.StartPosition = FormStartPosition.CenterParent;

                var result = add.ShowDialog(this);

            }
        }
    }
}
