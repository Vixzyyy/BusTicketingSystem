using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;


namespace Domain.Interfaces
{
    public interface ITripRepository
    {
        List<TripDetails> GetTripPartsByDateAndOriginDestination(DateTime date, String Origin, String Destination);
        List<TripDetails> GetUpcomingTrips();
        void UpdateTripSchedule(Trip t);
        public Trip GetTripById(long t);
        void CancelTrip(Trip t);
        int GetTravelTimeByRouteId(long routeId);
    }

}
