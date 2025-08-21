using BiteBell.OrderItemAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BiteBell.OrderItemAPI.Interfaces
{
    public interface IOrderItemRepository
    {
        Task<IEnumerable<OrderItem>> GetAllAsync();
        Task<OrderItem?> GetByIdAsync(int id);
        Task<OrderItem> CreateAsync(OrderItem item);
        Task<OrderItem?> UpdateAsync(int id, OrderItem item);
        Task<bool> DeleteAsync(int id);
    }
}
