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
using Domain.Entities;
using MySql.Data.MySqlClient;

namespace UserInterfaceLayer.StaffApplication.AdminForms
{
    public partial class EditCompany : Form
    {
        private Dictionary<long, string> busCompanies = new();
        public EditCompany()
        {
            InitializeComponent();
        }

        private void LoadCombo()
        {
            cbBus.DataSource = new BindingSource(busCompanies, null);
            cbBus.DisplayMember = "Value";  // show the name
            cbBus.ValueMember = "Key";
        }

        private void GetData()
        {
            var db = DatabaseConnection.Instance;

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

        private void EditCompany_Load(object sender, EventArgs e)
        {
            GetData();
            LoadCombo();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {

            
            var db = DatabaseConnection.Instance;

            try
            {
                string insert = @"UPDATE bus_company SET company_name = @company WHERE company_id = @id ;
";

                var conn = db.GetConnection();
                conn.Open();

                using (MySqlCommand cmd = new MySqlCommand(insert, conn))
                {
                    cmd.Parameters.AddWithValue("@id", cbBus.SelectedValue);
                    cmd.Parameters.AddWithValue("@company", guna2TextBox1.Text.Trim());

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Company updated successfully.");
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
