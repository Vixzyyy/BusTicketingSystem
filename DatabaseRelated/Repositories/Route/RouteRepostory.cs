using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseRelated.Connection;
using DatabaseRelated.Mappers;
using Domain.Entities;
using MySql.Data.MySqlClient;

namespace DatabaseRelated.Repositories
{
    public class RouteRepostory
    {
        public List<Route> GetDestination()
        {
            var routes = new List<Route>();

            try 
            {
                using (var conn = DatabaseConnection.Instance.GetConnection())
                {
                    conn.Open();
                    string query =  " select route_id As RouteId, origin As Origin, " +
                                    " destination As Destination, created_at As CreatedAt, " +
                                    " travel_time As TravelTime, updated_at As UpdatedAt from routes";

                    using (var cmd = new MySqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            routes.Add(EntityMapping.MapEntity<Route>(reader));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Eror in route repo"+ ex.Message);
            }
            return routes;
        }

        public void UpdateIsActiveStatus(Route r)
        {
            try
            {
                using (var conn = DatabaseConnection.Instance.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE routes SET is_active = @isActive WHERE route_id = @routeId";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@isActive", r.IsActive);
                        cmd.Parameters.AddWithValue("@routeId", r.RouteId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating route status: " + ex.Message);
            }
        }

        public void UpdateTravelTime(Route r)
        {
            try
            {
                using (var conn = DatabaseConnection.Instance.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE routes SET travel_time = @travelTime WHERE route_id = @routeId";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@travelTime", r.TravelTime);
                        cmd.Parameters.AddWithValue("@routeId", r.RouteId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating travel time: " + ex.Message);
            }
        }
    }
}
