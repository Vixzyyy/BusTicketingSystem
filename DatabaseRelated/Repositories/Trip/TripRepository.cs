using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Interfaces;
using Domain.Entities;
using MySql.Data.MySqlClient;
using DatabaseRelated.Connection;
using DatabaseRelated.Mappers;


namespace DatabaseRelated.Repositories
{
    public class TripRepository : ITripRepository
    {

        public Trip GetTripById(long t)
        {
            try
            {
                using (var conn = DatabaseConnection.Instance.GetConnection())
                {
                    string query = @"
                                    SELECT trip_id AS TripId, route_id AS RouteId, bus_id AS Busid, trip_date AS DepartureDate,
	                                       departure_time AS ScheduleTime, arrival_time AS ArrivalTime, trip_status AS Status, 
                                           fare AS Fare
                                    FROM busticketing.trips
                                    WHERE trip_id = @p_trip_id;
                                ";
                    conn.Open();
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@p_trip_id", MySqlDbType.Int64).Value = t;

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return EntityMapping.MapEntity<Trip>(reader);
                            }
                            else
                            {
                                return null; // Trip not found
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error in TripRepository.GetTripById: " + ex.Message);
            }
        }

        public List<TripDetails> GetTripPartsByDateAndOriginDestination(DateTime date, string origin, string destination)
        {
            var trips = new List<TripDetails>();

            try
            {
                using (var conn = DatabaseConnection.Instance.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand("GenerateTripsByDateAndOriginDestination", conn))
                    {

                        cmd.CommandType = System.Data.CommandType.StoredProcedure;


                        cmd.Parameters.Add("@p_date", MySqlDbType.Date).Value = date.Date;
                        cmd.Parameters.Add("@p_origin", MySqlDbType.VarChar).Value = origin;
                        cmd.Parameters.Add("@p_destination", MySqlDbType.VarChar).Value = destination;

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                trips.Add(EntityMapping.MapEntity<TripDetails>(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error in TripRepository.GetTripPartsByDateAndOriginDestination: " + ex.Message);
            }

            return trips;
        }

        public List<TripDetails> GetUpcomingTrips()
        {
            var trips = new List<TripDetails>();

            try
            {
                using (var conn = DatabaseConnection.Instance.GetConnection())
                {

                    conn.Open();
                    string query = @"SELECT 
                                        t.trip_id AS TripId,
                                        bt.name AS BusType,
                                        r.origin AS Origin,
                                        r.destination AS Destination,
                                        t.trip_date AS TripDate,
                                        t.departure_time AS DepartureTime,
                                        t.arrival_time AS ArrivalTime,
                                        t.fare AS Fare,
                                        b.plate_no AS PlateNo,
                                        t.trip_status AS Status,
                                        bc.company_name AS Company
                                    FROM trips t
                                    INNER JOIN routes r ON t.route_id = r.route_id
                                    INNER JOIN buses b ON t.bus_id = b.bus_id
                                    INNER JOIN bus_company bc ON b.company_id = bc.company_id
                                    INNER JOIN bus_types bt ON b.bus_type_id = bt.bus_type_id
                                    WHERE 
                                        (t.trip_date > CURDATE())
                                        OR 
                                        (t.trip_date = CURDATE() AND t.departure_time >= CURTIME())
                                    ORDER BY t.trip_date, t.departure_time;";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                trips.Add(EntityMapping.MapEntity<TripDetails>(reader));
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return trips;
        }

        public void UpdateTripSchedule(Trip t)
        {
            using (var conn = DatabaseConnection.Instance.GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand(
                                    @"UPDATE trips 
                              SET trip_date = @date, 
                                  departure_time = @start, 
                                  arrival_time = @end,
                                  trip_status = @status
                              WHERE trip_id = @id", conn))
                                {
                    cmd.Parameters.Add("@id", MySqlDbType.Int64).Value = t.TripId;
                    cmd.Parameters.Add("@date", MySqlDbType.Date).Value = t.DepartureDate;
                    cmd.Parameters.Add("@start", MySqlDbType.Time).Value = t.ScheduleTime;
                    cmd.Parameters.Add("@end", MySqlDbType.Time).Value = t.ArrivalTime;
                    cmd.Parameters.Add("@status", MySqlDbType.VarString).Value = t.Status;

                    cmd.ExecuteNonQuery();
                }
            }
        }


        public void CancelTrip(Trip t)
        {
            var conn = DatabaseConnection.Instance.GetConnection();

            string updateQuery = @"
                                    UPDATE trips 
                                    SET trip_status = @p_status
                                    WHERE trip_id = @p_trip_id;
                                ";

            conn.Open();

            try
            {
                using (var cmd = new MySqlCommand(updateQuery, conn))
                {
                    cmd.Parameters.Add("@p_trip_id", MySqlDbType.Int64).Value = t.TripId;
                    cmd.Parameters.Add("@p_status", MySqlDbType.VarString).Value = t.Status;


                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }
        }

        public int GetTravelTimeByRouteId(long routeId)
        {
            using (var conn = DatabaseConnection.Instance.GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand("SELECT travel_time FROM routes WHERE route_id = @id", conn))
                {
                    cmd.Parameters.Add("@id", MySqlDbType.Int64).Value = routeId;
                    var result = cmd.ExecuteScalar();
                    return result == null ? 0 : Convert.ToInt32(result);
                }
            }
        }

    }
}
