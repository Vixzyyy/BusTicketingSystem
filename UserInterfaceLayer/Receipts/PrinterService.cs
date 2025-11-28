using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserInterfaceLayer.Receipts
{
    internal static class PrinterService
    {
        public static void PrintReceipt(Receipt receipt)
        {
            PrintDocument doc = new PrintDocument();
            doc.DefaultPageSettings.PaperSize = new PaperSize("Receipt", 280, 400);
            doc.PrintPage += (s, e) => receipt.Print(e.Graphics, 10);

            PrintPreviewDialog preview = new PrintPreviewDialog
            {
                Document = doc
            };

            preview.PrintPreviewControl.Zoom = 1.0;
            preview.StartPosition = FormStartPosition.CenterScreen;
            preview.ShowDialog();
        }
    }
}
