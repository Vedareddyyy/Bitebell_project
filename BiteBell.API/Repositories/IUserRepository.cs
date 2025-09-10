using System.Collections.Generic;
using System.Threading.Tasks;
using BiteBell.API.Models;
using BiteBell.Models;

namespace BiteBell.Repositories
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAll();
        Task<User?> GetById(Guid id);
        Task Add(User user);
        Task Update(User user);
        Task Delete(Guid id);

        Task<User> Login(LoginDTO loginDTO);
    }
}
