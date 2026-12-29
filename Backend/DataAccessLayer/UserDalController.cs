using IntroSE.Kanban.Backend.DataAccessLayer.DTOs;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using log4net;
using IntroSE.Kanban.Backend.BuisnessLayer;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class UserDalController : DalController
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(UserDalController));
        public UserDalController() : base("Users") { }

        public UserDTO SelectByEmail(string email)
        {
            using var connection = new SQLiteConnection(_connectionString);
            using var command = new SQLiteCommand("SELECT * FROM Users WHERE Email = @Email;", connection);
            command.Parameters.AddWithValue("@Email", email);
            {
                

                try
                {
                    connection.Open();
                    using var reader = command.ExecuteReader();
                    {
                        if (reader.Read())
                        {
                            var dto = ConvertReaderToObject(reader);
                            if (dto is UserDTO userDto)
                                return userDto;
                        }
                    }
                }
                catch (Exception ex)
                {
                    log.Warn($"SelectByEmail failed: {ex.Message}");
                }
                finally
                {
                    connection.Close();
                }
            }
            return null;
        }

        public List<UserDTO> SelectAll()
        {
            try
            {
                return Select().OfType<UserDTO>().ToList();
            }
            catch (Exception ex)
            {
                log.Warn($"SelectAll failed in UserDalController: {ex.Message}");
                return new List<UserDTO>();
            }

        }

        protected override DTO ConvertReaderToObject(SQLiteDataReader reader)
        {
            try
            {
                int id = Convert.ToInt32(reader["Id"]);
                string email = reader["Email"].ToString();
                string password = reader["Password"].ToString();
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    log.Warn("ConvertReaderToObject: Email or Password is null/empty.");
                    return null;
                }

                log.Info($"User loaded: Id={id}, Email={email}");
                return new UserDTO(id, email, password);
            }
            catch (Exception ex)
            {
                log.Warn($"ConvertReaderToObject failed in UserDalController: {ex.Message}");
                return null;
            }
        }

        public bool Insert(UserDTO user)
        {
            int res = -1;
            using var connection = new SQLiteConnection(_connectionString);
            using var command = new SQLiteCommand("INSERT INTO Users (Email, Password) VALUES (@Email, @Password);", connection);
            command.Parameters.AddWithValue("@Email", user.Email);
            command.Parameters.AddWithValue("@Password", user.Password);
            {
                try
                {
                    connection.Open();
                    res = command.ExecuteNonQuery();
                    user.Id = (int)connection.LastInsertRowId; 
                    log.Info($"User inserted: Id={user.Id}, Email={user.Email}");
                }
                catch (Exception ex)
                {
                    log.Warn($"Insert failed for User Email={user.Email}: {ex.Message}");
                    return false;
                }
                return res > 0;
            }
        }

        public bool DeleteAll()
        {
            using var connection = new SQLiteConnection(_connectionString);
            using var command = new SQLiteCommand("DELETE FROM Users;", connection);
            {
                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    log.Info("All users deleted from Users table");
                    return true;
                }
                catch (Exception ex)
                {
                    log.Warn($"UserDalController: DeleteAll failed — {ex.Message}");
                    return false;
                }
                
            }
        }
    }
}
