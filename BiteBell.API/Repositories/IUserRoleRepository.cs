using System.Collections.Generic;
using System.Threading.Tasks;
using BiteBell.Models;

namespace BiteBell.Repositories
{
    public interface IUserRoleRepository
    {
        Task<IEnumerable<UserRole>> GetAll();
        Task<UserRole?> GetById(int id);
        Task Add(UserRole userRole);
        Task Update(UserRole userRole);
        Task Delete(int id);
    }
}
