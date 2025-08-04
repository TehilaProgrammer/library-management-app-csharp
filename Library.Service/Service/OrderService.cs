using Library.Core.DTOs;
using Library.Core.Models;
using Library.Core.Repository;
using Library.Core.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Service.Service
{
    public class OrderService:IOrderService
    {
        private readonly IOrderRepository _orderRepository; 

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public List<Order> GetOrders()
        {
            return _orderRepository.GetOrders();
        }

        public Order GetOrderById(int id)
        {
            return _orderRepository.GetOrderById(id);
        }

        public List<Order> GetOrdersByClientId(int id)
        {
            return _orderRepository.GetOrdersByClientId(id);
        }

        public void DeleteOrder(int id)
        {
            _orderRepository.DeleteOrder(id);
        }

        public Order updateOrder(Order order, int id)
        {
            return _orderRepository.updateOrder(order, id);
        }

        public Order addOrder(Order order, List<Book> books)
        {
            return _orderRepository.addOrder(order, books);
        }
    }
}
