using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using IntroSE.Kanban.Backend.ServiceLayer;

[assembly: InternalsVisibleTo("BackendTests")]


namespace IntroSE.Kanban.Backend.BuisnessLayer
{
    internal class TasksListBL
    {
        //public BoardBL _boardBL { get; set; }
        public LinkedList<TaskBL> _list { get; set; }
        public string name { get; set; }
        public int _capacity { get; private set; }

        private int size;

        private int id;

        public TasksListBL(string name)
        {
            _list = new LinkedList<TaskBL>();
            this.name = name;
            this.size = 0;
            this._capacity = -1;
            if (name == "Back Log")
                id = 0;
            else if (name == "In Progress")
                id = 1;
            else if (name == "Done")
                id = 2;
        }

        public TasksListBL(int id)
        {
            _list = new LinkedList<TaskBL>();
            if (id == 0)
                name = "Back Log";
            else if (id == 1)
                name = "In Progress";
            else if (id == 2)
                name = "Done";
            this.size = 0;
            this._capacity = -1;
            this.id = id;
        }

        public TaskBL AddTask(TaskBL taskBL)
        {
            if (size >= _capacity && _capacity != -1)
            {
                throw new Exception("No more room");
            }
            if (string.IsNullOrWhiteSpace(taskBL._title))
            {
                throw new Exception("Empty title");
            }
            
            _list.AddLast(taskBL);
            size++;
            return taskBL;
        }

        public bool AdvanceTask(TaskBL task)
        {
            if (size >= _capacity && _capacity != -1)
            {
                return false;
            }

            _list.AddLast(task);
            size++;
            return true;
        }

        public TaskBL DeleteTask(TaskBL task)
        {
            if (_list.Contains(task))
            {
                _list.Remove(task);
                size--;
                return task;
            }
            else
            {
                throw new Exception("Task is no in list");
            }
        }

        public int LimitColumn(int n)
        {
            if(n >= -1 && n != 0)
            {
                this._capacity = n;
                return n;
            }
            throw new Exception("Limit cannot be negative");
        }

        public int GetCapacity()
        {
            return _capacity;
        }

        public string GetName()
        {
            return name;
        }

   
        public TaskBL GetTask(int taskID)
        {
            foreach (TaskBL taskBL in _list)
            {
                if(taskBL._id == taskID)
                    return taskBL;
            }
            return null;
        }

    }
}