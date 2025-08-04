using Library.Core.DTOs;
using Library.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.Service
{
    public interface IOrderService
    {
        public List<Order> GetOrders();

        public Order GetOrderById(int id);

        public List<Order> GetOrdersByClientId(int id);

        public void DeleteOrder(int id);

        public Order updateOrder(Order order, int id);

        public Order addOrder(Order order, List<Book> books);
    }
}
