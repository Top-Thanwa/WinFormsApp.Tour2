using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp.Tour
{
    internal class connectDB
    {
        public SqlConnection SqlStrCon()
        {
            string connectionString = "Data Source=.\\SQLExpress; Initial Catalog=TourDB;" +
            " Integrated Security=True; Encrypt=False;";
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            return conn;
        }
    }
}
