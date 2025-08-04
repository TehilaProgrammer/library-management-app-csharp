using Library.Core.DTOs;
using Library.Core.Models;
using Library.Core.Repository;
using Library.Core.Service;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Data.Repository
{
    public class OrderRepository:IOrderRepository
    {
        private readonly DataContext _context;
        private readonly IBookService _bookService;
        private readonly IClientRepository _clientRepository;


        public OrderRepository (DataContext context,IBookService bookService,IClientRepository clientRepository)
        {
            _context = context;
            _bookService = bookService;
            _clientRepository = clientRepository;
        }
        public List<Order> GetOrders()
        {
            return _context.Orders.Include(o=>o.Books).Include(o=>o.Client).ToList();
        }

        public Order GetOrderById(int id)
        {
            return _context.Orders.Include(o => o.Books).FirstOrDefault(o => o.Id == id);
        }

        public List<Order> GetOrdersByClientId(int id)
        {
            return _context.Orders.Where(o=>o.ClientId == id).Include(o => o.Books).ToList(); 
        }

        public void DeleteOrder(int id)
        {
            Order o=GetOrderById(id);
            foreach (var book in o.Books)
            {
                book.Status = true;
            }
            _context.Orders.Remove(o);
            _context.SaveChanges();
        }

        public Order updateOrder(Order order, int id)
        {
            Order o = GetOrderById(id);
            o.Status = order.Status;
            o.Date = order.Date;
            _context.Orders.Update(o);
            _context.SaveChanges();
            return o;
        }


        public Order addOrder(Order order, List<Book> books)
        {
            _context.Orders.Add(order);
            _context.SaveChanges();
            order = _context.Orders.Find(order.Id);  
            Console.WriteLine($"Order ID after Find: {order.Id}");
            int orderId = order.Id;
            foreach (var book in books)
            {
                book.Status = true;
                book.Order= order;
                book.OrderId = orderId;
                _bookService.updateBook(book,book.Id);
            }
            Client c = _clientRepository.GetClientById(order.ClientId);
            c.NumOfBook=c.NumOfBook+books.Count;
            _context.SaveChanges();
            return order;
        }
    }
}
