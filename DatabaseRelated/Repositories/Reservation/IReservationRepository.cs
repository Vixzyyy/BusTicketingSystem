using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IReservationRepository
    {
        
        Reservation CreateReservation(Reservation reservation);

        void CreateReservationPassenger(long reservationId, long tripSeatId, string fullName);
      
        long CreateReservationWithPassengers(long trip_id,string contactName, string contactEmail, string contactPhone,
            List<(string seatNo, string fullName)> passengers);
      
        Reservation GetReservationById(long reservationId);

        IEnumerable<Reservation> GetAllReservations();

        bool DeleteReservation(long reservationId);
        public void CancelReservation(Refund r);
    }
}
