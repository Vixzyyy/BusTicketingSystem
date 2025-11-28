using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms; // Required for MessageBox and PrintPreviewDialog

namespace Application.Services
{
    public class PrinterService
    {

        public static void ShowReservationPreview(long reservationId)
        {
            PrintDocument printDoc = new PrintDocument();
            printDoc.DefaultPageSettings.PaperSize = new PaperSize("Receipt", 300, 300);
            printDoc.DefaultPageSettings.Margins = new Margins(5, 5, 5, 5);

            printDoc.PrintPage += (sender, e) =>
            {
                Font titleFont = new Font("Arial", 12, FontStyle.Bold);
                Font codeFont = new Font("Consolas", 22, FontStyle.Bold);
                Font infoFont = new Font("Arial", 8);
                float y = 10;
                float centerX = printDoc.DefaultPageSettings.PaperSize.Width / 2;

                void DrawCentered(string text, Font font, Brush brush)
                {
                    SizeF size = e.Graphics.MeasureString(text, font);
                    e.Graphics.DrawString(text, font, brush, centerX - size.Width / 2, y);
                    y += size.Height + 4;
                }

                DrawCentered("RESERVATION CODE", titleFont, Brushes.Black);
                DrawCentered($"#{reservationId}", codeFont, Brushes.Black);
                y += 6;
                DrawCentered("Please keep this code for verification.", infoFont, Brushes.Black);
                y += 10;
                DrawCentered($"Printed: {DateTime.Now:MM/dd/yyyy hh:mm tt}", infoFont, Brushes.Gray);
            };

            PrintPreviewDialog preview = new PrintPreviewDialog { Document = printDoc };

            preview.Shown += (s, e) =>
            {
                Form frm = (Form)preview;
                frm.WindowState = FormWindowState.Maximized;

                foreach (Control ctrl in frm.Controls)
                {
                    if (ctrl is PrintPreviewControl previewControl)
                    {
                        previewControl.AutoZoom = false;
                        previewControl.Zoom = 1.0;
                        break;
                    }
                }
            };

            preview.ShowDialog();
        }




    }
}