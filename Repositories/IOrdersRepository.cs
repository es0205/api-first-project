using Entities;

namespace Repositories
{
    public interface IOrdersRepository
    {
        Task AddOrder(Order order);
        Task<IEnumerable<Order>> GetAllOrders();
        Task<Order> GetOrder(int id);
        Task UpdateOrder(int id, Order updateOrderDetails);
    }
}