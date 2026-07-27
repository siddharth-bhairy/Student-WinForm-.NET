using System;
using System.Data;
using System.Data.SqlClient;

namespace StudentApp
{
    /// <summary>
    /// Centralized database helper — single connection string, reusable open/close helpers.
    /// </summary>
    public static class DatabaseHelper
    {
        // ── Connection String ──────────────────────────────────────────────────────
        private const string ConnectionString =
            @"Server=Siddharth-Yoga\SQLEXPRESS;Database=StudentDB;Integrated Security=True;";

        /// <summary>Returns an open SqlConnection. Caller is responsible for disposal.</summary>
        public static SqlConnection GetConnection()
        {
            var conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        /// <summary>Executes a non-query (INSERT / UPDATE / DELETE) and returns rows affected.</summary>
        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Fills and returns a DataTable for the given SELECT query.</summary>
        public static DataTable GetDataTable(string sql, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(parameters);
                var dt = new DataTable();
                using (var adapter = new SqlDataAdapter(cmd))
                    adapter.Fill(dt);
                return dt;
            }
        }

        /// <summary>Tests connectivity. Returns true on success.</summary>
        public static bool TestConnection(out string errorMessage)
        {
            try
            {
                using (GetConnection()) { }
                errorMessage = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}