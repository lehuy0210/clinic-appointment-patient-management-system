using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DAL
{
    public class DBConnect
    {
        protected SqlConnection _conn = new SqlConnection(@"Data Source=LAPTOP-5RU50CLF\HUY;Initial Catalog=ClinicSystem;User ID=sa;Password=123456;Encrypt=True;TrustServerCertificate=True;");
    }
}
