namespace LibraryAPI.Models.Book
{
    public class BookPostModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Author { get; set; }
        public int CategoryId { get; set; }
        public int? OrderId { get; set; }
        public int NumShelf { get; set; }
        public bool Status { get; set; }
        public int NodeId { get; set; }
        public IFormFile? File { get; set; }
        public string? ImageUrl { get; set; }


    }
}
