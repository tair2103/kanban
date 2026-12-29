using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using IntroSE.Kanban.Backend.BuisnessLayer;
using System.Data.SQLite;
using Microsoft.VisualBasic;
using log4net;

[assembly: InternalsVisibleTo("BackendTests")]

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    internal class BoardService
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(BoardService));
        public BoardFacade _boardFacade { get; set; }

        public BoardService()
        {
            this._boardFacade = new BoardFacade();
        }

        public string CreateBoard(string email, string name)
        {
            log.Info($"User {email} requested to create board '{name}'");
            Response res;
            try
            {
                BoardBL board = _boardFacade.CreateBoard(email, name);
                BoardSL boardSL = new BoardSL(board);
                res = new Response(boardSL);
                log.Info($"Board '{name}' created successfully for user {email}");
                return res.ToJson();
            }
            catch (Exception ex)
            {
                res = new Response(ex.Message);
                log.Warn($"Failed to create board '{name}' for user {email}: {ex.Message}");
                return res.ToJson();
            }
        }

        public string DeleteBoard(string email, string name)
        {
            log.Info($"User {email} requested to delete board '{name}'");
            Response res;
            try
            {
                bool success = _boardFacade.DeleteBoard(email, name);
                if (success)
                {
                    res = new Response(success);
                    log.Info($"Board '{name}' deleted successfully for user {email}");
                    return res.ToJson();
                }
                res = new Response("could not delete");
                log.Warn($"Failed to delete board '{name}' for user {email}");
                return res.ToJson();

            }
            catch (Exception ex)
            {
                res = new Response(ex.Message);
                log.Warn($"Failed to delete board '{name}' for user {email}: {ex.Message}");
                return res.ToJson();
            }

        }

        /*public string GetInProgress(string email)
        {
            log.Info($"User {email} requested to retrieve in-progress tasks");
            try
            {
                LinkedList<TaskSL> list = _boardFacade.GetInProgress(email);
                Response response = new Response(list);
                log.Info($"In-progress tasks retrieved successfully for user {email}");
                return response.ToJson();
            }
            catch(Exception ex)
            {
                log.Warn($"Failed to retrieve in-progress tasks for user {email}: {ex.Message}");
                return new Response(ex.Message).ToJson();
            }
        }*/

        public string AddTask(string email, string boardName, string title, string description, DateTime dueDate)
        {
            log.Info($"User {email} requested to add task '{title}' to board '{boardName}'");
            try
            {
                TaskBL Task = _boardFacade.AddTask(email, boardName, title, description, dueDate);
                TaskSL output = new TaskSL(Task);
                log.Info($"Task '{title}' added to board '{boardName}' for user {email}");
                return new Response(output).ToJson();
            }
            catch (Exception e)
            {
                log.Warn($"Failed to add task '{title}' to board '{boardName}' for user {email}: {e.Message}");
                return new Response(e.Message).ToJson();
            }
        }

        public string AdvanceTask(string email, string boardName, int columnOrdinal, int taskId)
        {
            log.Info($"User {email} requested to move task {taskId} to column {columnOrdinal} on board '{boardName}'");
            try
            {
                TaskBL taskBL = _boardFacade.AdvanceTask(email, boardName, columnOrdinal, taskId);
                TaskSL output = new TaskSL(taskBL);
                log.Info($"Task {taskId} moved successfully to column {columnOrdinal} on board '{boardName}' for user {email}");
                return new Response(output).ToJson(); 
            }
            catch (Exception e)
            {
                log.Warn($"Failed to move task {taskId} to column {columnOrdinal} on board '{boardName}' for user {email}: {e.Message}");
                return new Response(e.Message).ToJson();
            }
        }


        public string DeleteTask(string email, string boardName, int columnOrdinal, int taskId)
        {
            log.Info($"User {email} requested to delete task {taskId} from column {columnOrdinal} on board '{boardName}'");
            try
            {
                TaskBL task = _boardFacade.DeleteTask(email, boardName, columnOrdinal, taskId);
                TaskSL output = new TaskSL(task);
                log.Info($"Task {taskId} deleted successfully from column {columnOrdinal} on board '{boardName}' for user {email}");
                return new Response(output).ToJson();
            }
            catch (Exception e)
            {
                log.Warn($"Failed to delete task {taskId} from column {columnOrdinal} on board '{boardName}' for user {email}: {e.Message}");
                return new Response(e.Message).ToJson();
            }
        }


        public string EditTaskDescription(string email, string boardName, int columnOrdinal, int taskId, string description)
        {
            log.Info($"User {email} requested to edit description of task {taskId} on board '{boardName}'");
            try
            {
                TaskBL task = _boardFacade.EditTaskDescription(email, boardName, columnOrdinal, taskId, description);
                TaskSL output = new TaskSL(task);
                log.Info($"Description of task {taskId} edited successfully on board '{boardName}' for user {email}");
                return new Response(output).ToJson();
            }
            catch (Exception e)
            {
                log.Warn($"Failed to edit description of task {taskId} on board '{boardName}' for user {email}: {e.Message}");
                return new Response(e.Message).ToJson();
            }
        }


        public string EditTaskTitle(string email, string boardName, int columnOrdinal, int taskId, string title)
        {
            log.Info($"User {email} requested to edit title of task {taskId} on board '{boardName}'");
            try
            {
                TaskBL task = _boardFacade.EditTaskTitle(email, boardName, columnOrdinal, taskId, title);
                TaskSL output = new TaskSL(task);
                log.Info($"Title of task {taskId} edited successfully on board '{boardName}' for user {email}");
                return new Response(output).ToJson();
            }
            catch (Exception e)
            {
                log.Warn($"Failed to edit title of task {taskId} on board '{boardName}' for user {email}: {e.Message}");
                return new Response(e.Message).ToJson();
            }
        }


        public string EditTaskDueDate(string email, string boardName, int columnOrdinal, int taskId, DateTime dueDate)
        {
            log.Info($"User {email} requested to edit due date of task {taskId} on board '{boardName}'");
            try
            {
                TaskBL task = _boardFacade.EditTaskDueDate(email, boardName, columnOrdinal, taskId, dueDate);
                TaskSL output = new TaskSL(task);
                log.Info($"Due date of task {taskId} edited successfully on board '{boardName}' for user {email}");
                return new Response(output).ToJson();
            }
            catch (Exception e)
            {
                log.Warn($"Failed to edit due date of task {taskId} on board '{boardName}' for user {email}: {e.Message}");
                return new Response(e.Message).ToJson();
            }
        }



        public string GetColumnName(string email, string boardName, int columnOrdinal)
        {
            log.Info($"User {email} requested to get name of column {columnOrdinal} on board '{boardName}'");
            try
            {
                string output = _boardFacade.GetColumnName(columnOrdinal);
                Response res = new Response((Object)output);
                log.Info($"Column name for column {columnOrdinal} on board '{boardName}' retrieved successfully for user {email}");
                return res.ToJson();
            }
            catch(Exception e)
            {
                log.Warn($"Failed to get name of column {columnOrdinal} on board '{boardName}' for user {email}: {e.Message}");
                return new Response(e.Message).ToJson();    
            }
        }


        public string TransferOwnership(string email, string newOwner, string newBoard)
        {
            log.Info($"User {email} requested to transfer ownership of board '{newBoard}' to {newOwner}");
            try
            {
                string output = _boardFacade.TransferOwnership(email, newOwner, newBoard);
                Response res = new Response((Object)output);
                log.Info($"Ownership of board '{newBoard}' transferred successfully from {email} to {newOwner}");
                return res.ToJson();
            }
            catch( Exception e )
            {
                log.Warn($"Failed to transfer ownership of board '{newBoard}' from {email} to {newOwner}: {e.Message}");
                return new Response(e.Message).ToJson();
            }
        }


        public string AssignTask(string email, string boardName, int columnOrdinal, int taskID, string emailAssignee)
        {
            log.Info($"User {email} requested to assign task {taskID} to {emailAssignee} on board '{boardName}' in column {columnOrdinal}");
            try
            {
                TaskBL task = _boardFacade.AssignTask(email, boardName, columnOrdinal, taskID, emailAssignee);
                Response res = new Response(task);
                log.Info($"Task {taskID} assigned successfully to {emailAssignee} on board '{boardName}' in column {columnOrdinal} by user {email}");
                return res.ToJson();
            }
            catch (Exception e)
            {
                log.Warn($"Failed to assign task {taskID} to {emailAssignee} on board '{boardName}' in column {columnOrdinal} by user {email}: {e.Message}");
                return new Response(e.Message).ToJson();
            }
        }

        public string GetBoardName(int boardId)
        {
            log.Info($"Request to get board name for board ID {boardId}");
            try
            {
                string name = _boardFacade.GetBoardName(boardId);
                log.Info($"Board name for board ID {boardId} retrieved successfully: {name}");
                return new Response((object)name).ToJson();
            }
            catch (Exception ex)
            {
                log.Warn($"Failed to retrieve board name for board ID {boardId}: {ex.Message}");
                return new Response(ex.Message).ToJson();
            }
        }

        public string GetColumn(string email, string boardName, int columnOrdinal)
        {
            log.Info($"User {email} requested to get column {columnOrdinal} on board '{boardName}'");
            try
            {
                TasksListBL column = _boardFacade.GetColumn(email, boardName, columnOrdinal);
                TasksListSL columnSL = new TasksListSL(column);
                LinkedList<TaskSL> tasks = columnSL._list;
                log.Info($"Column {columnOrdinal} on board '{boardName}' retrieved successfully for user {email}");
                return new Response(tasks).ToJson();
            }

            catch (Exception ex)
            {
                log.Warn($"Failed to retrieve column {columnOrdinal} on board '{boardName}' for user {email}: {ex.Message}");
                return new Response(ex.Message).ToJson();
            }
        }

        public string GetColumnLimit(string email, string boardName, int columnOrdinal)
        {
            log.Info($"User {email} requested to get limit of column {columnOrdinal} on board '{boardName}'");
            try
            {
                int limit = _boardFacade.GetColumnLimit(email, boardName, columnOrdinal);
                log.Info($"Limit for column {columnOrdinal} on board '{boardName}' retrieved successfully for user {email}: {limit}");
                return new Response(limit).ToJson();
            }
            catch (Exception ex)
            {
                log.Warn($"Failed to retrieve limit for column {columnOrdinal} on board '{boardName}' for user {email}: {ex.Message}");
                return new Response(ex.Message).ToJson();
            }
        }

        public string LimitColumn(string email, string boardName, int columnOrdinal, int limit)
        {
            log.Info($"User {email} requested to set limit {limit} on column {columnOrdinal} in board '{boardName}'");
            Response res;

            try
            {
                _boardFacade.LimitColumn(email, boardName, columnOrdinal, limit);
                res = new Response();
                log.Info($"Limit {limit} set successfully on column {columnOrdinal} in board '{boardName}' by user {email}");
                return res.ToJson();
            }
            catch (Exception ex)
            {
                res = new Response(ex.Message);
                log.Warn($"Failed to set limit on column {columnOrdinal} in board '{boardName}' for user {email}: {ex.Message}");
                return res.ToJson();
            }
        }


        public string LoadData()
        {
            log.Info("Request to load board data");
            try
            {
                _boardFacade.LoadData();
                log.Info("Board data loaded successfully");
                return new Response().ToJson(); 
            }
            catch (Exception ex)
            {
                log.Warn($"Failed to load board data: {ex.Message}");
                return new Response(ex.Message).ToJson();
            }
        }

        public string DeleteData()
        {
            log.Info("Request to delete board data");
            try
            {
                _boardFacade.DeleteData();
                log.Info("Board data deleted successfully");
                return new Response().ToJson();
            }
            catch (Exception ex)
            {
                log.Warn($"Failed to delete board data: {ex.Message}");
                return new Response(ex.Message).ToJson(); 
            }
        }
    }
}
