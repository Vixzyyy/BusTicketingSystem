using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DatabaseRelated.Repositories;
using Domain.Entities;

namespace UserInterfaceLayer.StaffApplication.AdminForms
{
    public partial class EditRoutes : Form
    {
        private Route route;
        private bool _isTravelTimeChanged = false;
        private bool _isStatusChanged = false;
        private int _originalTravelTime;
        private bool _originalStatus;
        public EditRoutes(Route r)
        {
            route = r;
            InitializeComponent();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
          
            if (_isTravelTimeChanged)
            {
                if (!int.TryParse(guna2TextBox1.Text.Trim(), out int travelTime) || travelTime <= 0)
                {
                    MessageBox.Show("Please enter a valid travel time (positive number).",
                        "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    guna2TextBox1.Focus();
                    return;
                }
            }

     
            if (!_isStatusChanged && !_isTravelTimeChanged)
            {
                this.Close();
                return;
            }

            try
            {
                var repo = new RouteRepostory(); 
                var r = new Route
                {
                    RouteId = route.RouteId
                };

                
                if (_isTravelTimeChanged)
                {
                    r.TravelTime = int.Parse(guna2TextBox1.Text.Trim());
                    repo.UpdateTravelTime(r);
                }

                if (_isStatusChanged)
                {
                    r.IsActive = tsStatus.Checked;
                    repo.UpdateIsActiveStatus(r);
                }

                MessageBox.Show("Route updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EditRoutes_Load(object sender, EventArgs e)
        {
            lblRouteID.Text = route.RouteId.ToString();
            lblRouteName.Text = route.Origin + " to " + route.Destination;

            tsStatus.Checked = route.IsActive;
            _originalStatus = route.IsActive;

            guna2TextBox1.Text = route.TravelTime.ToString();
            _originalTravelTime = route.TravelTime;

            UpdateConfirmButtonState();
        }


        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(guna2TextBox1.Text.Trim(), out int newTravelTime))
            {
                _isTravelTimeChanged = newTravelTime != _originalTravelTime;
            }
            else
            {
                _isTravelTimeChanged = false;
            }

            UpdateConfirmButtonState();
        }

        private void UpdateConfirmButtonState()
        {
            btnConfirm.Enabled = _isTravelTimeChanged || _isStatusChanged;
        }

        private void tsStatus_CheckedChanged(object sender, EventArgs e)
        {
            _isStatusChanged = tsStatus.Checked != _originalStatus;
            UpdateConfirmButtonState();
        }
    }
}
