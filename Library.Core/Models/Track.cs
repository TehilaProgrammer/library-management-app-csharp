using Library.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.Models
{
    public class Track
    {
        public int source { get; set; }
        public int book { get; set; }
        public int distenetion { get; set; }
        public List<int> restoration { get; set; }

    }
}
