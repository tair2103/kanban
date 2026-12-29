using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.DataAccessLayer;
using IntroSE.Kanban.Backend.DataAccessLayer.DTOs;
using IntroSE.Kanban.Backend.ServiceLayer;
[assembly: InternalsVisibleTo("BackendTests")]

namespace IntroSE.Kanban.Backend.BuisnessLayer
{
    internal class BoardBL
    {
        public string _name { get; set; }
        public int _id { get; set; }
        public TasksListBL _backLog { get; set; }
        public TasksListBL _inProgress { get; set; }
        public TasksListBL _done { get; set; }
        public string owner { get; set; }

        public LinkedList<string> users { get; set; }

        public BoardBL(string name, int id, string owner)
        {
            this._name = name;
            this._id = id;
            this.owner = owner;

            this._backLog = new TasksListBL("Back Log");
            this._inProgress = new TasksListBL("In Progress");
            this._done = new TasksListBL("Done");
            
            users = new LinkedList<string>();

            LoadUsers();
            LoadTasks();
        }

        private void LoadUsers()
        {
            var controller = new BoardDalController();
            var emails = controller.GetUsersForBoard(_id);

            foreach (var email in emails)
                users.AddLast(email);

            if (!users.Contains(owner)) 
                users.AddFirst(owner);
        }

        private void LoadTasks()
        {
            var controller = new TaskDalController();
            var taskDTOs = controller.SelectByBoardId(_id);

            foreach (var dto in taskDTOs)
            {
                var task = new TaskBL(dto.Id, dto.CreationDate, dto.Title, dto.Description, dto.DueDate);
                task.assignee = dto.Assignee;
                switch (dto.ColumnOrdinal)
                {
                    case 0: _backLog.AddTask(task); break;
                    case 1: _inProgress.AddTask(task); break;
                    case 2: _done.AddTask(task); break;
                }
            }
        }

        public TasksListBL GetListByName(string name)
        {
            if (name == "Back Log")
            {
                return this._backLog;
            }
            else if (name == "In Progress")
            {
                return this._inProgress;
            }
            else if (name == "Done")
            {
                return this._done;
            }
            throw new Exception("not a valid column");
        }

        public TasksListBL GetListById(int id)
        {
            if (id == 0)
            {
                return this._backLog;
            }
            else if (id == 1)
            {
                return this._inProgress;
            }
            else if (id == 2)
            {
                return this._done;
            }
            throw new Exception("Not a valid column");
        }

        public TasksListBL GetInProgress()
        {
            return _inProgress;
        }

        public TaskBL AddTask(TaskBL task, int columnID)
        {
            if (columnID == 0)
            {
                return _backLog.AddTask(task);

            }
            else if (columnID == 1)
            {
                return _inProgress.AddTask(task);

            }
            else if (columnID == 2)
            {
                return _done.AddTask(task);

            }
            throw new Exception("Not a valid column");
        }

        public TaskBL AdvanceTask(int taskID, int columnID)
        {
            if (columnID == 0)
            {
                TaskBL task = _backLog.GetTask(taskID);
                bool added = _inProgress.AdvanceTask(task);
                if (!added)
                    throw new Exception("No more room in 'In Progress' column");

                _backLog.DeleteTask(task);
                return task;
            }
            else if (columnID == 1)
            {
                TaskBL task = _inProgress.GetTask(taskID);
                bool added = _done.AdvanceTask(task);
                if (!added)
                    throw new Exception("No more room in 'Done' column");

                _inProgress.DeleteTask(task);
                return task;
            }
            throw new Exception("Not a valid column");
        }


        public string GetColumnName(int columnID)
        {
            if (columnID == 0)
            {
                return _backLog.name;
            }
            else if (columnID == 1)
            {
                return _inProgress.name;
            }
            else if (columnID == 2)
            {
                return _done.name;

            }
            throw new Exception("not a valid column");
        }

        public string TransferOwnership(string email, string newOwner)
        {
            if (email != owner)
                throw new Exception("Only the owner can change ownership");
            if (email == newOwner)
                throw new Exception("You are already the owner");
            if (!users.Contains(newOwner))
                throw new Exception("the new owner is not a member of the board");
            owner = newOwner;
            return owner;
        }
    }
}
