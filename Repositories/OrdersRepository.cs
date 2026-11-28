using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class OrdersRepository : IOrdersRepository
    {
        private readonly ManagementDbContext _mdc;
        public OrdersRepository(ManagementDbContext mdc)
        {
            _mdc = mdc;
        }
        public async Task AddOrder(Order order)
        {
            await _mdc.Orders.AddAsync(order);
            await _mdc.SaveChangesAsync();
        }

        public async Task<Order> GetOrder(int id)
        {

            var order = await _mdc.Orders.FirstOrDefaultAsync(c => c.Id == id);
            return order;
        }
        public async Task<IEnumerable<Order>> GetAllOrders()
        {
            return await _mdc.Orders.ToListAsync();
        }
        public async Task UpdateOrder(int id, Order updateOrderDetails)
        {
            var order = await _mdc.Orders.FirstOrDefaultAsync(c => c.Id == id);
            if (order != null)
            {
                order.UserId = updateOrderDetails.UserId;
                order.TotalSum = updateOrderDetails.TotalSum;
                order.Date = updateOrderDetails.Date;
                await _mdc.SaveChangesAsync();
            }
        }

    }
}
