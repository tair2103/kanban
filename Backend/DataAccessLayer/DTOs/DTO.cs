using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.DataAccessLayer.DTOs
{
    public abstract class DTO
    {
        public int Id { get; set; }
        public DTO(int id)
        {
            Id = id;
        }

    }
}
