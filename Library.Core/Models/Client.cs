using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.Models
{
    public class Client
    {
        [Key]
        public int Id {  get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public Type_User_Enum UserType { get; set; }

        [DefaultValue(0)]
        public int? NumOfChildren { get; set; }

        [DefaultValue(0)]
        public int NumOfBook { get; set; }

        [DefaultValue(3)]
        public int MaxBook { get; set; }
        public List<Order>? Invites { get; set; }

    }
}
