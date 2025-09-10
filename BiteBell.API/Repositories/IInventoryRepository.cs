using System.Collections.Generic;
using System.Threading.Tasks;
using BiteBell.API.Models;
using BiteBell.Models;

namespace BiteBell.Repositories
{
    public interface IInventoryRepository
    {
        Task<IEnumerable<InventoryDTO>> GetAll();
        Task<InventoryDTO?> GetById(int id);
        Task Add(Inventory inventory);
        Task Update(Inventory inventory);
        Task Delete(int id);
    }
}
