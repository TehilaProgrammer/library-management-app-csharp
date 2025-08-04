using Library.Core.DTOs;
using Library.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Service.Service.TrackBooks
{
    public class Vertex
    {
        public NodeDto current {  get; set; }
        public Book book { get; set; }
        public Edge[] edges { get; set; }

        public Vertex(int numNode) {
           edges = new Edge[numNode];
        }

        
    }
}
