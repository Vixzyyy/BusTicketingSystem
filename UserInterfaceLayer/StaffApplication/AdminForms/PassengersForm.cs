using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserInterfaceLayer.StaffApplication.AdminForms;

namespace UserInterfaceLayer.StaffApplication.Forms
{
    public partial class PassengersForm : Form
    {
        private bool isEditing = false;
        private bool hasSelectedPassenger = false;

        public PassengersForm()
        {
            InitializeComponent();
        }

        private void PassengersForm_Load(object sender, EventArgs e)
        {
            //DisableEditing();
            //LoadPassengers();
        }

        private void LoadPassengers()
        {
            dgvPassengers.Rows.Add("P-001", "Ava Santos", "Female", 25, "09123456789", "ava@mail.com", "Active");
            dgvPassengers.Rows.Add("P-003", "Sophia Dela Torre", "Female", 27, "09771234567", "sophia@mail.com", "Inactive");
        }/*

        private void DisableEditing()
        {
            tbFName.ReadOnly = true;
            tbContactNo.ReadOnly = true;
            tbEmail.ReadOnly = true;
            tbAddress.ReadOnly = true;
            nudAge.Enabled = false;
            rbFemale.Enabled = false;
            rbMale.Enabled = false;
            rbSecret.Enabled = false;

            isEditing = false;
            btnConfirm.Visible = false;
        }

        private void EnableEditing()
        {
            tbFName.ReadOnly = false;
            tbContactNo.ReadOnly = false;
            tbEmail.ReadOnly = false;
            tbAddress.ReadOnly = false;
            nudAge.Enabled = true;
            rbFemale.Enabled = true;
            rbMale.Enabled = true;
            rbSecret.Enabled = true;

            isEditing = true;
            btnConfirm.Visible = true;
        }*/

        private void dgvPassengers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                hasSelectedPassenger = true;
                //tabControl.SelectedTab = tabPassDetails;
            }
        }
        /*
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!hasSelectedPassenger)
            {
                MessageBox.Show(
                    "Please select a passenger first.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            if (!isEditing)
                EnableEditing();
            else
                DisableEditing();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Passenger details have been updated successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
            DisableEditing();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!hasSelectedPassenger)
            {
                MessageBox.Show(
                    "Please select a passenger to delete.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this passenger record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                MessageBox.Show(
                    "Passenger record deleted.",
                    "Deleted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                hasSelectedPassenger = false;
                //tabControl.SelectedTab = tabPassList;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (isEditing)
            {
                MessageBox.Show(
                    "Please confirm your changes before going back.",
                    "Action Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation
                );
                return;
            }

            hasSelectedPassenger = false;
            //tabControl.SelectedTab = tabPassList;
        }*/

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            string searchValue = tbSearch.Text.ToLower();

            foreach (DataGridViewRow row in dgvPassengers.Rows)
            {
                if (row.IsNewRow) continue;

                bool visible = row.Cells.Cast<DataGridViewCell>()
                    .Any(cell => cell.Value != null &&
                                 cell.Value.ToString().ToLower().Contains(searchValue));

                row.Visible = visible;
            }
        }

        private void dgvPassengers_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}
