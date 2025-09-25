using Microsoft.Data.Sqlite;
using System.Data;

namespace Crud_Operations.Data
{
    public class DatabaseHelper
    {
        private readonly string connectionString;

        public DatabaseHelper(string dbPath)
        {
            connectionString = $"Data Source={dbPath}";
        }

        public DataTable ExecuteQuery(string query, params SqliteParameter[] parameters)
        {
            DataTable dt = new DataTable();

            using (var con = new SqliteConnection(connectionString))
            {
                con.Open();
                using (var cmd = new SqliteCommand(query, con))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    using (var reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }
            return dt;
        }

        public int ExecuteNonQuery(string query, params SqliteParameter[] parameters)
        {
            using (var con = new SqliteConnection(connectionString))
            {
                con.Open();
                using (var cmd = new SqliteCommand(query, con))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
