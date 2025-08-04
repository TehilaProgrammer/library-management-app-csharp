using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.Models
{
   
    public class Book
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Author { get; set; }
        public int CategoryId { get; set; }
       
        [ForeignKey("CategoryId")]
        public Category Category { get; set; }
        public int? OrderId { get; set; } 

        [ForeignKey("OrderId")]
        public Order? Order { get; set; }
        public int NumShelf {  get; set; }
        public bool Status { get; set; }

        public int NodeId { get; set; }

        [ForeignKey("NodeId")]
        public Node node { get; set; }
        public string? ImageUrl { get; set; }


    }
}
