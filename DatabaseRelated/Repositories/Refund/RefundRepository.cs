using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using Domain.Entities;

namespace DatabaseRelated.Repositories
{
    public class RefundRepository : IRefundRepository
    {
        public void AddRefund(Refund r, MySqlConnection conn, MySqlTransaction transaction)
        {
            string refundQuery = "INSERT INTO refunds (reservation_id, remarks, amount) VALUES (@id, @remarks, @amount)";
            using (var cmd = new MySqlCommand(refundQuery, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@id", r.reservation_id);
                cmd.Parameters.AddWithValue("@remarks", r.remarks);
                cmd.Parameters.AddWithValue("@amount", r.amount);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
