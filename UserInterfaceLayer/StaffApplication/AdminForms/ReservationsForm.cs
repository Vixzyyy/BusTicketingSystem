using System;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using DatabaseRelated.Connection;
using MySql.Data.MySqlClient;
using UserInterfaceLayer.KioskApplication.Forms;
using UserInterfaceLayer.StaffApplication.AdminForms;
using UserInterfaceLayer.StaffApplication.Helpers;
using static Guna.UI2.Native.WinApi;

namespace UserInterfaceLayer.StaffApplication.Forms
{
    public partial class ReservationsForm : Form
    {
        private bool isEditing = false;
        private bool hasSelectedReservation = false;
        private string currentAction = "";
        private string input;

        public ReservationsForm()
        {
            InitializeComponent();
        }

        private void ReservationsForm_Load(object sender, EventArgs e)
        {
            DataGridHelper.ApplyDefaultStyle(dgvReservations);
            DataGridHelper.SetReadOnlyExceptButtons(dgvReservations);
            dgvReservations.CellContentClick += DataGridHelper.HandleCellClick;



            var db = DatabaseConnection.Instance;

            try
            {
                string query = @"SELECT reservation_id, contact_name, contact_email, 
                                       contact_phone, status, created_at
                                FROM reservations;";

                using (var conn = db.GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dgvReservations.Rows.Add(
                                reader["reservation_id"].ToString(),
                                reader["contact_name"].ToString(),
                                reader["contact_email"].ToString(),
                                reader["contact_phone"].ToString(),
                                reader["status"].ToString(),
                                reader["created_at"].ToString()
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        private void dgvReservations_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            resPanel.Controls.Clear();

            InputResIDForm inputForm = new InputResIDForm();
            inputForm.TopLevel = false;
            inputForm.FormBorderStyle = FormBorderStyle.None;
            inputForm.Dock = DockStyle.Fill;

            resPanel.Controls.Add(inputForm);
            inputForm.Show();
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            string searchValue = tbSearch.Text.ToLower();
            foreach (DataGridViewRow row in dgvReservations.Rows)
            {
                if (row.IsNewRow) continue;
                bool visible = false;
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null && cell.Value.ToString().ToLower().Contains(searchValue))
                    {
                        visible = true;
                        break;
                    }
                }
                row.Visible = visible;
            }
        }

        private void btnResched_Click(object sender, EventArgs e)
        {
            //currentAction = "cancel";
            //using (var inputForm = new EnterReservationId())
            //{
            //    inputForm.StartPosition = FormStartPosition.CenterParent;
            //    var result = inputForm.ShowDialog(this);

            //    if (result == DialogResult.OK)
            //    {
            //        input = inputForm.guna2TextBox2.Text?.Trim();

            //        if (string.IsNullOrEmpty(input))
            //        {
            //            MessageBox.Show("Please enter a valid Reservation ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //            return;
            //        }
            //        if (!int.TryParse(input, out int id))
            //        {
            //            MessageBox.Show("Reservation ID must be a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //            return;
            //        }
            //        try
            //        {
            //            ShowFormInResPanel(new tabCancelReservation(id));
            //        }
            //        catch (Exception ee)
            //        {
            //            MessageBox.Show(ee.Message);
            //        }

            //    }
            //}
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

        }


        private void ShowFormInResPanel(Form formToShow)
        {

            var panel = this.Controls.Find("resPanel", true).FirstOrDefault() as Panel;
            if (panel == null) return;

            // Always clear and load a brand-new form instance
            panel.Controls.Clear();

            formToShow.TopLevel = false;
            formToShow.FormBorderStyle = FormBorderStyle.None;
            formToShow.Dock = DockStyle.Fill;

            panel.Controls.Add(formToShow);
            formToShow.Show();
        }




        private void guna2DateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            DateTime selectedDate = guna2DateTimePicker1.Value.Date;

            foreach (DataGridViewRow row in dgvReservations.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string createdAtText = row.Cells[5].Value?.ToString();

                if (DateTime.TryParse(createdAtText, out DateTime createdAt))
                {

                    row.Visible = createdAt.Date <= selectedDate;
                }
                else
                {
                    row.Visible = false;
                }
            }
        }

        public void LoadReservationList()
        {
            resPanel.Controls.Clear();

            ReservationsForm refreshed = new ReservationsForm();

            refreshed.TopLevel = false;
            refreshed.FormBorderStyle = FormBorderStyle.None;
            refreshed.Dock = DockStyle.Fill;

            var parent = this.Parent;
            if (parent is Panel panel)
            {
                panel.Controls.Clear();
                panel.Controls.Add(refreshed);
            }

            refreshed.Show();
        }


        private void btnCancelRes_Click(object sender, EventArgs e)
        {
            using (var inputForm = new EnterReservationId())
            {
                inputForm.StartPosition = FormStartPosition.CenterParent;
                var result = inputForm.ShowDialog(this);

                if (result == DialogResult.OK)
                {
                    string input = inputForm.guna2TextBox2.Text?.Trim();

                    if (!ValidateReservationIdInput(input, out int reservationId))
                        return;

                    try
                    {
                        var cancelForm = new tabCancelReservation(reservationId);

                        // Subscribe to form closed event to refresh data
                        cancelForm.FormClosed += (s, args) => LoadReservationList();

                        ShowFormInResPanel(cancelForm);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Failed to open cancellation form: {ex.Message}",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
        }

        private bool ValidateReservationIdInput(string input, out int reservationId)
        {
            reservationId = 0;

            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show(
                    "Please enter a valid Reservation ID.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return false;
            }

            if (!int.TryParse(input, out reservationId) || reservationId <= 0)
            {
                MessageBox.Show(
                    "Reservation ID must be a positive number.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return false;
            }

            return true;
        }

    }
}
