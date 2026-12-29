using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.DataAccessLayer;
using IntroSE.Kanban.Backend.DataAccessLayer.DTOs;
using IntroSE.Kanban.Backend.ServiceLayer;
using log4net;

[assembly: InternalsVisibleTo("BackendTests")]

namespace IntroSE.Kanban.Backend.BuisnessLayer
{
    internal class UserFacade
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(UserFacade));

        public static Dictionary<string, UserBL> _users = new Dictionary<string, UserBL>();

        public const int MIN_PASSWORD_LENGTH = 6;
        public const int MAX_PASSWORD_LENGTH = 20;

        private readonly UserDalController _userDalController = new UserDalController();
        
        //Old constructor 
        /*public UserFacade(Dictionary<string, UserBL> users)
        {
            this._users = users;
        }*/
        
        public UserFacade()
        {
            try
            {
                DatabaseInitializer.Initialize();

                var userDTOS = _userDalController.SelectAll();
                foreach (var dto in userDTOS)
                {
                    var user = new UserBL(dto.Id, dto.Email, dto.Password);
                    _users[dto.Email] = user;
                }
                log.Info($"UserFacade initialized with {_users.Count} users.");
            }
            catch (Exception ex)
            {
                log.Error("Failed to initialize UserFacade", ex);
                //keep going with no users 
            }

        }

        public static UserBL GetUser(string email)
        {
            return _users[email];
        }


        public UserBL Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                throw new Exception("Email and password cannot be empty");
  
            email = email.Trim().ToLower();

            if (!_users.ContainsKey(email))
                throw new Exception("User does not exist");

            if (Authentication.IsLoggedIn(email))
                throw new Exception("Already logged in");

            if (!Authentication.Login(email, password))
                throw new Exception("Wrong email/password");

            return _users[email];
        }

        public UserBL Register(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                throw new Exception("Email and password cannot be empty");

            email = email.Trim().ToLower();

            if (_users.ContainsKey(email))
                throw new Exception("User already exists");

            if (!IsValidEmail(email))
                throw new Exception("Invalid email");

            if (!IsValidPassword(password))
                throw new Exception("Invalid password");

            bool registered = Authentication.Register(email, password);

            if (!registered)
                throw new Exception("Registration failed");

            UserDTO dto = new UserDalController().SelectByEmail(email);

            if (dto == null)
                throw new Exception("Failed to retrieve user data after registration");

            UserBL user = new UserBL(dto.Id, dto.Email, dto.Password);
      
            _users[email] = user;

            return user;
        }

        public UserBL Logout(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new Exception("Email cannot be empty");

            email = email.Trim().ToLower();

            if(!_users.ContainsKey(email))
                throw new Exception("User does not exist");

            if (!Authentication.IsLoggedIn(email))
                throw new Exception("User is not logged in");

            if (Authentication.Logout(email))
                return _users[email];

            throw new Exception("Logout failed");
        }

        public bool IsValidEmail(string email)
        {
            try
            {
                System.Net.Mail.MailAddress addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email && email[0] != '.';
            }
            catch
            {
                return false;
            }
        }

        public bool IsValidPassword(string password)
        {
            string pattern = $"^(?=.*[A-Z])(?=.*[a-z])(?=.*\\d).{{{MIN_PASSWORD_LENGTH},{MAX_PASSWORD_LENGTH}}}$";
            return Regex.IsMatch(password, pattern);
        }

        public LinkedList<TaskBL> GetInProgress(string email)
        {
            UserBL user = _users[email];
            LinkedList<TaskBL> inProgress = user.GetInProgress();
            if (inProgress == null)
                throw new Exception("the user does not have any boards");
            return inProgress;
        }

        public List<int> GetUserBoards(string email)
        {
            if (!Authentication.IsLoggedIn(email))
            {
                log.Warn("The user is not logged in");
                throw new Exception("User is not logged in");
            }
                
            if (!_users.ContainsKey(email))
            {
                log.Warn("user does not exist");
                throw new Exception("User does not exist");
            }
                

            UserBL user = _users[email];
            List<int> boardIds = new List<int>();
            foreach (BoardBL board in user.myBoards)
            {
                boardIds.Add(board._id);
            }
            if (boardIds.Count == 0)
            {
                log.Warn("user has no boards");
                throw new Exception("User has no boards");
            }
                

            return boardIds;
        }

        public void JoinBoard(string email, int boardId)
        {
            if (!Authentication.IsLoggedIn(email))
                throw new Exception("User is not logged in");

            BoardDTO boardDTO = new BoardDalController().SelectById(boardId);
            if (boardDTO == null)
                throw new Exception("Board does not exist");

            var boardUsersDal = new BoardUsersDalController();

            if (boardUsersDal.IsUserInBoard(boardId, email))
                throw new Exception("User already joined this board");

            UserBL user = _users[email];

            if (user.HasBoardWithName(boardDTO.Name))
                throw new Exception($"User already has a board named '{boardDTO.Name}'");


            bool inserted = boardUsersDal.Insert(boardId, email);
            
            if (!inserted)
                throw new Exception("Failed to add user to board in DB");
            BoardFacade boardFacade = new BoardFacade();
            BoardBL board = boardFacade.GetBoardById(boardId);
            user.myBoards.AddLast(board);
        }

        public void LeaveBoard(string email, int boardId)
        {
            if (!Authentication.IsLoggedIn(email))
                throw new Exception("User is not logged in");

            BoardDTO boardDTO = new BoardDalController().SelectById(boardId);
            if (boardDTO == null)
                throw new Exception("Board does not exist");

            if (boardDTO.Owner == email)
                throw new Exception("Board owner cannot leave the board");

            var boardUsersDal = new BoardUsersDalController();

            if (!boardUsersDal.IsUserInBoard(boardId, email))
                throw new Exception("User is not a member of the board");

            bool deleted = boardUsersDal.Delete(boardId, email);
            if (!deleted)
                throw new Exception("Failed to remove user from board in DB");

            UserBL user = _users[email];
            BoardFacade boardFacade = new BoardFacade();
            BoardBL board = boardFacade.GetBoardById(boardId);
            user.myBoards.Remove(board);

            var taskDal = new TaskDalController();
            List<TaskDTO> tasks = taskDal.SelectByBoardId(boardId);

            foreach (TaskDTO task in tasks)
            {
                if (task.Assignee == email && task.ColumnOrdinal != 2)
                {
                    bool updated = taskDal.Update(task.Id, "Assignee", null);
                    if (!updated)
                        throw new Exception($"Failed to unassign task {task.Id}");
                }
            }
        }

        public void LoadData()
        {
            var users = new UserDalController().SelectAll();
            foreach (UserDTO dto in users)
            {
                UserBL user = new UserBL(dto.Id, dto.Email, dto.Password);
                _users[dto.Email] = user;
            }
        }

        public void DeleteData()
        {
            new UserDalController().DeleteAll();
            new SessionDalController().DeleteAll();
            _users.Clear();
        }
    }
}