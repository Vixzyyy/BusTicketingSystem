using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseRelated.Connection;
using DatabaseRelated.Mappers;
using Domain.Entities;
using Domain.Interfaces;
using MySql.Data.MySqlClient;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DatabaseRelated.Repositories
{
    public class TripSeatRepository : ITripSeatRepository
    {
        public List<Seat> GetSeatsByTripPartId(long tripPartId)
        {
            var seats = new List<Seat>();
            try
            {
                using (var conn = DatabaseConnection.Instance.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT  
                                            ts.trip_id as TripId,
                                            ts.trip_seat_id as TripSeatId,
                                            s.seat_no as SeatNo,
                                            ts.status as status
                                     FROM trip_seats ts
                                     JOIN seats s ON ts.seat_id = s.seat_id
                                     JOIN trips t ON t.trip_id = ts.trip_id
                                     JOIN buses b ON t.bus_id = b.bus_id
                                     WHERE s.bus_type_id = b.bus_type_id AND ts.trip_id = @tripPartId";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@tripPartId", MySqlDbType.Int64).Value = tripPartId;

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                seats.Add(EntityMapping.MapEntity<Seat>(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                Console.WriteLine("Error in TripSeatRepository.GetSeatsByTripPartId: " + ee.Message);
            }

            return seats;
        }

        //public void UpdateReservedSeats(List<long> tripId)
        //{
        //    using (var conn = DatabaseConnection.Instance.GetConnection())
        //    {
        //        conn.Open();
        //        string query = @"
        //                            UPDATE trip_seats ts
        //                            INNER JOIN seats s ON ts.seat_id = s.seat_id
        //                            INNER JOIN reservation_passengers rp ON rp.seat_name = s.seat_no
        //                            INNER JOIN reservations r ON r.reservation_id = rp.reservation_id
        //                            SET ts.status = ''RESERVED'
        //                            WHERE ts.trip_id = @tripId;
        //                        ";

        //        using (var cmd = new MySqlCommand(query, conn))
        //        {
        //            cmd.Parameters.AddWithValue("@tripId", tripId);
        //            cmd.ExecuteNonQuery();
        //        }
        //    }
        //}

        public void UpdateReservedSeats(List<long> tripIds)
{
            if (tripIds == null || tripIds.Count == 0)
            {
            
                return;
            }

            using (var conn = DatabaseConnection.Instance.GetConnection())
            {
                conn.Open();
        
            
                var placeholders = string.Join(",", tripIds.Select((_, i) => $"@tripId{i}"));
        
                string query = $@"
                    UPDATE trip_seats ts
                    INNER JOIN seats s ON ts.seat_id = s.seat_id
                    INNER JOIN reservation_passengers rp ON rp.seat_name = s.seat_no
                    INNER JOIN reservations r ON r.reservation_id = rp.reservation_id
                    SET ts.status = 'RESERVED'
                    WHERE ts.trip_seat_id IN ({placeholders});
                ";

                using (var cmd = new MySqlCommand(query, conn))
                {
               
                    for (int i = 0; i < tripIds.Count; i++)
                    {
                        cmd.Parameters.AddWithValue($"@tripId{i}", tripIds[i]);
                    }
            
                    try
                    {
                        int rowsAffected = cmd.ExecuteNonQuery();
        
                    }
                    catch (Exception ex)
                    {
                      
                        throw; 
                    }
                }
            }
        }

        public List<long> GetTripSeatIdsByReservationId(long reservationId)
        {
            var tripSeatIds = new List<long>();
            try
            {
                using (var conn = DatabaseConnection.Instance.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT r.trip_id, ts.trip_seat_id, rp2.full_name, rp2.seat_name, s.seat_no
                        FROM reservations r 
                        INNER JOIN trips t ON r.trip_id = t.trip_id
                        INNER JOIN trip_seats ts ON ts.trip_id = t.trip_id
                        INNER JOIN seats s ON ts.seat_id = s.seat_id
                        INNER JOIN reservation_passengers rp2 ON rp2.reservation_id = r.reservation_id
                            AND rp2.seat_name = s.seat_no
                        WHERE r.reservation_id = @reservationId
                    ";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@reservationId", reservationId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                              
                                tripSeatIds.Add(reader.GetInt64("trip_seat_id"));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in TripSeatRepository.GetTripSeatIdsByReservationId: " + ex.Message);
         
            }
            return tripSeatIds;
        }

       
        public void UpdateSeatsToAvailable(List<long> tripSeatIds, MySqlConnection conn, MySqlTransaction transaction)
        {
            if (tripSeatIds == null || tripSeatIds.Count == 0)
            {
                return; 
            }

           
            var placeholders = string.Join(",", tripSeatIds.Select((_, i) => $"@tripSeatId{i}"));
            string query = $"UPDATE trip_seats SET status = 'available' WHERE trip_seat_id IN ({placeholders})";

            using (var cmd = new MySqlCommand(query, conn, transaction))
            {
              
                for (int i = 0; i < tripSeatIds.Count; i++)
                {
                    cmd.Parameters.AddWithValue($"@tripSeatId{i}", tripSeatIds[i]);
                }

                try
                {
                    int rowsAffected = cmd.ExecuteNonQuery();
                 
                }
                catch (Exception ex)
                {
                   
                    throw;
                }
            }
        }
    }
}