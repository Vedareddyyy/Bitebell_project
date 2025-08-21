using BiteBell.InventoryAPI.Models;

namespace BiteBell.InventoryAPI.Repositories
{
    public interface IInventoryRepository
    {
        Task<IEnumerable<Inventory>> GetAllAsync();
        Task<Inventory?> GetByIdAsync(int id);
        Task<Inventory> AddAsync(Inventory inventory);
        Task<Inventory?> UpdateAsync(Inventory inventory);
        Task<bool> DeleteAsync(int id);
    }
}
