using DatabaseRelated.Connection;
using Domain.Entities;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserInterfaceLayer.Receipts;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace UserInterfaceLayer.StaffApplication.AdminForms
{
    public partial class tabVerify2 : Form
    {
        private List<ReservationPassenger> passengers;
        private long reservationid;
        private decimal totalFare;
        private string contactName;
        private string contactPhone;
        private string contactEmail;

        private string route;
        private string departuretime;
        private string busType;
        private string arrivaltime;

        private decimal fareamount;
        private int noOfSeat;
        private decimal dicountedfare;
        public tabVerify2(List<ReservationPassenger> passengers, decimal totalFare,
             string contactName, string contactPhone, string contactEmail, string route,
             string departuretime, string bustype, string arrival, decimal fareamount, int noOfSeat,
             decimal discountedfare, long reservationid)
        {
            InitializeComponent();
            this.passengers = passengers ?? new List<ReservationPassenger>();
            this.totalFare = totalFare;
            this.contactName = contactName;
            this.contactPhone = contactPhone;
            this.contactEmail = contactEmail;
            this.route = route;
            this.departuretime = departuretime;
            this.busType = bustype;
            this.arrivaltime = arrival;
            this.fareamount = fareamount;
            this.noOfSeat = noOfSeat;
            this.dicountedfare = discountedfare;
            this.reservationid = reservationid;

            tbAmount.TextChanged += tbAmount_TextChanged;
            tbAmount.KeyPress += tbAmount_KeyPress;

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void DisplayPassengerList(List<(string Seat, string Name, string Type)> passengers)
        {
            pnlPassNames.Controls.Clear();
            int y = 10;
            foreach (var p in passengers)
            {
                Label lblSeat = new Label
                {
                    Text = $"[{p.Seat}]",
                    Font = new Font("Segoe UI Variable Display Semib", 10, FontStyle.Bold),
                    ForeColor = Color.FromArgb(26, 26, 26),
                    Location = new Point(30, y),
                    AutoSize = true
                };

                Label lblName = new Label
                {
                    Text = p.Name,
                    Font = new Font("Segoe UI Variable Text", 10.5f, FontStyle.Regular),
                    ForeColor = Color.FromArgb(26, 26, 26),
                    Location = new Point(135, y),
                    AutoSize = true
                };

                Label lblType = new Label
                {
                    Text = p.Type,
                    Font = new Font("Segoe UI Variable Text", 10f, FontStyle.Italic),
                    ForeColor = Color.FromArgb(26, 26, 26),
                    Location = new Point(350, y),
                    AutoSize = true
                };

                pnlPassNames.Controls.Add(lblSeat);
                pnlPassNames.Controls.Add(lblName);
                pnlPassNames.Controls.Add(lblType);

                y += 25;
            }
        }

        string calcExpression = "";
        bool justEvaluated = false;

        private void Number_Click(object sender, EventArgs e)
        {
            if (justEvaluated)
            {
                calcExpression = "";
                justEvaluated = false;
            }

            Guna.UI2.WinForms.Guna2Button btn = sender as Guna.UI2.WinForms.Guna2Button;
            if (btn == null) return;

            calcExpression += btn.Text;
            tbAmount.Text = calcExpression;

            UpdateAmountTenderedColor();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            calcExpression = "";
            tbAmount.Text = "";
            tbAmount.ForeColor = Color.Black;
            lblChange.Text = "₱0.00";
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (calcExpression.Length > 0)
                calcExpression = calcExpression.Substring(0, calcExpression.Length - 1);
            tbAmount.Text = calcExpression;
            UpdateAmountTenderedColor();
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            try
            {
                if (calcExpression.Contains("+"))
                {
                    double result = Convert.ToDouble(new DataTable().Compute(calcExpression, null));
                    tbAmount.Text = result.ToString("N2");
                    calcExpression = result.ToString();
                }

                string amountDueText = lblAmountDue.Text.Replace("₱", "").Replace(",", "").Trim();
                decimal amountDue = decimal.Parse(amountDueText);

                if (string.IsNullOrEmpty(tbAmount.Text))
                {
                    MessageBox.Show("Please enter the amount tendered.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal amountTendered = decimal.Parse(tbAmount.Text.Replace(",", ""));

                decimal change = amountTendered - amountDue;

                if (change < 0)
                {
                    tbAmount.ForeColor = Color.Maroon;
                    MessageBox.Show($"Insufficient payment!\n\nAmount Due: ₱{amountDue:N2}\nAmount Tendered: ₱{amountTendered:N2}\nShort by: ₱{Math.Abs(change):N2}",
                                  "Insufficient Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    lblChange.Text = "₱0.00";
                    return;
                }

                lblChange.Text = "₱" + change.ToString("N2");

                tbAmount.Text = amountTendered.ToString("N2");
                tbAmount.ForeColor = Color.Green;

                justEvaluated = true;

                MessageBox.Show($"Payment successful!\n\nAmount Due: ₱{amountDue:N2}\nAmount Tendered: ₱{amountTendered:N2}\nChange: ₱{change:N2}",
                               "Payment Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid amount format. Please enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                calcExpression = "";
                tbAmount.Text = "";
                tbAmount.ForeColor = Color.Black;
                lblChange.Text = "₱0.00";
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                calcExpression = "";
                tbAmount.Text = "";
                tbAmount.ForeColor = Color.Black;
                lblChange.Text = "₱0.00";
            }
        }

        private void btnDecimal_Click(object sender, EventArgs e)
        {
            if (!calcExpression.Contains(".") || calcExpression.Contains("+"))
            {
                if (string.IsNullOrEmpty(calcExpression) || justEvaluated)
                {
                    calcExpression = "0.";
                    justEvaluated = false;
                }
                else
                {
                    calcExpression += ".";
                }
                tbAmount.Text = calcExpression;
                UpdateAmountTenderedColor();
            }
        }

        private void UpdateAmountTenderedColor()
        {
            try
            {
                string amountDueText = lblAmountDue.Text.Replace("₱", "").Replace(",", "").Trim();
                decimal amountDue = decimal.Parse(amountDueText);

                if (string.IsNullOrEmpty(tbAmount.Text))
                {
                    tbAmount.ForeColor = Color.Black;
                    return;
                }

                string textToParse = calcExpression.TrimEnd('+', '-', '*', '/', '.');
                if (string.IsNullOrEmpty(textToParse))
                {
                    tbAmount.ForeColor = Color.Black;
                    return;
                }

                decimal amountTendered = decimal.Parse(textToParse.Replace(",", ""));

                if (amountTendered < amountDue)
                {
                    tbAmount.ForeColor = Color.Maroon;
                }
                else if (amountTendered >= amountDue)
                {
                    tbAmount.ForeColor = Color.Green;
                }
            }
            catch
            {
                tbAmount.ForeColor = Color.Black;
            }
        }

        private void pnlPassNames_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tabCashier2_Load(object sender, EventArgs e)
        {
            var passengerData = passengers.Select(p => (p.SeatName, p.FullName, p.PassangerTYpe)).ToList();
            DisplayPassengerList(passengerData);

            // Populate other UI elements (assuming labels exist; adjust names as needed)
            lblAmountDue.Text = $"₱{totalFare:N2}";  // Or whatever label holds the amount due
            lblRoute.Text = route;  // Assuming a label for route
            lblDateTime.Text = departuretime;  // Assuming a label for departure
            lblTypeClass.Text = busType;  // Assuming a label for bus type
            lblFName.Text = contactName;  // Assuming labels for contact info
            lblContactNo.Text = contactPhone;
            lblEmail.Text = contactEmail;
            lblFareSeat.Text = $"₱{fareamount:N2}";
            lblSeatCount.Text = noOfSeat.ToString();
            lblDiscountedFare.Text = $"₱{dicountedfare:N2}";
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            var db = DatabaseConnection.Instance;
            try
            {
                using (var conn = db.GetConnection())
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())  // Use transaction for safety
                    {
                        // Update passenger types
                        string updatePassengerQuery = @"
                            UPDATE reservation_passengers 
                            SET type = @type 
                            WHERE reservation_id = @reservationId AND seat_name = @seatName";

                        foreach (var passenger in passengers)
                        {
                            using (var cmd = new MySqlCommand(updatePassengerQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@type", passenger.PassangerTYpe);
                                cmd.Parameters.AddWithValue("@reservationId", reservationid);
                                cmd.Parameters.AddWithValue("@seatName", passenger.SeatName);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Update reservation status to "Paid" (assuming a status column in reservations)
                        string updateReservationQuery = @"
                            UPDATE reservations 
                            SET status = 'Paid' 
                            WHERE reservation_id = @reservationId";

                        using (var cmd = new MySqlCommand(updateReservationQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@reservationId", reservationid);
                            cmd.ExecuteNonQuery();
                        }

                        // Insert into payments table
                        string insertPaymentQuery = @"
                            INSERT INTO payments (reservation_id, payment_date, amount) 
                            VALUES (@reservationId, @paymentDate, @amount)";

                        using (var cmd = new MySqlCommand(insertPaymentQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@reservationId", reservationid);
                            cmd.Parameters.AddWithValue("@paymentDate", DateTime.Now.Date);  // Today's date
                            cmd.Parameters.AddWithValue("@amount", totalFare);  // Final amount due
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                }
                MessageBox.Show("Payment successful! Printing receipt...",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                var data = new
                {
                    ReservationId = reservationid,
                    Route = route,
                    FarePerSeat = fareamount,
                    SeatCount = noOfSeat,
                    Subtotal = fareamount * noOfSeat,
                    Discount = dicountedfare,
                    Total = totalFare
                };

                var receipt = ReceiptFactory.CreateReceipt("cashier", data);
                PrinterService.PrintReceipt(receipt);

                var passengerList = passengers.Select(x => (x.SeatName, x.FullName, x.PassangerTYpe)).ToList();
                Cashier cashierReceipt = (Cashier)receipt;
                cashierReceipt.PrintPerPassenger(passengerList);

                if (this.Parent is Panel parentPanel && parentPanel.Parent is PaymentsForm paymentsForm)
                {
                    paymentsForm.LoadPaymentMainView();
                }
                else
                {
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing payment: {ex.Message}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2ShadowPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tbAmount_TextChanged(object sender, EventArgs e)
        {
            calcExpression = tbAmount.Text;
            justEvaluated = false;

            UpdateAmountTenderedColor();
        }
        private void tbAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != '\b' && e.KeyChar != '+')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && tbAmount.Text.Contains('.'))
            {
                e.Handled = true;
            }

            if (e.KeyChar == '+' && tbAmount.Text.Contains('+'))
            {
                e.Handled = true;
            }
        }
    }
}

