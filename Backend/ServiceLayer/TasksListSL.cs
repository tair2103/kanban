using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BuisnessLayer;
using System.Data.SQLite;
[assembly: InternalsVisibleTo("BackendTests")]


namespace IntroSE.Kanban.Backend.ServiceLayer
{
    internal class TasksListSL
    {
        public BoardSL boardSL { get; set; }
        public LinkedList<TaskSL> _list { get; set; }
        public TasksListSL(TasksListBL tasks)
        {
           //this.boardSL = new BoardSL(tasks._boardBL);
            this._list = new LinkedList<TaskSL>();
            foreach (TaskBL task in tasks._list)
            {
                _list.AddLast(new TaskSL(task));
            }
        }


        //public string AddTask(string email, string title, string description, DateTime dueDate, int id)
        //{
        //    Response res;
        //    if (Authentication.IsLoggedIn(email))
        //    {
        //        try
        //        {
        //            TaskBL newTask = new TaskBL(id, DateTime.Now, title, description, dueDate);
        //            TaskBL task = _current.AddTask(newTask);
        //            res = new Response(task);
        //            return res.ToJson();
        //        }
        //        catch (Exception ex)
        //        {
        //            res = new Response(ex.Message);
        //            return res.ToJson();
        //        }

        //    }
        //    res = new Response("The user is not logged in");
        //    return res.ToJson();

        //}

        //public string MoveTask(int id)
        //{
        //    Response res;
        //    try
        //    {
        //        TaskBL task = _current.AdvanceTask(id);
        //        TaskSL output = new TaskSL(task);
        //        res = new Response(output);
        //        return res.ToJson();
        //    }
        //    catch (Exception ex)
        //    {
        //        res = new Response(ex.Message);
        //        return res.ToJson();
        //    }
        //}

        //public string DeleteTask(string email, TaskBL task)
        //{
        //    Response res;
        //    if (Authentication.IsLoggedIn(email))
        //    {
        //        try
        //        {
        //            TaskBL taskbl = _current.DeleteTask(task);
        //            res = new Response(taskbl);
        //            return res.ToJson();
        //        }
        //        catch (Exception ex)
        //        {
        //            res = new Response(ex.Message);
        //            return res.ToJson();
        //        }
        //    }
        //    res = new Response("The user is not logged in");
        //    return res.ToJson();
        //}

        //public string LimitColumn(string email, int n)
        //{
        //    Response res;
        //    if (Authentication.IsLoggedIn(email))
        //    {
        //        try
        //        {
        //            int limit = _current.LimitColumn(n);
        //            res = new Response(limit);
        //            return res.ToJson();
        //        }
        //        catch (Exception ex)
        //        {
        //            res = new Response(ex.Message);
        //            return res.ToJson();
        //        }
        //    }
        //    res = new Response("User is not logged in");
        //    return res.ToJson();

        //}

        //public string GetCapacity(string email)
        //{
        //    Response res;
        //    if (Authentication.IsLoggedIn(email))
        //    {
        //        try
        //        {
        //            int limit = _current.GetCapacity();
        //            res = new Response(limit);
        //            return res.ToJson();
        //        }
        //        catch (Exception ex)
        //        {
        //            res = new Response(ex.Message);
        //            return res.ToJson();
        //        }
        //    }
        //    res = new Response("User is not logged in");
        //    return res.ToJson();
        //}

        //public string GetName(string email)
        //{
        //    Response res;
        //    if (Authentication.IsLoggedIn(email))
        //    {
        //        try
        //        {
        //            string name = _current.GetName();
        //            res = new Response(name);
        //            return res.ToJson();
        //        }
        //        catch (Exception ex)
        //        {
        //            res = new Response(ex.Message);
        //            return res.ToJson();
        //        }
        //    }
        //    res = new Response("User is not logged in");
        //    return res.ToJson();
        //}
    }
}
