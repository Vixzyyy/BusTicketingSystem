using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserInterfaceLayer.Receipts
{
    internal class Cashier : Receipt
    {
        public decimal Subtotal { get; set; }
        public decimal Discount { get; set; }

        public override void Print(Graphics g, float y)
        {
            int centerX = 140;
            Font headerFont = new Font("Segoe UI Variable Small Semibol", 10, FontStyle.Bold);
            Font titleFont = new Font("Segoe UI Variable Small", 13, FontStyle.Bold);
            Font normalFont = new Font("Segoe UI Variable", 9, FontStyle.Regular);
            Font bigFont = new Font("Segoe UI Variable", 20, FontStyle.Bold);
            StringFormat center = new StringFormat { Alignment = StringAlignment.Center };

            g.DrawString("UNO EXPRESS", headerFont, Brushes.Black, centerX, y, center); y += 25;
            g.DrawString("RESERVATION CODE", titleFont, Brushes.Black, centerX, y, center); y += 20;
            g.DrawString($"#{ReservationId}", bigFont, Brushes.Black, centerX, y, center); y += 35;
            g.DrawString("----------------------------------------------------------------", normalFont, Brushes.Black, 5, y); y += 20;
            g.DrawString($"Date & Time Issued: {DateIssued:MM/dd/yyyy hh:mm tt}", normalFont, Brushes.Black, 5, y); y += 20;
            g.DrawString($"Route: {Route}", normalFont, Brushes.Black, 5, y); y += 20;
            g.DrawString($"Subtotal: ₱{Subtotal:N2}", normalFont, Brushes.Black, 5, y); y += 20;
            g.DrawString($"Discount: ₱{Discount:N2}", normalFont, Brushes.Black, 5, y); y += 20;
            g.DrawString($"Total: ₱{Total:N2}", normalFont, Brushes.Black, 5, y); y += 25;
            g.DrawString("----------------------------------------------------------------", normalFont, Brushes.Black, 5, y); y += 40;
            g.DrawString("Thank you for choosing UNO EXPRESS!", normalFont, Brushes.Black, centerX, y, center);
        }
        public void PrintPerPassenger(List<(string Seat, string FullName, string Type)> passengers)
        {
            PrintDocument printDoc = new PrintDocument();
            printDoc.DefaultPageSettings.PaperSize = new PaperSize("Ticket", 280, 350);

            int currentIndex = 0;

            printDoc.PrintPage += (sender, e) =>
            {
                Graphics g = e.Graphics;
                float y = 10;
                int centerX = e.PageBounds.Width / 2;

                Font headerFont = new Font("Segoe UI Variable Small Semibol", 10, FontStyle.Bold);
                Font titleFont = new Font("Segoe UI Variable Small", 12, FontStyle.Bold);
                Font normalFont = new Font("Segoe UI Variable", 9, FontStyle.Regular);
                StringFormat center = new StringFormat { Alignment = StringAlignment.Center };

                g.DrawString("UNO EXPRESS", headerFont, Brushes.Black, centerX, y, center); y += 25;
                g.DrawString("PASSENGER TICKET", titleFont, Brushes.Black, centerX, y, center); y += 25;
                g.DrawString($"Reservation #{ReservationId}", normalFont, Brushes.Black, centerX, y, center); y += 30;
                g.DrawString("------------------------------------------------------------", normalFont, Brushes.Black, 5, y); y += 20;

                var passenger = passengers[currentIndex];

                g.DrawString($"Passenger: {passenger.FullName}", normalFont, Brushes.Black, 5, y); y += 20;
                g.DrawString($"Seat: {passenger.Seat}", normalFont, Brushes.Black, 5, y); y += 20;
                g.DrawString($"Type: {passenger.Type}", normalFont, Brushes.Black, 5, y); y += 20;
                g.DrawString($"Route: {Route}", normalFont, Brushes.Black, 5, y); y += 20;
                g.DrawString($"Issued: {DateIssued:MM/dd/yyyy hh:mm tt}", normalFont, Brushes.Black, 5, y); y += 20;
                g.DrawString($"Fare: ₱{Total / passengers.Count:N2}", normalFont, Brushes.Black, 5, y); y += 40;
                g.DrawString("Thank you for choosing UNO EXPRESS!", normalFont, Brushes.Black, centerX, y, center);

                currentIndex++;
                e.HasMorePages = currentIndex < passengers.Count;
            };

            PrintPreviewDialog preview = new PrintPreviewDialog
            {
                Document = printDoc,
                PrintPreviewControl = { Zoom = 1.0 },
                StartPosition = FormStartPosition.CenterScreen
            };
            preview.ShowDialog();
        }
    }
}
