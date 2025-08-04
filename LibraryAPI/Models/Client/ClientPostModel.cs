using Library.Core.Models;

namespace LibraryAPI.Models.Client
{
    public class ClientPostModel
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public Type_User_Enum UserType { get; set; }
        public int? NumOfChildren { get; set; }
    }
}
