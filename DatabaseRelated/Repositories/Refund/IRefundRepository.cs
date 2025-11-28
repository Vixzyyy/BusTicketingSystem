using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using MySql.Data.MySqlClient;

namespace DatabaseRelated.Repositories
{
    public interface IRefundRepository
    {
        public void AddRefund(Refund r, MySqlConnection conn, MySqlTransaction transaction);
    }
}
