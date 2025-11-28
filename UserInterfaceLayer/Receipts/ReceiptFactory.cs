using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserInterfaceLayer.Receipts
{
    internal class ReceiptFactory
    {
        public static Receipt CreateReceipt(string type, dynamic data)
        {
            switch (type.ToLower())
            {
                case "confirm":
                    return new ConfirmReservation
                    {
                        ReservationId = data.ReservationId,
                        Route = data.Route,
                        Total = data.Total
                    };

                case "cashier":
                    return new Cashier
                    {
                        ReservationId = data.ReservationId,
                        Route = data.Route,
                        Subtotal = data.Subtotal,
                        Discount = data.Discount,
                        Total = data.Total
                    };

                case "refund":
                    return new Refund
                    {
                        ReservationId = data.ReservationId,
                        Route = data.Route,
                        RefundReason = data.RefundReason,
                        Total = data.Total
                    };

                default:
                    throw new ArgumentException($"Unknown receipt type: {type}");
            }
        }
    }
}
