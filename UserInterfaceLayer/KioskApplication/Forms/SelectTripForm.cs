using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Application.Services;
using UserInterfaceLayer.UserControls;
using DatabaseRelated.Repositories;
using Domain.Entities;
using System.Transactions;




namespace UserInterfaceLayer.KioskApplication.Forms
{
    public partial class SelectTripForm : Form
    {
        private List<TripDetails> currentTrips;
        private int currentStep = 0;
        private const int STEP_SELECT_TRIP = 0;
        private const int STEP_SELECT_SEATS = 1;
        private const int STEP_PASSENGER_DETAILS = 2;
        private const int STEP_CONFIRM_PAYMENT = 3;

        private SeatForm currentSeatForm;
        private PassengerDetailsForm currentPassengerForm;
        private ConfirmPaymentForm currentConfirmForm;


        private List<CheckBox> companyCheckboxes = new();
        private List<CheckBox> classCheckboxes = new();


        public SelectTripForm()
        {
            this.SuspendLayout();
            InitializeComponent();

            typeof(FlowLayoutPanel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic,
                null, flowLayoutPanelTrips, new object[] { true });

            ClearForm();
            AttachNavigationHandlers();
            this.ResumeLayout(false);
            kioskProgressBar1.StepNavigationRequested += KioskProgressBar1_StepNavigationRequested;
        }
        private void KioskProgressBar1_StepNavigationRequested(object sender, KioskProgressBar.ProgressStep e)
        {
            switch (e)
            {
                case KioskProgressBar.ProgressStep.SelectTrip:
                    BtnSelectTrip_Click(sender, EventArgs.Empty);
                    break;
                case KioskProgressBar.ProgressStep.SelectSeats:
                    BtnSelectSeats_Click(sender, EventArgs.Empty);
                    break;
                case KioskProgressBar.ProgressStep.PassengerDetails:
                    BtnPassengerDetails_Click(sender, EventArgs.Empty);
                    break;
                case KioskProgressBar.ProgressStep.ConfirmPayment:
                    BtnConfirmPayment_Click(sender, EventArgs.Empty);
                    break;
            }
        }

        private void AttachNavigationHandlers()
        {
            kioskProgressBar1.StepNavigationRequested += KioskProgressBar1_StepNavigationRequested;

            //cbMini.CheckedChanged += (s, ev) => ApplyFilters();
            //cbCoach.CheckedChanged += (s, ev) => ApplyFilters();
            //cbTourBus.CheckedChanged += (s, ev) => ApplyFilters();
            cbRegular.CheckedChanged += (s, ev) => ApplyFilters();
            cbDeluxe.CheckedChanged += (s, ev) => ApplyFilters();
            //cbEasyRide.CheckedChanged += (s, ev) => ApplyFilters();

            //btnSelectTrip.Click += BtnSelectTrip_Click;
            //btnSelectSeats.Click += BtnSelectSeats_Click;
            //btnPassengerDetails.Click += BtnPassengerDetails_Click;
            //btnConfirmPayment.Click += BtnConfirmPayment_Click;
        }

        private void BtnSelectTrip_Click(object sender, EventArgs e)
        {
            if (currentStep > STEP_SELECT_TRIP)
            {
                var result = MessageBox.Show(
                    "Are you sure you want to go back? Your current progress will be lost.",
                    "Confirm Navigation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    currentSeatForm = null;
                    currentPassengerForm = null;
                    currentConfirmForm = null;
                    ShowTripSelection();
                }
            }
        }

        private void BtnSelectSeats_Click(object sender, EventArgs e)
        {
            if (currentStep < STEP_SELECT_SEATS)
            {
                MessageBox.Show("Please select a trip first.", "Navigation Blocked",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (currentStep > STEP_SELECT_SEATS)
            {
                var result = MessageBox.Show(
                    "Are you sure you want to go back? Your current progress will be lost.",
                    "Confirm Navigation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.No) return;

                currentPassengerForm = null;
                currentConfirmForm = null;
            }

            if (currentSeatForm != null)
            {
                LoadFormInMainPanel(currentSeatForm);
            }
        }

        private void BtnPassengerDetails_Click(object sender, EventArgs e)
        {
            if (currentStep < STEP_PASSENGER_DETAILS)
            {
                MessageBox.Show("Please complete seat selection first.", "Navigation Blocked",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (currentStep > STEP_PASSENGER_DETAILS)
            {
                var result = MessageBox.Show(
                    "Are you sure you want to go back? Your current progress will be lost.",
                    "Confirm Navigation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.No) return;
                currentConfirmForm = null;
            }

            if (currentPassengerForm != null)
            {
                LoadFormInMainPanel(currentPassengerForm);
            }
        }

        private void BtnConfirmPayment_Click(object sender, EventArgs e)
        {
            if (currentStep < STEP_CONFIRM_PAYMENT)
            {
                MessageBox.Show("Please complete passenger details first.", "Navigation Blocked",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (currentConfirmForm != null)
            {
                LoadFormInMainPanel(currentConfirmForm);
            }
        }

        public void LoadFormInMainPanel(Form childForm)
        {
            mainPanel.SuspendLayout();

            guna2Panel1.Visible = false;

            mainPanel.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            mainPanel.Controls.Add(childForm);
            childForm.Show();

            if (childForm is SeatForm seatForm)
            {
                currentStep = STEP_SELECT_SEATS;
                currentSeatForm = seatForm;
            }
            else if (childForm is PassengerDetailsForm passengerForm)
            {
                currentStep = STEP_PASSENGER_DETAILS;
                currentPassengerForm = passengerForm;
            }
            else if (childForm is ConfirmPaymentForm confirmForm)
            {
                currentStep = STEP_CONFIRM_PAYMENT;
                currentConfirmForm = confirmForm;
            }

            mainPanel.ResumeLayout(true);
            UpdateNavigationProgress();
        }

        public void ShowTripSelection()
        {
            mainPanel.SuspendLayout();
            mainPanel.Controls.Clear();

            guna2Panel1.Visible = true;
            guna2Panel1.Dock = DockStyle.Fill;
            mainPanel.Controls.Add(guna2Panel1);

            currentStep = STEP_SELECT_TRIP;

            if (currentTrips != null && currentTrips.Any())
            {
                LoadTripCards(currentTrips);
            }

            mainPanel.ResumeLayout(true);
            UpdateNavigationProgress();
        }

        //private void UpdateNavigationButtons()
        //{
        //    btnSelectTrip.Enabled = true;
        //    btnSelectSeats.Enabled = currentStep >= STEP_SELECT_SEATS;
        //    btnPassengerDetails.Enabled = currentStep >= STEP_PASSENGER_DETAILS;
        //    btnConfirmPayment.Enabled = currentStep >= STEP_CONFIRM_PAYMENT;

        //    ResetButtonStyle(btnSelectTrip, currentStep == STEP_SELECT_TRIP);
        //    ResetButtonStyle(btnSelectSeats, currentStep == STEP_SELECT_SEATS);
        //    ResetButtonStyle(btnPassengerDetails, currentStep == STEP_PASSENGER_DETAILS);
        //    ResetButtonStyle(btnConfirmPayment, currentStep == STEP_CONFIRM_PAYMENT);
        //}

        //private void ResetButtonStyle(Guna.UI2.WinForms.Guna2Button button, bool isCurrent)
        //{
        //    button.FillColor = Color.Transparent;
        //    button.ForeColor = Color.FromArgb(128, 64, 0);
        //    button.Font = isCurrent
        //        ? new Font("Segoe UI Variable Display Semib", 12F, FontStyle.Bold)
        //        : new Font("Segoe UI Variable Display", 12F, FontStyle.Regular);
        //}


        private void UpdateNavigationProgress()
        {
            if (kioskProgressBar1 == null) return;

            // Map your current step (int) to the user control enum
            KioskProgressBar.ProgressStep step = currentStep switch
            {
                STEP_SELECT_TRIP => KioskProgressBar.ProgressStep.SelectTrip,
                STEP_SELECT_SEATS => KioskProgressBar.ProgressStep.SelectSeats,
                STEP_PASSENGER_DETAILS => KioskProgressBar.ProgressStep.PassengerDetails,
                STEP_CONFIRM_PAYMENT => KioskProgressBar.ProgressStep.ConfirmPayment,
                _ => KioskProgressBar.ProgressStep.SelectTrip
            };

            kioskProgressBar1.SetCurrentStep(step);
        }


        private void PopulateComboBoxes()
        {
            try
            {
                var route = new RouteRepostory();
                List<Route> routes = route.GetDestination();
                cbOrigin.Items.Add("Davao");



                foreach (var dest in routes)
                {
                    cbDestination.Items.Add(dest.Destination);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadTripCards(List<TripDetails> trips)
        {
            flowLayoutPanelTrips.SuspendLayout();
            flowLayoutPanelTrips.Controls.Clear();

            flowLayoutPanelTrips.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelTrips.WrapContents = false;
            flowLayoutPanelTrips.AutoScroll = true;
            flowLayoutPanelTrips.Padding = new Padding(10);

            flowLayoutPanelTrips.HorizontalScroll.Enabled = false;
            flowLayoutPanelTrips.HorizontalScroll.Visible = false;

            dtpDeparture.MinDate = DateTime.Now;

            if (trips == null || !trips.Any())
            {
                flowLayoutPanelTrips.Controls.Add(new Label
                {
                    Text = "No trips available for the selected route and date.",
                    AutoSize = true,
                    ForeColor = Color.FromArgb(26, 26, 26),
                    Dock = DockStyle.Fill
                });
                flowLayoutPanelTrips.ResumeLayout();
                return;
            }

            foreach (var trip in trips)
            {
                if (trip.Status != "CANCELLED")
                {
                    var card = new TripCardControl
                    {
                        Origin = trip.Origin,
                        TripCode = $"Trip #{trip.TripId}",
                        TravelTime = (trip.ArrivalTime - trip.DepartureTime).ToString(@"hh\:mm") + " hrs",
                        Destination = trip.Destination,
                        Departure = trip.TripDate.ToString("yyyy-MM-dd") + " " + trip.DepartureTime.ToString(@"hh\:mm"),
                        Arrival = trip.ArrivalTime.ToString(@"hh\:mm"),
                        BusTypeTrip = trip.BusType ?? "Bus Type",
                        Fare = $"₱{trip.Fare:N2}",
                        Company = trip.Company,
                        Margin = new Padding(10),
                        Width = flowLayoutPanelTrips.ClientSize.Width - 30
                    };
                    card.SelectSeatsClicked += (s, e) =>
                    {
                        try
                        {
                            SeatForm seatForm = new SeatForm(
                                    trip.Origin,
                                    trip.Destination,
                                    trip.BusType,
                                    "Class",
                                    trip.DepartureTime.ToString(@"hh\:mm"),
                                    trip.ArrivalTime.ToString(@"hh\:mm"),
                                    trip.Fare,
                                    this, trip.TripId);
                            seatForm.LoadSeatLayout(trip.BusType, trip.Fare);
                            LoadFormInMainPanel(seatForm);

                        }
                        catch (Exception ee)
                        {
                            MessageBox.Show(ee.Message);
                        }
                    };
                    flowLayoutPanelTrips.Controls.Add(card);
                }
            }

            flowLayoutPanelTrips.ResumeLayout();
        }

        private void ClearForm()
        {
            cbOrigin.SelectedIndex = -1;
            cbOrigin.Text = string.Empty;

            cbDestination.SelectedIndex = -1;
            cbDestination.Text = string.Empty;
        }


        private void SelectTripForm_Load(object sender, EventArgs e)
        {
            PopulateComboBoxes();
            UpdateNavigationProgress();

            LoadDynamicFilters();

            var service = new TripService(new TripRepository());
            try
            {
                currentTrips = service.GetUpcomingTrips();
                LoadTripCards(currentTrips);
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void ApplyFilters()
        {
            if (currentTrips == null || !currentTrips.Any())
            {
                flowLayoutPanelTrips.Controls.Clear();
                return;
            }

            var selectedCompanies = companyCheckboxes
                        .Where(cb => cb.Checked)
                        .Select(cb => cb.Tag.ToString())
                        .ToList();

            var filteredTrips = currentTrips.Where(t =>
            {
                bool companyMatch = !selectedCompanies.Any()
               || selectedCompanies.Any(c =>
                      t.Company.Contains(c, StringComparison.OrdinalIgnoreCase));


                bool classMatch = (!cbRegular.Checked && !cbDeluxe.Checked)
                    || (cbRegular.Checked && t.BusType.Contains("Regular", StringComparison.OrdinalIgnoreCase))
                    || (cbDeluxe.Checked && t.BusType.Contains("Deluxe", StringComparison.OrdinalIgnoreCase));


                return companyMatch && classMatch;
            }).ToList();

            LoadTripCards(filteredTrips);
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            LandingForm landing = new LandingForm();
            landing.Show();
            KioskBaseForm? parent = this.ParentForm as KioskBaseForm;
            if (parent != null) parent.Close();
            else this.Close();
        }

        private void flowLayoutPanelTrips_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            var service = new TripService(new TripRepository());
            List<TripDetails> trips;

            string origin = cbOrigin.Text;
            string destination = cbDestination.Text;
            DateTime date = dtpDeparture.Value.Date;

            try
            {
                trips = service.TripsByDateAndOriginDestination(date, origin, destination);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching trips: " + ex.Message);
                return;
            }



            if (trips == null || trips.Count == 0)
            {
                MessageBox.Show("No trips found for this route and date.");
                return;
            }

            currentTrips = trips;

            LoadTripCards(trips);
            ApplyFilters();
        }

        private void kioskProgressBar1_Load(object sender, EventArgs e)
        {

        }


        private void LoadDynamicFilters()
        {
            flowCompany.Controls.Clear();
            companyCheckboxes.Clear();

            var service = new CompanyService(new CompanyRepository());
            var companies = service.GetAllCompanies();

            foreach (var comp in companies)
            {
                var cb = new CheckBox()
                {
                    Text = comp.Name,
                    AutoSize = true,
                    Tag = comp.Name
                };

                cb.CheckedChanged += (s, e) => ApplyFilters();
                companyCheckboxes.Add(cb);
                flowCompany.Controls.Add(cb);
            }
        }

    }
}