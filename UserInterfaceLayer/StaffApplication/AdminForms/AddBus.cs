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
    public partial class AddBus : Form
    {
        private Dictionary<int, string> busTypes = new();
        private Dictionary<long, string> busCompanies = new();
        public AddBus()
        {
            InitializeComponent();
        }

        private void AddBus_Load(object sender, EventArgs e)
        {
            GetData();
            Load_ComboBoxes();
            
        }

        private void Load_ComboBoxes()
        {
            cbType.DataSource = new BindingSource(busTypes, null);
            cbType.DisplayMember = "Value";  // show the name
            cbType.ValueMember = "Key";

            cbCompany.DataSource = new BindingSource(busCompanies, null);
            cbCompany.DisplayMember = "Value";  // show the name
            cbCompany.ValueMember = "Key";
        }

        private void GetData()
        {
            var db = DatabaseConnection.Instance;

            try
            {
                string query = @"SELECT bus_type_id, name FROM bus_types ";
                var conn = db.GetConnection();
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(query, conn);

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    busTypes.Add(reader.GetInt32("bus_type_id"), reader.GetString("name"));
                }

            }
            catch (Exception ee)
            { 
            }

            try
            {
                string query = @"SELECT company_id, company_name FROM bus_company ";
                var conn = db.GetConnection();
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(query, conn);

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    busCompanies.Add(reader.GetInt64("company_id"), reader.GetString("company_name"));
                }
            }
            catch (Exception ee)
            {

            }
        }
        
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {


            var db = DatabaseConnection.Instance;

            try
            {
                string insert = @"INSERT INTO buses (bus_type_id, plate_no, company_id)
                          VALUES (@id, @plate, @company)";

                var conn = db.GetConnection();
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(insert, conn))
                {
                    cmd.Parameters.AddWithValue("@id", cbType.SelectedValue);    
                    cmd.Parameters.AddWithValue("@plate", guna2TextBox1.Text.Trim());   
                    cmd.Parameters.AddWithValue("@company", cbCompany.SelectedValue); 

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Bus added successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
