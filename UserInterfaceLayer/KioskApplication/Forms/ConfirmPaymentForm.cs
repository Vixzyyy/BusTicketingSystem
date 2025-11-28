using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Application.Services;
using DatabaseRelated.Repositories;
using Domain.Entities;
using UserInterfaceLayer.Receipts;
using ReceiptPrinterService = UserInterfaceLayer.Receipts.PrinterService;

namespace UserInterfaceLayer.KioskApplication.Forms
{
    public partial class ConfirmPaymentForm : Form
    {
        private readonly string passengerName;
        private readonly string passengerContact;
        private readonly string passengerEmail;
        private readonly long tripId;

        private readonly List<string> seatid;
        private readonly List<long> tripseatid;
        private readonly string seats;
        private readonly string busTypeClass;
        private readonly string route;
        private readonly string tripDateTime;
        private readonly decimal farePerSeat;
        private readonly int noOfSeats;

        private List<ReservationPassenger> p = new List<ReservationPassenger>();
        private readonly SelectTripForm parentTripForm;
        private readonly PassengerDetailsForm previousPassengerForm;

        public ConfirmPaymentForm(
            string mainName, string contact,
            string email,
            string seats, string busTypeClass, string route, string dateTime,
            decimal farePerSeat, int noOfSeats,
            SelectTripForm parentTripForm, PassengerDetailsForm previousPassengerForm,
            List<string> tripSeatIds, long tripId, List<long> tripseatid)
        {
            InitializeComponent();

            this.parentTripForm = parentTripForm;
            this.previousPassengerForm = previousPassengerForm;

            passengerName = mainName;
            passengerContact = contact;
            passengerEmail = email;
            seatid = tripSeatIds ?? new List<string>();
            this.seats = seats;
            this.busTypeClass = busTypeClass;
            this.route = route;
            tripDateTime = dateTime;
            this.farePerSeat = farePerSeat;
            this.noOfSeats = noOfSeats;
            this.tripId = tripId;
            this.tripseatid = tripseatid;

            lblFName.Text = mainName;
            lblContactNo.Text = contact;
            lblEmail.Text = email;

            var seatList = seats
                .Split(',')
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrEmpty(s))
                .ToList();

            PopulateSeatListView(lvSelectedSeats, seatList, itemsPerRow: 6);

            lblTypeClass.Text = busTypeClass;
            lblRoute.Text = route;
            lblDateTime.Text = dateTime;

            lblFareSeat.Text = $"₱{farePerSeat:N2}";
            lblSeatCount.Text = noOfSeats.ToString();

            var otherPassengers = previousPassengerForm?.Controls
                .Find("panelInfo", true)
                .FirstOrDefault() as Panel;

            pnlDisplayInfo.Controls.Clear();

            if (otherPassengers != null)
            {
                int y = 0;
                var passengerTextBoxes = otherPassengers.Controls
                    .OfType<Guna.UI2.WinForms.Guna2TextBox>()
                    .Where(tb => tb.Name.StartsWith("tb_", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                foreach (var txtName in passengerTextBoxes)
                {
                    var text = txtName.Text?.Trim();
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        string seatNumber = txtName.Name.Replace("tb_", "");
                        var cbType = otherPassengers.Controls
                            .OfType<Guna.UI2.WinForms.Guna2ComboBox>()
                            .FirstOrDefault(cb => cb.Name.Equals($"cb_{seatNumber}", StringComparison.OrdinalIgnoreCase));

                        string passengerFullName = text;
                        string passType = cbType?.SelectedItem?.ToString() ?? "Regular";

                        var lblPassLine = new Label
                        {
                            Text = $"{seatNumber}       {passengerFullName}",
                            Font = new Font("Segoe UI Variable Small", 9f, FontStyle.Regular),
                            ForeColor = Color.FromArgb(26, 26, 26),
                            Location = new Point(5, y),
                            AutoSize = false,
                            Width = 220,
                            TextAlign = ContentAlignment.MiddleLeft
                        };

                        var lblPassType = new Label
                        {
                            Text = passType,
                            Font = new Font("Segoe UI Variable Small", 9f, FontStyle.Regular),
                            ForeColor = Color.FromArgb(26, 26, 26),
                            Location = new Point(275, y),
                            AutoSize = false,
                            Width = 100,
                            TextAlign = ContentAlignment.MiddleLeft
                        };

                        ReservationPassenger rp = new ReservationPassenger();
                        rp.FullName = passengerFullName;
                        rp.SeatName = seatNumber;
                        rp.PassangerTYpe = passType;
                        p.Add(rp);

                        pnlDisplayInfo.Controls.Add(lblPassLine);
                        pnlDisplayInfo.Controls.Add(lblPassType);
                        y += 25;
                    }
                }

                if (pnlDisplayInfo.Controls.Count == 0)
                {
                    var lblNoPassengers = new Label
                    {
                        Text = "No additional passenger information",
                        Font = new Font("Segoe UI Variable Small", 12f, FontStyle.Italic),
                        ForeColor = Color.Gray,
                        Location = new Point(5, 30),
                        AutoSize = true
                    };
                    pnlDisplayInfo.Controls.Add(lblNoPassengers);
                }

                int totalHeight = pnlDisplayInfo.Controls.Cast<Control>().Max(c => c.Bottom);
                if (totalHeight > pnlDisplayInfo.Height)
                {
                    pnlDisplayInfo.AutoScroll = true;
                    pnlDisplayInfo.HorizontalScroll.Enabled = false;
                    pnlDisplayInfo.HorizontalScroll.Visible = false;
                }

                pnlDisplayInfo.BringToFront();
                pnlDisplayInfo.Visible = true;
            }
            else
            {
                var lblNoPassengers = new Label
                {
                    Text = "No passenger data found.",
                    Font = new Font("Segoe UI Variable Small", 12f, FontStyle.Italic),
                    ForeColor = Color.Gray,
                    Location = new Point(5, 30),
                    AutoSize = true
                };
                pnlDisplayInfo.Controls.Add(lblNoPassengers);
            }

            UpdateFare();
            this.tripId = tripId;
            this.tripseatid = tripseatid;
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

        private void UpdateFare()
        {
            decimal totalFare = 0m;
            decimal totalDiscount = 0m;
            int discountedCount = 0;

            var otherPassengers = previousPassengerForm?.Controls
                .Find("panelInfo", true)
                .FirstOrDefault() as Panel;

            if (otherPassengers != null)
            {
                foreach (Control c in otherPassengers.Controls)
                {
                    if (c is Guna.UI2.WinForms.Guna2ComboBox cb)
                    {
                        string passType = cb.SelectedItem?.ToString() ?? "Regular";
                        decimal fare = farePerSeat;

                        if (passType == "Senior Citizen" || passType == "Student" || passType == "PWD")
                        {
                            decimal discountAmount = fare * 0.20m;
                            fare -= discountAmount;
                            totalDiscount += discountAmount;
                            discountedCount++;
                        }

                        totalFare += fare;
                    }
                }
            }

            lblDiscountedFare.Text = discountedCount > 0
                ? $"({discountedCount}) - ₱{totalDiscount:N2}"
                : "₱0.00";

            lblSeatCount.Text = noOfSeats.ToString();
            lblTotalAmount.Text = $"₱{totalFare:N2}";
        }

        private void BookSeatForm_Paint(object sender, PaintEventArgs e) { }
        private void lblSeats_Click(object sender, EventArgs e) { }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                $"Confirm payment of {lblTotalAmount.Text}?\n\nSeats: {seats}\nRoute: {route}",
                "Confirm Payment",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No) return;
            var seat = new SeatService(new TripSeatRepository());
            var reservationRepo = new ReservationRepository(
                                                new TripSeatRepository(),
                                                new PaymentRepository(),
                                                new RefundRepository());
            var service = new ReservationService(reservationRepo);

            //var service = new ReservationService(new ReservationRepository());
            var passengers = new List<(string seatNo, string fullName)>();

            var passengerTextBoxes = previousPassengerForm?.Controls
                .Find("panelInfo", true)
                .FirstOrDefault()?
                .Controls
                .OfType<Guna.UI2.WinForms.Guna2TextBox>()
                .Where(tb => tb.Name.StartsWith("tb_", StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (passengerTextBoxes != null)
            {
                for (int i = 0; i < passengerTextBoxes.Count; i++)
                {
                    var tb = passengerTextBoxes[i];
                    var name = tb.Text?.Trim();
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        string tripSeatId = (i < seatid.Count) ? seatid[i] : "";
                        passengers.Add((tripSeatId, name));
                    }
                }
            }
            TripDetails t = new TripDetails();
            Reservation r = new Reservation();
            r.TripDetail = t;
            r.TripDetail.TripId = tripId;
            r.ContactName = passengerName;
            r.ContactEmail = passengerEmail;
            r.ContactPhone = passengerContact;

            r.TripDetail.passengers = p;

            long reservationCode = service.SavePassanger(r);

            //long reservationCode = service.CreateReservationWithPassengers(tripId,
            //    passengerName, passengerEmail, passengerContact, passengers);

            seat.ReserveSeats(tripseatid);
            //PrinterService.ShowReservationPreview(reservationCode);

            decimal totalFare = decimal.Parse(lblTotalAmount.Text.Replace("₱", "").Trim());
            var data = new
            {
                ReservationId = reservationCode,
                Route = route,
                Total = totalFare
            };
            var receipt = ReceiptFactory.CreateReceipt("confirm", data);
            ReceiptPrinterService.PrintReceipt(receipt);
            //var passengerList = p.Select(x => (x.SeatName, x.FullName, x.PassangerTYpe)).ToList();
            //ConfirmReservation confirmReceipt = (ConfirmReservation)receipt;
            //confirmReceipt.PrintPerPassenger(passengerList);

            if (KioskBaseForm.x != null)
            {
                KioskBaseForm.x.Close();
            }
            var landing = new LandingForm();
            landing.Show();
        }

        private void guna2Button1_Click(object sender, EventArgs e) {
            if (parentTripForm != null && previousPassengerForm != null)
            {
                parentTripForm.LoadFormInMainPanel(previousPassengerForm);
                this.Close();
            }
        }
        private void guna2Panel1_Paint(object sender, PaintEventArgs e) { }

        private void guna2ShadowPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
