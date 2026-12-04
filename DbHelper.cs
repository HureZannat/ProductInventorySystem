using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace InventoryOOP
{
    public static class DbHelper
    {
        private static readonly string connectionString =
            ConfigurationManager.ConnectionStrings["InventoryDB"].ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static DataTable GetDataTable(
            string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parameters);

                DataTable table = new DataTable();

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(table);
                }

                return table;
            }
        }

        public static int ExecuteNonQuery(
            string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parameters);

                con.Open();

                return cmd.ExecuteNonQuery();
            }
        }

        public static bool TestConnection(out string message)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.Open();

                    message = "Connected to database '" +
                        con.Database + "' on server '" +
                        con.DataSource + "'.";

                    return true;
                }
            }
            catch (Exception ex)
            {
                message = "Connection failed: " + ex.Message;
                return false;
            }
        }
    }
}