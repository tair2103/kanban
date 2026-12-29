using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SQLite;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using IntroSE.Kanban.Backend.DataAccessLayer;
using IntroSE.Kanban.Backend.DataAccessLayer.DTOs;
using IntroSE.Kanban.Backend.ServiceLayer;
using log4net;

[assembly: InternalsVisibleTo("BackendTests")]

namespace IntroSE.Kanban.Backend.BuisnessLayer
{
    internal class BoardFacade
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(BoardFacade));

        private readonly Dictionary<int, BoardBL> _boards; 

        public BoardFacade()
        {
            this._boards = new Dictionary<int, BoardBL>();
            try
            {
                LoadAllBoards();
                log.Info($"BoardFacade initialized with {_boards.Count} boards.");
            }
            catch (Exception ex)
            {
                log.Error("Failed to initialize BoardFacade", ex);
                //keep going with an empty boards dictionary
            }

        }

        private void LoadAllBoards()
        {
            var controller = new BoardDalController();
            var boardDTOs = controller.SelectAll();

            foreach (var dto in boardDTOs)
            {
                var board = new BoardBL(dto.Name, dto.Id, dto.Owner);
                _boards[dto.Id] = board;
            }
        }

        private BoardBL GetBoardByNameForUser(string email, string boardName)
        {
            if (string.IsNullOrWhiteSpace(boardName))
            {
                log.Warn($"Board name cannot be empty");
                throw new Exception("Board name cannot be empty");
            }
                

            var boardUsersDal = new BoardUsersDalController();
            int? boardId = boardUsersDal.GetBoardIdByNameForUser(email, boardName.ToLower());

            if (boardId == null)
            {
                log.Warn($"Board '{boardName}' not found for user '{email}'");
                throw new Exception($"Board '{boardName}' not found for user '{email}'");
            }
                

            if (!_boards.ContainsKey(boardId.Value))
            {
                log.Warn($"Board with ID {boardId.Value} not found in memory");
                throw new Exception($"Board with ID {boardId.Value} not found in memory");
            }
                

            return _boards[boardId.Value];
        }

        public BoardBL CreateBoard(string email, string name)
        {
            if (Authentication.IsLoggedIn(email))
            {
                if (string.IsNullOrWhiteSpace(name))
                    throw new Exception("not a valid name");

                name.ToLower();

                var boardUsersDal = new BoardUsersDalController();
                if (boardUsersDal.DoesUserHaveBoardWithName(email, name))
                {
                    log.Warn("User already has a board with this name");
                    throw new Exception("User already has a board with this name");
                }
                    

                var dto = new BoardDTO(name, email);
                var controller = new BoardDalController();
                bool saved = controller.Insert(dto);

                if (!saved)
                {
                    log.Warn("failed to save the board to the DB");
                    throw new Exception("failed to save the board to the DB");
                }
                    

                BoardBL newBoard = new BoardBL(dto.Name, dto.Id, dto.Owner);
                
                controller.AddUserToBoard(dto.Id, email);
                UserBL user = UserFacade.GetUser(email);

                if (user != null)
                {
                    user.myBoards.AddLast(newBoard);
                    log.Info($"Board {dto.Name} added to user {email}'s board list.");
                }
                else
                {
                    log.Warn($"User {email} not found when adding board {dto.Name} to their list.");
                }
                if (!_boards.ContainsKey(dto.Id))
                {
                    _boards.Add(dto.Id, newBoard);
                    return newBoard;
                }
                else
                {
                    log.Warn($"Board with ID {dto.Id} already exists in memory");
                    throw new Exception($"Board with ID {dto.Id} already exists in memory");
                }
            }
            else
            {
                log.Warn("The user is not logged in");
                throw new Exception("The user is not logged in");
            }
                
        }

        public bool DeleteBoard(string email, string name)
        {
            if (Authentication.IsLoggedIn(email))
            {
                var board = _boards.Values.FirstOrDefault(b => b._name == name && b.owner == email);

                if (board == null) 
                {
                    log.Warn("Board not found or you are not the owner");
                    throw new Exception("Board not found or you are not the owner");
                }
                int boardId = board._id;

                // Delete all tasks associated with this board
                var taskController = new TaskDalController();
                var taskDTOs = taskController.SelectByBoardId(boardId);
                foreach (var task in taskDTOs)
                {
                    taskController.Delete(task);
                }

                new BoardDalController().Delete(boardId);

                if (_boards.ContainsKey(boardId))
                {
                    _boards.Remove(boardId);
                    return true;
                }

                else
                {
                    log.Warn("Board already removed from memory");
                    throw new Exception("Board already removed from memory");
                }

            }
            throw new Exception("The user is not logged in");
        }

        
        public BoardBL GetBoardByName(string name)
        {
            foreach (var board in _boards.Values)
            {
                if (board._name == name)
                    return board;
            }
            return null;
        }

        public BoardBL GetBoardById(int boardId)
        {
            return _boards.ContainsKey(boardId) ? _boards[boardId] : null;
        }

        public string GetBoardName(int boardId)
        {
            if (_boards.ContainsKey(boardId))
            {
                return _boards[boardId]._name;
            }
            else
            {
                throw new Exception("Board not found");
            }
        }
        public TaskBL AddTask(string email, string boardName, string title, string description, DateTime dueDate)
        {
            if (!Authentication.IsLoggedIn(email))
            {
                log.Warn("the user id not logged in");
                throw new Exception("The user is not logged in");
            }

            BoardBL board = GetBoardByNameForUser(email, boardName);

            if (board == null)
            {
                log.Warn("Board not found");
                throw new Exception("Board not found");
            }

            if (!board.users.Contains(email))
            {
                log.Warn("You are not a member of this board");
                throw new Exception("You are not a member of this board");
            }
                

            if (string.IsNullOrWhiteSpace(title))
            {
                log.Warn("Title cannot be empty");
                throw new Exception("Title cannot be empty");
            }

            if (dueDate < DateTime.Now)
            {
                log.Warn("Due date cannot be in the past");
                throw new Exception("Due date cannot be in the past");
            }

            var dto = new TaskDTO(DateTime.Now, title, description, dueDate, email, board._id, 0);
            var controller = new TaskDalController();
            bool inserted = controller.Insert(dto);

            if (!inserted)
            {
                log.Warn("Failed to save the task to the DB");
                throw new Exception("Failed to save the task to the DB");
            }
            TaskBL newTask = new TaskBL(dto.Id, dto.CreationDate, dto.Title, dto.Description, dto.DueDate);
            newTask.assignee = dto.Assignee;

            return board.AddTask(newTask, 0);

        }


        public TaskBL AdvanceTask(string email, string boardName, int columnOrdinal, int taskId)
        {
            if(!Authentication.IsLoggedIn(email))
            {
                throw new Exception("The user is not logged in");
            }

            BoardBL board = GetBoardByNameForUser(email, boardName);

            if (board == null)
            {

                log.Warn("Board not found");
                throw new Exception("Board not found");
            }

            if (!board.users.Contains(email))
            {
                log.Warn("You are not a member of this board");
                throw new Exception("You are not a member of this board");
            }

            TaskDalController taskController = new TaskDalController();
            TaskDTO taskDTO = taskController.SelectById(taskId);

            if (taskDTO == null)
            {
                log.Warn("Task does not exist");
                throw new Exception("Task does not exist");
            }
                

            if (taskDTO.BoardId != board._id)
            {
                log.Warn("Task does not belong to this board");
                throw new Exception("Task does not belong to this board");
            }
                

            if (taskDTO.Assignee != email)
            {
                log.Warn("Only the assignee can move this task");
                throw new Exception("Only the assignee can move this task");
            }
                

            if (!((columnOrdinal == 0 && taskDTO.ColumnOrdinal == 0) ||
                  (columnOrdinal == 1 && taskDTO.ColumnOrdinal == 1)))
            {
                log.Warn("Invalid task movement");
                throw new Exception("Invalid task movement");
            }
                

            TaskBL taskBL = board.AdvanceTask(taskId, columnOrdinal);
        
            taskDTO.ColumnOrdinal = columnOrdinal + 1;
            bool updated = taskController.Update(taskDTO);
            if (!updated)
            {
                log.Warn("Task column update in DB failed");
                throw new Exception("Task column update in DB failed");
            }
                

            return taskBL;
        }


        public TaskBL DeleteTask(string email, string boardName, int columnOrdinal, int taskId)
        {
            if (!Authentication.IsLoggedIn(email))
            {
                log.Warn("User is not logged in");
                throw new Exception("User is not logged in");
            }
                

            BoardBL board = GetBoardByNameForUser(email, boardName);
            if (board == null)
            {
                log.Warn("Board not found");
                throw new Exception("Board not found");
            }
                

            if (columnOrdinal < 0 || columnOrdinal > 2)
            {
                log.Warn("Invalid column ordinal. Must be 0, 1, or 2");
                throw new Exception("Invalid column ordinal. Must be 0, 1, or 2");
            }
                

            TasksListBL column = board.GetListById(columnOrdinal);
            TaskBL task = column.GetTask(taskId);

            if (task == null)
            {
                log.Warn("Task does not exist in this column");
                throw new Exception("Task does not exist in this column");
            }
                

            if (task.assignee != email)
            {
                log.Warn("Only the assignee can delete this task");
                throw new Exception("Only the assignee can delete this task");
            }
                

            column.DeleteTask(task);
            bool deleted = new TaskDalController().Delete(task._id);
            if (!deleted)
            {
                log.Warn("Task deletion in DB failed");
                throw new Exception("Task deletion in DB failed");
            }
                
            return task;
        }

        public TaskBL EditTaskDescription(string email, string boardName, int columnOrdinal, int taskId, string description)
        {
            if (!Authentication.IsLoggedIn(email))
                throw new Exception("User is not logged in");

            BoardBL board = GetBoardByNameForUser(email, boardName);
            if (board == null)
                throw new Exception("Board not found");

            if (!board.users.Contains(email))
                throw new Exception("User is not a member of this board");

            TasksListBL column = board.GetListById(columnOrdinal);
            TaskBL task = column.GetTask(taskId);

            if (task == null)
                throw new Exception("Task not found in this column");

            if (task.assignee != email)
                throw new Exception("Only the assignee can edit this task");

            task.EditDescription(taskId, description);

            bool updated = new TaskDalController().Update(task._id, "Description", description);
            if (!updated)
                throw new Exception("Task description update in DB failed");

            return task;

        }


        public TaskBL EditTaskTitle(string email, string boardName, int columnOrdinal, int taskId, string title)
        {
            if (!Authentication.IsLoggedIn(email))
                throw new Exception("User is not logged in");

            BoardBL board = GetBoardByNameForUser(email, boardName);
            if (board == null)
                throw new Exception("Board not found");

            if (!board.users.Contains(email))
                throw new Exception("User is not a member of this board");

            TasksListBL column = board.GetListById(columnOrdinal);
            TaskBL task = column.GetTask(taskId);

            if (task == null)
                throw new Exception("Task not found in this column");

            if (task.assignee != email)
                throw new Exception("Only the assignee can edit this task");

            task.EditTitle(taskId, title);

            bool updated = new TaskDalController().Update(task._id, "Title", title);
            if (!updated)
                throw new Exception("Task title update in DB failed");

            return task;


        }


        public TaskBL EditTaskDueDate(string email, string boardName, int columnOrdinal, int taskId, DateTime dueDate)
        {
            if (!Authentication.IsLoggedIn(email))
                throw new Exception("User is not logged in");

            BoardBL board = GetBoardByNameForUser(email, boardName);
            if (board == null)
                throw new Exception("Board not found");

            if (!board.users.Contains(email))
                throw new Exception("User is not a member of this board");

            TasksListBL column = board.GetListById(columnOrdinal);
            TaskBL task = column.GetTask(taskId);

            if (task == null)
                throw new Exception("Task not found in this column");

            if (task.assignee != email)
                throw new Exception("Only the assignee can edit this task");

            task.EditDate(taskId, dueDate);

            bool updated = new TaskDalController().Update(task._id, "DueDate", dueDate);
            if (!updated)
                throw new Exception("Task due date update in DB failed");

            return task;

        }


        //this is the milestone 1 version of this function, now its in userService

        //public LinkedList<TaskSL> GetInProgress(string email)
        //{
        //    if (!tasksIds.ContainsKey(email))
        //    {
        //        throw new Exception("email does not exist");
        //    }
        //    if (!tasksIds[email].ContainsKey(1))
        //    {
        //        throw new Exception("No InProgress tasks found");
        //    }
        //    if (!Authentication.IsLoggedIn(email))
        //    {
        //        throw new Exception("user not logged in");
        //    }
        //    LinkedList<TaskSL> list = new LinkedList<TaskSL>();
        //    foreach(TaskBL task in tasksIds[email][1])
        //    {
        //        TaskSL newTask = new TaskSL(task);
        //        list.AddLast(newTask);  
        //    }
        //    return list;
        //}


        public string GetColumnName(int columnOrdinal)
        {
            return columnOrdinal switch
            {
                0 => "Backlog",
                1 => "In Progress",
                2 => "Done",
                _ => throw new Exception("Invalid column ordinal")
            };


        }

        public string TransferOwnership(string email, string newOwner, string boardName)
        {
            if (string.IsNullOrWhiteSpace(newOwner) || string.IsNullOrWhiteSpace(email))
                throw new Exception("email cannot be empty");

            if (string.IsNullOrEmpty(boardName))
                throw new Exception("board name cannot be empty");

            if (!Authentication.IsLoggedIn(email))
                throw new Exception("The user is not logged in");

            BoardBL board = GetBoardByNameForUser(email, boardName);
            if (board == null)
                throw new Exception("Board not found");

            if (board.owner != email)
                throw new Exception("Only the board owner can transfer ownership");

            if (email == newOwner)
                throw new Exception("You are already the owner");

            if (!board.users.Contains(newOwner))
                throw new Exception("The new owner is not a member of the board");

            bool updated = new BoardDalController().Update(board._id, "Owner", newOwner);
            if (!updated)
                throw new Exception("Board ownership update failed in DB");

            return board.TransferOwnership(email, newOwner);

        }
        

        public TaskBL AssignTask(string email, string boardName, int columnOrdinal, int taskID, string emailAssignee)
        {
            if (string.IsNullOrWhiteSpace(emailAssignee) || string.IsNullOrWhiteSpace(email))
                throw new Exception("email cannot be empty");

            if (string.IsNullOrEmpty(boardName))
                throw new Exception("board name cannot be empty");
            
            if (!Authentication.IsLoggedIn(email))
                throw new Exception("The user is not logged in");

            if (columnOrdinal == 2)
                throw new Exception("task is already done");

            BoardBL board = GetBoardByNameForUser(email, boardName);

            if (board == null)
                throw new Exception("Board not found");

            if (! board.users.Contains(email))
                throw new Exception("the user is not a member of the board");

            if (!board.users.Contains(emailAssignee))
                throw new Exception("the assignee is not a member of the board");

            TasksListBL column = board.GetListById(columnOrdinal);
            TaskBL task = column.GetTask(taskID);

            if (task == null)
                throw new Exception("Task does not exist in this column");

            task.AssignTask(email, emailAssignee);

            bool updated = new TaskDalController().Update(task._id, "Assignee", task.assignee);
            if (!updated)
                throw new Exception("Failed to update assignee in DB");

            return task;
        }

        public void LimitColumn(string email, string boardName, int columnOrdinal, int limit)
        {
            BoardBL board = GetBoardByNameForUser(email, boardName);
            if (board == null)
                throw new Exception("Board not found");

            if (!board.users.Contains(email))
                throw new Exception("You are not a member of this board");

            if(columnOrdinal < 0 || columnOrdinal > 2)
                throw new Exception("Invalid column ordinal. Must be 0, 1, or 2");

            TasksListBL column = board.GetListById(columnOrdinal);

            if (column == null)
                throw new Exception("Column does not exist");

            column.LimitColumn(limit);
        }

        public TasksListBL GetColumn(string email, string boardName, int columnOrdinal)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(boardName))
            {
                log.Warn("Email and board name cannot be empty");
                throw new Exception("Email and board name cannot be empty");
            }

            if (!Authentication.IsLoggedIn(email))
            {
                log.Warn("The user is not logged in");
                throw new Exception("The user is not logged in");
            }
                

            if (columnOrdinal < 0 || columnOrdinal > 2)
            {
                log.Warn("Invalid column ordinal. Must be 0, 1, or 2");
                throw new Exception("Invalid column ordinal. Must be 0, 1, or 2");
            }
                

            BoardBL board = GetBoardByNameForUser(email, boardName);

            if (board == null)
            {
                log.Warn("Board " + boardName + "not found for uise " + email);
                throw new Exception("Board not found");
            }
                

            TasksListBL column = board.GetListById(columnOrdinal);

            if (column == null)
            {
                log.Warn("Column not found");
                throw new Exception("Column not found");
            }
                

            return column;
        }

        public int GetColumnLimit(string email, string boardName, int columnOrdinal)
        {
            TasksListBL column = GetColumn(email, boardName, columnOrdinal);
            return column._capacity;
        }

        public void LoadData()
        {
                List<BoardDTO> boards = new BoardDalController().SelectAll();

                foreach (BoardDTO dto in boards)
                {
                    BoardBL board = new BoardBL(dto.Name, dto.Id, dto.Owner);
                    _boards[dto.Id] = board;
                }
        }


        public void DeleteData()
        {
            new TaskDalController().DeleteAll();  
            new BoardDalController().DeleteAll(); 
            new BoardUsersDalController().DeleteAll();
            _boards.Clear();
        }
    }
}
