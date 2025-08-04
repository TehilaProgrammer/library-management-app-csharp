using Library.Core.Models;

namespace LibraryAPI.Models.Order
{
    public class OrderPutModel
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public Status_Order Status { get; set; }
        
    }
}
