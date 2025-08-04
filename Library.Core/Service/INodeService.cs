using Library.Core.Models;
using Library.Service.Service.TrackBooks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.Service
{
    public interface INodeService
    {
        public Queue<Track> FindTrackByOrder(Order order, Book source);
        public Queue<Track> FindTrackByBooks(List<Book> books, Book source);

        public List<Node> GetAllNodes();
        public Node GetNodeById(int id);

    }
}
