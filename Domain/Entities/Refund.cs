using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Refund
    {
        public long refund_id {  get; set; }
        public long reservation_id { get; set; }
        public string remarks { get; set; }
        public decimal amount { get; set; }
    }
}
