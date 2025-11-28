using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UserInterfaceLayer.StaffApplication.Forms
{
    public partial class BusnDriverForm : Form
    {
        private bool isEditing = false;
        private bool hasSelectedBusDriver = false;

        public BusnDriverForm()
        {
            InitializeComponent();
            LoadBusDrivers();
        }

        private void BusnDriverForm_Load(object sender, EventArgs e)
        {
            DisableEditing();
            btnConfirm.Visible = false;
        }

        private void LoadBusDrivers()
        {
            dgvBusDrivers.Rows.Add("P-001", "Ava Santos", "Female", 25, "09123456789", "ava@mail.com", "Active");
            dgvBusDrivers.Rows.Add("P-002", "Liam Cruz", "Male", 30, "09998887777", "liam@mail.com", "Active");
            dgvBusDrivers.Rows.Add("P-003", "Sophia Dela Torre", "Female", 27, "09771234567", "sophia@mail.com", "Inactive");
        }

        private void tabControl_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPage == tabBusDriverDetails && !hasSelectedBusDriver)
            {
                e.Cancel = true;
                MessageBox.Show(
                    "Please select a record from the list first.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void DisableEditing()
        {
            tbPlateNo.ReadOnly = true;
            cbBusType.Enabled = false;
            tbCapacity.Enabled = false;
            cbBusStatus.Enabled = false;

            tbDriverName.ReadOnly = true;
            tbLicenseNo.ReadOnly = true;
            tbContactNo.ReadOnly = true;
            cbDriverStatus.Enabled = false;

            isEditing = false;
            btnConfirm.Visible = false;
        }

        private void EnableEditing()
        {
            tbPlateNo.ReadOnly = false;
            cbBusType.Enabled = true;
            tbCapacity.Enabled = true;
            cbBusStatus.Enabled = true;

            tbDriverName.ReadOnly = false;
            tbLicenseNo.ReadOnly = false;
            tbContactNo.ReadOnly = false;
            cbDriverStatus.Enabled = true;

            isEditing = true;
            btnConfirm.Visible = true;
        }

        private void dgvBusDrivers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                hasSelectedBusDriver = true;
                tabControl.SelectedTab = tabBusDriverDetails;
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!hasSelectedBusDriver)
            {
                MessageBox.Show(
                    "Please select a record first.",
                    "Notice",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            EnableEditing();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Bus & Driver details saved successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            DisableEditing();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!hasSelectedBusDriver)
            {
                MessageBox.Show(
                    "Please select a record to delete first.",
                    "Notice",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                MessageBox.Show(
                    "Record deleted successfully!",
                    "Deleted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                hasSelectedBusDriver = false;
                tabControl.SelectedTab = tabBusDriverList;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (isEditing)
            {
                MessageBox.Show(
                    "Please confirm or cancel editing before going back.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation
                );
                return;
            }

            tabControl.SelectedTab = tabBusDriverList;
        }

        private void BookSeatForm_Paint(object sender, PaintEventArgs e) { }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string searchValue = tbSearch.Text.ToLower();

            foreach (DataGridViewRow row in dgvBusDrivers.Rows)
            {
                if (row.IsNewRow) continue;

                bool visible = row.Cells.Cast<DataGridViewCell>()
                    .Any(cell => cell.Value != null &&
                                 cell.Value.ToString().ToLower().Contains(searchValue));

                row.Visible = visible;
            }
        }
    }
}
