using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using DatabaseRelated.Connection;
using DatabaseRelated.Repositories;
using Domain.Entities;
using Domain.Interfaces;



namespace Application.Services
{
    public class TripService 
    {
        private readonly ITripRepository _tripPartRepository;

        public TripService(ITripRepository tripRepository)
        {
            _tripPartRepository = tripRepository;
        }

        public List<TripDetails> TripsByDateAndOriginDestination(DateTime date, string origin, string destination)
        {
            if (date <= DateTime.Now)
            {
                throw new Exception("Date is already passed");
            }

            var trips = _tripPartRepository.GetTripPartsByDateAndOriginDestination(date, origin, destination);

            return trips;
        }

        public void RescheduleTrip(long id, DateTime newDate, TimeSpan newDepartureTime)
        {
            var trip = _tripPartRepository.GetTripById(id);
            if (trip == null)
                throw new Exception("Trip not found");

            int travelMinutes = _tripPartRepository.GetTravelTimeByRouteId(trip.RouteId);
            if (travelMinutes <= 0)
                throw new Exception("Route travel time not found");



            var newArrivalTime = newDepartureTime.Add(TimeSpan.FromMinutes(travelMinutes));

            trip.Reschedule(newDate, newDepartureTime, newArrivalTime);

            _tripPartRepository.UpdateTripSchedule(trip);
        }




        public List<TripDetails> GetUpcomingTrips()
        {
            
            try
            {
                return _tripPartRepository.GetUpcomingTrips();
            }
            catch (Exception ex)
            {
                throw new Exception("Eror in Upcoming trips" + ex.Message);
            }
        }



        public void CancelTrip(long id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid trip ID", nameof(id));

            try
            {
                Trip trip = _tripPartRepository.GetTripById(id);
                if (trip == null)
                {
                    throw new Exception("Trip not found");
                }

                trip.CancelTrip();
                _tripPartRepository.CancelTrip(trip);

            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("Error cancelling trip: " + ex.Message, ex);
            }
        }
    }
}

