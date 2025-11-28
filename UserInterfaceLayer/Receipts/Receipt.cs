using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserInterfaceLayer.Receipts
{
    internal abstract class Receipt
    {
        public long ReservationId { get; set; }
        public string Route { get; set; }
        public DateTime DateIssued { get; set; } = DateTime.Now;
        public decimal Total { get; set; }
        public abstract void Print(Graphics g, float startY);
    }
}
