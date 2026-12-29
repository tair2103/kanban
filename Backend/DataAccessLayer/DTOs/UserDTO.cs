using IntroSE.Kanban.Backend.DataAccessLayer.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.DataAccessLayer.DTOs
{
    internal class UserDTO : DTO
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public List<int> BoardIds { get; set; } = new List<int>();

        public UserDTO(string email, string password): base(0)
        {
            Email = email;
            Password = password;
        }

        public UserDTO(int id, string email, string password) : base(id)
        {
            Email = email;
            Password = password;
        }
    }
}