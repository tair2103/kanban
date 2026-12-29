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
    internal class TaskDalController : DalController
        {
        private static readonly ILog log = LogManager.GetLogger(typeof(TaskDalController));
        public TaskDalController() : base("Tasks") { }
        public List<TaskDTO> SelectByBoardId(int boardId)
        {
            try
            {
                return Select()
                .OfType<TaskDTO>()
                .Where(t => t.BoardId == boardId)
                .ToList();
            }
            catch (Exception ex)
            {
                log.Warn($"SelectByBoardId failed in TaskDalController: {ex.Message}");
                return new List<TaskDTO>();
            }
        }

        protected override DTO ConvertReaderToObject(SQLiteDataReader reader)
        {
            try
            {
                int id = Convert.ToInt32(reader["Id"]);
                DateTime creationDate = DateTime.Parse(reader["CreationDate"].ToString());
                string title = reader["Title"].ToString();
                string description = reader["Description"].ToString();
                DateTime dueDate = DateTime.Parse(reader["DueDate"].ToString());
                string assignee = reader["AssigneeEmail"].ToString();
                int boardId = Convert.ToInt32(reader["BoardId"]);
                int columnOrdinal = Convert.ToInt32((long)reader["ColumnOrdinal"]);
                if (string.IsNullOrWhiteSpace(title))
                {
                    log.Warn($"Task missing title: Id={id}");
                    return null;
                }

                log.Info($"Task loaded: Id = {id}, Title = {title}, DueDate = {dueDate}");
                return new TaskDTO(id, creationDate, title, description, dueDate, assignee, boardId, columnOrdinal);
            }
            catch (Exception ex)
            {
                log.Warn($"ConvertReaderToObject failed in TaskDalController: {ex.Message}");
                return null;
            }
        }

        public TaskDTO SelectById(int id)
        {
            using var connection = new SQLiteConnection(_connectionString);
            using var command = new SQLiteCommand("SELECT * FROM Tasks WHERE Id = @id;", connection);
            command.Parameters.AddWithValue("@id", id);

            try
            {
                connection.Open();
                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    var dto = ConvertReaderToObject(reader);
                    if (dto is TaskDTO taskDto)
                        return taskDto;
                }
            }
            catch (Exception ex)
            {
                log.Warn($"SelectById failed: {ex.Message}");
            }

            return null;

        }
        public bool Insert(TaskDTO task)
        {
            using var connection = new SQLiteConnection(_connectionString);
            using var command = new SQLiteCommand(@"
            INSERT INTO Tasks 
            (CreationDate, Title, Description, DueDate, AssigneeEmail, BoardId, ColumnOrdinal) 
            VALUES (@cd, @title, @desc, @dd, @email, @board, @column);", connection);

            command.Parameters.AddWithValue("@cd", task.CreationDate.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@title", task.Title);
            command.Parameters.AddWithValue("@desc", task.Description);
            command.Parameters.AddWithValue("@dd", task.DueDate.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@email", task.Assignee);
            command.Parameters.AddWithValue("@board", task.BoardId);
            command.Parameters.AddWithValue("@column", task.ColumnOrdinal);

            try
            {
                connection.Open();
                int res = command.ExecuteNonQuery();
                task.Id = (int)connection.LastInsertRowId;
                log.Info($"Task inserted: Id={task.Id}, Title={task.Title}, Assignee={task.Assignee}");
                return res > 0;
            }
            catch (Exception ex)
            {
                log.Warn($"Insert failed for Task Title={task.Title}: {ex.Message}");
                return false;
            }
        }

        public bool Update(TaskDTO task)
        {
            bool success1 = Update(task.Id, "Title", task.Title);
            bool success2 = Update(task.Id, "Description", task.Description);
            bool success3 = Update(task.Id, "DueDate", task.DueDate.ToString("yyyy-MM-dd HH:mm:ss"));
            bool success4 = Update(task.Id, "AssigneeEmail", task.Assignee);
            bool success5 = Update(task.Id, "BoardId", task.BoardId);
            bool success6 = Update(task.Id, "ColumnOrdinal", task.ColumnOrdinal);

            if (success1 && success2 && success3 && success4 && success5 && success6)
                log.Info($"Task updated: Id={task.Id}, Title={task.Title}, Assignee={task.Assignee}, Column={task.ColumnOrdinal}");
            else
                log.Warn($"Task update incomplete (Id={task.Id}) - Fields Success: T={success1}, D={success2}, DD={success3}, AE={success4}, B={success5}, C={success6}");

            return success1 && success2 && success3 && success4 && success5 && success6;
        }

        public bool DeleteAll()
        {
            using var connection = new SQLiteConnection(_connectionString);
            using var command = new SQLiteCommand("DELETE FROM Tasks;", connection);

            try
            {
                connection.Open();
                command.ExecuteNonQuery();
                log.Info("All tasks deleted.");
                return true;
            }
            catch (Exception ex)
            {
                log.Warn($"TaskDalController: DeleteAll failed — {ex.Message}");
                return false;
            }

        }
    }

}
