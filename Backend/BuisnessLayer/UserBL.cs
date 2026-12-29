using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using IntroSE.Kanban.Backend.ServiceLayer;
using IntroSE.Kanban.Backend.DataAccessLayer;
using IntroSE.Kanban.Backend.DataAccessLayer.DTOs;

[assembly: InternalsVisibleTo("BackendTests")]

namespace IntroSE.Kanban.Backend.BuisnessLayer
{
    internal class UserBL
    {
        public int id { get; set; } 
        public string _email { get; }
        private string _password { get; set; }

        public LinkedList<BoardBL> myBoards { get; set; }

        public UserBL(int id, string email, string password)
        {
            this.id = id;
            this._email = email;
            this._password = password;
            this.myBoards = new LinkedList<BoardBL>();

            LoadBoards();
        }

        public void LoadBoards()
        {
            var controller = new BoardDalController();
            List<BoardDTO> boardDTOs = controller.SelectByOwner(_email);

            foreach (var dto in boardDTOs)
            {
                var board = new BoardBL(dto.Name, dto.Id, dto.Owner);
                myBoards.AddLast(board);
            }
        }
        public LinkedList<TaskBL> GetInProgress()
        {
            LinkedList<TaskBL> output = new LinkedList<TaskBL>();
            foreach (BoardBL board in myBoards)
            {
                LinkedList<TaskBL> list = board.GetListById(1)._list;
                foreach (TaskBL task in list)
                {
                    if(_email == task.assignee)
                        output.AddLast(task);
                }
            }
            return output;
        }

        public bool HasBoardWithName(string boardName)
        {
            if (string.IsNullOrWhiteSpace(boardName))
                throw new Exception("Board name cannot be empty");

            return myBoards.Any(b => b._name == boardName);
        }

        public BoardBL GetBoardByName(string boardName)
        {
            if (string.IsNullOrWhiteSpace(boardName))
                throw new Exception("Board name cannot be empty");

            return myBoards.FirstOrDefault(b => b._name.ToLower() == boardName.ToLower())
                ?? throw new Exception($"Board '{boardName}' not found for user {_email}");
        }
        //public BoardBL JoinBoard(BoardBL board)
        //{
        //    if (myBoards.Contains(board))
        //        throw new Exception("you are already a member of this board");
        //    myBoards.AddLast(board);
        //    return board;
        //}

    }
}