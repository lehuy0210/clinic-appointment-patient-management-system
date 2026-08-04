using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Microsoft.Extensions.Configuration;

namespace Repositories
{
    public class DBConnect
    {
        private readonly string _connectionString;

        public DBConnect(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";

            if (string.IsNullOrWhiteSpace(_connectionString))
            {
                throw new InvalidOperationException("Thiếu biến cấu hình: DefaultConnection");
            }
        }

        protected string GetConnectionString()
        {
            return _connectionString;
        }
    }
}
