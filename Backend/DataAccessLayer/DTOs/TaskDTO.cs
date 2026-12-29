using IntroSE.Kanban.Backend.DataAccessLayer.DTOs;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.DataAccessLayer.DTOs
{
    public class TaskDTO : DTO
    {
        public DateTime CreationDate { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public string Assignee { get; set; }
        public int BoardId { get; set; }

        public int ColumnOrdinal { get; set; }
        private static int globalID = 0;

        public TaskDTO(DateTime creationDate, string title, string description, DateTime dueDate, string assignee, int boardId, int columnOrdinal) : base(globalID++)
        {
            CreationDate = creationDate;
            Title = title;
            Description = description;
            DueDate = dueDate;
            Assignee = assignee;
            BoardId = boardId;
            ColumnOrdinal = columnOrdinal;
        }

        public TaskDTO(int id, DateTime creationDate, string title, string description, DateTime dueDate, string assignee, int boardId, int columnOrdinal)
        : base(id)
        {
            CreationDate = creationDate;
            Title = title;
            Description = description;
            DueDate = dueDate;
            Assignee = assignee;
            BoardId = boardId;
            ColumnOrdinal = columnOrdinal;
        }

        
    }
}
