using System.Collections.Generic;
using System.Threading.Tasks;
using BiteBell.Models;

namespace BiteBell.Repositories
{
    public interface IMenuItemRepository
    {
        Task<IEnumerable<MenuItem>> GetAll();
        Task<MenuItem> GetById(int id);
        Task Add(MenuItem item);
        Task Update(MenuItem item);
        Task Delete(int id);
    }
}
