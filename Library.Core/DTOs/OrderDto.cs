using Library.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public Status_Order Status { get; set; }
        public int? ClientId { get; set; }
        public Client? Client { get; set; }
        public List<BookToOrderDto> Books { get; set; }
    }
}
