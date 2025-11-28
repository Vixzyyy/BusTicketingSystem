using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using MySql.Data.MySqlClient;

namespace Domain.Interfaces
{
    public interface ITripSeatRepository
    {
        List<Seat> GetSeatsByTripPartId(long tripPartId);
        void UpdateReservedSeats(List<long> tripId);
        void UpdateSeatsToAvailable(List<long> tripSeatIds, MySqlConnection conn, MySqlTransaction transaction);
        List<long> GetTripSeatIdsByReservationId(long reservationId);
    }
}
