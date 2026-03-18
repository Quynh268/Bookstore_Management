using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace DAL
{
    public class DBConnect
    {
        public static string conn = "Data Source = HyunWeeh; Initial Catalog = BOOKSTORE; Integrated Security = True";
        protected SqlConnection con = new SqlConnection(conn);
    }
}
