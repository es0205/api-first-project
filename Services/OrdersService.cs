using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repositories;
using Entities;
using Microsoft.EntityFrameworkCore;
namespace Services
{
    public class OrdersService : IOrdersService
    {
        private readonly IOrdersRepository _ordersRepository;

        public OrdersService(IOrdersRepository ordersRepository)
        {
            _ordersRepository = ordersRepository;
        }

        public async Task AddOrder(Order order)
        {
            await _ordersRepository.AddOrder(order);
        }

        public async Task<IEnumerable<Order>> GetAllOrders()
        {
            return await _ordersRepository.GetAllOrders();
        }
        public async Task<Order> GetOrder(int id)
        {
            return await _ordersRepository.GetOrder(id);
        }
        public async Task UpdateOrder(int id, Order updateOrderDetails)
        {
            await _ordersRepository.UpdateOrder(id, updateOrderDetails);
        }
    }
}
