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
    internal class UserSL
    {
        public int id { get; private set; }
        public string email { get; private set; }


        public UserSL (UserBL user)
        {
            id = user.id;
            email = user._email;
        }

        public UserSL() { }
    }
}