using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.DataAccessLayer.DTOs
{
    namespace IntroSE.Kanban.Backend.DataAccessLayer.DTOs
    {
        public class SessionDTO : DTO
        {
            public string Email { get; set; }
            public bool LoggedIn { get; set; }

            public SessionDTO(string email, bool loggedIn) : base(0)
            {
                Email = email;
                LoggedIn = loggedIn;
            }

            public SessionDTO(int id, string email, bool loggedIn) : base(id)
            {
                Email = email;
                LoggedIn = loggedIn;
            }


            public override string ToString()
            {
                return $"[SessionDTO] Email: {Email}, LoggedIn: {LoggedIn}";
            }
        }
    }
}