using Library.Core.Models;

namespace LibraryAPI.Models.Client
{
    public class ClientPutModel
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public Type_User_Enum UserType { get; set; }
        public int? NumOfChildren { get; set; }
        public int NumOfBook { get; set; }

    }
}
