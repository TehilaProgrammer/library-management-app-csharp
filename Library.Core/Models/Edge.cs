using Library.Core.DTOs;
using Library.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Service.Service.TrackBooks
{
    public class Edge
    {
        public NodeDto n {  get; set; }
        public int dist {  get; set; }

        public Book book { get; set; }

        public List<NodeDto> restoration { get; set; }

        public Edge(NodeDto n)
        {
            this.n=n;
        }
    }
}
