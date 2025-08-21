using System.Collections.Generic;
using System.Threading.Tasks;
using BiteBell.Models;

namespace BiteBell.Repositories
{
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetAll();
        Task<Order?> GetById(int id);
        Task Add(Order order);
        Task Update(Order order);
        Task Delete(int id);
    }
}
