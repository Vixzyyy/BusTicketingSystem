using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class TripDetails
    {
        public long TripId { get; set; }
        public string? BusType { get; set; }
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public DateTime TripDate { get; set; }
        public TimeSpan DepartureTime { get; set; }
        public TimeSpan ArrivalTime { get; set; }
        public decimal Fare { get; set; }
        public string? PlateNo { get; set; }
        public string? Status { get; set; }
        public string? Company { get; set; }

        public List<ReservationPassenger> passengers { get; set; }

        public TripDetails()
        {

        }
         
    }
}
