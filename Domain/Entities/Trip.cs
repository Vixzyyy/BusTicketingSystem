using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic;

namespace Domain.Entities
{
    public class Trip
    {
        public long TripId { get; set; }
        public long RouteId { get; set; }
        public long Busid { get; set; }
        public DateTime DepartureDate { get; set; }
        public TimeSpan ScheduleTime { get; set; }
        public TimeSpan ArrivalTime { get; set; }
        public string? Status { get; set; }
        public decimal Fare { get; set; }

        public Trip() { }
        public Trip(long TripId, long RouteId, long BusId, TimeSpan ScheduleTime, DateTime DepartureDate, string Status)
        {
            this.TripId = TripId;
            this.RouteId = RouteId;
            this.Busid = BusId;
            this.ScheduleTime = ScheduleTime;
            this.DepartureDate = DepartureDate;
            this.Status = Status;
        }

        public void CancelTrip()
        {
            this.Status = "Cancelled";
        }

        public void Reschedule(DateTime newDate, TimeSpan newDeparture, TimeSpan newArrivalTime)
        {
            if (newDate < DateTime.Now.Date)
                throw new Exception("New date must be in the future");

            if (newDeparture < TimeSpan.Zero || newDeparture >= TimeSpan.FromHours(24))
                throw new Exception("Invalid departure time");

            ArrivalTime = newArrivalTime;
            DepartureDate = newDate;
            ScheduleTime = newDeparture;
            Status = "RESCHEDULED";
        }

    }
}
