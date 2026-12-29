using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BuisnessLayer;
using IntroSE.Kanban.Backend.ServiceLayer;
using System.Data.SQLite;
using log4net;


[assembly: InternalsVisibleTo("BackendTests")]

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    internal class UserService
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(UserService));

        private readonly UserFacade _userFacade;

        public UserService(UserFacade userFacade) 
        { 
            _userFacade = userFacade;
        }

        public string Login(string email, string password)
        {
            log.Info($"User {email} requested to login");
            try
            {
                UserBL user = _userFacade.Login(email, password);
                UserSL userSL = new UserSL(user);
                Response response = new Response(userSL);
                log.Info($"User {email} logged in successfully");
                return new Response(userSL).ToJson();
            }
            catch (Exception ex)
            {
                log.Warn($"Login failed for user {email}: {ex.Message}");
                return new Response(ex.Message).ToJson();
            }

        }

        public string Register(string email, string password)
        {
            log.Info($"User {email} requested to register");
            try
            {
                UserBL user = _userFacade.Register(email, password);
                UserSL userSL = new UserSL(user);
                log.Info($"User {email} registration completed successfully");
                return new Response(userSL).ToJson();
            }
            catch (Exception ex)
            {
                log.Warn($"Registration failed for user {email}: {ex.Message}");
                return new Response(ex.Message).ToJson();
            }
        }

        public string Logout(string email)
        {
            log.Info($"User {email} requested to logout");
            try
            {
                UserBL user = _userFacade.Logout(email);
                UserSL userSL = new UserSL(user);
                log.Info($"User {email} logged out successfully");
                return new Response(userSL).ToJson();
            }
            catch (Exception ex)
            {
                log.Warn($"Logout failed for user {email}: {ex.Message}");
                return new Response(ex.Message).ToJson();
            }
        }

        public string GetInProgress(string email)
        {
            log.Info($"User '{email}' requested their in-progress tasks");
            try
            {
                LinkedList<TaskBL> inProgress = _userFacade.GetInProgress(email);
                LinkedList<TaskSL> output = new LinkedList<TaskSL>();
                foreach(TaskBL taskBL in inProgress)
                {
                    TaskSL task = new TaskSL(taskBL);
                    output.AddLast(task);
                }
                log.Info($"User '{email}' retrieved their in-progress tasks successfully");
                return new Response(output).ToJson();
            }
            catch(Exception ex)
            {
                log.Warn($"GetInProgress failed for user '{email}': {ex.Message}");
                return new Response(ex.Message).ToJson();
            }
        }

        public string GetUserBoards(string email)
        {
            log.Info($"User '{email}' requested their boards");
            try
            {
                List<int> boardIds = _userFacade.GetUserBoards(email);
                return new Response(boardIds).ToJson();
            }
            catch (Exception ex)
            {
                return new Response(ex.Message).ToJson(); 
            }
        }

        public string JoinBoard(string email, int boardId)
        {
            log.Info($"User '{email}' requested to join board {boardId}");
            try
            {
                _userFacade.JoinBoard(email, boardId);
                log.Info($"User '{email}' successfully joined board {boardId}");
                return new Response().ToJson(); 
            }
            catch (Exception ex)
            {
                log.Warn($"JoinBoard failed for user '{email}' and board {boardId}: {ex.Message}");
                return new Response(ex.Message).ToJson(); 
            }
        }

        public string LeaveBoard(string email, int boardId)
        {
            log.Info($"User '{email}' requested to leave board {boardId}");
            try
            {
                _userFacade.LeaveBoard(email, boardId);
                log.Info($"User '{email}' successfully left board {boardId}");
                return new Response().ToJson(); 
            }
            catch (Exception ex)
            {
                log.Warn($"LeaveBoard failed for user '{email}' and board {boardId}: {ex.Message}");
                return new Response(ex.Message).ToJson(); 
            }
        }
        public string LoadData()
        {
            log.Info("Loading Data Requested");
            try
            {
                _userFacade.LoadData();
                log.Info("Data loaded successfully");
                return new Response().ToJson(); 
            }
            catch (Exception ex)
            {
                log.Warn($"LoadData failed: {ex.Message}");
                return new Response(ex.Message).ToJson(); 
            }
        }
        public string DeleteData()
        {
            log.Info("Delete Data Requested");
            try
            {
                _userFacade.DeleteData();
                log.Info("Data deleted successfully");
                return new Response().ToJson();
            }
            catch (Exception ex)
            {
                log.Warn($"DeleteData failed: {ex.Message}");
                return new Response(ex.Message).ToJson(); 
            }
        }
    }
}



