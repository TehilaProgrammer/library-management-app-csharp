using Library.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.DTOs
{
    public class CategoryDto
    {
        public string Name { get; set; }
        public List<BookDto> Books { get; set; }
    }
}
