using System;
using System.Data;
using System.Data.SqlClient;

namespace SmartMedPharmacy
{
    internal class DbConnection
    {
        private static readonly string conString =
            @"Data Source=HEAVENFAIRY\SQLEXPRESS;Initial Catalog=SmartMedPharmacyDB;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(conString);
        }

        public static DataTable GetData(string query)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = GetConnection())
            {
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }

        public static void ExecuteQuery(string query)
        {
            using (SqlConnection con = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static object ExecuteScalar(string query)
        {
            using (SqlConnection con = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    return cmd.ExecuteScalar();
                }
            }
        }

        public static string GetSingleValue(string query)
        {
            object value = ExecuteScalar(query);

            if (value == null || value == DBNull.Value)
            {
                return "0";
            }

            return value.ToString();
        }

        public static bool RecordExists(string query)
        {
            object value = ExecuteScalar(query);

            if (value == null || value == DBNull.Value)
            {
                return false;
            }

            int count = Convert.ToInt32(value);
            return count > 0;
        }
    }
}