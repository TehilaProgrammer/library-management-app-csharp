using AutoMapper;
using Library.Core.DTOs;
using Library.Core.Models;
using Library.Core.Repository;
using Library.Core.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Service.Service.TrackBooks
{
    public class BFS 
    {
        private readonly IMapper _mapper;
        private readonly INodeRepository _nodeRepository;


        public BFS(IMapper mapper,INodeRepository nodeRepository)
        {
            _mapper = mapper;
            _nodeRepository = nodeRepository;
        }
        public Vertex restoration(Book src, List<Book> books)
        {
            var parents = new Dictionary<int, Node>();
            Dictionary<int, int> dist = Bfs(src.node, out parents);
            Vertex v=new Vertex(books.Count());
            v.book = src;
            Node node = _nodeRepository.GetNodeById(src.NodeId);
            v.current = _mapper.Map<NodeDto>(node);
            for (int i=0;i<books.Count();i++)
            {
                books[i].node = _nodeRepository.GetNodeById(books[i].NodeId);
                NodeDto n= _mapper.Map<NodeDto>(books[i].node);
                v.edges[i] = new Edge(null);
                v.edges[i].n = n;
                v.edges[i].book = books[i];
                v.edges[i].dist = dist[books[i].NodeId];
                Node curr = parents[books[i].NodeId];
                while(curr != null)
                {
                    NodeDto currDto = _mapper.Map<NodeDto>(curr);
                    if (v.edges[i].restoration == null)
                    {
                        v.edges[i].restoration=new List<NodeDto> { currDto };
                    }
                    else
                    {
                        v.edges[i].restoration.Add(currDto);
                    }
                    curr = parents[curr.Id];
                }
            }
            return v;
        }


        public  Dictionary<int, int> Bfs(Node startRun,out Dictionary<int, Node> parentMap)
        {

            if (startRun == null)
            {
                throw new ArgumentNullException(nameof(startRun), "startRun cannot be null");
            }

            var dist = new Dictionary<int, int>();
            var parents = new Dictionary<int, Node>();
            var queue = new Queue<Node>();

            queue.Enqueue(startRun);
            dist[startRun.Id] = 0;
            parents[startRun.Id] = null;

            while (queue.Count > 0)
            {
                Node currentNode = queue.Dequeue();
                currentNode.Up= _nodeRepository.GetNodeById(currentNode.UpId == null ? 0 : currentNode.UpId.Value);
                currentNode.Down = _nodeRepository.GetNodeById(currentNode.DownId == null ? 0 : currentNode.DownId.Value);
                currentNode.Left = _nodeRepository.GetNodeById(currentNode.LeftId == null ? 0 : currentNode.LeftId.Value);
                currentNode.Right = _nodeRepository.GetNodeById(currentNode.RightId == null ? 0 : currentNode.RightId.Value);

                CheckNeighbor(currentNode.Up, currentNode, dist, parents, queue);
                CheckNeighbor(currentNode.Down, currentNode, dist, parents, queue);
                CheckNeighbor(currentNode.Right, currentNode, dist, parents, queue);
                CheckNeighbor(currentNode.Left, currentNode, dist, parents, queue);

            }
            parentMap = parents;
            return dist;

        }

        public void CheckNeighbor(Node neighbor, Node currentNode, Dictionary<int, int> distances, Dictionary<int, Node> parents, Queue<Node> queue)
        {
            if ( neighbor != null&&!distances.ContainsKey(neighbor.Id) && !neighbor.Bookcase )
            {
                queue.Enqueue(neighbor);
                distances[neighbor.Id] = distances[currentNode.Id] + 1;
                parents[neighbor.Id] = currentNode;
            }
        }

    }
}
