using IntroSE.Kanban.Backend.DataAccessLayer;
using IntroSE.Kanban.Backend.DataAccessLayer.DTOs;
using IntroSE.Kanban.Backend.ServiceLayer;
using System;
using System.CodeDom;
using System.Collections;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
[assembly: InternalsVisibleTo("BackendTests")]

namespace IntroSE.Kanban.Backend.BuisnessLayer
{
    internal class TaskBL
    {
        public int _id { get; set; }
        public DateTime _creationDate { get; set; }
        public string _title { get; set; }
        public string _description { get; set; }
        public DateTime _dueDate { get; set; }
        public string assignee { get; set; }
        
        public TaskBL(int id, DateTime creationDate, string title, string description, DateTime dueDate)
        {
            this._id = id;
            this._creationDate = creationDate;
            this._title = title;
            this._description = description;
            this._dueDate = dueDate;
            assignee = null;
        }

        public TaskBL(TaskDTO dto)
        {
            _id = dto.Id;
            _creationDate = dto.CreationDate;
            _title = dto.Title;
            _description = dto.Description;
            _dueDate = dto.DueDate;
            assignee = dto.Assignee;
        }

        public TaskBL() { }

        public TaskBL EditTask(string email, string newTitle, string newDescription, DateTime newDueDate, int id)
        {
            this._title = newTitle;
            this._description = newDescription;
            this._dueDate = newDueDate;
            return this;
        }

        public TaskBL EditDate(int id, DateTime newDueDate)
        {
            if(newDueDate >= DateTime.Now)
            {
                this._dueDate = newDueDate;
                return this;
            }
            throw new Exception("cannot update to a duedate in the past");
        }

        public TaskBL EditTitle(int id, string title)
        {
            if(string.IsNullOrWhiteSpace(title))
            {
                throw new Exception("Empty title");
            }
            if(title.Length == 0)
            {
                throw new Exception("Empty title");
            }

            this._title = title;
            return this;
        }

        public TaskBL EditDescription(int id, string description)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                throw new Exception("Empty title");
            }
            if (description.Length == 0)
            {
                throw new Exception("Empty title");
            }
            this._description = description;
            return this;
        }


        public void AssignTask(string email, string emailAssignee)
        {
            if (assignee == null)
                assignee = email;
            else if (assignee == email)
                assignee = emailAssignee;
            else
                throw new Exception("Only the assignee can change an assigned task");
        }


    }
}
