using BiteBell.OrderStatusAPI.Models;

namespace BiteBell.OrderStatusAPI.Repositories
{
    public interface IOrderStatusRepository
    {
        Task<IEnumerable<OrderStatus>> GetAllAsync();
        Task<OrderStatus?> GetByIdAsync(int id);
        Task<OrderStatus> CreateAsync(OrderStatus status);
        Task<OrderStatus?> UpdateAsync(int id, OrderStatus status);
        Task<bool> DeleteAsync(int id);
    }
}
