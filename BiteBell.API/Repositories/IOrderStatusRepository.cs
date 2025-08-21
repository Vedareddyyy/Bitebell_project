using System.Collections.Generic;
using System.Threading.Tasks;
using BiteBell.Models;

namespace BiteBell.Repositories
{
    public interface IOrderStatusRepository
    {
        Task<IEnumerable<OrderStatus>> GetAll();
        Task<OrderStatus> GetById(int id);
        Task Add(OrderStatus status);
        Task Update(OrderStatus status);
        Task Delete(int id);
    }
}
