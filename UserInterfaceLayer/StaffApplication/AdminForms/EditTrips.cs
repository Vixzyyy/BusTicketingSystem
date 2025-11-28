using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Application.Services;
using DatabaseRelated.Repositories;
using Domain.Entities;

namespace UserInterfaceLayer.StaffApplication.AdminForms
{
    public partial class EditTrips : Form
    {
        private TripDetails _tripDetails;
        private bool _isDateChanged = false;
        private bool _isTimeChanged = false;
        private TimeSpan _originalDepartureTime;
        private DateTime _originalTripDate;
        public EditTrips(TripDetails entity)
        {
            InitializeComponent();

            _tripDetails = entity ?? throw new ArgumentNullException(nameof(entity));
        }

        private void EditTrips_Load(object sender, EventArgs e)
        {
            lblTripID.Text = _tripDetails.TripId.ToString();
            lblRouteName.Text = _tripDetails.Origin + " to " + _tripDetails.Destination;
            label11.Text = _tripDetails.BusType;
            label8.Text = _tripDetails.PlateNo;
            _originalDepartureTime = _tripDetails.DepartureTime;
            _originalTripDate = _tripDetails.TripDate;
            dateTimePicker1.Value = _tripDetails.TripDate; // Renamed
            guna2TextBox1.Text = _tripDetails.DepartureTime.ToString(@"hh\:mm"); // Renamed
            CancelTrip.Checked = false; // Renamed
            UpdateConfirmButtonState();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {

            bool isChecked = CancelTrip.Checked;

            if (isChecked)
            {
                if (MessageBox.Show("Are you sure you want to cancel this trip?", "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        var tripService = new TripService(new TripRepository());
                        tripService.CancelTrip(_tripDetails.TripId);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error cancelling trip: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                return;
            }
            if (!_isDateChanged && !_isTimeChanged)
            {
                MessageBox.Show("No changes detected.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!TimeSpan.TryParse(guna2TextBox1.Text, out TimeSpan newDepartureTime))
            {
                MessageBox.Show("Invalid time format. Please enter time as HH:MM.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                guna2TextBox1.Focus();
                return;
            }

            DateTime newDate = dateTimePicker1.Value.Date;

            try
            {
                var tripService = new TripService(new TripRepository());
                tripService.RescheduleTrip(_tripDetails.TripId, newDate, newDepartureTime);
                MessageBox.Show("Trip rescheduled successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating trip: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {
            if (TimeSpan.TryParse(guna2TextBox1.Text, out TimeSpan parsedTime))
            {
                _tripDetails.DepartureTime = parsedTime;
                _isTimeChanged = (parsedTime != _originalDepartureTime);
               
            }
            else
            {
                _isTimeChanged = false;
            }
            UpdateConfirmButtonState();
        }

        private void UpdateConfirmButtonState()
        {
            btnConfirm.Enabled = CancelTrip.Checked || _isDateChanged || _isTimeChanged;
        }

    
        private void guna2ComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CancelTrip_CheckedChanged(object sender, EventArgs e)
        {
            UpdateConfirmButtonState();

            guna2TextBox1.Enabled = !CancelTrip.Checked;
            dateTimePicker1.Enabled = !CancelTrip.Checked;
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            _tripDetails.TripDate = dateTimePicker1.Value.Date;
            _isDateChanged = (dateTimePicker1.Value.Date != _originalTripDate);
            UpdateConfirmButtonState();
        }
    }
}
