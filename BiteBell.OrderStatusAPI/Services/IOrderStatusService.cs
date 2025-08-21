using BiteBell.OrderStatusAPI.Models;
using BiteBell.OrderStatusAPI.Services;


namespace BiteBell.OrderStatusAPI.Services
{
    public interface IOrderStatusService
    {
        Task<IEnumerable<OrderStatus>> GetAllAsync();
        Task<OrderStatus?> GetByIdAsync(int id);
        Task<OrderStatus> CreateAsync(OrderStatus status);
        Task<OrderStatus?> UpdateAsync(int id, OrderStatus status);
        Task<bool> DeleteAsync(int id);
    }
}
