using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryAPI.Models.Book
{
    public class BookPutModel
    {
        //public string Name { get; set; }

        //public string Description { get; set; }

        //public string author { get; set; }

        //public int CategoryId { get; set; }

        public int OrderId { get; set; }

        //public int numShelf { get; set; }
        public bool Status { get; set; }

        //public int nodeId { get; set; }
        public IFormFile File { get; set; }
    }
}
