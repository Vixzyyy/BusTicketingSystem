using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Domain.Domain_Services;
using Guna.UI2.WinForms;

namespace UserInterfaceLayer.KioskApplication.Forms
{
    public partial class PassengerDetailsForm : Form
    {
        private readonly long tripId;
        private readonly string selectedSeats;
        private readonly string busTypeClass;
        private readonly string route;
        private readonly string dateTime;
        private readonly decimal farePerSeat;
        private readonly decimal totalAmount;

        private readonly SelectTripForm parentTripForm;
        private readonly SeatForm previousSeatForm;
        private readonly List<string> TripseatIds;
        private readonly List<long> seatid;

        public PassengerDetailsForm(
            string seats, string busType, string busClass,
            string origin, string destination, string tripDateTime,
            decimal fare, decimal total,
            SelectTripForm parentTripForm, SeatForm previousSeatForm, List<string> tripseatIds, long tripId, List<long> seatid)
        {
            InitializeComponent();

            this.parentTripForm = parentTripForm;
            this.previousSeatForm = previousSeatForm;
            selectedSeats = seats;
            busTypeClass = $"{busType} - {busClass}";
            route = $"{origin} → {destination}";
            dateTime = tripDateTime;
            farePerSeat = fare;
            totalAmount = total;
            TripseatIds = tripseatIds;
            this.seatid = seatid;

            InitializeBookingSummary();
            InitializeOtherPassengerInputs();
            this.tripId = tripId;
        }

        private void InitializeBookingSummary()
        {
            var seatList = selectedSeats
                .Split(',')
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrEmpty(s))
                .ToList();

            PopulateSeatListView(lvSelectedSeats, seatList, itemsPerRow: 6);

            lblTypeClass.Text = busTypeClass;
            lblRoute.Text = route;
            lblDateTime.Text = dateTime;
            lblFareSeat.Text = $"₱{farePerSeat:N2}";
            lblTotalAmount.Text = $"₱{totalAmount:N2}";
        }

        private void PopulateSeatListView(ListView listView, List<string> seatNumbers, int itemsPerRow)
        {
            listView.Clear();
            listView.View = View.Details;
            listView.HeaderStyle = ColumnHeaderStyle.None;
            listView.GridLines = false;
            listView.FullRowSelect = false;
            listView.BorderStyle = BorderStyle.None;
            listView.Scrollable = false;
            listView.MultiSelect = false;
            listView.BackColor = Color.White;

            if (seatNumbers.Count == 0) return;

            int columnWidth = listView.Width / itemsPerRow;

            for (int i = 0; i < itemsPerRow; i++)
            {
                listView.Columns.Add("", columnWidth);
            }

            for (int i = 0; i < seatNumbers.Count; i += itemsPerRow)
            {
                var rowSeats = seatNumbers.Skip(i).Take(itemsPerRow).ToList();
                var listItem = new ListViewItem(rowSeats.FirstOrDefault() ?? "");

                for (int j = 1; j < rowSeats.Count; j++)
                {
                    listItem.SubItems.Add(rowSeats[j]);
                }

                listView.Items.Add(listItem);
            }
            listView.Font = new Font("Segoe UI Variable Small", 9f, FontStyle.Regular);
            listView.ForeColor = Color.FromArgb(26, 26, 26);
        }

        private void InitializeOtherPassengerInputs()
        {
            Label lblTitle = new Label
            {
                Text = "Other Passenger Information",
                Font = new Font("Segoe UI Black", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 26, 26),
                Location = new Point(37, 24),
                AutoSize = true
            };
            panelInfo.Controls.Add(lblTitle);

            string[] seatNumbers = selectedSeats
                .Split(',')
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrEmpty(s))
                .ToArray();

            int yPosition = 71;
            foreach (string seat in seatNumbers)
            {
                AddPassengerRow(seat, yPosition);
                yPosition += 50;
            }
        }

        private void AddPassengerRow(string seatNumber, int yPosition)
        {
            Label lblSeat = new Label
            {
                Text = $"[{seatNumber}]",
                Font = new Font("Segoe UI Variable Small", 12f, FontStyle.Regular),
                ForeColor = Color.FromArgb(26,26,26),
                Location = new Point(24, yPosition),
                AutoSize = true
            };

            Guna2TextBox tbName = new Guna2TextBox
            {
                Name = $"tb_{seatNumber}",
                Size = new Size(270, 36),
                Location = new Point(95, yPosition - 3),
                Font = new Font("Segoe UI Variable Small", 10.8f, FontStyle.Regular),
                ForeColor = Color.FromArgb(26, 26, 26),
                BorderColor = Color.FromArgb(108, 108, 108),
                FocusedState = { BorderColor = Color.FromArgb(197, 85, 15) },
                HoverState = { BorderColor = Color.FromArgb(197, 85, 15) },
                BorderRadius = 10,
                TextOffset = new Point(10, 0),
                PlaceholderText = "Enter name"
            };

            Guna2ComboBox cbType = new Guna2ComboBox
            {
                Name = $"cb_{seatNumber}",
                Size = new Size(145, 36),
                Location = new Point(380, yPosition - 3),
                Font = new Font("Segoe UI Variable Small", 10.8f, FontStyle.Regular),
                ForeColor = Color.FromArgb(26, 26, 26),
                BorderColor = Color.FromArgb(108,108,108),
                FocusedState = { BorderColor = Color.FromArgb(197, 85, 15) },
                HoverState = { BorderColor = Color.FromArgb(197, 85, 15) },
                BorderRadius = 10,
                DrawMode = DrawMode.OwnerDrawFixed,
                DropDownStyle = ComboBoxStyle.DropDownList,
                TextOffset = new Point(10, 0)
            };

            cbType.Items.AddRange(new object[] { "Regular", "Student", "PWD", "Senior Citizen" });
            cbType.SelectedIndex = 0;

            panelInfo.Controls.Add(lblSeat);
            panelInfo.Controls.Add(tbName);
            panelInfo.Controls.Add(cbType);
        }

        public void SetPassengerInfo(string name, string contact, string email)
        {
            tbFName.Text = name;
            tbContactNo.Text = contact;
            tbEmail.Text = email;
        }

        private bool ValidateMainPassenger(out string error)
        {
            var validator = new PassengerValidationService();

            if (!validator.ValidateName(tbFName.Text, out error)) return false;
            if (!validator.ValidateContact(tbContactNo.Text, out error)) return false;
            if (!validator.ValidateEmail(tbEmail.Text, out error)) return false;

            return true;
        }

        private void BookSeatForm_Paint(object sender, PaintEventArgs e) { }

        private void btnNext_Click_1(object sender, EventArgs e)
        {
            if (!ValidateMainPassenger(out string error))
            {
                MessageBox.Show(error, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int invalidCount = 0;
            StringBuilder errorMessages = new StringBuilder();
            var validator = new PassengerValidationService();

            foreach (Control c in panelInfo.Controls.OfType<Guna2TextBox>())
                {
                    if (c.Name.StartsWith("tb_") && !validator.ValidateName(c.Text, out string msg))
                {
                    invalidCount++;
                    string seat = c.Name.Substring(3);
                    errorMessages.AppendLine($"Seat {seat}: {msg}");
                }
            }

            if (invalidCount > 0)
            {
                MessageBox.Show(
                    $"Found {invalidCount} invalid input(s):\n\n{errorMessages}",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            ConfirmPaymentForm confirmForm = new ConfirmPaymentForm(
                tbFName.Text,
                tbContactNo.Text,
                tbEmail.Text,
                selectedSeats,
                busTypeClass,
                route,
                dateTime,
                farePerSeat,
                selectedSeats.Split(',').Length,
                parentTripForm,
                this,
                TripseatIds, tripId, seatid
            );

            parentTripForm.LoadFormInMainPanel(confirmForm);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (parentTripForm != null && previousSeatForm != null)
            {
                parentTripForm.LoadFormInMainPanel(previousSeatForm);
            }
        }

        private void guna2ShadowPanel1_Paint_1(object sender, PaintEventArgs e)
        {

        }
    }
}
