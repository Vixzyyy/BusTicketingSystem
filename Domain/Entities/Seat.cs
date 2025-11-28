namespace Domain.Entities
{
    public class Seat
    {
             
        public long TripId { get; set; }
        public long TripSeatId { get; set; }        
        public string SeatNo { get; set; }        
        public string Status { get; set; }

        public Seat() { }
        public Seat(long tripseatid, long trippartid, long seatid, string seatno, string status)
        {
            TripSeatId = tripseatid;
            TripId = trippartid;
            SeatNo = seatno;
            Status = status;
        }
    }
}
