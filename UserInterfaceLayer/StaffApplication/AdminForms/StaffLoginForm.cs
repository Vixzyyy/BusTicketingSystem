using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Application.Services;
using DatabaseRelated.Repositories;
using MySql.Data.MySqlClient;
using UserInterfaceLayer.KioskApplication.Forms;

namespace UserInterfaceLayer.StaffApplication.Forms
{
    public partial class StaffLoginForm : Form
    {
        public static string LoggedInRole { get; private set; }

        public StaffLoginForm()
        {
            InitializeComponent();
        }

        private void userLogin_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblDateTime.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy hh:mm:ss tt");
        }

        private void lblTime_Click(object sender, EventArgs e)
        {

        }

        //private void btnLogin_Click(object sender, EventArgs e)
        //{
        //    string username = tbUsername.Text.Trim();
        //    string password = tbPassword.Text.Trim();

        //    if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        //    {
        //        MessageBox.Show("Please enter both username and password.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        return;
        //    }

        //    try
        //    {
        //        string connStr = "server=localhost;user=root;password=root;database=busticketing;";
        //        using (MySqlConnection conn = new MySqlConnection(connStr))
        //        {
        //            conn.Open();

        //            string query = @"
        //                SELECT r.role_name 
        //                FROM employee_accounts ea
        //                JOIN accounts a ON ea.user_id = a.user_id
        //                JOIN roles r ON a.role_id = r.role_id
        //                WHERE a.user_name = @username 
        //                  AND ea.password = @password 
        //                  AND ea.is_active = 1;
        //            ";

        //            using (MySqlCommand cmd = new MySqlCommand(query, conn))
        //            {
        //                cmd.Parameters.AddWithValue("@username", username);
        //                cmd.Parameters.AddWithValue("@password", password);

        //                using (MySqlDataReader reader = cmd.ExecuteReader())
        //                {
        //                    if (reader.Read())
        //                    {
        //                        LoggedInRole = reader["role_name"].ToString().ToLower();

        //                        MessageBox.Show($"Welcome, {username}!", "Login Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        //                        BaseDashboardForm dashboard = new BaseDashboardForm();
        //                        LandingForm l = new LandingForm();
        //                        l.Hide();
        //                        dashboard.Show();
        //                        this.Hide();
        //                    }
        //                    else
        //                    {
        //                        MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Database Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = tbUsername.Text.Trim();
            string password = tbPassword.Text.Trim();

            var service = new StaffService(new StaffRepository());

            try
            {
                var staff = service.Login(username, password);

                if (staff == null)
                {
                    MessageBox.Show("Invalid username or password.", "Login Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                LoggedInRole = staff.role; 

                MessageBox.Show("Welcome " + staff.userName + "!");

               
                var dashboard = new BaseDashboardForm();
                dashboard.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    }
}
