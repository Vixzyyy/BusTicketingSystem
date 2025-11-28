using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseRelated.Connection;
using DatabaseRelated.Repositories;
using Domain.Entities;
using Domain.Interfaces;
using MySql.Data.MySqlClient;

namespace DatabaseRelated.Repositories
{

    public class ReservationRepository : IReservationRepository
    {
        private readonly ITripSeatRepository tripSeatRepository;
        private readonly IPaymentRepository paymentRepository;
        private readonly IRefundRepository refundRepository;
        public ReservationRepository(
            ITripSeatRepository tripSeatRepository,
            IPaymentRepository paymentRepository,
            IRefundRepository refundRepository)
        {
            this.tripSeatRepository = tripSeatRepository ?? throw new ArgumentNullException(nameof(tripSeatRepository));
            this.paymentRepository = paymentRepository ?? throw new ArgumentNullException(nameof(paymentRepository));
            this.refundRepository = refundRepository ?? throw new ArgumentNullException(nameof(refundRepository));
        }
        public Reservation CreateReservation(Reservation reservation)
        {
            try
            {
                using (var conn = DatabaseConnection.Instance.GetConnection())
                {
                    conn.Open();

                    using (var cmd = new MySqlCommand("ReservationDetails", conn))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        
                        var outParam = new MySqlParameter("@p_reservation_id", MySqlDbType.Int64)
                        {
                            Direction = System.Data.ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outParam);

                        
                        cmd.Parameters.AddWithValue("@p_contact_name", reservation.ContactName);
                        cmd.Parameters.AddWithValue("@p_contact_email", reservation.ContactEmail);
                        cmd.Parameters.AddWithValue("@p_contact_phone", reservation.ContactPhone);

                        
                        cmd.ExecuteNonQuery();

                  
                        reservation.ReservationId = Convert.ToInt64(outParam.Value);
                        reservation.CreatedAt = DateTime.Now;
                    }
                }
            }
            catch (Exception ex)
            {
               
                Console.WriteLine($"Error creating reservation: {ex.Message}");
                throw;
            }

            return reservation;
        }
    
        public void CreateReservationPassenger(long reservationId, long tripSeatId, string fullName)
        {

        }

        public long CreateReservationWithPassengers(long tripId, string contactName, string contactEmail, string contactPhone,
            List<(string seatNo, string fullName)> passengers)
        {
             long reservationID = 0;

            using (var conn = DatabaseConnection.Instance.GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = new MySqlCommand("ReservationDetails", conn, transaction))
                        {
                            cmd.CommandType = System.Data.CommandType.StoredProcedure;

                            var outParam = new MySqlParameter("@p_reservation_id", MySqlDbType.Int64);
                            outParam.Direction = System.Data.ParameterDirection.Output;
                            cmd.Parameters.Add(outParam);

                            cmd.Parameters.AddWithValue("@p_trip_id", tripId);
                            cmd.Parameters.AddWithValue("@p_contact_name", contactName);
                            cmd.Parameters.AddWithValue("@p_contact_email", contactEmail);
                            cmd.Parameters.AddWithValue("@p_contact_phone", contactPhone);

                            cmd.ExecuteNonQuery();
                            reservationID = Convert.ToInt64(outParam.Value);
                        }

                        foreach (var passenger in passengers)
                        {
                            using (var cmd = new MySqlCommand("ReservationPassengerDetails", conn, transaction))
                            {
                                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@p_reservation_id", reservationID);
                                cmd.Parameters.AddWithValue("@p_trip_seat_id", passenger.seatNo);
                                cmd.Parameters.AddWithValue("@p_full_name", passenger.fullName);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine("Transaction failed: " + ex.Message);
                        throw;
                    }
                }
            }

            return reservationID;
        }
        public Reservation GetReservationById(long reservationId)
        {
            return null;
        }
        

        public IEnumerable<Reservation> GetAllReservations()
        {
            return new List<Reservation>();
        }

        public bool DeleteReservation(long reservationId)
        {
            return true;
        }

        public void CancelReservation(Refund r)
        {
            using (var conn = DatabaseConnection.Instance.GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string updateQuery = "UPDATE reservations SET status = 'Cancelled' WHERE reservation_id = @id";
                        using (var cmd = new MySqlCommand(updateQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", r.reservation_id);
                            cmd.ExecuteNonQuery();
                        }

                        var seat_id = tripSeatRepository.GetTripSeatIdsByReservationId(r.reservation_id);

                        tripSeatRepository.UpdateSeatsToAvailable(seat_id, conn, transaction);

                        decimal refundAmount = r.amount;

                        if (refundAmount > 0)
                        {
                            refundRepository.AddRefund(r, conn, transaction);

                            var payment = new Payment
                            {
                                reservationId = r.reservation_id,
                                refundAmount = refundAmount
                            };
                            paymentRepository.DeductRefund(payment, conn, transaction);
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

    }
}

