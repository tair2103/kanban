using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using IntroSE.Kanban.Backend.BuisnessLayer;

[assembly: InternalsVisibleTo("BackendTests")]

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    internal class BoardSL
    {
        public string name { get; set; }
        public int id { get; set; }
        public TasksListBL backLog { get; set; }
        public TasksListBL inProgress { get; set; }
        public TasksListBL done { get; set; }


        public BoardSL(BoardBL boardBL)
        {
            name = boardBL._name;
            id = boardBL._id;
            backLog = boardBL._backLog;
            inProgress = boardBL._inProgress;
            done = boardBL._done;
        }

/*        public TasksListBL GetListByName(string name)
        {
            try
            {
                return boardBL.GetListByName(name);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public TasksListBL GetListByID(int id )
        {
            try
            {
                return boardBL.GetListById(id);
            }
            catch (Exception ex) 
            { 
                return null;
            }
            
        }

        public string GetInProgress()
        {
            try
            {
                Response res = new Response(boardBL.GetInProgress()._list);
                return res.ToJson();
            }
            catch (Exception e)
            {
                return new Response(e.Message).ToJson();
            }
            
        }


        public string GetColumn(string email, int id)
        {
            if (Authentication.IsLoggedIn(email))
            {
                try
                {
                    TasksListBL tasks = boardBL.GetListById(id);
                    LinkedList<TaskBL> list = tasks._list;
                    LinkedList < TaskSL > output = new LinkedList<TaskSL>();
                    foreach (TaskBL task in list) 
                    {
                        TaskSL t = new TaskSL(task);
                        output.AddLast(t);
                    }
                    Response res = new Response(output);
                    return res.ToJson();
                }
                catch (Exception e)
                {
                    return new Response(e.Message).ToJson();
                }
            }
            return (new Response("user not logged in")).ToJson();
        }


        public string AddTask(string email, TaskBL task, int columnID)
        {
            if (Authentication.IsLoggedIn(email))
            {
                try
                {
                    TaskBL taskBL = boardBL.AddTask(task, columnID);
                    TaskSL output = new TaskSL(taskBL);
                    Response res = new Response(output);
                    return res.ToJson();
                }
                catch (Exception e)
                {
                    return new Response(e.Message).ToJson();
                }
            }
            return (new Response("user not logged in")).ToJson();
        }


        public string AdvanceTask(string email, int taskID, int cloumnID)
        {
            if (Authentication.IsLoggedIn(email))
            {
                try
                {
                    TaskBL task = boardBL.AdvanceTask(taskID, cloumnID);
                    TaskSL output = new TaskSL(task);
                    Response res = new Response(output);
                    return res.ToJson();
                }
                catch (Exception e)
                {
                    return new Response(e.Message).ToJson();
                }
            }
            return (new Response("user not logged in")).ToJson();

        }


        public string GetColumnName(string email, int columnID)
        {
            if (Authentication.IsLoggedIn(email))
            {
                try
                {
                    string output = boardBL.GetColumnName(columnID);
                    Response res = new Response(output);
                    return res.ToJson();
                }
                catch (Exception e)
                {
                    return new Response(e.Message).ToJson();
                }
            }
            return (new Response("user not logged in")).ToJson();

        }*/
    }
}
