using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Application.Services;
using DatabaseRelated.Repositories;
using Guna.UI2.WinForms;
using static System.Net.Mime.MediaTypeNames;

namespace UserInterfaceLayer.KioskApplication.Forms
{
    public class SeatLayoutBase : UserControl
    {
        protected Dictionary<Guna2Button, (long TripSeatId, string SeatNo)> seatButtonMap = new Dictionary<Guna2Button, (long, string)>();
        protected List<Guna2Button> selectedSeats = new List<Guna2Button>();
        protected ListView lvSelectedSeats;
        protected Label lblTotalAmount;
        protected Label lblFareSeat;
        protected decimal farePerSeat = 0;

        public SeatLayoutBase()
        {
            this.Load += (s, e) => AttachSeatClickEvents(this);
        }

        private void AttachSeatClickEvents(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is Guna2Button btn)
                {
                    btn.FillColor = Color.White;
                    btn.ForeColor = Color.FromArgb(237, 164, 80);

                    btn.HoverState.FillColor = Color.FromArgb(255, 244, 230);
                    btn.HoverState.ForeColor = btn.ForeColor;

                    btn.Click += Seat_Click;
                }

                if (ctrl.HasChildren)
                    AttachSeatClickEvents(ctrl);
            }
        }

        public void LoadSeats(long tripPartId)
        {


            var repo = new SeatService(new TripSeatRepository());
            var seats = repo.GetSeats(tripPartId);

            ApplyToAllControls(this, ctrl =>
            {
                if (ctrl is Guna2Button btn)
                {
                    var seat = seats.FirstOrDefault(s => s.SeatNo.Trim().Equals(btn.Text.Trim(), StringComparison.OrdinalIgnoreCase));
                    if (seat != null)
                    {
                        seatButtonMap[btn] = (seat.TripSeatId, seat.SeatNo);
                        if (seat.Status == "RESERVED")
                            MarkSeatAsTaken(btn);
                        else
                        {
                            btn.FillColor = Color.White;
                            btn.ForeColor = Color.FromArgb(255, 244, 230);
                        }
                    }
                }
            });
        }

        private void ApplyToAllControls(Control parent, Action<Control> action)
        {
            foreach (Control ctrl in parent.Controls)
            {
                action(ctrl);
                if (ctrl.HasChildren)
                    ApplyToAllControls(ctrl, action);
            }
        }



        private void Seat_Click(object sender, EventArgs e)
        {
            var btn = sender as Guna2Button;
            if (btn == null) return;

            if (!btn.Enabled || btn.FillColor == Color.Red) return;

            if (selectedSeats.Contains(btn))
            {
                selectedSeats.Remove(btn);
                btn.FillColor = Color.White;
                btn.ForeColor = Color.FromArgb(250, 145, 65);
            }
            else
            {
                selectedSeats.Add(btn);
                btn.FillColor = Color.FromArgb(250, 145, 65);
                btn.ForeColor = Color.White;
            }
            UpdateSummary();
        }

        public void MarkSeatAsTaken(Guna2Button btn)
        {

            btn.Enabled = false;
            btn.DisabledState.FillColor = Color.FromArgb(229, 231, 235);
            btn.DisabledState.ForeColor = Color.FromArgb(107, 114, 128);
            btn.DisabledState.BorderColor = Color.FromArgb(250, 145, 65);
        }

        protected void UpdateSummary()
        {
            if (lvSelectedSeats != null)
            {
                var seatNumbers = selectedSeats
                    .Where(btn => seatButtonMap.ContainsKey(btn))
                    .Select(btn => seatButtonMap[btn].SeatNo)
                    .ToList();

                PopulateSeatListView(lvSelectedSeats, seatNumbers, itemsPerRow: 6);
            }

            if (lblFareSeat != null)
            {
                lblFareSeat.Text = "₱" + farePerSeat.ToString("N2");
            }

            if (lblTotalAmount != null)
            {
                lblTotalAmount.Text = "₱" + (selectedSeats.Count * farePerSeat).ToString("N2");
            }
        }

        private void PopulateSeatListView(ListView listView, List<string> seatNumbers, int itemsPerRow)
        {
            listView.Clear();
            listView.View = View.Details;
            listView.HeaderStyle = ColumnHeaderStyle.None;
            listView.GridLines = false;
            listView.FullRowSelect = false;
            listView.BorderStyle = BorderStyle.None;
            listView.Scrollable = true;
            listView.MultiSelect = false;
            listView.BackColor = Color.White;

            if (seatNumbers.Count == 0)
            {
                listView.Columns.Add("", listView.Width);
                var emptyItem = new ListViewItem("None");
                emptyItem.ForeColor = Color.Gray;
                listView.Items.Add(emptyItem);
                return;
            }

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
        }

        public void SetSummaryLabels(ListView lvSeats, Label lblAmount, Label lblFare, decimal fare)
        {
            lvSelectedSeats = lvSeats;
            lblTotalAmount = lblAmount;
            lblFareSeat = lblFare;
            farePerSeat = fare;

            UpdateSummary();
        }

        public List<long> GetSelectedTripSeatIds()
        {
            return selectedSeats
                .Where(btn => seatButtonMap.ContainsKey(btn))
                .Select(btn => seatButtonMap[btn].TripSeatId)
                .ToList();
        }
        public List<string> GetSelectedSeatNos()
        {
            return selectedSeats
                .Where(btn => seatButtonMap.ContainsKey(btn))
                .Select(btn => seatButtonMap[btn].SeatNo)
                .ToList();
        }

    }
}

