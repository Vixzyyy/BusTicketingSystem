using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DatabaseRelated.Connection;
using MySql.Data.MySqlClient;

namespace UserInterfaceLayer.StaffApplication.AdminForms
{
    public partial class AddTrip : Form
    {
        public AddTrip()
        {
            InitializeComponent();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            Addtrip();
            
        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
        }

        private void AddTrip_Load(object sender, EventArgs e)
        {
            getData();

            //DepartureTimePicker1.Format = DateTimePickerFormat.Custom;
            //DepartureTimePicker1.CustomFormat = "HH:mm";
            //DepartureTimePicker1.ShowUpDown = true;

            //ArrivalTimePicker2.Format = DateTimePickerFormat.Custom;
            //ArrivalTimePicker2.CustomFormat = "HH:mm";
            //ArrivalTimePicker2.ShowUpDown = true;


            




        }
        private void getData()
        {
            var db = DatabaseConnection.Instance;

            var route = new Dictionary<int, string>();
            var bus = new Dictionary<int, string>();

            try
            {
                using (var conn = db.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT route_id, origin, destination FROM routes";

                    using (var cmd = new MySqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            route.Add(
                                reader.GetInt32("route_id"),
                                reader.GetString("origin") + " ➜ " + reader.GetString("destination")
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Route error: " + ex.Message);
            }

            try
            {
                using (var conn = db.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT bus_id, plate_no FROM buses";

                    using (var cmd = new MySqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            bus.Add(reader.GetInt32("bus_id"), reader.GetString("plate_no"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bus error: " + ex.Message);
            }

            // Bind after both dictionaries are filled
            cbRoute.DataSource = new BindingSource(route, null);
            cbRoute.DisplayMember = "Value";
            cbRoute.ValueMember = "Key";

            cbBus.DataSource = new BindingSource(bus, null);
            cbBus.DisplayMember = "Value";
            cbBus.ValueMember = "Key";
        }

        private void Addtrip()
        {
            var db = DatabaseConnection.Instance;

            if (cbRoute.SelectedValue == null || cbBus.SelectedValue == null)
            {
                MessageBox.Show("Please select both route and bus.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

         
            if (string.IsNullOrWhiteSpace(txtFare.Text))
            {
                MessageBox.Show("Please enter a fare amount.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtFare.Text, out decimal fareAmount) || fareAmount <= 0)
            {
                MessageBox.Show("Please enter a valid fare amount.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (DepartureTimePicker1.Value.TimeOfDay >= ArrivalTimePicker2.Value.TimeOfDay)
            {
                MessageBox.Show("Departure time must be before arrival time.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            if (dtpTripDate.Value.Date < DateTime.Now.Date)
            {
                MessageBox.Show("Trip date cannot be in the past.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = db.GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("CreateTrip", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_route_id", cbRoute.SelectedValue);
                        cmd.Parameters.AddWithValue("@p_bus_id", cbBus.SelectedValue);
                        cmd.Parameters.AddWithValue("@p_trip_date", dtpTripDate.Value.Date);
                        cmd.Parameters.AddWithValue("@p_start_time", DepartureTimePicker1.Value.TimeOfDay);
                        cmd.Parameters.AddWithValue("@p_arrival_time", ArrivalTimePicker2.Value.TimeOfDay);
                        cmd.Parameters.AddWithValue("@p_fare_amount", fareAmount);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Trip added successfully!", "Success",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ClearForm();

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            cbRoute.SelectedIndex = -1;
            cbBus.SelectedIndex = -1;
            txtFare.Clear();
            dtpTripDate.Value = DateTime.Now;
            DepartureTimePicker1.Value = DateTime.Now;
            ArrivalTimePicker2.Value = DateTime.Now;
        }
        private void guna2DateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
