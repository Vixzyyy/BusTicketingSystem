using Application.Services;
using DatabaseRelated.Repositories;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using UserInterfaceLayer.UserControls;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace UserInterfaceLayer.KioskApplication.Forms
{
    public partial class SeatForm : Form
    {
        private long currentTripPartId;
        private SelectTripForm parentTripForm;

        public SeatForm(
            string origin, string destination, string busType, string busClass,
            string departureTime, string arrivalTime, decimal fare,
            SelectTripForm parentTripForm, long currentTripPartId)
        {
            InitializeComponent();
            this.parentTripForm = parentTripForm;
            this.currentTripPartId = currentTripPartId;

            InitializeTripSummary(origin, destination, busType, busClass, departureTime, arrivalTime, fare);
        }

        private void InitializeTripSummary(string origin, string destination, string busType,
            string busClass, string departureTime, string arrivalTime, decimal fare)
        {
            lblOrigin.Text = origin;
            lblDestination.Text = destination;
            lblBusType.Text = busType;
            lblBusClass.Text = busClass;
            lblDeparture.Text = departureTime;
            lblArrival.Text = arrivalTime;
            lblFareSeat.Text = $"₱{fare:N2}";

            lvSelectedSeats.View = View.Details;
            lvSelectedSeats.HeaderStyle = ColumnHeaderStyle.None;
            lvSelectedSeats.GridLines = false;
            lvSelectedSeats.FullRowSelect = false;
            lvSelectedSeats.BorderStyle = BorderStyle.None;
            lvSelectedSeats.Scrollable = false;
        }

        public void LoadSeatLayout(string busType, decimal fare)
        {
            try
            {
                UserControl seatLayout = SeatLayoutFactory.GetSeatLayout(busType);

                seatLayout.Dock = DockStyle.Fill;
                pnlSeatsLayout.Controls.Clear();
                pnlSeatsLayout.Controls.Add(seatLayout);

                if (seatLayout is SeatLayoutBase layoutBase)
                {
                    layoutBase.SetSummaryLabels(lvSelectedSeats, lblTotalAmount, lblFareSeat, fare);
                    layoutBase.LoadSeats(currentTripPartId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Seat Layout Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PnlSelectTrip_Paint(object sender, PaintEventArgs e)
        {
        }

        private void Label5_Click(object sender, EventArgs e)
        {
        }

        private void btnNext_Click_1(object sender, EventArgs e)
        {
            if (pnlSeatsLayout.Controls.Count == 0 || pnlSeatsLayout.Controls[0] is not SeatLayoutBase layoutBase)
                return;

            var selectedTripSeatNos = layoutBase.GetSelectedSeatNos();
            var selectedTripSeatIds = layoutBase.GetSelectedTripSeatIds();

            if (selectedTripSeatNos.Count == 0)
            {
                MessageBox.Show("Please select at least one seat.", "No Seats Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string seats = string.Join(", ", selectedTripSeatNos);
            decimal farePerSeat = decimal.Parse(lblFareSeat.Text.Replace("₱", "").Trim());
            decimal totalAmount = decimal.Parse(lblTotalAmount.Text.Replace("₱", "").Trim());

            PassengerDetailsForm passengerForm = new PassengerDetailsForm(
                seats, lblBusType.Text, lblBusClass.Text,
                lblOrigin.Text, lblDestination.Text,
                $"{lblDeparture.Text} - {lblArrival.Text}",
                farePerSeat, totalAmount,
                parentTripForm, this, selectedTripSeatNos, currentTripPartId, selectedTripSeatIds
            );

            parentTripForm.LoadFormInMainPanel(passengerForm);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (parentTripForm != null)
            {
                parentTripForm.ShowTripSelection();
            }
        }

        private void lblSelectedSeats_Click(object sender, EventArgs e)
        {

        }
    }
}
