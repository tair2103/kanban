using IntroSE.Kanban.Backend.DataAccessLayer.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.DataAccessLayer.DTOs
{
    public class BoardDTO : DTO
    {
        public string Name { get; set; }
        public string Owner { get; set; }

        public BoardDTO(string name, string owner) : base(0)
        {
            Name = name;
            Owner = owner;
        }

        public BoardDTO(int id, string name, string owner) : base(id)
        {
            Name = name;
            Owner = owner;
        }
    }
}
