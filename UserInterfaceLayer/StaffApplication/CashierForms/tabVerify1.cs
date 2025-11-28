using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DatabaseRelated.Connection;
using Domain.Entities;
using Microsoft.VisualBasic.Devices;
using MySql.Data.MySqlClient;

namespace UserInterfaceLayer.StaffApplication.AdminForms
{
    public partial class tabVerify1 : Form
    {

        private long currentReservationId;
        private decimal farePerSeat;
        private int noOfSeats;
        private string route;
        private string departuretime;
        private string arrivaltime;
        private string bustype;
        private decimal discountedFare;
        List<ReservationPassenger> passengersToPass;
        decimal totalFareToPass;

        private const decimal Discount = 0.20m;

        public tabVerify1(int id)
        {
            InitializeComponent();
            try
            {
                trip(id);
            }
            catch (Exception ee)
            {
                throw new Exception(ee.Message);
            }

        }

        private void tabCashier1_Load(object sender, EventArgs e)
        {

        }

        private void trip(int ixd)
        {
            TripDetails tp = new TripDetails();
            var db = DatabaseConnection.Instance;

            try
            {
                string query = @"
                                SELECT r.reservation_id, r.contact_name, r.contact_phone,
	                                   r.contact_email, ro.origin, ro.destination,
	                                   t.trip_date, t.departure_time, t.arrival_time,
                                       bt.name, r.status, t.fare FROM reservations r 
                                INNER JOIN trips t ON r.trip_id = t.trip_id 
                                INNER JOIN buses b ON t.bus_id = b.bus_id
                                INNER JOIN bus_types bt ON b.bus_type_id = bt.bus_type_id
                                INNER JOIN routes ro ON t.route_id = ro.route_id
                                WHERE r.reservation_id = @id
                                                    ";
                var conn = db.GetConnection();
                conn.Open();
                MySqlCommand command = new MySqlCommand(query, conn);
                command.Parameters.AddWithValue("@id", ixd);
                var reader = command.ExecuteReader();

                bool hasData = false;
                while (reader.Read())
                {
                    hasData = true;
                    string status = reader.GetString("status");

                    if (status == "PAID" || status == "CANCELLED")
                    {
                        throw new Exception("Cannot proceed! the reservation is either paid or cancelled");
                    }
                    Reservation r = new Reservation();
                    r.ReservationId = reader.GetInt32("reservation_id");
                    r.ContactName = reader.GetString("contact_name");
                    r.ContactPhone = reader.GetString("contact_phone");
                    r.ContactEmail = reader.GetString("contact_email");

                    TripDetails tx = new TripDetails();
                    tx.Origin = reader.GetString("origin");
                    tx.Destination = reader.GetString("destination");
                    tx.TripDate = reader.GetDateTime("trip_date");
                    tx.DepartureTime = reader.GetTimeSpan("departure_time");
                    tx.ArrivalTime = reader.GetTimeSpan("arrival_time");
                    tx.BusType = reader.GetString("name");
                    tx.Fare = reader.GetDecimal("fare");

                    r.TripDetail = tx;


                    seat(r);

                }
                if (!hasData)
                {
                    throw new Exception("Invalid reservation ID: No matching record found in the database.");
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private void seat(Reservation r)
        {
            var db = DatabaseConnection.Instance;
            List<ReservationPassenger> rp = new List<ReservationPassenger>();
            try
            {
                string query = @"
                       SELECT  rp.full_name, rp.seat_name, rp.type
                                FROM reservation_passengers rp 
                                WHERE rp.reservation_id = @id
                        ";
                var conn = db.GetConnection();
                conn.Open();
                MySqlCommand command = new MySqlCommand(query, conn);
                command.Parameters.AddWithValue("@id", r.ReservationId);
                var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    ReservationPassenger rs = new ReservationPassenger();
                    rs.FullName = reader.GetString("full_name");
                    rs.SeatName = reader.GetString("seat_name");
                    rs.PassangerTYpe = reader.GetString("type");
                    rp.Add(rs);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                PaymentsForm p = new PaymentsForm();
                p.Show();
                this.Close();
            }
            r.TripDetail.passengers = rp;

            lblTypeClass.Text = r.TripDetail.BusType;
            lblRoute.Text = $"{r.TripDetail.Origin}  ➜  {r.TripDetail.Destination}";
            lblDateTime.Text = r.TripDetail.TripDate.ToString("yyyy-MM-dd") + " " + r.TripDetail.DepartureTime.ToString();
            lblSeats.Text = r.TripDetail.TripDate.ToString("yyyy-MM-dd") + " " + r.TripDetail.ArrivalTime.ToString();
            lblName.Text = r.ContactName;
            lblContactNo.Text = r.ContactPhone;
            lblEmail.Text = r.ContactEmail;

            farePerSeat = r.TripDetail.Fare;
            lblFareSeat.Text = $"₱{farePerSeat:N2}";

            noOfSeats = r.TripDetail.passengers.Count;
            route = $"{r.TripDetail.Origin} to {r.TripDetail.Destination}";
            departuretime = r.TripDetail.TripDate.ToString("yyyy-MM-dd") + " " + r.TripDetail.DepartureTime.ToString();
            arrivaltime = r.TripDetail.TripDate.ToString("yyyy-MM-dd") + " " + r.TripDetail.ArrivalTime.ToString();
            bustype = r.TripDetail.BusType;
            currentReservationId = r.ReservationId;

            passengersToPass = r.TripDetail.passengers;

            DisplayEditablePassengerList(r.TripDetail.passengers);
            UpdateFare();
        }

        public void UpdateFare()
        {
            decimal totalFare = farePerSeat * noOfSeats;
            decimal totalDiscount = 0m;
            int discountedCount = 0;


            var comboBoxes = pnlPassNames.Controls
                .OfType<Guna.UI2.WinForms.Guna2ComboBox>();

            foreach (var cb in comboBoxes)
            {
                string passType = cb.SelectedItem?.ToString() ?? "Regular";
                switch (passType)
                {
                    case "Senior Citizen":
                        totalDiscount += farePerSeat * Discount;
                        discountedCount++;
                        break;
                    case "Student":
                        totalDiscount += farePerSeat * Discount;
                        discountedCount++;
                        break;
                    case "PWD":
                        totalDiscount += farePerSeat * Discount;
                        discountedCount++;
                        break;
                }
            }


            label7.Text = discountedCount > 0
                ? $"({discountedCount}) - ₱{totalDiscount:N2}"
                : "₱0.00";
            lblTotalSeats.Text = noOfSeats.ToString();
            label2.Text = $"₱{(totalFare - totalDiscount):N2}";
            discountedFare = totalDiscount;
        }


        private void DisplayEditablePassengerList(List<ReservationPassenger> passengers)
        {
            pnlPassNames.Controls.Clear();
            pnlPassNames.AutoScroll = true;

            int y = 10;
            foreach (var p in passengers)
            {
                Label lblSeat = new Label
                {
                    Text = $"[{p.SeatName}]",
                    Font = new Font("Segoe UI Variable Display Semib", 10, FontStyle.Bold),
                    ForeColor = Color.FromArgb(26, 26, 26),
                    Location = new Point(10, y + 7),
                    AutoSize = true
                };

                Guna.UI2.WinForms.Guna2TextBox tbName = new Guna.UI2.WinForms.Guna2TextBox
                {
                    Name = $"tb_{p.FullName}",
                    Text = p.FullName,
                    Size = new Size(295, 35),
                    Location = new Point(70, y),
                    Font = new Font("Segoe UI Variable Text", 10.5f, FontStyle.Regular),
                    ForeColor = Color.FromArgb(26, 26, 26),
                    BorderColor = Color.FromArgb(108, 108, 108),
                    FocusedState = { BorderColor = Color.FromArgb(232, 105, 21) },
                    HoverState = { BorderColor = Color.FromArgb(232, 105, 21) },
                    BorderRadius = 15,
                    TextOffset = new Point(10, 0)
                };

                Guna.UI2.WinForms.Guna2ComboBox cbType = new Guna.UI2.WinForms.Guna2ComboBox
                {
                    Name = $"cb_{p.PassangerTYpe}",
                    Size = new Size(120, 35),
                    Location = new Point(380, y),
                    Font = new Font("Segoe UI Variable Text", 10.5f, FontStyle.Regular),
                    ForeColor = Color.FromArgb(26, 26, 26),
                    BorderColor = Color.FromArgb(108, 108, 108),
                    FocusedState = { BorderColor = Color.FromArgb(232, 105, 21) },
                    HoverState = { BorderColor = Color.FromArgb(232, 105, 21) },
                    BorderRadius = 15,
                    DrawMode = DrawMode.OwnerDrawFixed,
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    TextOffset = new Point(10, 0)
                };

                cbType.Items.AddRange(new object[] { "Regular", "Student", "PWD", "Senior Citizen" });

                int typeIndex = cbType.Items.IndexOf(p.PassangerTYpe);
                cbType.SelectedIndex = typeIndex >= 0 ? typeIndex : 0;

                cbType.SelectedIndexChanged += CbType_SelectedIndexChanged;

                pnlPassNames.Controls.Add(lblSeat);
                pnlPassNames.Controls.Add(tbName);
                pnlPassNames.Controls.Add(cbType);

                y += 45;
            }
        }
        private void CbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateFare();
        }
        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            Control host = this.Parent;
            if (host == null) return;

            decimal totalFareToPass = decimal.Parse(label2.Text.Replace("₱", "").Trim());  // Parse from label2
            string contactNameToPass = lblName.Text;
            string contactPhoneToPass = lblContactNo.Text;
            string contactEmailToPass = lblEmail.Text;
            string routeToPass = lblRoute.Text;
            string departureTimeToPass = lblDateTime.Text;
            string busTypeToPass = lblTypeClass.Text;
            string arrivalTimeToPass = lblSeats.Text;  // Assuming this is arrival time
            decimal fareAmountToPass = farePerSeat;
            int noOfSeatsToPass = noOfSeats;
            decimal discountedFareToPass = discountedFare;
            long reservationIdToPass = currentReservationId;


            var verify2Form = new tabVerify2(
                   passengersToPass,
                   totalFareToPass,
                   contactNameToPass,
                   contactPhoneToPass,
                   contactEmailToPass,
                   routeToPass,
                   departureTimeToPass,
                   busTypeToPass,
                   arrivalTimeToPass,
                   fareAmountToPass,
                   noOfSeatsToPass,
                   discountedFareToPass,
                   reservationIdToPass
               )
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };

            host.Controls.Clear();
            host.Controls.Add(verify2Form);
            verify2Form.Show();
        }

        private void guna2ShadowPanel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}