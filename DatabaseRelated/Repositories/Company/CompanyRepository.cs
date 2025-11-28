using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using DatabaseRelated.Connection;
using Domain.Entities;
using MySql.Data.MySqlClient;

namespace DatabaseRelated.Repositories
{
    public class CompanyRepository
    {
        public List<Company> GetAllCompanies()
        {
            List<Company> companies = new List<Company>();

            var db = DatabaseConnection.Instance;

            using (var conn = db.GetConnection())
            {
                conn.Open();
                string query = "SELECT company_name, company_id FROM bus_company";

                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        companies.Add(new Company 
                        { 
                          CompanyId = reader.GetInt64("company_id"),
                            Name = reader.GetString("company_name")
                        });
                    }
                }
            }

            return companies;
        }
    }
}
