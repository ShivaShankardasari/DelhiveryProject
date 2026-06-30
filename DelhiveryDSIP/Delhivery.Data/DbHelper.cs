using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delhivery.Data
{
    internal class DbHelper
    {
        private readonly string connectionString =
            @"Server=ACU-HYD-LT-1911\SQLEXPRESS;Database=DelhiveryDSIP;Trusted_Connection=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
