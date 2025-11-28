using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using MySql.Data.MySqlClient;

namespace DatabaseRelated.Repositories
{
    public interface IPaymentRepository
    {
        void DeductRefund(Payment p, MySqlConnection conn, MySqlTransaction transaction);
    }
}
