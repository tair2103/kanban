using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;


namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    public static class DatabaseConnector
    {
        private static readonly string _connectionString =
            "Data Source=kanban.db;Version=3;Foreign Keys=True;";

        public static SQLiteConnection CreateConnection()
        {
            return new SQLiteConnection(_connectionString);
        }
    }
}
