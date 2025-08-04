using Library.Core.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace LibraryAPI.Models.Order
{
    public class OrderPostModel
    {
        public DateTime Date { get; set; }
        public Status_Order Status { get; set; }
        public int ClientId { get; set; }
    }
}
