using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Bus
    {
        public long BusId { get; set; }
        public long BusTypeId { get; set; }
        public string PlateNumber { get; set; }
        public string BusStatus { get; set; }

    }
}
