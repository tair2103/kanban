using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using IntroSE.Kanban.Backend.BuisnessLayer;
using System.Data.SQLite;
using log4net;

[assembly: InternalsVisibleTo("BackendTests")]

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    internal class TaskService
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(TaskService));
        public TaskBL _current { get; set; }  

        public TaskService(TaskBL current)
        {
            _current = current;
        }

       

        public string EditTask(string email, string newTitle, string newDescription, DateTime newDueDate, int id)
        {
            log.Info($"User {email} requested to edit task {id}");
            Response res;
            try
            {
                TaskBL task = _current.EditTask(email, newTitle, newDescription, newDueDate, id);
                TaskSL output = new TaskSL(task);
                res = new Response(output);
                log.Info($"Task {id} edited successfully by user {email}");
                return res.ToJson();
            }
            catch (Exception ex)
            {
                res = new Response(ex.Message);
                log.Warn($"Failed to edit task {id} by user {email}: {ex.Message}");
                return res.ToJson();
            }
        }

        public string EditDate(string email, int id, DateTime newDueDate)
        {
            log.Info($"User {email} requested to edit due date of task {id}");
            Response res;
            if (Authentication.IsLoggedIn(email))
            {
                try
                {
                    TaskBL task = _current.EditDate(id, newDueDate);
                    TaskSL output = new TaskSL(task);
                    res = new Response(output);
                    log.Info($"Due date of task {id} updated successfully by user {email}");
                    return res.ToJson();
                }
                catch (Exception ex)
                {
                    res = new Response(ex.Message);
                    log.Warn($"Failed to edit due date of task {id} by user {email}: {ex.Message}");
                    return res.ToJson();
                }
            }
            res = new Response("The user is not logged in");
            log.Warn($"EditDate failed: user {email} is not logged in");
            return res.ToJson();

        }

        public string EditTitle(string email, int id, string title)
        {
            log.Info($"User {email} requested to edit title of task {id}");
            Response res;
            if (Authentication.IsLoggedIn(email))
            {
                try
                {
                    TaskBL task = _current.EditTitle(id, title);
                    TaskSL output = new TaskSL(task);
                    res = new Response(output);
                    log.Info($"Title of task {id} updated successfully by user {email}");
                    return res.ToJson();
                }
                catch (Exception ex)
                {
                    res = new Response(ex.Message);
                    log.Warn($"Failed to edit title of task {id} by user {email}: {ex.Message}");
                    return res.ToJson();
                }
            }
            res = new Response("The user is not logged in");
            log.Warn($"EditTitle failed: user {email} is not logged in");
            return res.ToJson();
        }

        public string EditDescription(string email, int id, string desc)
        {
            log.Info($"User {email} requested to edit description of task {id}");
            Response res;
            if (Authentication.IsLoggedIn(email))
            {
                try
                {
                    TaskBL task = _current.EditDescription(id, desc);
                    TaskSL output = new TaskSL(task);
                    res = new Response(output);
                    log.Info($"Description of task {id} updated successfully by user {email}");
                    return res.ToJson();
                }
                catch (Exception ex)
                {
                    res = new Response(ex.Message);
                    log.Warn($"Failed to edit description of task {id} by user {email}: {ex.Message}");
                    return res.ToJson();
                }
            }
            res = new Response("The user is not logged in");
            log.Warn($"EditDescription failed: user {email} is not logged in");
            return res.ToJson();

        }

        
    }
}
