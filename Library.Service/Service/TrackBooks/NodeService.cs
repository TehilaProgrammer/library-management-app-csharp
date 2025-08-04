using Library.Core.Models;
using Library.Core.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Service.Service.TrackBooks;
using AutoMapper;
using Library.Core.Repository;
using Library.Core.DTOs;

namespace Library.Service.Service.TrackBooks
{
    public class NodeService:INodeService
    {
        private readonly IMapper _mapper;
        private readonly INodeRepository _nodeRepository;

        public NodeService(IMapper mapper,INodeRepository nodeRepository) { 
             _mapper = mapper;
            _nodeRepository = nodeRepository;
        }


        public List<Node> GetAllNodes()
        {
            return _nodeRepository.GetAllNodes();
        }
        public Node GetNodeById(int id)
        {
            return _nodeRepository.GetNodeById(id);
        }

        public Queue<Track> FindTrackByOrder(Order order,Book source)
        {
            List<Book> books=new List<Book>();
            books.Add(source);
            books.AddRange(order.Books);
            List<Vertex> vertices=new List<Vertex>();
            foreach (var book in books)
            {
                BFS bfs = new BFS(_mapper,_nodeRepository);
                _mapper.Map<Book>(book);
                book.node = _nodeRepository.GetNodeById(book.NodeId);
                Vertex v = bfs.restoration(book, books);
                vertices.Add(v);
            }
            vertices.Add(vertices[0]);
            Christofides christofides=new Christofides();
            Queue<Vertex> track = christofides.tsp(vertices);
            track.Enqueue(vertices[0]);
            Queue<Track> tracks=new Queue<Track>();
            int size=track.Count;
            for (int i = 0; i < size-1; i++)
            {
                Vertex v=track.Dequeue();
                int s = v.current.Id;
                int b = v.book.Id;
                int d = 0;
                List<int> restoration= new List<int>();
                for (int j = 0; j < v.edges.Length; j++)
                {
                    if (v.edges[j].n.Id == track.Peek().current.Id)
                    {
                        d = v.edges[j].n.Id;
                        for (int k = 0; k < v.edges[j].restoration.Count; k++)
                        {
                            restoration.Add(v.edges[j].restoration[k].Id);
                        }
                        break;
                    }
                }
                Track t= new Track();
                t.book = b;
                t.source = s;
                t.distenetion = d;
                t.restoration =restoration ;
                tracks.Enqueue(t);
            }
            return tracks;
        }
        public Queue<Track> FindTrackByBooks(List<Book> books, Book source)
        {
            List<Book> newListBooks = new List<Book>();
            newListBooks.Add(source);
            newListBooks.AddRange(books);
            List<Vertex> vertices = new List<Vertex>();
            foreach (var book in books)
            {
                BFS bfs = new BFS(_mapper, _nodeRepository);
                Vertex v = bfs.restoration(book, books);
                vertices.Add(v);
            }
            vertices.Add(vertices[0]);
            Christofides christofides = new Christofides();
            Queue<Vertex> track = christofides.tsp(vertices);
            track.Enqueue(vertices[0]);
            Queue<Track> tracks = new Queue<Track>();
            int size = track.Count;
            for (int i = 0; i < size - 1; i++)
            {
                Vertex v = track.Dequeue();
                int s = v.current.Id;
                int b = v.book.Id;
                int d = 0;
                List<int> restoration = new List<int>();
                for (int j = 0; j < v.edges.Length; j++)
                {
                    if (v.edges[j].n.Id == track.Peek().current.Id)
                    {
                        d = v.edges[j].n.Id;
                        for (int k = 0; k < v.edges[j].restoration.Count; k++)
                        {
                            restoration.Add(v.edges[j].restoration[k].Id);
                        }
                        break;
                    }
                }
                Track t = new Track();
                t.book = b;
                t.source = s;
                t.distenetion = d;
                t.restoration = restoration;
                tracks.Enqueue(t);
            }
            return tracks;
        }
    }
}
