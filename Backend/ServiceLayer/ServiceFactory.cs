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
    internal class ServiceFactory
    {
        private UserService _userService { get; set; }
        private BoardService _boardService { get; set; }
        private TaskService _taskService { get; set; }

        public ServiceFactory(UserService userService, BoardService boardService, TaskService taskService)
        {
            this._userService = userService;
            this._boardService = boardService;
            this._taskService = taskService;
        }
    }

}

