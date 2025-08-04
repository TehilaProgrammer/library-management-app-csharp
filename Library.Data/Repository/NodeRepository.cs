using Library.Core.Models;
using Library.Core.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Data.Repository
{
    public class NodeRepository:INodeRepository
    {
        private readonly DataContext _context;

        public NodeRepository(DataContext context)
        {
            _context = context;
        }


        public Node GetNodeById(int id)
        {
            return _context.Nodes.FirstOrDefault(c => c.Id == id);

        }
        public List<Node> GetAllNodes()
        {
            return _context.Nodes.ToList();
        }

    }
}
