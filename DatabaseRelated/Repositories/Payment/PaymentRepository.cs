using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using Domain.Entities;

namespace DatabaseRelated.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        public void DeductRefund(Payment p, MySqlConnection conn, MySqlTransaction transaction)
        {
            string deductQuery = "UPDATE payments SET amount = amount - @refundAmount WHERE reservation_id = @id";
            using (var cmd = new MySqlCommand(deductQuery, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@refundAmount", p.refundAmount);
                cmd.Parameters.AddWithValue("@id", p.reservationId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
