using System.Collections.Generic;
using System.Threading.Tasks;
using BiteBell.Models;

namespace BiteBell.Repositories
{
    public interface IPaymentRepository
    {
        Task<IEnumerable<Payment>> GetAll();
        Task<Payment?> GetById(int id);
        Task Add(Payment payment);
        Task Update(Payment payment);
        Task Delete(int id);
    }
}
