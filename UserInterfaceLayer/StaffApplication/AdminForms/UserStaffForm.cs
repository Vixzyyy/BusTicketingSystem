using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Guna.UI2.WinForms.Suite.Descriptions;

namespace UserInterfaceLayer.StaffApplication.Forms
{
    public partial class UserStaffForm : Form
    {
        private bool isEditMode = false;
        private string originalGender;
        private string originalBirthdate;
        private string originalAddress;
        private string originalEmail;
        private string originalContactNo;
        private Image originalProfileImage;

        public UserStaffForm()
        {
            InitializeComponent();
            btnChangePhoto.Visible = false;
            SetFieldsReadOnly(true);
        }

        private void UserStaffForm_Load(object sender, EventArgs e)
        {
            StoreOriginalValues();
        }

        private void SetFieldsReadOnly(bool readOnly)
        {
            tbGender.ReadOnly = readOnly;
            tbBirthdate.ReadOnly = readOnly;
            tbAddress.ReadOnly = readOnly;
            tbEmail.ReadOnly = readOnly;
            tbContactNo.ReadOnly = readOnly;
        }

        private void StoreOriginalValues()
        {
            originalGender = tbGender.Text;
            originalBirthdate = tbBirthdate.Text;
            originalAddress = tbAddress.Text;
            originalEmail = tbEmail.Text;
            originalContactNo = tbContactNo.Text;
            originalProfileImage = pbProfile.Image;
        }

        private void SaveChanges()
        {
            try
            {
                originalGender = tbGender.Text;
                originalBirthdate = tbBirthdate.Text;
                originalAddress = tbAddress.Text;
                originalEmail = tbEmail.Text;
                originalContactNo = tbContactNo.Text;
                originalProfileImage = pbProfile.Image;

                MessageBox.Show("Profile updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving changes: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CancelChanges()
        {
            tbGender.Text = originalGender;
            tbBirthdate.Text = originalBirthdate;
            tbAddress.Text = originalAddress;
            tbEmail.Text = originalEmail;
            tbContactNo.Text = originalContactNo;
            pbProfile.Image = originalProfileImage;
        }

        private void lblRole_Click(object sender, EventArgs e)
        {

        }

        private void btnChangePhoto_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog openFile = new OpenFileDialog())
                {
                    openFile.Title = "Select a Profile Picture";
                    openFile.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*";
                    openFile.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);

                    if (openFile.ShowDialog() == DialogResult.OK)
                    {
                        Image newImage = Image.FromFile(openFile.FileName);
                        pbProfile.Image = newImage;
                        pbProfile.SizeMode = PictureBoxSizeMode.Zoom;

                        MessageBox.Show("Profile picture updated! Click 'Save' to confirm changes.", "Photo Changed",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading image: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (!isEditMode)
            {
                isEditMode = true;
                btnChangePhoto.Visible = true;
                SetFieldsReadOnly(false);
                btnEditProfile.Text = "Save";
            }
            else
            {
                DialogResult result = MessageBox.Show(
                    "Do you want to save the changes?",
                    "Save Changes",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (ValidateFields())
                    {
                        SaveChanges();
                        isEditMode = false;
                        btnChangePhoto.Visible = false;
                        SetFieldsReadOnly(true);
                        btnEditProfile.Text = "Edit Profile";
                    }
                }
                else if (result == DialogResult.No)
                {
                    CancelChanges();
                    isEditMode = false;
                    btnChangePhoto.Visible = false;
                    SetFieldsReadOnly(true);
                    btnEditProfile.Text = "Edit Profile";
                }
            }
        }

        private bool ValidateFields()
        {
            if (!string.IsNullOrWhiteSpace(tbEmail.Text))
            {
                if (!tbEmail.Text.Contains("@") || !tbEmail.Text.Contains("."))
                {
                    MessageBox.Show("Please enter a valid email address.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tbEmail.Focus();
                    return false;
                }
            }

            if (!string.IsNullOrWhiteSpace(tbContactNo.Text))
            {
                if (tbContactNo.Text.Length < 10)
                {
                    MessageBox.Show("Please enter a valid contact number.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tbContactNo.Focus();
                    return false;
                }
            }

            return true;
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            string searchValue = tbSearch.Text.ToLower();

            foreach (DataGridViewRow row in dgvStaffs.Rows)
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

        private void btnSignout_Click(object sender, EventArgs e)
        {
            if (isEditMode)
            {
                DialogResult result = MessageBox.Show(
                    "You have unsaved changes. Do you want to save before logging out?",
                    "Unsaved Changes",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    if (ValidateFields())
                    {
                        SaveChanges();
                    }
                    else
                    {
                        return;
                    }
                }
                else if (result == DialogResult.Cancel)
                {
                    return;
                }
            }

            if (MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                new StaffLoginForm().Show();
                this.ParentForm?.Close();
            }
        }
    }
}