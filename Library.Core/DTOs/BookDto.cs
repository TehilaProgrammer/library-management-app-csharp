using Library.Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.DTOs
{
    public class BookDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Author { get; set; }

        public int CategoryId { get; set; }

        public int OrderId { get; set; }

        public int NumShelf { get; set; }

        public bool Status { get; set; }

        public int NodeId { get; set; }

        public string? fileImage { get; set; }

        public string? ImageUrl { get; set; }

    }
}
