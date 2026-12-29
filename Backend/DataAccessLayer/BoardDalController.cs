using IntroSE.Kanban.Backend.DataAccessLayer.DTOs;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using log4net;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class BoardDalController : DalController
        {
        private static readonly ILog log = LogManager.GetLogger(typeof(BoardDalController));
        public BoardDalController() : base("Boards") { }

        public List<BoardDTO> SelectByOwner(string email)
        {
            return Select()
                .OfType<BoardDTO>()
                .Where(b => b.Owner == email)
                .ToList();
        }
        protected override DTO ConvertReaderToObject(SQLiteDataReader reader)
        {
            try
            {
                int id = (int)reader["Id"];
                string name = reader["Name"].ToString();
                string owner = reader["Owner"].ToString();

                log.Info($"Board loaded: Id = {id}, Name = {name}, Owner = {owner}");
                return new BoardDTO(id, name, owner);
            }
            catch (Exception ex)
            {
                log.Warn($"ConvertReaderToObject failed: {ex.Message}");
                return null;
            }
        }
 
        public bool Insert(BoardDTO board)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(_connectionString))
            {
                var command = new SQLiteCommand
                {
                    Connection = connection,
                    CommandText = $"INSERT INTO Boards (Name, Owner) VALUES (@name, @owner);"
                };

                command.Parameters.AddWithValue("@name", board.Name);
                command.Parameters.AddWithValue("@owner", board.Owner);

                try
                {
                    connection.Open();
                    res = command.ExecuteNonQuery();
                    board.Id = (int)connection.LastInsertRowId;
                    log.Info($"Board inserted: Id = {board.Id}, Name = {board.Name}, Owner = {board.Owner}");
                }
                catch (Exception ex)
                {
                    log.Warn($"Insert failed for Board Id={board.Id}: {ex.Message}");
                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }

            return res > 0;
            }
        }

        public List<BoardDTO> SelectAllBoards()
        {
            List<BoardDTO> boards = new List<BoardDTO>();
            try
            {
                foreach (BoardDTO dto in Select())
                {
                    boards.Add((BoardDTO)dto);
                }
                log.Info($"SelectAllBoards: Retrieved {boards.Count} boards.");
            }
            catch (Exception ex)
            {
                log.Warn($"SelectAllBoards failed: {ex.Message}");
            }
            return boards;
        }

        public bool AddUserToBoard(int boardId, string email)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(_connectionString))
            {
                var command = new SQLiteCommand
                {
                    Connection = connection,
                    CommandText = @"INSERT INTO BoardUsers (BoardId, Email) VALUES (@BoardId, @Email);"
                };

                command.Parameters.AddWithValue("@BoardId", boardId);
                command.Parameters.AddWithValue("@Email", email);

                try
                {
                    connection.Open();
                    res = command.ExecuteNonQuery();
                    log.Info($"User added to board {boardId}: {email}");
                }
                catch (Exception ex)
                {
                    log.Warn($"AddUserToBoard failed: {ex.Message}");
                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }
                return res > 0;
            }
        }

        public List<string> GetUsersForBoard(int boardId)
        {
            List<string> users = new List<string>();
            using (var connection = new SQLiteConnection(_connectionString))
            {
                var command = new SQLiteCommand
                {
                    Connection = connection,
                    CommandText = @"SELECT Email FROM BoardUsers WHERE BoardId = @BoardId;"
                };

                command.Parameters.AddWithValue("@BoardId", boardId);

                try
                {
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                            users.Add(reader.GetString(0));
                    }
                    log.Info($"Retrieved {users.Count} users for board {boardId}");
                }
                catch (Exception ex)
                {
                    log.Warn($"GetUsersForBoard failed: {ex.Message}");
                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }
            }
            return users;
        }


        public BoardDTO SelectById(int id)
        {
            BoardDTO result = null;

            using (var connection = new SQLiteConnection(_connectionString))
            {
                using (var command = new SQLiteCommand("SELECT * FROM Boards WHERE Id = @id;", connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    try
                    {
                        connection.Open();
                        var reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            var dto = ConvertReaderToObject(reader);
                            if (dto != null)
                            {
                                result = (BoardDTO)dto;
                                log.Info($"Found Board with Id = {id}");
                            }
                            else
                            {
                                log.Warn($"Board DTO is null for Id {id}");
                            }
                        }
                        else
                        {
                            log.Warn($"Board with Id {id} not found");
                        }
                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        log.Warn($"SelectById failed: {ex.Message}");
                    }
                    finally
                    {
                        command.Dispose();
                        connection.Close();
                    }
                } 
            }
            return result;
        }

        public List<BoardDTO> SelectAll()
        {
            List<BoardDTO> boards = new List<BoardDTO>();

            using (var connection = new SQLiteConnection(_connectionString))
            using (var command = new SQLiteCommand("SELECT * FROM Boards;", connection))
            {
                try
                {
                    connection.Open();
                    var reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        var dto = ConvertReaderToObject(reader) as BoardDTO;
                        if (dto != null)
                            boards.Add(dto);
                        reader.Close();
                        log.Info($"SelectAll: Retrieved {boards.Count} boards.");


                        //int id = Convert.ToInt32(reader["Id"]);
                        //string name = reader["Name"].ToString();
                        //string owner = reader["Owner"].ToString();

                        //boards.Add(new BoardDTO(id, name, owner));
                    }
                }
                catch (Exception ex)
                {
                    log.Warn($"SelectAll Boards failed: {ex.Message}");
                }
                
            }

            return boards;
        }

        public bool DeleteAll()
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                var command = new SQLiteCommand("DELETE FROM Boards;", connection);
                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    log.Warn($"BoardDalController: DeleteAll failed — {ex.Message}");
                    return false;
                }
                finally
                {
                    connection.Close();
                    command.Dispose();
                }
            }
        }
    }
}
