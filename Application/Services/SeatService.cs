using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseRelated.Repositories;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services
{
    public class SeatService
    {
        private readonly ITripSeatRepository tripSeatRepo;

        public SeatService(ITripSeatRepository tripSeatRepo)
        {
            this.tripSeatRepo = tripSeatRepo; 
        }
        public List<Seat> GetSeats(long trippartid)
        {
           return  tripSeatRepo.GetSeatsByTripPartId(trippartid);
        } 
        public void ReserveSeats(List<long> tripid)
        {
                tripSeatRepo.UpdateReservedSeats(tripid);
          
        }
    }
}
