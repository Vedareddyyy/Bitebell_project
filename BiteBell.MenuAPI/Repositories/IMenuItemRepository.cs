using BiteBell.MenuAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BiteBell.MenuAPI.Repositories
{
    public interface IMenuItemRepository
    {
        Task<IEnumerable<MenuItem>> GetAllAsync();
        Task<MenuItem> GetByIdAsync(int id);
        Task AddAsync(MenuItem item);
        Task UpdateAsync(MenuItem item);
        Task DeleteAsync(int id);
    }
}
