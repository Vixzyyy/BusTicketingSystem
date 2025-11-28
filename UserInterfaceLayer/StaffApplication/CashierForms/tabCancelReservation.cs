using Application.Services;
using DatabaseRelated.Connection;
using DatabaseRelated.Repositories;
using Domain.Entities;
using Google.Protobuf.Reflection;
using Microsoft.VisualBasic.Devices;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserInterfaceLayer.Receipts;
using UserInterfaceLayer.StaffApplication.Forms;
using ReceiptPrinterService = UserInterfaceLayer.Receipts.PrinterService;

namespace UserInterfaceLayer.KioskApplication.Forms
{
    public partial class tabCancelReservation : Form
    {
        private decimal _paymentAmount;
        private readonly Dictionary<int, string> _refundReasons = new Dictionary<int, string>()
        {
            { 1, "More than 48 hours before departure" },
            { 2, "12 to 48 hours before departure" },
            { 3, "6 to 12 hours before departure" },
            { 4, "Cancelled by the company" },
            { 5, "Missed the bus" }
        };

        private int _reservationId;

        public tabCancelReservation(int id)
        {


            InitializeComponent();
            _reservationId = id;
            if (_reservationId <= 0)
            {
                MessageBox.Show("Invalid reservation ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                Close();
                return;
            }
            LoadReservationDetails(_reservationId);

        }

        private void LoadReservationDetails(int reservationId)
        {
            var db = DatabaseConnection.Instance;
            using (var conn = db.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT 
                        r.reservation_id, r.contact_name, r.contact_phone,
                        r.contact_email, ro.origin, ro.destination,
                        t.trip_date, t.departure_time, t.arrival_time,
                        bt.name, t.fare, COALESCE(p.amount, 0) AS amount,
                        r.status
                    FROM reservations r 
                    LEFT JOIN payments p ON p.reservation_id = r.reservation_id
                    INNER JOIN trips t ON r.trip_id = t.trip_id 
                    INNER JOIN buses b ON t.bus_id = b.bus_id
                    INNER JOIN bus_types bt ON b.bus_type_id = bt.bus_type_id
                    INNER JOIN routes ro ON t.route_id = ro.route_id
                    WHERE r.reservation_id = @id
                ";
                using (MySqlCommand command = new MySqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@id", reservationId);
                    using (var reader = command.ExecuteReader())
                    {
                        bool hasData = false;
                        while (reader.Read())
                        {
                            hasData = true;

                            lblReservationID.Text = "#" + reader.GetInt32("reservation_id").ToString();
                            lblFName.Text = reader.IsDBNull(reader.GetOrdinal("contact_name")) ? "N/A" : reader.GetString("contact_name");
                            lblContNo.Text = reader.IsDBNull(reader.GetOrdinal("contact_phone")) ? "N/A" : reader.GetString("contact_phone");
                            lblTrip.Text = $"{reader.GetString("origin")} to {reader.GetString("destination")}";
                            lblDate.Text = reader.GetDateTime("trip_date").ToString("yyyy-MM-dd");
                            lblTypeClass.Text = reader.GetString("name");
                            _paymentAmount = reader.GetDecimal("amount");
                        }
                        if (!hasData)
                        {
                            MessageBox.Show("Invalid reservation ID: No matching record found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            Close();
                            return;
                        }
                    }
                }

                string passengerQuery = @"
                    SELECT 
                        rp.reservation_id,
                        rp.seat_name AS seat,
                        rp.full_name AS name,
                        rp.type AS passType
                    FROM reservation_passengers rp
                    WHERE rp.reservation_id = @id;
                ";

                using (MySqlCommand command = new MySqlCommand(passengerQuery, conn))
                {
                    command.Parameters.AddWithValue("@id", reservationId);
                    using (var reader = command.ExecuteReader())
                    {
                        dgvReservations.Rows.Clear();
                        while (reader.Read())
                        {
                            dgvReservations.Rows.Add(
                                reader["reservation_id"].ToString(),
                                reader["seat"].ToString(),
                                reader["name"].ToString(),
                                reader["passType"].ToString()
                            );
                        }
                    }
                }
            }

            cbRefundReason.DataSource = new BindingSource(_refundReasons, null);
            cbRefundReason.DisplayMember = "Value";
            cbRefundReason.ValueMember = "Key";
            cbRefundReason.SelectedIndex = 0;

            CalculateRefund();
        }

        private void CalculateRefund()
        {
            if (cbRefundReason.SelectedItem == null)
                return;

            int reasonId;


            if (cbRefundReason.SelectedItem is KeyValuePair<int, string> kv)
            {
                reasonId = kv.Key;
            }
            else
            {

                reasonId = Convert.ToInt32(cbRefundReason.SelectedValue);
            }

            decimal refundAmount;
            string policy = _refundReasons[reasonId];

            switch (reasonId)
            {
                case 1:
                case 4:
                    refundAmount = _paymentAmount;
                    break;

                case 2:
                case 5:
                    refundAmount = _paymentAmount * 0.50m;
                    break;

                case 3:
                    refundAmount = _paymentAmount * 0.20m;
                    break;

                default:
                    refundAmount = 0;
                    policy = "Invalid reason";
                    break;
            }

            lblRefAmount.Text = refundAmount.ToString("N2");
            lblRefPolicy.Text = policy;
        }


        private void cbRefundReason_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateRefund();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to cancel this reservation?",
                "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    decimal refundAmount = decimal.Parse(lblRefAmount.Text);
                    string refundReason = lblRefPolicy.Text;

                    var reservationRepo = new ReservationRepository(
                        new TripSeatRepository(),
                        new PaymentRepository(),
                        new RefundRepository());
                    var reservationService = new ReservationService(reservationRepo);
                    reservationService.CancelReservation(_reservationId, refundReason, refundAmount);

                    MessageBox.Show("Reservation cancelled successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    string route = lblTrip.Text;

                    var data = new
                    {
                        ReservationId = _reservationId,
                        Route = route,
                        RefundReason = refundReason,
                        Total = refundAmount
                    };
                    
                    var receipt = ReceiptFactory.CreateReceipt("refund", data);
                    ReceiptPrinterService.PrintReceipt(receipt);

                    Close();
                }
                catch (FormatException)
                {
                    MessageBox.Show("Refund amount is invalid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error cancelling reservation: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void guna2ShadowPanel1_Paint(object sender, PaintEventArgs e) { }
        private void pnlCheckRes_Paint(object sender, PaintEventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
        private void tabCancelReservation_Load(object sender, EventArgs e) { }

        private void dgvReservations_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
