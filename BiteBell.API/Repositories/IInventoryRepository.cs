using System.Collections.Generic;
using System.Threading.Tasks;
using BiteBell.Models;

namespace BiteBell.Repositories
{
    public interface IInventoryRepository
    {
        Task<IEnumerable<Inventory>> GetAll();
        Task<Inventory?> GetById(int id);
        Task Add(Inventory inventory);
        Task Update(Inventory inventory);
        Task Delete(int id);
    }
}
