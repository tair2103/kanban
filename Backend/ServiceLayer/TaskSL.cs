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
    internal class TaskSL
    {
        public int Id { get; set; }
        public DateTime CreationDate { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }

        public TaskSL(TaskBL task)
        {
            Id = task._id;
            CreationDate = task._creationDate;
            Title = task._title;    
            Description = task._description;
            DueDate = task._dueDate;
        }

    }
}
