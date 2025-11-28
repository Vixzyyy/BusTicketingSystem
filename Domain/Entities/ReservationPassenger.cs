using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class ReservationPassenger
    {
        public long PassengerId { get; set; }
        public long ReservationId { get; set; }
        public string SeatName { get; set; }
        public string FullName { get; set; }
        public string PassangerTYpe { get; set; }
    }
}
