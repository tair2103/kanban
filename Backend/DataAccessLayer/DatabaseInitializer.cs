using IntroSE.Kanban.Backend.DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using log4net;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    public class DatabaseInitializer
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(DatabaseInitializer));
        public static void Initialize()
        {
            using (var connection = DatabaseConnector.CreateConnection())
            {
                using (var command = new SQLiteCommand(connection))
                {
                    connection.Open();

                    command.CommandText =
                        @"CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Email TEXT NOT NULL UNIQUE,
                        Password TEXT NOT NULL
                        );";
                    command.ExecuteNonQuery();
                    log.Info("Users table initialized.");


                    command.CommandText =
                        @"CREATE TABLE IF NOT EXISTS Tasks (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        CreationDate TEXT NOT NULL,
                        Title TEXT NOT NULL,
                        Description TEXT,
                        DueDate TEXT,
                        Assignee TEXT,
                        BoardId INTEGER,
                        ColumnOrdinal INTEGER
                        );";
                    command.ExecuteNonQuery();
                    log.Info("Tasks table initialized.");

                    command.CommandText =
                        @"CREATE TABLE IF NOT EXISTS Boards (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Owner TEXT NOT NULL
                         );";
                    command.ExecuteNonQuery();
                    log.Info("Boards table initialized.");

                    command.CommandText =
                        @"CREATE TABLE IF NOT EXISTS UserSessions (
                        Email TEXT PRIMARY KEY,
                        LoggedIn INTEGER NOT NULL
                        );";
                    command.ExecuteNonQuery();
                    log.Info("UserSessions table initialized.");

                    command.CommandText =
                        @"CREATE TABLE IF NOT EXISTS BoardUsers (
                        BoardId INTEGER NOT NULL,
                        Email TEXT NOT NULL,
                        PRIMARY KEY (BoardId, Email),
                        FOREIGN KEY (BoardId) REFERENCES Boards(Id)
                        );";
                    command.ExecuteNonQuery();
                    log.Info("BoardUsers table initialized.");


                    log.Info("All database tables initialized successfully.");
                }
            }
        }
    }
}