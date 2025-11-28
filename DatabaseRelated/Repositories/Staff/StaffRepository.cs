using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseRelated.Connection;
using Domain.Entities;
using MySql.Data.MySqlClient;

namespace DatabaseRelated.Repositories
{
    public class StaffRepository : IStaffRepository
    {
        public Staff Login(Staff s)
        {
            var db = DatabaseConnection.Instance;

            try
            {
                using (var conn = db.GetConnection())
                {
                    conn.Open();

                    const string query = @"
                SELECT user_name, role 
                FROM staffs 
                WHERE user_name = @username 
                AND password = @password
                LIMIT 1;
            ";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", s.userName);
                        cmd.Parameters.AddWithValue("@password", s.password);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Staff
                                {
                                    userName = reader["user_name"].ToString(),
                                    role = reader["role"].ToString()
                                };
                            }
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return null;
        }


    }
}
