using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserInterfaceLayer.Receipts
{
    internal class Refund : Receipt
    {
        public string RefundReason { get; set; }

        public override void Print(Graphics g, float y)
        {
            int centerX = 140;
            Font headerFont = new Font("Segoe UI Variable Small Semibol", 10, FontStyle.Bold);
            Font titleFont = new Font("Segoe UI Variable Small", 13, FontStyle.Bold);
            Font normalFont = new Font("Segoe UI Variable", 9, FontStyle.Regular);
            Font bigFont = new Font("Segoe UI Variable", 20, FontStyle.Bold);
            StringFormat center = new StringFormat { Alignment = StringAlignment.Center };

            g.DrawString("UNO EXPRESS", headerFont, Brushes.Black, centerX, y, center); y += 25;
            g.DrawString("REFUND RECEIPT", titleFont, Brushes.Black, centerX, y, center); y += 20;
            g.DrawString($"#{ReservationId}", bigFont, Brushes.Black, centerX, y, center); y += 35;
            g.DrawString("Please keep this code for verification.", normalFont, Brushes.DimGray, centerX, y, center); y += 40;
            g.DrawString("----------------------------------------------------------------", normalFont, Brushes.Black, 5, y); y += 20;
            g.DrawString($"Date & Time Issued: {DateIssued:MM/dd/yyyy hh:mm tt}", normalFont, Brushes.Black, 5, y); y += 20;
            g.DrawString($"Route: {Route}", normalFont, Brushes.Black, 5, y); y += 20;
            g.DrawString($"Refund Reason: {RefundReason}", normalFont, Brushes.Black, 5, y); y += 20;
            g.DrawString($"Refund Amount: ₱{Total:N2}", normalFont, Brushes.Black, 5, y); y += 25;
            g.DrawString("----------------------------------------------------------------", normalFont, Brushes.Black, 5, y); y += 40;
            g.DrawString("Refund processed successfully!", normalFont, Brushes.Black, centerX, y, center);
        }
    }
}
