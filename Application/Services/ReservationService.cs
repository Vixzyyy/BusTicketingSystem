using System;
using System.Collections.Generic;
using DatabaseRelated.Connection;
using Domain.Entities;
using Domain.Interfaces;
using MySql.Data.MySqlClient;

namespace Application.Services
{
    public class ReservationService
    {
        private readonly IReservationRepository _reservationRepository;

        public ReservationService(IReservationRepository reservationRepository)
        {
            _reservationRepository = reservationRepository;
        }

        public long CreateReservation(string contactName, string contactEmail, string contactPhone)
        {
            var reservation = new Reservation
            {
                ContactName = contactName,
                ContactEmail = contactEmail,
                ContactPhone = contactPhone
            };

            var createdReservation = _reservationRepository.CreateReservation(reservation);
            return createdReservation.ReservationId;
        }

        public long CreateReservationWithPassengers(long tripid, string contactName, string contactEmail, string contactPhone,
            List<(string seatname, string fullName)> passengers)
        {
            return _reservationRepository.CreateReservationWithPassengers(tripid, contactName, contactEmail, contactPhone, passengers);
        }

        public long SavePassanger(Reservation r)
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

                            cmd.Parameters.AddWithValue("@p_trip_id", r.TripDetail.TripId);
                            cmd.Parameters.AddWithValue("@p_contact_name", r.ContactName);
                            cmd.Parameters.AddWithValue("@p_contact_email", r.ContactEmail);
                            cmd.Parameters.AddWithValue("@p_contact_phone", r.ContactPhone);

                            cmd.ExecuteNonQuery();
                            reservationID = Convert.ToInt64(outParam.Value);
                        }

                        foreach (var passenger in r.TripDetail.passengers)
                        {
                            using (var cmd = new MySqlCommand("ReservationPassengerDetails2", conn, transaction))
                            {
                                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@p_reservation_id", reservationID);
                                cmd.Parameters.AddWithValue("@p_trip_seat_id", passenger.SeatName);
                                cmd.Parameters.AddWithValue("@p_full_name", passenger.FullName);
                                cmd.Parameters.AddWithValue("@p_passenger_Type", passenger.PassangerTYpe);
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
                    return reservationID;
                }
            }
        }

        public void CancelReservation(int id, string reason, decimal refundAmount)
        {
            var refund = new Refund
            {
                reservation_id = id,
                remarks = reason,
                amount = refundAmount
            };

            try
            {
                _reservationRepository.CancelReservation(refund);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
           
        }
    }
}
