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

namespace UserInterfaceLayer.StaffApplication.AdminForms
{
    public partial class AddRoute : Form
    {
        public AddRoute()
        {
            InitializeComponent();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            // Basic input validation
            if (string.IsNullOrWhiteSpace(tbOrigin.Text) ||
                string.IsNullOrWhiteSpace(tbDestination.Text) ||
                string.IsNullOrWhiteSpace(tbTravelTime.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            var db = DatabaseConnection.Instance;

            try
            {
                string insert = @"
            INSERT INTO routes (origin, destination, travel_time)
            VALUES (@Origin, @Destination, @Travel_time)";

                using (var conn = db.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(insert, conn))
                    {
                        // Correctly bind the Text properties
                        cmd.Parameters.AddWithValue("@Origin", tbOrigin.Text);
                        cmd.Parameters.AddWithValue("@Destination", tbDestination.Text);

                        // Assuming travel_time is a string; adjust if it's an int
                        cmd.Parameters.AddWithValue("@Travel_time", tbTravelTime.Text);

                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Route added successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                // Optionally log the full exception for debugging
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
