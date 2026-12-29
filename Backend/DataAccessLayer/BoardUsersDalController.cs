using System;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.DataAccessLayer.DTOs;
using log4net;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    public class BoardUsersDalController : DalController
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(BoardUsersDalController));

        public BoardUsersDalController() : base("BoardUsers") { }

        protected override DTO ConvertReaderToObject(SQLiteDataReader reader)
        {
            try
            {
                int boardId = Convert.ToInt32(reader["BoardId"]);
                string email = reader["Email"].ToString();
                if (string.IsNullOrWhiteSpace(email))
                {
                    log.Warn("ConvertReaderToObject failed: Email is null or empty.");
                    return null;
                }

                log.Info($"BoardUser loaded: BoardId = {boardId}, Email = {email}");
                return new BoardUserDTO(boardId, email);
            }
            catch (Exception ex)
            {
                log.Warn($"ConvertReaderToObject failed in BoardUsersDalController: {ex.Message}");
                return null;
            }
        }

        public bool Insert(int boardId, string email)
        {
            int res = -1;
            using var connection = new SQLiteConnection(_connectionString);
            using var command = new SQLiteCommand("INSERT INTO BoardUsers (BoardId, Email) VALUES (@boardId, @Email);", connection);
            command.Parameters.AddWithValue("@boardId", boardId);
            command.Parameters.AddWithValue("@Email", email);
            {
               
                try
                {
                    connection.Open();
                    res = command.ExecuteNonQuery();
                    log.Info($"User '{email}' joined board {boardId}");
                }
                catch (Exception ex)
                {
                    log.Warn($"Insert to BoardUsers failed: {ex.Message}");
                }
                
            }
            return res > 0;
        }

        
        public bool IsUserInBoard(int boardId, string email)
        {
            using var connection = new SQLiteConnection(_connectionString);
            using var command = new SQLiteCommand(
                    "SELECT COUNT(*) FROM BoardUsers WHERE BoardId = @boardId AND Email = @Email;", connection);

            command.Parameters.AddWithValue("@boardId", boardId);
            command.Parameters.AddWithValue("@Email", email);
            {
                

                try
                {
                    connection.Open();
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
                catch (Exception ex)
                {
                    log.Warn($"IsUserInBoard failed: {ex.Message}");
                    return false;
                }
               
            }
        }

        public List<int> GetBoardIdsByEmail(string email)
        {
            List<int> result = new List<int>();
            using var connection = new SQLiteConnection(_connectionString);
            using var command = new SQLiteCommand("SELECT BoardId FROM BoardUsers WHERE Email = @Email;", connection);
            command.Parameters.AddWithValue("@Email", email);

            try
            {
                connection.Open();
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(reader.GetInt32(0));
                }
                log.Info($"User '{email}' is linked to {result.Count} boards.");
            }
            catch (Exception ex)
            {
                log.Warn($"GetBoardIdsByEmail failed: {ex.Message}");
            }

            return result;
        }



        public bool Delete(int boardId, string email)
        {
            int res = -1;
            using var connection = new SQLiteConnection(_connectionString);
            using var command = new SQLiteCommand("DELETE FROM BoardUsers WHERE BoardId = @boardId AND Email = @Email;", connection);

            command.Parameters.AddWithValue("@boardId", boardId);
            command.Parameters.AddWithValue("@Email", email);
            {
                try
                {
                    connection.Open();
                    res = command.ExecuteNonQuery();
                    log.Info($"User '{email}' left board {boardId}");
                }
                catch (Exception ex)
                {
                    log.Warn($"Delete from BoardUsers failed: {ex.Message}");
                }
            }
            return res > 0;
        }

        public bool DeleteAll()
        {
            using var connection = new SQLiteConnection(_connectionString);
            using var command = new SQLiteCommand("DELETE FROM BoardUsers;", connection);
            {
                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    log.Info("All BoardUsers deleted successfully.");
                    return true;
                }
                catch (Exception ex)
                {
                    log.Warn($"BoardUsersDalController: DeleteAll failed — {ex.Message}");
                    return false;
                }
                finally
                {
                    connection.Close();
                    command.Dispose();
                }
            }
        }

        public bool DoesUserHaveBoardWithName(string email, string boardName)
        {
            using var connection = new SQLiteConnection(_connectionString);
            using var command = new SQLiteCommand(@"
            SELECT COUNT(*)
            FROM BoardUsers BU
            JOIN Boards B ON BU.BoardId = B.Id
            WHERE BU.Email = @Email AND LOWER(B.Name) = @BoardName;", connection);

            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@BoardName", boardName.ToLower());
            {
                try
                {
                    connection.Open();
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
                catch (Exception ex)
                {
                    log.Warn($"DoesUserHaveBoardWithName failed: {ex.Message}");
                    return false;
                }
            }
        }

        public int? GetBoardIdByNameForUser(string email, string boardName)
        {
            using var connection = new SQLiteConnection(_connectionString);
            using var command = new SQLiteCommand(@"
            SELECT BU.BoardId
            FROM BoardUsers BU
            JOIN Boards B ON BU.BoardId = B.Id
            WHERE BU.Email = @Email AND LOWER(B.Name) = @BoardName;", connection);

            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@BoardName", boardName.ToLower());
            {
                try
                {
                    connection.Open();
                    var result = command.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        return Convert.ToInt32(result);
                    else
                        return null;
                }
                catch (Exception ex)
                {
                    log.Warn($"GetBoardIdByNameForUser failed: {ex.Message}");
                    return null;
                }
            }
        }
    }
}