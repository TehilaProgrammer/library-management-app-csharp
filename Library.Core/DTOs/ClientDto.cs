using Library.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.DTOs
{
    public class ClientDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public Type_User_Enum UserType { get; set; }
        public int? NumOfChildren { get; set; } = 0;
        public int NumOfBook { get; set; } = 0;

        [DefaultValue(3)]
        public int MaxBook { get; set; } = 3;
        public List<Order> Invites { get; set; }
    }
}
