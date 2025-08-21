using System.Collections.Generic;
using System.Threading.Tasks;
using BiteBell.Models;

namespace BiteBell.Repositories
{
    public interface IRoleRepository
    {
        Task<IEnumerable<Role>> GetAll();
        Task<Role?> GetById(int id);
        Task Add(Role role);
        Task Update(Role role);
        Task Delete(int id);
    }
}
