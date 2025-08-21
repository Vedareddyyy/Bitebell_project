using BiteBell.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BiteBell.Repositories
{
    public interface IOrderItemRepository
    {
        Task<IEnumerable<OrderItem>> GetAll();
        Task<OrderItem?> GetById(int id);
        Task Add(OrderItem item);
        Task Update(OrderItem item);
        Task Delete(int id);
    }
}
