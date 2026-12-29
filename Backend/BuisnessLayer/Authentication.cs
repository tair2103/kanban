using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.ServiceLayer;
using System.Data.SQLite;
using IntroSE.Kanban.Backend.DataAccessLayer;
using IntroSE.Kanban.Backend.DataAccessLayer.DTOs;
using System.Net.Http.Headers;

[assembly: InternalsVisibleTo("BackendTests")]

namespace IntroSE.Kanban.Backend.BuisnessLayer
{
    internal class Authentication
    {
        private static readonly UserDalController _userDal = new UserDalController();
        private static readonly SessionDalController _sessionDal = new SessionDalController();

        public static bool IsLoggedIn(string email)
        {
            return _sessionDal.IsLoggedIn(email);
        }

        public static bool Login(string email, string password)
        {
            var user = _userDal.SelectByEmail(email);
            if (user == null || user.Password != password || IsLoggedIn(email))
                return false;

            return _sessionDal.SetLoginStatus(email, true);
        }

        public static bool Logout(string email)
        {
            return _sessionDal.SetLoginStatus(email, false);
        }

        public static bool Register(string email, string password)
        {
            var existingUser = _userDal.SelectByEmail(email);
            if (existingUser != null)
                return false;

            var newUser = new UserDTO(email, password);
            bool inserted = _userDal.Insert(newUser);

            if (inserted)
                _sessionDal.SetLoginStatus(email, true);

            return inserted;
        }
    }
}
