using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.DataAccessLayer.DTOs;
using IntroSE.Kanban.Backend.DataAccessLayer.DTOs.IntroSE.Kanban.Backend.DataAccessLayer.DTOs;
using log4net;


namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    public class SessionDalController : DalController
    {
        public SessionDalController() : base("UserSessions") { }

        private static readonly ILog log = LogManager.GetLogger(typeof(SessionDalController));
        protected override DTO ConvertReaderToObject(SQLiteDataReader reader)
        {
            try
            {
                string email = reader["Email"]?.ToString();
                bool loggedIn = Convert.ToInt32(reader["LoggedIn"]) == 1;

                if (string.IsNullOrWhiteSpace(email))
                {
                    log.Warn("ConvertReaderToObject: Email is empty or null");
                    return null;
                }

                return new SessionDTO(email, loggedIn);
            }
            catch (Exception ex)
            {
                log.Warn($"ConvertReaderToObject failed: {ex.Message}");
                return null;
            }

        }

        public bool SetLoginStatus(string email, bool isLoggedIn)
        {
            using var connection = new SQLiteConnection(_connectionString);
            using var command = new SQLiteCommand(@"
            INSERT INTO UserSessions (Email, LoggedIn)
            VALUES (@Email, @LoggedIn)
            ON CONFLICT(Email)
            DO UPDATE SET LoggedIn = @LoggedIn;", connection);

            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@LoggedIn", isLoggedIn ? 1 : 0);

            try
            {
                connection.Open();
                int res = command.ExecuteNonQuery();
                log.Info($"SetLoginStatus: Email={email}, LoggedIn={isLoggedIn}, Result={res}");
                return res > 0;
            }
            catch (Exception ex)
            {
                log.Warn($"SetLoginStatus failed for {email}: {ex.Message}");
                return false;
            }
        }

        public bool IsLoggedIn(string email)
        {
            using var connection = new SQLiteConnection(_connectionString);
            using var command = new SQLiteCommand("SELECT LoggedIn FROM UserSessions WHERE Email = @Email;", connection);
            command.Parameters.AddWithValue("@Email", email);

            try
            {
                connection.Open();
                using var reader = command.ExecuteReader();
                if (reader.Read())
                {
                    int value = Convert.ToInt32(reader["LoggedIn"]);
                    log.Info($"IsLoggedIn: Email={email}, Status={value == 1}");
                    return value == 1;
                }
                log.Info($"IsLoggedIn: No session found for {email}");
            }
            catch (Exception ex)
            {
                log.Warn($"IsLoggedIn failed: {ex.Message}");
            }

            return false;
        }

        public List<SessionDTO> SelectAll()
        {
            List<SessionDTO> result = new List<SessionDTO>();
            using var connection = new SQLiteConnection(_connectionString);
            using var command = new SQLiteCommand("SELECT Email, LoggedIn FROM UserSessions;", connection);

            try
            {
                connection.Open();
                using var reader = command.ExecuteReader();
                int tempId = 0;
                while (reader.Read())
                {
                    string email = reader["Email"]?.ToString();
                    bool loggedIn = Convert.ToInt32(reader["LoggedIn"]) == 1;
                    result.Add(new SessionDTO(tempId++, email, loggedIn));
                }
                log.Info($"SelectAll: Retrieved {result.Count} sessions.");
            }
            catch (Exception ex)
            {
                log.Warn($"SelectAll sessions failed: {ex.Message}");
            }

            return result;

        }

        public bool DeleteAll()
        {
            using var connection = new SQLiteConnection(_connectionString);
            using var command = new SQLiteCommand("DELETE FROM UserSessions;", connection);

            try
            {
                connection.Open();
                command.ExecuteNonQuery();
                log.Info("All sessions deleted successfully.");
                return true;
            }
            catch (Exception ex)
            {
                log.Warn($"DeleteAll failed: {ex.Message}");
                return false;
            }
        }
    }
}
