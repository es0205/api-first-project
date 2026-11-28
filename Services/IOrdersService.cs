using Entities;

namespace Services
{
    public interface IOrdersService
    {
        Task AddOrder(Order order);
        Task<IEnumerable<Order>> GetAllOrders();
        Task<Order> GetOrder(int id);
        Task UpdateOrder(int id, Order updateOrderDetails);


    }
}