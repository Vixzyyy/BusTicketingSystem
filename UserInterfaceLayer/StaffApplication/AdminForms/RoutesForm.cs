using DatabaseRelated.Connection;
using Google.Protobuf.WellKnownTypes;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserInterfaceLayer.StaffApplication.AdminForms;
using UserInterfaceLayer.StaffApplication.Helpers;

namespace UserInterfaceLayer.StaffApplication.Forms
{
    public partial class TicketsForm : Form
    {
        private bool isEditing = false;
        private bool hasSelectedTicket = false;

        public TicketsForm()
        {
            InitializeComponent();
            FormBorderStyle = FormBorderStyle.None;
        }

        private void TicketsForm_Load(object sender, EventArgs e)
        {
            LoadRoutes();
        }

        private void LoadRoutes()
        {
            DataGridHelper.ApplyDefaultStyle(dgvRoutes);
            DataGridHelper.SetReadOnlyExceptButtons(dgvRoutes);
            dgvRoutes.CellContentClick += DataGridHelper.HandleCellClick;

            //dgvRoutes.Rows.Clear();
            //dgvRoutes.Rows.Add("101", "A–B–C", "A to C via B", "A → B → C", "Active");
            //dgvRoutes.Rows.Add("102", "A–C", "Direct route", "A → C", "Active");
            //dgvRoutes.Rows.Add("103", "B–C–A", "Circular route", "B → C → A", "Active");
            //dgvRoutes.Rows.Add("104", "D–E–F", "Mountain path", "D → E → F", "Inactive");
            //dgvRoutes.Rows.Add("105", "X–Y–Z", "Tourist route", "X → Y → Z", "Active");
            LoadData();
        }

        private void dgvRoutes_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void LoadData()
        {
            var db = DatabaseConnection.Instance;

            try
            {
                string query = @"SELECT route_id, origin, destination , travel_time, is_active 
                                 FROM routes;";

                var conn = db.GetConnection();
                conn.Open();

                MySqlCommand cmd = new MySqlCommand(query, conn);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    dgvRoutes.Rows.Add(
                        reader["route_id"].ToString(),
                        reader["origin"].ToString(),
                        reader["destination"].ToString(),
                        reader["travel_time"].ToString(),
                        (Convert.ToBoolean(reader["is_active"]) ? "Active" : "Inactive")
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading routes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            string searchValue = tbSearch.Text.ToLower();

            foreach (DataGridViewRow row in dgvRoutes.Rows)
            {
                if (row.IsNewRow) continue;

                bool visible = row.Cells.Cast<DataGridViewCell>()
                    .Any(cell => cell.Value != null &&
                                 cell.Value.ToString().ToLower().Contains(searchValue));

                row.Visible = visible;
            }
        }

        private void dgvDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var addRouteForm = new AddRoute())
            {
                addRouteForm.StartPosition = FormStartPosition.CenterParent;

                var result = addRouteForm.ShowDialog(this);

                if (result == DialogResult.OK)
                {
                    dgvRoutes.Rows.Clear();
                    LoadRoutes();
                }
            }
        }
    }
}
