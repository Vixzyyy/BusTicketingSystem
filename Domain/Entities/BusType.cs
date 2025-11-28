using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public  class BusType
    {
        public long BusTypeId { get; set; }
        public string BusName { get; set; }
        public long ClassId { get; set; }
        public long CategoryId { get; set; }
        public long Capacity { get; set; }
    }
}
