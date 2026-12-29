using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.DataAccessLayer.DTOs
{
    internal class BoardUserDTO : DTO
    {
        public int BoardId { get; set; }
        public string Email { get; set; }

        public BoardUserDTO(int boardId, string email) : base(ComputeId(boardId, email))
        {
            BoardId = boardId;
            Email = email;
        }

        private static int ComputeId(int boardId, string email)
        {
            // מחולל מזהה זמני ייחודי על בסיס BoardId ו־Email
            return $"{boardId}-{email}".GetHashCode();
        }

    }
}
